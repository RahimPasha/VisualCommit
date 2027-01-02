using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels.Commands;
using VisualCommit.App.ViewModels.Graph;
using VisualCommit.App.Views.Dialogs;
using VisualCommit.Core.Git;

namespace VisualCommit.App.Views.Commands;

/// <summary>
/// The command palette's view (<c>CommandPalette</c>, docs/phase-6-design.md 5.2, 5.3, 5.8):
/// its box takes the focus on opening (the caret at the end) and keeps it; on the box's
/// tunnelling pass Up and Down move the highlight by one, wrapping, PageUp and PageDown by
/// <see cref="CommandPaletteViewModel.PageRows"/>, stopping at the ends, and Enter runs the
/// highlighted entry, each handled; Home, End, Left, Right and the text keys stay the box's. The
/// pointer: moving over a row highlights it, a press and release on one row runs it, the wheel
/// scrolls the list, a press outside the card cancels the palette and is handled (KD15).
/// <para>
/// Where its window announces (D474 (2), D476, D482; docs/phase-8a-design.md 15.1.4's P1 to P4,
/// 15.3.3), it tells a screen reader the highlighted entry (<see cref="SpokenWords"/>): as it opens,
/// once the box has the focus; at each move by Down, Up, PageDown or PageUp, at once; after the typing
/// has paused for <see cref="TypingPause"/>, when the entry is not the last one asked for; and
/// "No matches" once when the typed text leaves none. The pointer's highlight and the items built
/// again ask for nothing. Without the backend nothing is asked, as before.
/// </para>
/// </summary>
public partial class CommandPaletteView : DialogView
{
    /// <summary>
    /// The pause after the last typed letter before the palette says its highlighted entry, or
    /// "No matches" (D476, D482; docs/phase-8a-design.md 15.1.4, P2 and P4): the search box's own
    /// delay for commits.
    /// </summary>
    public static readonly TimeSpan TypingPause = SearchViewModel.DelayOf(SearchMode.Commits);

    /// <summary>The slot of the palette's one request per turn (<see cref="SpeechTurn"/>).</summary>
    private const string HighlightSlot = "highlight";

    /// <summary>
    /// <see cref="_spokenKey"/> once "No matches" was asked for: the key separator alone, which no
    /// entry's key is, every key starting with its entry's label.
    /// </summary>
    private static readonly string NoMatchesKey = PaletteEntry.KeySeparator.ToString();

    /// <summary>Says the palette's request once per dispatcher turn, after the turn's focus moves.</summary>
    private readonly SpeechTurn _turn;

    /// <summary>Runs once the typing has paused for <see cref="TypingPause"/> (P2, P4).</summary>
    private readonly DispatcherTimer _typingPause;

    private CommandPaletteViewModel? _viewModel;
    private ListBoxItem? _pressed;

    /// <summary>
    /// The <see cref="PaletteEntry.Key"/> of the entry the view last asked for, <see cref="NoMatchesKey"/>
    /// once it asked for "No matches", null before the first ask of an opening.
    /// </summary>
    private string? _spokenKey;

    /// <summary>A palette was opened whose highlighted entry has not been asked for: the box's next focus asks (P3).</summary>
    private bool _openingUntold;

