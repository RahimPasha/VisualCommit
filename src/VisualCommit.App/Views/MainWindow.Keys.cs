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

    // D492's seam (docs/phase-8a-design.md 15.14.3), as the contract's stub (15.14.4): the look reads
    // none of the three yet, and StartFrontPeriod is always null.

    /// <summary>
    /// The reader of the front the start focus waits on (D492): null, the product's, for the window's
    /// own (<c>WindowFront.Of</c>). Public for the tests: a test sets a <c>FakeWindowFront</c> before
    /// the first-run screen shows.
    /// </summary>
    public IWindowFront? StartFront { get; set; }

    /// <summary>The clock of the wait's age (D492); tests set a <c>ManualTimeProvider</c>.</summary>
    public TimeProvider StartFrontClock { get; set; } = TimeProvider.System;

    /// <summary>The wait's period while it is on (D492); else null.</summary>
    public TimeSpan? StartFrontPeriod => null;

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
    /// The first-run screen's start focus (D490; docs/phase-8a-design.md 15.13.2's S1 to S3), which the
    /// screen's view offers as a showing first lies in the window: when an element has had the keyboard
    /// focus since the window opened, or the window's one look has run (ruling 131),
    /// <paramref name="then"/> at once; else a look once the window is
    /// active (<see cref="FocusReturn.WhenActive"/>: at once for a window that started behind another,
    /// which Avalonia holds active), which reads the rule's conditions again (nothing has had the
    /// focus, nothing or the window has it, no dialog is open, <paramref name="target"/> gives an
    /// element shown and enabled), gives that element the focus without the keyboard's frame
    /// (<see cref="NavigationMethod.Unspecified"/>, as Windows shows no focus cue before a key is used),
    /// writes one line, and calls <paramref name="then"/> in every case. The line names the element by
    /// its automation id at Info, or says at Debug why no focus was given; neither holds a word of the
    /// screen.
    /// </summary>
    internal void OfferStartFocus(Func<InputElement?> target, Action then)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(then);
        if (_hadFocus || _startLooked)
        {
            then();
            return;
        }

        FocusReturn.WhenActive(this, () =>
        {
            // The first look to run is the window's only one: another that waited beside it for the
            // window's activation only goes on.
            if (!_startLooked)
            {
                _startLooked = true;
                GiveStartFocus(target);
            }

            then();
        });
    }

    /// <summary>The look of <see cref="OfferStartFocus"/>: the focus given to <paramref name="target"/>'s element when the rule's conditions hold, and its line.</summary>
    private void GiveStartFocus(Func<InputElement?> target)
    {
        var log = _shell?.Services.Log ?? NullAppLog.Instance;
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
