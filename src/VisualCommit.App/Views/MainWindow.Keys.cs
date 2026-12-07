using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using VisualCommit.App.ViewModels;
using VisualCommit.App.ViewModels.Commands;
using VisualCommit.App.Views.Shell;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Views;

// The window's keys (docs/phase-6-design.md 6.2, 6.3, D192, D213, D214): the router (KeyRouter)
// on the window's two passes, and what the window does for a key or a palette entry that moves
// the focus (IWindowKeyActions): the commit message, the filter, F6's regions.
public partial class MainWindow : IWindowKeyActions
{
    /// <summary>The pseudo-class of an element that shows the keyboard's frame (its focus came by Tab or the arrows).</summary>
    private const string FocusVisibleClass = ":focus-visible";

    private readonly KeyRegionNavigator _regions = new();
    private KeyRouter? _router;
    private bool _focusFollowed;
    private MainWindowViewModel? _shell;

    /// <summary>Where the focus lay as the active tab began to change: its region, that region's root (the panel) and whether it showed the keyboard's frame; null outside every region.</summary>
    private (KeyRegionRole Role, Control Root, bool Framed)? _focusAtSwitch;

    /// <summary>
    /// An element of the window other than the window itself has had the keyboard focus since the
    /// window opened: by a key, a click, a dialog, the palette, a menu or the start focus itself. Once
    /// set, no start focus is given (<see cref="OfferStartFocus"/>).
    /// </summary>
    private bool _hadFocus;

    /// <summary>
    /// The start focus's look has run in this window, whether or not it gave a focus: a window has one
    /// look (docs/phase-8a-design.md 13.1's ruling 131), so a later showing of the first-run screen is
    /// told by its announcement and gets no focus by the rule.
    /// </summary>
    private bool _startLooked;

    /// <summary>The start focus's wait for its window's front (D492, S2); null while none.</summary>
    private StartFrontWait? _frontWait;

    /// <summary>
    /// The offers of a wait that found the window in front while Avalonia held it inactive, kept for
    /// the look at its activation, which a new offer joins (D492, S2); null while none.
    /// </summary>
    private List<(Func<InputElement?> Target, Action Then)>? _lookOffers;

    /// <summary>
    /// The reader of the front the start focus waits on (D492): null, the product's, for the window's
    /// own (<c>WindowFront.Of</c>). Public for the tests: a test sets a <c>FakeWindowFront</c> before
    /// the first-run screen shows.
    /// </summary>
    public IWindowFront? StartFront { get; set; }

    /// <summary>The clock of the wait's age (D492); tests set a <c>ManualTimeProvider</c>.</summary>
    public TimeProvider StartFrontClock { get; set; } = TimeProvider.System;

    /// <summary>The wait's period while it is on (D492); else null.</summary>
    public TimeSpan? StartFrontPeriod => _frontWait?.Period;

    /// <summary>The log the start focus's lines go to: the session's, else none.</summary>
    private IAppLog StartLog => _shell?.Services.Log ?? NullAppLog.Instance;

    /// <summary>The window's reader of its front: the test's, else <see cref="WindowFront.Of"/>'s; null without a Win32 handle.</summary>
    private IWindowFront? FrontReader => StartFront ?? WindowFront.Of(this);

    /// <summary>The window's key router (6.3).</summary>
    private KeyRouter Router => _router ??= new KeyRouter(this);

    /// <summary>Focuses <c>CommitSummary</c> once the stage panel is laid out (6.3: the working-changes row is selected first).</summary>
    public void FocusCommitMessage() =>
        Dispatcher.UIThread.Post(
            () => VisibleTextBox("CommitSummary")?.Focus(NavigationMethod.Unspecified),
            DispatcherPriority.Loaded);

    /// <summary>Focuses <c>FilterBox</c>, its text selected (6.1's row 33).</summary>
    public void FocusFilter()
    {
        if (VisibleTextBox("FilterBox") is { } filter && filter.Focus(NavigationMethod.Tab))
        {
            filter.SelectAll();
        }
    }

    /// <summary>F6 and Shift+F6 (6.6).</summary>
    public void MoveFocusToRegion(bool backwards) => _regions.Move(this, FocusManager?.GetFocusedElement(), backwards);