    public CommandPaletteView()
    {
        InitializeComponent();
        _turn = new SpeechTurn(this);
        _typingPause = new DispatcherTimer { Interval = TypingPause };
        _typingPause.Tick += OnTypingPaused;
        CommandPaletteBox.AddHandler(KeyDownEvent, OnBoxKeyDown, RoutingStrategies.Tunnel);
        CommandPaletteBox.AddHandler(GotFocusEvent, OnBoxGotFocus);
        PaletteBackdrop.AddHandler(PointerPressedEvent, OnBackdropPressed, RoutingStrategies.Tunnel);
        CommandPaletteList.AddHandler(PointerMovedEvent, OnListPointerMoved, RoutingStrategies.Tunnel, handledEventsToo: true);
        CommandPaletteList.AddHandler(PointerPressedEvent, OnListPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        CommandPaletteList.AddHandler(PointerReleasedEvent, OnListReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
        DataContextChanged += (_, _) => Follow(DataContext as CommandPaletteViewModel);
    }

    protected override TextBox? InitialTextBox => CommandPaletteBox;

    /// <summary>
    /// What a screen reader is told of an entry (docs/phase-8a-design.md 15.1.4): its label, then its
    /// key where it has one, then a disabled entry's reason where it has one, joined by
    /// <see cref="GraphRowSpeech.Separator"/>; no word for "disabled". The row's own name, accelerator
    /// key and help text, as its row shows them.
    /// </summary>
    public static string SpokenWords(PaletteEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var words = entry.Label;
        if (entry.KeyText is { } key)
        {
            words += GraphRowSpeech.Separator + key;
        }

        // The menus' own test of a reason before they show it: a disabled entry's, not empty.
        if (!string.IsNullOrEmpty(entry.ToolTip))
        {
            words += GraphRowSpeech.Separator + entry.ToolTip;
        }

        return words;
    }

    /// <summary>The view leaves its window (the palette closed): the pause says nothing after it.</summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _typingPause.Stop();
    }

    private void Follow(CommandPaletteViewModel? viewModel)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelChanged;
            _viewModel.SelectQueryRequested -= OnSelectQueryRequested;
        }

        _viewModel = viewModel;
        if (viewModel is not null)
        {
            viewModel.PropertyChanged += OnViewModelChanged;
            viewModel.SelectQueryRequested += OnSelectQueryRequested;
        }

