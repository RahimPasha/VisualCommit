using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using VisualCommit.App.Accessibility;
using VisualCommit.App.ViewModels.GitSetup;

namespace VisualCommit.App.Views.Shell;

/// <summary>
/// The first-run screen's view. "Check again" is disabled while it searches, which drops the
/// keyboard focus: when the search ends with the focus on nothing or on the window, the button
/// takes it again, as by Tab when the button that started the search, "Check again" or "Use the Git
/// on the PATH" ("Use the Git it found"), had the keyboard outline as it was pressed (D462); or, the
/// screen gone, the graph area's focus target takes it. "Choose git.exe…" is disabled while its
/// file dialog is open and its file is probed: a cancelled pick or a refused file starts no search,
/// so the button takes the focus back itself once its run has ended, in the same way. The screen
/// hidden while it holds the focus gives it to the graph area's target too.
/// <para>
/// A showing is told by one channel (D490; docs/phase-8a-design.md 15.13.2's S1 and G1 as amended,
/// 15.13.3). Once the view first lies in its window, shown, with a showing begun (at start, after a
/// search that ends on one of its states while git had worked, after "Details…" undoes "Continue
/// without it", and at the first switch to an empty tab of a showing that began while a repository tab
/// was active), it offers its window the start focus (<c>MainWindow.OfferStartFocus</c>, at Loaded):
/// in a window where nothing has had the keyboard focus, the screen's first button takes it, once the
/// window is in front (D492). Then, at Background, after the turn's focus moves, and once the window is
/// active, it decides: with the keyboard focus inside the screen, whose group's name is its message
/// (S4), the focus says the showing and nothing is announced; otherwise, where the window announces
/// (D474 (2), D476), its title and then its body, each held for the window's front, once. Either way
/// the showing counts as its title asked, for G2 and G4.
/// </para>
/// <para>
/// Where its window announces (docs/phase-8a-design.md 15.1.4's G2 and G3, 15.3.3) it also tells a
/// screen reader, each held for the front: a new title while it shows (G2); each new text of the error
/// line (G3); and the title again after a search that began while the view showed and ended on the
/// state it began on (G4; D489; docs/phase-8a-design.md 15.12): the focus given back to the button that
/// started it goes onto the element a reader is already on, which Narrator does not speak, so without
/// G4 a press of "Check again" has no audible answer. When the screen hides, the window withdraws its
/// texts, the showing's and the error line's, so that a text of a screen that has gone is never said
/// or held. The title and the error line are polite live regions only where the window has no backend
/// (their <c>Speech.LiveText</c>); there a search that ends where it began says nothing.
/// </para>
/// </summary>
public partial class GitSetupView : UserControl
{
    private const string TitleSlot = "title";
    private const string BodySlot = "body";
    private const string ErrorSlot = "error";

    /// <summary>Says the screen's requests once per dispatcher turn, after the turn's focus moves.</summary>
    private readonly SpeechTurn _turn;

    private GitSetupViewModel? _viewModel;
    private IAsyncRelayCommand? _checkAgain;

    /// <summary>The screen showed when the running search started: its end may give the focus back here.</summary>
    private bool _shownWhenSearchStarted;

    /// <summary>The button that started the search had the keyboard outline as it was pressed: the focus goes back as by Tab.</summary>
    private bool _pressedWithKeys;

    /// <summary>The view model's <see cref="GitSetupViewModel.IsShown"/> as last seen: its change from false to true begins a showing.</summary>
    private bool _shown;

    /// <summary>A showing has begun whose view has not yet been shown in its window: its start focus and its decision are not posted yet.</summary>
    private bool _showingUntold;

    /// <summary>A showing's decision is posted and has not run (D490): until it runs, a new title waits for it, and a hide ends it.</summary>
    private bool _decisionPending;

    /// <summary>How many showings have posted their decision: a decision acts only for the latest one.</summary>
    private int _showings;

    /// <summary>The view handles its own <see cref="Layoutable.LayoutUpdated"/>: only while a showing is untold.</summary>
    private bool _watchesLayout;

    /// <summary>The title last asked for, by G1, G2 or G4, or told by the focus at a showing's decision: a title other than it is a new state's (G2).</summary>
    private string? _titleAsked;

    /// <summary>How many times G1 or G2 has asked for the title, a showing told by the focus counted as one: a search's end reads whether its run asked one (G4).</summary>
    private int _titleAsks;