    /// <summary>
    /// The first-run screen's start focus (D490, D492; docs/phase-8a-design.md 15.13.2's S1 to S3,
    /// 15.14.2's S2), which the screen's view offers as a showing first lies in the window. An offer
    /// made while the window's look waits for its front, or for the activation after it, joins that
    /// look. Else, when an element has had the keyboard focus since the window opened, or the window's
    /// one look has run (ruling 131), <paramref name="then"/> at once; else a look once the window is
    /// active (<see cref="FocusReturn.WhenActive"/>) and, for a window with a Win32 handle, in front:
    /// the window reads its front (<see cref="FrontReader"/>) and, behind another window, waits for it
    /// (<see cref="StartFrontWait"/>), with no focus given, no <paramref name="then"/> run and nothing
    /// said, until a read finds it in front. The look reads the rule's conditions again (nothing has had
    /// the focus, nothing or the window has it, no dialog is open, the latest joined offer's target gives
    /// an element shown and enabled), gives that element the focus without the keyboard's frame
    /// (<see cref="NavigationMethod.Unspecified"/>, as Windows shows no focus cue before a key is used),
    /// writes one line, and then calls every joined offer's <paramref name="then"/>, in the order
    /// offered, in every case but the window's close while it waits, or between the read that found it
    /// in front and its activation. The line names the element by its
    /// automation id at Info, or says at Debug why no focus was given; neither holds a word of the
    /// screen, nor do the lines of the front, which begin <c>Start focus front: </c>.
    /// </summary>
    internal void OfferStartFocus(Func<InputElement?> target, Action then)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(then);

        // First: an offer made while the look waits for the front, or for the activation after it,
        // waits beside it, whatever has had the focus meanwhile, so that no then runs before the look
        // (ruling 131, S2).
        if (_frontWait is { } waiting)
        {
            waiting.Join(target, then);
            return;
        }

        if (_lookOffers is { } pending)
        {
            pending.Add((target, then));
            return;
        }

        if (_hadFocus || _startLooked)
        {
            then();
            return;
        }

