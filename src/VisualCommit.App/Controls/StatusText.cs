using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;
using VisualCommit.App.ViewModels.Operations;

namespace VisualCommit.App.Controls;

/// <summary>
/// The status bar's operation text, which tells a screen reader what an operation says, not each
/// step of its progress. It shows its <see cref="TextBlock.Text"/>, git's stage and percentage
/// included, and UI Automation names it by that text, as a <see cref="TextBlock"/>; but where a text
/// block's peer raises a Name change on every new text, up to ten times a second while git reports
/// its progress, this one raises it only when <see cref="SpokenText"/> changes: an operation's start,
/// its result, ssh's notice. Where its window announces (D474 (2), docs/phase-8a-design.md 15.1.4's
/// S1 to S5, 15.3.3), it says the news of its <see cref="Operation"/>, the active tab's, through the
/// window's backend, and its live setting is Off (<see cref="Speech.LiveTextProperty"/>, set in the
/// XAML); without one it is a polite live region (D435), whose Name changes speak. Styled as a plain
/// <see cref="TextBlock"/>.
/// </summary>
public sealed class StatusText : TextBlock
{
    /// <summary>Defines the <see cref="SpokenText"/> property.</summary>
    public static readonly StyledProperty<string?> SpokenTextProperty =
        AvaloniaProperty.Register<StatusText, string?>(nameof(SpokenText));

    /// <summary>The slot of the text's one request per turn (<see cref="SpeechTurn"/>).</summary>
    private const string StatusSlot = "status";

    /// <summary>Says the operation's news once per dispatcher turn, after the turn's focus moves.</summary>
    private readonly SpeechTurn _turn;

    /// <summary>The operation whose <see cref="IStatusBarOperation.AnnouncementRequested"/> it handles.</summary>
    private IStatusBarOperation? _watched;

    /// <summary>The text it last asked the turn for: what <see cref="StatusSlot"/> holds while <see cref="SpeechTurn.Holds"/> says so.</summary>
    private string? _asked;

    public StatusText()
    {
        _turn = new SpeechTurn(this);
    }

    /// <summary>The text without its progress: each change raises one Name change on the peer, with the text shown as the new name. Bind it after <see cref="TextBlock.Text"/>.</summary>
    public string? SpokenText
    {
        get => GetValue(SpokenTextProperty);
        set => SetValue(SpokenTextProperty, value);
    }

    /// <summary>Defines the <see cref="Operation"/> property.</summary>
    public static readonly StyledProperty<IStatusBarOperation?> OperationProperty =
        AvaloniaProperty.Register<StatusText, IStatusBarOperation?>(nameof(Operation));

    /// <summary>
    /// The active tab's operation (D474 (2), docs/phase-8a-design.md 15.3.3), whose
    /// <see cref="IStatusBarOperation.AnnouncementRequested"/> the text says where its window
    /// announces. A new one takes the place of the old one's handler, drops what the old one asked in
    /// the turn but ssh's notice, the window's, and asks for its <see cref="IStatusBarOperation.UntoldNews"/>:
    /// what the user started in that tab while another tab was shown.
    /// </summary>
    public IStatusBarOperation? Operation
    {
        get => GetValue(OperationProperty);
        set => SetValue(OperationProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(TextBlock);

    protected override AutomationPeer OnCreateAutomationPeer() => new StatusTextAutomationPeer(this);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SpokenTextProperty)
        {
            // Only a peer a client has made hears it: none is made here.
            if (ControlAutomationPeer.FromElement(this) is { } peer)
            {
                peer.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, change.OldValue, Text);
            }

            TellUntold(change.GetNewValue<string?>());
        }
        else if (change.Property == OperationProperty)
        {
            Follow(change.GetNewValue<IStatusBarOperation?>());
        }
    }

    /// <summary>
    /// The spoken text has become its operation's untold news without an event: the end of ssh's
    /// notice over news that was asked for but never said, the notice having taken its place in the
    /// slot in the same turn. That news is asked for again now, in the tab shown, and not left for a
    /// later switch back to it. News told, or never the operation's, asks for nothing.
    /// </summary>
    private void TellUntold(string? spokenText)
    {
        if (Operation is { UntoldNews: { } news } operation && string.Equals(news, spokenText, StringComparison.Ordinal))
        {
            Ask(operation, news);
        }
    }

    /// <summary>
    /// The text follows another tab's operation (a switch of tabs, a tab whose repository opens, a
    /// dashboard): the old one's news asked in this turn is not said after the switch, and since its
    /// request's <c>said</c> is never called, that tab's news stays untold; but a request whose text is
    /// the new operation's spoken text too is kept, which is ssh's notice, shown in every tab and told
    /// once for the window. Then the new operation's untold news, if any, is asked for.
    /// </summary>
    private void Follow(IStatusBarOperation? operation)
    {
        if (_watched is not null)
        {
            _watched.AnnouncementRequested -= OnAnnouncementRequested;
        }

        _watched = operation;
        if (operation is not null)
        {
            operation.AnnouncementRequested += OnAnnouncementRequested;
        }

        if (_turn.Holds(StatusSlot) && !string.Equals(_asked, operation?.SpokenText, StringComparison.Ordinal))
        {
            _turn.Drop(StatusSlot);
        }

        if (operation?.UntoldNews is { } news)
        {
            Ask(operation, news);
        }
    }

    /// <summary>An operation's news (raised on the UI thread): asked for only while it is the text's operation; another tab's stays untold until a switch shows it.</summary>
    private void OnAnnouncementRequested(object? sender, string text)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => OnAnnouncementRequested(sender, text));
            return;
        }

        if (sender is IStatusBarOperation operation && ReferenceEquals(operation, Operation))
        {
            Ask(operation, text);
        }
    }

    /// <summary>
    /// Asks the turn for <paramref name="text"/> (15.1.4: <c>OperationStatus</c>, MostRecent, not held).
    /// Once the request has been passed on, or at once when no reader listens, the text counts as told:
    /// <see cref="IStatusBarOperation.MarkTold"/>, when it is still the operation's untold news, so that
    /// a notice passed on never marks a result behind it told.
    /// </summary>
    private void Ask(IStatusBarOperation operation, string text)
    {
        _asked = text;
        _turn.Ask(
            StatusSlot,
            new SpeechRequest(text, SpeechActivities.OperationStatus, SpeechProcessing.MostRecent),
            () =>
            {
                if (string.Equals(operation.UntoldNews, text, StringComparison.Ordinal))
                {
                    operation.MarkTold();
                }
            });
    }

    /// <summary>A text block's peer, but for the Name changes it raises: the owner raises them, for its spoken text alone.</summary>
    private sealed class StatusTextAutomationPeer(StatusText owner) : ControlAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;

        protected override string GetClassNameCore() => nameof(TextBlock);

        protected override string? GetNameCore() => owner.Inlines?.Text ?? owner.Text;

        protected override bool IsControlElementCore() => owner.TemplatedParent is null && base.IsControlElementCore();
    }
}