    /// <summary><see cref="_titleAsks"/> as the running search started.</summary>
    private int _titleAsksAtSearchStart;

    /// <summary>The error line's text as last seen: a new text that is not empty is asked for (G3).</summary>
    private string? _errorSeen;

    public GitSetupView()
    {
        InitializeComponent();
        _turn = new SpeechTurn(this);
        DataContextChanged += (_, _) => Watch(DataContext as GitSetupViewModel);
        GitSetupCheckAgainButton.Click += (_, _) => _pressedWithKeys = PressedWithKeys(GitSetupCheckAgainButton);

        // Its command drops the setting and always starts a search, whose end reads the flag.
        GitSetupUsePathButton.Click += (_, _) => _pressedWithKeys = PressedWithKeys(GitSetupUsePathButton);
        GitSetupChooseButton.Click += OnChooseClick;
    }

    /// <summary>Runs before the button's command: whether the press came with the keyboard outline (<c>:focus-visible</c>).</summary>
    private static bool PressedWithKeys(Button button) => button.IsFocused && button.Classes.Contains(":focus-visible");

    /// <summary>
    /// Runs before Choose's command: once the run has ended with the focus lost (a cancelled pick, a
    /// refused file), the button takes it back, as by Tab when it had the keyboard outline as it was
    /// pressed. A run that found git hides the button, and the search's end has placed the focus.
    /// </summary>
    private void OnChooseClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel is not { } viewModel)
        {
            return;
        }

        var withKeys = PressedWithKeys(GitSetupChooseButton);
        FocusReturn.AfterRun(
            viewModel.ChooseCommand,
            this,
            () => GitSetupChooseButton,
            withKeys ? NavigationMethod.Tab : NavigationMethod.Unspecified,
            FocusReturn.LostFrom(TopLevel.GetTopLevel(this), GitSetupChooseButton, static () => true));
    }

    private void Watch(GitSetupViewModel? viewModel)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        if (_checkAgain is not null)
        {
            _checkAgain.PropertyChanged -= OnCheckAgainChanged;
        }

        _viewModel = viewModel;
        _checkAgain = viewModel?.CheckAgainCommand;
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        if (_checkAgain is not null)
        {
            _checkAgain.PropertyChanged += OnCheckAgainChanged;
        }

        // A view model already shown begins a showing (the view is made after the first state that
        // shows the screen). Nothing is decided here: the view is in no window yet when its data
        // context comes, so it is decided once the view is in its window and shown (15.3.3). A text
        // already on the error line is no news.
        _shown = viewModel?.IsShown == true;
        _showingUntold = _shown;
        _decisionPending = false;
        _titleAsked = null;
        _errorSeen = viewModel?.ErrorText;
        WatchLayout();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AskShowingWhenShown();
    }

    /// <summary>A layout pass while a showing is untold: the view may be shown now (Avalonia's own visibility event is internal).</summary>
    private void OnLayoutUpdated(object? sender, EventArgs e) => AskShowingWhenShown();

    /// <summary>Handles <see cref="Layoutable.LayoutUpdated"/> while a showing is untold, and only then.</summary>
    private void WatchLayout()
    {
        if (_showingUntold && !_watchesLayout)
        {
            LayoutUpdated += OnLayoutUpdated;
            _watchesLayout = true;
        }
        else if (!_showingUntold && _watchesLayout)
        {
            LayoutUpdated -= OnLayoutUpdated;
            _watchesLayout = false;
        }
    }

    /// <summary>
    /// The first moment the view is in its window and effectively visible with a showing untold
    /// (D490; docs/phase-8a-design.md 15.13.3): the showing's decision becomes pending, and at Loaded,
    /// once the layout that showed the view has run, the view offers its window the start focus
    /// (<c>MainWindow.OfferStartFocus</c>, with <see cref="StartTarget"/>), which then posts the
    /// decision at Background (<see cref="DecideShowing"/>), after the turn's other focus moves (a
    /// switch of tabs gives its focus at Loaded too). The offer's continuation, which posts the
    /// decision, runs after the window's look, so at a start behind another window only once the
    /// window is in front (D492; docs/phase-8a-design.md 15.14.2's S2 and G1 as amended), never while
    /// the look waits for the front. In a window that is no <see cref="MainWindow"/> the
    /// decision is posted at once. The decision reads the focus once the window is active
    /// (<see cref="FocusReturn.WhenActive"/>), as the focus moves do: the platform's deactivation takes
    /// the focus from the window (Avalonia's <c>TopLevel</c> sets it to nothing) and its activation gives
    /// it back, so a decision read in between would find no focus and announce a showing that the focus
    /// given back tells too, the message twice (docs/phase-8a-design.md 15.13.6's (d)).
    /// </summary>
    private void AskShowingWhenShown()
    {
        if (!_showingUntold || _viewModel is not { IsShown: true } || TopLevel.GetTopLevel(this) is not { } topLevel || !IsEffectivelyVisible)
        {
            return;
        }

        _showingUntold = false;
        WatchLayout();
        _decisionPending = true;
        var showing = ++_showings;
        void PostDecision() => Dispatcher.UIThread.Post(() => FocusReturn.WhenActive(topLevel, () => DecideShowing(showing)), DispatcherPriority.Background);
        if (topLevel is MainWindow window)
        {
            Dispatcher.UIThread.Post(() => window.OfferStartFocus(StartTarget, PostDecision), DispatcherPriority.Loaded);
        }
        else
        {
            PostDecision();
        }
    }

    /// <summary>The element the start focus goes to: the graph area's focus target, the screen's first button shown, when it lies inside this view, shown; else null.</summary>
    private InputElement? StartTarget() =>
        IsEffectivelyVisible && this.FindAncestorOfType<CommitGraphView>()?.GraphAreaFocusTarget() is { } target && this.IsVisualAncestorOf(target)
            ? target
            : null;

    /// <summary>
    /// A showing's decision (D490; docs/phase-8a-design.md 15.13.2's G1 as amended): nothing when the
    /// showing has ended (the screen hid) or a later one has begun; else the showing counts as its title
    /// asked, and when the keyboard focus lies inside the view, the focus says the screen's message and
    /// nothing is announced, while otherwise the title and the body are (G1). The title and the body
    /// are the view model's as they are now: a new title that came while the decision was pending waited
    /// for it.
    /// </summary>
    private void DecideShowing(int showing)
    {
        if (!_decisionPending || showing != _showings || _viewModel is not { IsShown: true } viewModel)
        {
            return;
        }

        _decisionPending = false;
        if (IsKeyboardFocusWithin)
        {
            _titleAsked = viewModel.Title;
            _titleAsks++;
            return;
        }

        AskShowing(viewModel);
    }

    /// <summary>
    /// G1: the title, then the body when it has one, each <c>GitSetup</c>, All, held for the front, so
    /// that neither takes the other's place; a title and a body are never of two states. Each is said
    /// once.
    /// </summary>
    private void AskShowing(GitSetupViewModel viewModel)
    {
        _titleAsked = viewModel.Title;
        _titleAsks++;
        _turn.Ask(TitleSlot, new SpeechRequest(viewModel.Title, SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true));
        if (string.IsNullOrEmpty(viewModel.Body))
        {
            _turn.Drop(BodySlot);
        }
        else
        {
            _turn.Ask(BodySlot, new SpeechRequest(viewModel.Body, SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true));
        }
    }

    /// <summary>
    /// <see cref="GitSetupViewModel.IsShown"/> changed: from false to true a showing begins (decided
    /// once the view is shown, G1); from true to false it ends, a decision still pending with it, and
    /// the window's backend withdraws the screen's texts, <c>GitSetup</c>'s and <c>GitSetupError</c>'s,
    /// in one call, so that what waited behind them is raised only once both are gone
    /// (docs/phase-8a-design.md 15.8.2, "Withdrawn"; the lead's ruling A). A switch of tabs neither
    /// begins nor ends one: the screen is the window's.
    /// </summary>
    private void OnShownChanged(GitSetupViewModel viewModel)
    {
        var shown = viewModel.IsShown;
        if (shown == _shown)
        {
            return;
        }

        _shown = shown;
        _showingUntold = shown;
        _decisionPending = false;
        _titleAsked = null;
        WatchLayout();
        if (!shown)
        {
            Speech.Withdraw(this, SpeechActivities.GitSetup, SpeechActivities.GitSetupError);
        }
    }

    /// <summary>
    /// G2: while the screen shows, its showing told, a title other than the last one asked for, MostRecent,
    /// held; but while the turn still holds G1's body, G1 again with the new state's title and body. A
    /// state that begins a showing is told once, by its decision (its <c>IsShown</c> comes before its
    /// title), and a title that comes while the decision is pending waits for it (D490).
    /// </summary>
    private void OnTitleChanged(GitSetupViewModel viewModel)
    {
        var title = viewModel.Title;
        if (!_shown || _showingUntold || _decisionPending || string.IsNullOrEmpty(title) || string.Equals(title, _titleAsked, StringComparison.Ordinal))
        {
            return;
        }

        if (_turn.Holds(BodySlot))
        {
            AskShowing(viewModel);
            return;
        }

        _titleAsked = title;
        _titleAsks++;
        _turn.Ask(TitleSlot, new SpeechRequest(title, SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true));
    }

    /// <summary>
    /// G4 (D489; docs/phase-8a-design.md 15.12.2): a search that began while the view showed has ended
    /// with the screen still shown, its showing told, and no title asked since the search began (a
    /// search that changed the state asked its title by G2, one that began a showing by its decision):
    /// the title again, MostRecent, held for the front, in the title's slot, so that the turn's job says
    /// it after the focus is given back. The body is not asked again.
    /// </summary>
    private void AskTitleAgain()
    {
        if (!_shown || _showingUntold || _decisionPending || _titleAsks != _titleAsksAtSearchStart || _viewModel is not { IsShown: true } viewModel)
        {
            return;
        }

        var title = viewModel.Title;
        if (string.IsNullOrEmpty(title))
        {
            return;
        }

        _titleAsked = title;
        _turn.Ask(TitleSlot, new SpeechRequest(title, SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true));
    }

    /// <summary>G3: a new text of the error line, not empty, on its own activity, MostRecent, held; an empty one takes back what the line asked in the turn.</summary>
    private void OnErrorChanged(GitSetupViewModel viewModel)
    {
        var error = viewModel.ErrorText;
        if (string.IsNullOrEmpty(error))
        {
            _errorSeen = null;
            _turn.Drop(ErrorSlot);
            return;
        }

        if (string.Equals(error, _errorSeen, StringComparison.Ordinal))
        {
            return;
        }

        _errorSeen = error;
        _turn.Ask(ErrorSlot, new SpeechRequest(error, SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true));
    }

    private void OnCheckAgainChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IAsyncRelayCommand.IsRunning) || _checkAgain is not { } command)
        {
            return;
        }

        if (command.IsRunning)
        {
            _shownWhenSearchStarted = IsEffectivelyVisible;
            _titleAsksAtSearchStart = _titleAsks;
            return;
        }

        if (_shownWhenSearchStarted)
        {
            _shownWhenSearchStarted = false;
            var withKeys = _pressedWithKeys;
            _pressedWithKeys = false;
            Dispatcher.UIThread.Post(() => GiveFocusBack(withKeys), DispatcherPriority.Loaded);

            // After the post: the turn's job (Background) says it once the focus is back (Loaded).
            AskTitleAgain();
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GitSetupViewModel.IsShown) && _viewModel is { IsShown: false } && IsKeyboardFocusWithin)
        {
            Dispatcher.UIThread.Post(FocusGraphArea, DispatcherPriority.Loaded);
        }

        if (_viewModel is not { } viewModel)
        {
            return;
        }

        switch (e.PropertyName)
        {
            case nameof(GitSetupViewModel.IsShown):
                OnShownChanged(viewModel);
                break;
            case nameof(GitSetupViewModel.Title):
                OnTitleChanged(viewModel);
                break;
            case nameof(GitSetupViewModel.ErrorText):
                OnErrorChanged(viewModel);
                break;
        }
    }

    /// <summary>
    /// The search ended: with the focus on nothing or the window, "Check again" takes it again, as
    /// by Tab when <paramref name="withKeys"/>, or, the screen gone, the graph area's target.
    /// </summary>
    private void GiveFocusBack(bool withKeys)
    {
        var focused = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
        if (focused is not null && focused is not TopLevel)
        {
            return;
        }

        if (GitSetupCheckAgainButton is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true }
            && GitSetupCheckAgainButton.Focus(withKeys ? NavigationMethod.Tab : NavigationMethod.Unspecified))
        {
            return;
        }

        FocusGraphArea();
    }

    private void FocusGraphArea() =>
        this.FindAncestorOfType<CommitGraphView>()?.GraphAreaFocusTarget()?.Focus(NavigationMethod.Unspecified);
}