        FocusReturn.WhenActive(this, () => LookWhenInFront(target, then));
    }

    /// <summary>
    /// Inside <see cref="FocusReturn.WhenActive"/>'s callback: the wait or the look after it pending,
    /// the offer joins it; the one look run, the offer goes on; else the window's front read (no reader:
    /// D490's look at once).
    /// </summary>
    private void LookWhenInFront(Func<InputElement?> target, Action then)
    {
        if (_frontWait is { } waiting)
        {
            waiting.Join(target, then);
            return;
        }

        if (_lookOffers is { } pending)
        {
            pending.Add((target, then));
            return;
        }

        if (_startLooked)
        {
            then();
            return;
        }

        if (FrontReader is { } front)
        {
            var inFront = ReadStartFront(front);
            if (inFront == false)
            {
                _frontWait = new StartFrontWait(this, front, StartFrontClock, OnFrontWaitEnded);
                _frontWait.Join(target, then);
                StartLog.Info(StartFrontWait.NotInFrontLine);
                return;
            }

            if (inFront == true)
            {
                StartLog.Debug(StartFrontWait.InFrontLine);
            }
        }

        Look([(target, then)]);
    }

    /// <summary>The look's read of the front: true or false; null when it threw, its Warning written.</summary>
    private bool? ReadStartFront(IWindowFront front)
    {
        try
        {
            return front.IsInFront;
        }
        catch (Exception exception)
        {
            StartLog.Warning(StartFrontWait.ReadFailedLine(exception.GetType().Name), exception);
            return null;
        }
    }

    /// <summary>
    /// The wait's end: at the close its Debug line and nothing more; else its line and, the window
    /// active, the one look over the offers that waited; the window inactive, the offers kept for the
    /// look at its activation (<see cref="LookAfterTheWait"/>).
    /// </summary>
    private void OnFrontWaitEnded(StartFrontWait wait, StartFrontEnd how, Exception? failure)
    {
        _frontWait = null;
        if (how == StartFrontEnd.Closed)
        {
            StartLog.Debug(StartFrontWait.ClosedLine);
            return;
        }

        if (failure is not null)
        {
            StartLog.Warning(StartFrontWait.ReadFailedLine(failure.GetType().Name), failure);
        }
        else
        {
            StartLog.Info(StartFrontWait.InFrontAfterLine((long)wait.Waited.TotalMilliseconds));
        }

        List<(Func<InputElement?> Target, Action Then)> offers = [.. wait.Offers];
        if (IsActive)
        {
            Look(offers);
            return;
        }

        // In front, but Avalonia has not handled the activation yet: a new offer joins these, and the
        // front is read once more at the activation, which can come with the window behind again
        // (docs/phase-8a-design.md 15.9.1).
        _lookOffers = offers;
        FocusReturn.WhenActive(this, LookAfterTheWait);
    }

    /// <summary>
    /// The look at the activation after a wait that found the window in front while it was inactive:
    /// the front read once more; behind again, the wait again with every kept offer, its line written
    /// again; else (in front, or the read threw) the one look.
    /// </summary>
    private void LookAfterTheWait()
    {
        if (_lookOffers is not { } offers)
        {
            return;
        }

        _lookOffers = null;
        if (FrontReader is { } front && ReadStartFront(front) == false)
        {
            _frontWait = new StartFrontWait(this, front, StartFrontClock, OnFrontWaitEnded);
            foreach (var (target, then) in offers)
            {
                _frontWait.Join(target, then);
            }

            StartLog.Info(StartFrontWait.NotInFrontLine);
            return;
        }

        Look(offers);
    }

    /// <summary>
    /// The window's one look (ruling 131), when none has run: the latest offer's target that gives an
    /// element shown and enabled (<see cref="GiveStartFocus"/>); then every offer's then, in their order.
    /// </summary>
    private void Look(IReadOnlyList<(Func<InputElement?> Target, Action Then)> offers)
    {
        if (!_startLooked)
        {
            _startLooked = true;
            GiveStartFocus(() => LatestTarget(offers));
        }

        foreach (var (_, then) in offers)
        {
            then();
        }
    }

    /// <summary>
    /// The latest offer's target that gives an element shown and enabled; null when none does
    /// (docs/phase-8a-design.md 15.14.3). Within one window the screen's view is made when the screen
    /// first shows and is then hidden and shown again (the tabs share its view model, which
    /// <c>CommitGraphView</c>'s slot keeps as its content), so the offers of a window name the same
    /// element; were a view made again, it would offer again with a target of its own, and an earlier
    /// view's target, no longer shown, would be passed over.
    /// </summary>
    private static InputElement? LatestTarget(IReadOnlyList<(Func<InputElement?> Target, Action Then)> offers)
    {
        for (var i = offers.Count - 1; i >= 0; i--)
        {
            if (offers[i].Target() is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } shown)
            {
                return shown;
            }
        }

        return null;
    }

    /// <summary>The look of <see cref="OfferStartFocus"/>: the focus given to <paramref name="target"/>'s element when the rule's conditions hold, and its line.</summary>
    private void GiveStartFocus(Func<InputElement?> target)
    {
        var log = StartLog;
        var focused = FocusManager?.GetFocusedElement();
        var why = _hadFocus ? "an element has had the focus"
            : focused is not null && !ReferenceEquals(focused, this) ? "the focus is on an element"
            : _shell is { Dialogs.IsOpen: true } ? "a dialog is open"
            : null;
        if (why is null)
        {
            if (target() is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } element && element.Focus(NavigationMethod.Unspecified))
            {
                log.Info($"Start focus: {(element is Control control ? AutomationProperties.GetAutomationId(control) : null) ?? element.GetType().Name}.");
                return;
            }

            why = "no button to take it";
        }

        log.Debug($"Start focus: none ({why}).");
    }

    /// <summary>
    /// Any element's <c>GotFocus</c>, as it bubbles to the window: the region it lies in remembers it
    /// (6.6), and a focus of any element but the window ends the start focus's rule (<see cref="_hadFocus"/>).
    /// </summary>
    private void OnGotFocusInWindow(object? sender, FocusChangedEventArgs args)
    {
        if (!ReferenceEquals(args.Source, this))
        {
            _hadFocus = true;
        }

        _regions.Remember(args.Source);
    }

    /// <summary>
    /// The window's data context is set (once, by the session): the window's actions are its
    /// view model's (6.3), from then on each region remembers its last focused element (6.6), and a
    /// press by the keys that takes the focus away puts it somewhere (D462).
    /// </summary>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (!_focusFollowed)
        {
            _focusFollowed = true;
            AddHandler(GotFocusEvent, OnGotFocusInWindow, RoutingStrategies.Bubble, handledEventsToo: true);

            // A press by the keys that takes the focus away puts it somewhere (D462).
            FocusReturn.FollowKeyboardPresses(this);
        }

        if (DataContext is MainWindowViewModel shell)
        {
            shell.WindowActions = this;
        }

        FollowShell(DataContext as MainWindowViewModel);
    }

    private void FollowShell(MainWindowViewModel? shell)
    {
        if (ReferenceEquals(shell, _shell))
        {
            return;
        }

        if (_shell is not null)
        {
            _shell.PropertyChanging -= OnShellChanging;
            _shell.PropertyChanged -= OnShellChanged;
        }

        _shell = shell;
        _focusAtSwitch = null;
        if (shell is not null)
        {
            shell.PropertyChanging += OnShellChanging;
            shell.PropertyChanged += OnShellChanged;
        }
    }

    /// <summary>
    /// The active tab is about to change: where the focus lies now, outside a menu (as a dialog
    /// keeps it, D104). The panels are the tabs' shared views, and the switch gives them the other
    /// tab's data: a focused row of a list leaves the window with the list's rows, a panel the
    /// other tab does not show hides with its focused element, and the focus is then on nothing.
    /// </summary>
    private void OnShellChanging(object? sender, PropertyChangingEventArgs e)
    {
        if (e.PropertyName != nameof(MainWindowViewModel.ActiveTab))
        {
            return;
        }

        var focused = MenuLayer.FocusOutsideMenus(FocusManager?.GetFocusedElement()) as Control;
        _focusAtSwitch = focused is not null && KeyRegion.RootOf(focused) is { } root
            ? (KeyRegion.GetRole(root), root, focused.Classes.Contains(FocusVisibleClass))
            : null;
    }

    /// <summary>
    /// The active tab has changed while the focus lay in a region: once the layout shows the new
    /// tab, and after what its views ask for themselves at the same priority (a dashboard's list, an
    /// open diff's text), a focus the switch took away goes to that region (<see cref="FocusAfterSwitch"/>).
    /// </summary>
    private void OnShellChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainWindowViewModel.ActiveTab) || _focusAtSwitch is not { } before)
        {
            return;
        }

        _focusAtSwitch = null;

        // Not while the window is inactive: a focus given then would be the one it comes back with (D462).
        Dispatcher.UIThread.Post(
            () => Dispatcher.UIThread.Post(() => FocusReturn.WhenActive(this, () => FocusAfterSwitch(before)), DispatcherPriority.Loaded),
            DispatcherPriority.Loaded);
    }

    /// <summary>
    /// After a switch of tabs that took the focus away from a region (nothing, the window or an
    /// element no longer shown has it, and no dialog is open): the focus goes to that region's
    /// target in the tab now shown, as F6 would give it without its memory of the other tab's
    /// element (D213), when the tab shows the same panel with a repository of its own; else to the
    /// graph area's target. A tab without a repository (a welcome page, the first-run screen, a tab
    /// still opening) shows only the panels' empty stand-ins, so its graph area's target is taken
    /// there. It comes with the keyboard's frame when the element that lost it had the frame. A tab
    /// still opening has no graph area's target, and the focus stays where it is; a focus the user
    /// or a view has placed meanwhile stays too.
    /// </summary>
    private void FocusAfterSwitch((KeyRegionRole Role, Control Root, bool Framed) before)
    {
        var focused = FocusManager?.GetFocusedElement();
        if (_shell is not { Dialogs.IsOpen: false }
            || !(focused is null || ReferenceEquals(focused, this) || focused is Visual { IsEffectivelyVisible: false } || focused is InputElement { IsEffectivelyEnabled: false }))
        {
            return;
        }

        var target = before.Role != KeyRegionRole.GraphArea && _shell.ActiveTab.HasRepository
            && before.Root.IsEffectivelyVisible && before.Root.IsAttachedToVisualTree()
            ? KeyRegionNavigator.MarkedTargetIn(before.Role, before.Root)
            : null;
        target ??= this.GetVisualDescendants().OfType<CommitGraphView>().FirstOrDefault(view => view.IsEffectivelyVisible)?.GraphAreaFocusTarget();
        if (target is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true })
        {
            target.Focus(before.Framed ? NavigationMethod.Tab : NavigationMethod.Unspecified);
        }
    }

    /// <summary>
    /// The window's bubbling pass (phase 5 design 1.3, D163), which the window's constructor adds:
    /// the toolbar's Undo and Redo by the platform's keys, after a text box or the conflict
    /// resolver had them first (<see cref="KeyRouter.OnBubble"/>).
    /// </summary>
    private void OnKeyBubble(object? sender, KeyEventArgs e) => Router.OnBubble(sender, e);

    /// <summary>
    /// The window's tunnelling pass, with <c>handledEventsToo</c>, which the window's constructor
    /// adds: the router's fixed set (<see cref="KeyRouter.OnTunnel"/>, 6.1, 6.3).
    /// </summary>
    private void OnKeyTunnel(object? sender, KeyEventArgs e) => Router.OnTunnel(sender, e);

    private TextBox? VisibleTextBox(string name) =>
        this.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(box => box.Name == name && box.IsEffectivelyVisible && box.IsEffectivelyEnabled);
}