        // A new opening (P3): nothing asked for it yet; what an earlier palette asked is not said.
        _typingPause.Stop();
        _turn.Drop(HighlightSlot);
        _spokenKey = null;
        _openingUntold = viewModel is not null;
    }

    /// <summary>The highlight moved: its row scrolls whole into view (5.8). The typed text changed: the pause begins again (P2, P4).</summary>
    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CommandPaletteViewModel.HighlightedIndex) && _viewModel is { HighlightedIndex: >= 0 and var index })
        {
            CommandPaletteList.ScrollIntoView(index);
        }
        else if (e.PropertyName == nameof(CommandPaletteViewModel.Query))
        {
            _typingPause.Stop();
            _typingPause.Start();
        }
    }

    /// <summary>
    /// The box's first focus after the palette opened (P3): the highlighted entry, MostRecent, so that
    /// it follows the box's own focus speech; "No matches" were nothing highlighted. A later focus of
    /// the box (a focus given back, the window activated again) asks nothing.
    /// </summary>
    private void OnBoxGotFocus(object? sender, FocusChangedEventArgs e)
    {
        if (!_openingUntold || _viewModel is not { } palette)
        {
            return;
        }

        _openingUntold = false;
        AskFor(palette.Highlighted, SpeechProcessing.MostRecent);
    }

    /// <summary>
    /// The typing has paused (P2, P4): the highlighted entry, MostRecent, when it is not the last one
    /// asked for; "No matches" when nothing is highlighted and it was not the last thing asked for;
    /// otherwise nothing.
    /// </summary>
    private void OnTypingPaused(object? sender, EventArgs e)
    {
        _typingPause.Stop();
        if (_viewModel is not { } palette)
        {
            return;
        }

        if (palette.Highlighted is { } entry)
        {
            if (!string.Equals(entry.Key, _spokenKey, StringComparison.Ordinal))
            {
                AskFor(entry, SpeechProcessing.MostRecent);
            }
        }
        else if (!string.Equals(_spokenKey, NoMatchesKey, StringComparison.Ordinal))
        {
            AskFor(null, SpeechProcessing.MostRecent);
        }
    }

    /// <summary>
    /// After a move by key (P1): when an entry is highlighted and the press moved the highlight or left
    /// highlighted an entry other than the last one asked for, the entry at once, ImportantMostRecent,
    /// and the pause stops; otherwise nothing changes, the pause included.
    /// </summary>
    private void AfterMove(CommandPaletteViewModel palette, string? keyBefore)
    {
        if (palette.Highlighted is { } entry
            && (!string.Equals(entry.Key, keyBefore, StringComparison.Ordinal) || !string.Equals(entry.Key, _spokenKey, StringComparison.Ordinal)))
        {
            _typingPause.Stop();
            AskFor(entry, SpeechProcessing.ImportantMostRecent);
        }
    }

    /// <summary>Asks the turn for <paramref name="entry"/>'s words, or "No matches" for null, and keeps its key as the last one asked for, whether or not a reader listens.</summary>
    private void AskFor(PaletteEntry? entry, SpeechProcessing processing)
    {
        var (words, key) = entry is null
            ? (CommandPaletteViewModel.NoMatchesText, NoMatchesKey)
            : (SpokenWords(entry), entry.Key);
        _spokenKey = key;
        _turn.Ask(HighlightSlot, new SpeechRequest(words, SpeechActivities.Palette, processing));
    }

    /// <summary>Mod+Shift+P while the palette is the top dialog (6.3, KD20): the box's whole text is selected.</summary>
    private void OnSelectQueryRequested(object? sender, EventArgs e) => CommandPaletteBox.SelectAll();

    private void OnBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (_viewModel is not { } palette || e.KeyModifiers != KeyModifiers.None)
        {
            return;
        }

        // The highlighted entry before the press: a move by key is heard when it moved the highlight (P1).
        var keyBefore = palette.Highlighted?.Key;
        switch (e.Key)
        {
            case Key.Up:
                palette.MoveHighlight(-1, wrap: true);
                AfterMove(palette, keyBefore);
                break;
            case Key.Down:
                palette.MoveHighlight(1, wrap: true);
                AfterMove(palette, keyBefore);
                break;
            case Key.PageUp:
                palette.MoveHighlight(-CommandPaletteViewModel.PageRows, wrap: false);
                AfterMove(palette, keyBefore);
                break;
            case Key.PageDown:
                palette.MoveHighlight(CommandPaletteViewModel.PageRows, wrap: false);
                AfterMove(palette, keyBefore);
                break;
            case Key.Enter:
                palette.RunHighlighted();
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    /// <summary>A press on the backdrop outside the card cancels the palette; neither it nor its release reaches what lies under it (KD15).</summary>
    private void OnBackdropPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source is Visual source && (ReferenceEquals(source, CommandPaletteCard) || CommandPaletteCard.IsVisualAncestorOf(source)))
        {
            return;
        }

        e.Handled = true;
        _viewModel?.Cancel();
    }

    /// <summary>The pointer's move over a row highlights it (5.8): the highlight follows the pointer, there is no hover look.</summary>
    private void OnListPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_viewModel is { } palette && RowAt(e.Source) is { } row && CommandPaletteList.IndexFromContainer(row) is >= 0 and var index)
        {
            palette.HighlightedIndex = index;
        }
    }

    private void OnListPressed(object? sender, PointerPressedEventArgs e)
    {
        _pressed = RowAt(e.Source);
        if (_pressed is not null && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && _viewModel is { } palette
            && CommandPaletteList.IndexFromContainer(_pressed) is >= 0 and var index)
        {
            palette.HighlightedIndex = index;
        }
    }

    /// <summary>A press and release on one row runs its entry (5.8); a disabled one does nothing and the palette stays.</summary>
    private void OnListReleased(object? sender, PointerReleasedEventArgs e)
    {
        var pressed = _pressed;
        _pressed = null;
        if (pressed is null || e.InitialPressMouseButton != MouseButton.Left || !ReferenceEquals(RowAt(e.Source), pressed))
        {
            return;
        }

        if (pressed.DataContext is PaletteEntry entry)
        {
            _viewModel?.Run(entry);
        }

        // The box keeps the focus (the rows take none, 5.8).
        e.Handled = true;
    }

    private static ListBoxItem? RowAt(object? source) =>
        (source as Visual)?.GetSelfAndVisualAncestors().OfType<ListBoxItem>().FirstOrDefault();
}
