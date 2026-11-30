using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Threading;

namespace VisualCommit.Testing.Headless;

/// <summary>
/// A window's focus events as a client is told of them (D474 (1); docs/phase-8a-design.md 15.1.6):
/// the window's automation peer, made on the call as a client's first read makes it, and each of its
/// <see cref="WindowBaseAutomationPeer.FocusChanged"/> events, with the focused peer and its own
/// properties read at the event. A different <see cref="RecordedFocus.Peer"/> is a different element,
/// as a different runtime id is to a client. Dispose it to stop. UI thread alone.
/// </summary>
public sealed class FocusEventRecorder : IDisposable
{
    private readonly WindowBaseAutomationPeer _window;
    private readonly List<RecordedFocus> _events = [];

    private FocusEventRecorder(WindowBaseAutomationPeer window)
    {
        _window = window;
        window.FocusChanged += OnFocusChanged;
    }

    /// <summary>Every focus event so far, the oldest first.</summary>
    public IReadOnlyList<RecordedFocus> Events => _events;

    /// <summary>How many focus events have come: a mark for <see cref="Since"/>.</summary>
    public int Count => _events.Count;

    /// <summary>The last focus event; throws when none has come.</summary>
    public RecordedFocus Last => _events.Count > 0 ? _events[^1] : throw new InvalidOperationException("No focus event has come.");

    /// <summary>Records <paramref name="window"/>'s focus events from now on, its peer made as a client's first read makes it.</summary>
    /// <exception cref="InvalidOperationException">The top level's peer is not a window's, which tells no focus event.</exception>
    public static FocusEventRecorder Of(TopLevel window)
    {
        ArgumentNullException.ThrowIfNull(window);
        Dispatcher.UIThread.VerifyAccess();
        return ControlAutomationPeer.CreatePeerForElement(window) is WindowBaseAutomationPeer peer
            ? new FocusEventRecorder(peer)
            : throw new InvalidOperationException($"The {window.GetType().Name}'s automation peer is not a window's, so it tells no focus event.");
    }

    /// <summary>The focus events that came after <paramref name="mark"/> (a <see cref="Count"/> read before).</summary>
    public IReadOnlyList<RecordedFocus> Since(int mark)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mark);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(mark, _events.Count);
        return _events.Skip(mark).ToList();
    }

    public void Dispose() => _window.FocusChanged -= OnFocusChanged;

    private void OnFocusChanged(object? sender, EventArgs e)
    {
        var peer = _window.GetFocus();
        _events.Add(peer is null
            ? new RecordedFocus(null, null, null, null, null, null, null)
            : new RecordedFocus(
                peer,
                peer.GetAutomationId(),
                peer.GetClassName(),
                peer.GetAutomationControlType(),
                peer.GetName(),
                peer.GetHelpText(),
                peer.GetProvider<ISelectionItemProvider>()?.IsSelected));
    }
}

/// <summary>
/// One focus event as a client is told of it (<see cref="FocusEventRecorder"/>): the focused peer, or
/// null when the focus left the window, and its own properties read at the event; <see cref="IsSelected"/>
/// is its SelectionItem pattern's, null for an element without one.
/// </summary>
public sealed record RecordedFocus(
    AutomationPeer? Peer,
    string? AutomationId,
    string? ClassName,
    AutomationControlType? ControlType,
    string? Name,
    string? HelpText,
    bool? IsSelected);
