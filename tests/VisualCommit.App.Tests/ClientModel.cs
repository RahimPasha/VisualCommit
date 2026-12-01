using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// What a client and Avalonia 12.1.3's Windows bridge do with the window's peers, as far as a focus
/// event's route goes: <see cref="Walk"/> walks the window's tree as UI Automation's search for an
/// element does through the bridge's <c>Navigate</c> (each peer's children; from each child its
/// parent, NextSibling's way), and every focus change is followed up the focused peer's parents, as
/// <c>AutomationNode.GetRoot</c> follows them for the event's fragment root
/// (<c>AutomationPeer.GetAutomationRoot</c>), each route kept with whether it reached the window's
/// peer. A peer whose parents end below the window has no fragment root (inferred: its event reaches
/// no client). The model follows a focus change in the window peer's <c>FocusChanged</c>, which
/// Avalonia raises after the element's <c>GotFocus</c> (KeyboardDevice.cs:214 and 223), as the bridge
/// does. UI thread alone.
/// </summary>
internal sealed class ClientModel : IDisposable
{
    /// <summary>More parents than any route of the window has: a route that long is a loop.</summary>
    private const int LongestRoute = 200;

    private readonly WindowBaseAutomationPeer _window;
    private readonly List<FocusRoute> _routes = [];

    private ClientModel(WindowBaseAutomationPeer window)
    {
        _window = window;
        _window.FocusChanged += OnFocusChanged;
    }

    /// <summary>How many focus changes the client has followed: a mark for <see cref="Since"/>.</summary>
    public int Count => _routes.Count;

    /// <summary>The window's peer made as a client's first read makes it, the window walked once, and every focus change followed from now on.</summary>
    public static ClientModel Of(ShellDriver app)
    {
        var client = new ClientModel((WindowBaseAutomationPeer)app.WindowPeer());
        client.Walk();
        return client;
    }

    /// <summary>The routes followed after <paramref name="mark"/>.</summary>
    public IReadOnlyList<FocusRoute> Since(int mark) => [.. _routes.Skip(mark)];

    /// <summary>A search of the window, as UI Automation's walks the bridge's nodes.</summary>
    public void Walk() => Walk(_window);

    public void Dispose() => _window.FocusChanged -= OnFocusChanged;

    /// <summary>
    /// The last focus change since <paramref name="mark"/> onto <paramref name="peer"/>'s element was
    /// followed, and its route reached the window's peer: the route by which the Windows bridge finds
    /// the event's fragment root.
    /// </summary>
    public void AssertReached(int mark, AutomationPeer peer, string what, string after)
    {
        var route = Since(mark).LastOrDefault(candidate => ReferenceEquals(candidate.Peer, peer));
        Assert.True(route is not null, $"After {after} the client followed no focus change onto {what}.");
        Assert.True(
            route.ReachesWindow,
            $"After {after} the focus event onto {what} does not reach the window by its element's parents, so on Windows it has no fragment root and no client hears it: {route.Chain}.");
    }

    /// <summary>
    /// The focus event onto the element that has the keyboard focus now came since <paramref name="mark"/>,
    /// and its route reached the window's peer (<see cref="AssertReached"/>).
    /// </summary>
    public void AssertFocusReached(ShellDriver app, int mark, string after)
    {
        var focused = Assert.IsAssignableFrom<Control>(app.FocusedElement);
        var peer = ControlAutomationPeer.FromElement(focused);
        Assert.True(peer is not null, $"After {after} the focused element {app.DescribeFocus()} has no peer: the window's peer told no focus event onto it.");
        AssertReached(mark, peer, app.DescribeFocus(), after);
    }

    /// <summary>Every focus change the client followed since <paramref name="mark"/> reached the window's peer by its element's parents.</summary>
    public void AssertEveryRouteReached(int mark, string after)
    {
        var broken = Since(mark).Where(route => !route.ReachesWindow).Select(route => route.Chain).ToList();
        Assert.True(
            broken.Count == 0,
            $"After {after} {broken.Count} of the focus events the client followed do not reach the window by their element's parents: {string.Join(" / ", broken)}.");
    }

    /// <summary>
    /// A Tab inside <paramref name="view"/>: <paramref name="start"/> given the focus as Tab gives it
    /// (unless it has it already), then a Tab; each focus event reaches the window by its element's
    /// parents, and the focus is on another element of <paramref name="view"/>.
    /// </summary>
    public async Task AssertTabInsideReachesAsync(ShellDriver app, Control view, Control start, string after)
    {
        var id = AutomationProperties.GetAutomationId(start) ?? start.Name;
        var mark = Count;
        if (!start.IsFocused)
        {
            Assert.True(start.Focus(NavigationMethod.Tab), $"{id} takes no focus at {after}.");
            app.Settle();
            AssertFocusReached(app, mark, $"the focus given to {id} as Tab gives it at {after}");
        }

        mark = Count;
        app.PressKey(Key.Tab);
        await app.WaitForIdleAsync();
        app.Settle();
        Assert.True(
            !ReferenceEquals(app.FocusedElement, start) && view.IsKeyboardFocusWithin,
            $"A Tab from {id} at {after} did not move the focus on inside the view: {app.DescribeFocus()}.");
        AssertFocusReached(app, mark, $"a Tab from {id} at {after}");
    }

    private static void Walk(AutomationPeer peer)
    {
        foreach (var child in peer.GetChildren())
        {
            _ = child.GetParent();
            Walk(child);
        }
    }

    private static string Brief(AutomationPeer peer) =>
        peer is ControlAutomationPeer { Owner: var owner }
            ? $"{owner.GetType().Name}{(string.IsNullOrEmpty(owner.Name) ? string.Empty : " " + owner.Name)}"
            : peer.GetType().Name;

    private void OnFocusChanged(object? sender, EventArgs e)
    {
        if (_window.GetFocus() is not { } focused)
        {
            return;
        }

        List<AutomationPeer> route = [];
        for (AutomationPeer? peer = focused; peer is not null && route.Count < LongestRoute; peer = peer.GetParent())
        {
            route.Add(peer);
        }

        _routes.Add(new FocusRoute(focused, ReferenceEquals(route[^1], _window), string.Join(" > ", route.Select(Brief))));
    }
}

/// <summary>A focus change the client followed: the focused peer, whether its parents reached the window's peer, and the route in words.</summary>
internal sealed record FocusRoute(AutomationPeer Peer, bool ReachesWindow, string Chain);
