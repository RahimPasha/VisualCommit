using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// A control's route up to its window in UI Automation, mended where Avalonia 12.1.3 leaves it
/// broken, so that a client hears the events of the peers on it: every control that takes the
/// keyboard focus has its route mended before the window's peer tells a client of the focus, and the
/// graph's peer mends its own before it answers its parent (a client's read of the row with no focus
/// change). It acts only where peers exist, which a client makes: with no client it makes no peer and
/// changes nothing. It places no focus and raises no event. A failure of the repair at a focus change
/// is caught and logged (<see cref="Configure"/>; at Warning the first time in a process, at Debug
/// after it), because the repair runs inside Avalonia's <c>KeyboardDevice.SetFocusedElement</c>, where
/// a throw would cut the focus change short for everybody: the window's peer untold, the text input's
/// element unset, the focus scope unrecorded and the exception thrown at whoever asked for the focus.
/// </summary>
/// <remarks>
/// <para>
/// Avalonia 12.1.3's <c>ControlAutomationPeer</c> drops a peer's parent when the parent's children
/// are read again while the peer's control is hidden (<c>GetOrCreateChildrenCore</c>, which gives
/// every child no longer listed <c>TrySetParent(null)</c>; <c>GetChildrenCore</c> lists the visible
/// children alone), and a peer looks for its parent once (<c>EnsureConnected</c>, which nothing makes
/// look again but a change of the control's visual parent). When the control shows again, its
/// parent's children are only marked to be read again. Those children are read again by a client's
/// search, and by Avalonia's own first look for a parent of any new peer under that parent; until
/// then the peers already made under the control end their route at its peer, below the window. The
/// Windows bridge finds a focus event's fragment root by that route (<c>AutomationNode.GetRoot</c>,
/// <c>AutomationPeer.GetAutomationRoot</c>), and an event whose element has none reaches no client
/// (inferred: UI Automation's own code is not open to read). In this app the panels of the graph area
/// (the graph, the interactive list, a diff, the resolver, a page) and the stage and details panels
/// hide and show so.
/// </para>
/// <para>
/// The walk goes up the focused control's visual parents; for each control whose peer exists, below
/// a control whose peer exists, and whose peer has no parent, the peer above reads its children
/// again, which gives every visible child it lists its parent (<c>TrySetParent(this)</c>). It makes
/// no peer but those a read of an existing peer's children makes, and a peer's parent asked for the
/// first time looks for it by Avalonia's own rule (<c>EnsureConnected</c>), as the bridge's walk for
/// the same event does next.
/// </para>
/// <para>
/// The order (Avalonia 12.1.3): <c>KeyboardDevice.SetFocusedElement</c> raises the focused element's
/// <c>GotFocus</c> (KeyboardDevice.cs:214) before <c>RaisePropertyChanged(nameof(FocusedElement))</c>
/// (:223), the one change of the focused element the window's peer listens to
/// (<c>WindowBaseAutomationPeer.KeyboardDevicePropertyChanged</c>), which raises its
/// <c>FocusChanged</c>, which the bridge's <c>RootAutomationNode.OnRootFocusChanged</c> turns into UI
/// Automation's focus event. A class handler of <c>GotFocus</c> runs inside that raise
/// (<c>EventRoute.RaiseEventImpl</c>, <c>RoutedEvent.InvokeRaised</c>), so the route is whole before the
/// event is raised.
/// </para>
/// </remarks>
internal static class AutomationRoute
{
    /// <summary>The log the repair's failures at a focus change go to (<see cref="Configure"/>).</summary>
    private static IAppLog _log = NullAppLog.Instance;

    /// <summary>A failure of the repair at a focus change was written at Warning: once per process, at Debug after it.</summary>
    private static int _failureLogged;

    /// <summary>
    /// Keeps <paramref name="log"/> for the repair's failures at a focus change from now on.
    /// Process-wide: <c>AppSession.Start</c> calls it, beside <see cref="Speech.Configure"/>, and a
    /// later call replaces the earlier one's log.
    /// </summary>
    public static void Configure(IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        _log = log;
    }

    /// <summary>
    /// Mends the route of every control that takes the keyboard focus, in its <c>GotFocus</c>, before
    /// the window's peer tells a client of the focus. Once per process: <c>App</c>'s static constructor.
    /// </summary>
    public static void MendAtEveryFocus() =>
        InputElement.GotFocusEvent.AddClassHandler<Control>(OnGotFocus, handledEventsToo: true);

    /// <summary>
    /// Mends the route above <paramref name="start"/>, whose peer is <paramref name="startPeer"/> (null
    /// when it has none), wherever an existing peer on it has lost its parent; a route that is whole
    /// is only read. <paramref name="parentOfStart"/>, when given, reads the start peer's parent as it
    /// stands, for a peer that mends from its own <c>GetParentCore</c>.
    /// </summary>
    public static void Mend(Control start, AutomationPeer? startPeer, Func<AutomationPeer?>? parentOfStart = null)
    {
        ArgumentNullException.ThrowIfNull(start);
        var below = startPeer;
        for (var visual = start.GetVisualParent(); visual is not null; visual = visual.GetVisualParent())
        {
            if (visual is not Control control)
            {
                continue;
            }

            var above = ControlAutomationPeer.FromElement(control);
            if (below is not null && above is not null && ParentOf(below) is null)
            {
                _ = above.GetChildren();
            }

            below = above;
        }

        AutomationPeer? ParentOf(AutomationPeer peer) =>
            parentOfStart is not null && ReferenceEquals(peer, startPeer) ? parentOfStart() : peer.GetParent();
    }

    /// <summary>
    /// The element that took the focus (not an element it bubbles through): its route mended. Nothing
    /// the mend throws leaves this handler (the class's summary): it is logged, naming the control and
    /// the exception, at Warning with the exception the first time in a process and at Debug after it.
    /// </summary>
    private static void OnGotFocus(Control control, FocusChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, control))
        {
            return;
        }

        try
        {
            Mend(control, ControlAutomationPeer.FromElement(control));
        }
        catch (Exception exception)
        {
            var name = string.IsNullOrEmpty(control.Name) ? "(no name)" : control.Name;
            var line = $"automation: the route of {control.GetType().Name} {name} to the window could not be mended ({exception.GetType().Name}: {exception.Message}); the focus change goes on.";
            if (Interlocked.Exchange(ref _failureLogged, 1) == 0)
            {
                _log.Warning(line + " Later failures are logged at Debug.", exception);
            }
            else
            {
                _log.Debug(line);
            }
        }
    }
}
