using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using VisualCommit.App.ViewModels;
using VisualCommit.App.Views;
using VisualCommit.App.Views.Diff;
using VisualCommit.App.Views.Pages;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// A focus event's route to the window in UI Automation after a panel of the graph area was hidden
/// and shown again (the conflict resolver's and the list's are in <see cref="ResolverFocusReturnTests"/>):
/// a diff and a page shown a second time, and the graph's row after Find's close and a page's close,
/// each with a <see cref="ClientModel"/> that searches the window as a client does and follows every
/// focus change up its element's parents as Avalonia 12.1.3's Windows bridge does. And the app with no
/// client: its focus changes make no peer; and a peer that throws in the repair: the focus change goes
/// on.
/// </summary>
/// <remarks>
/// Avalonia 12.1.3's peer drops its parent when its parent's children are read again while its
/// control is hidden (<c>ControlAutomationPeer.GetOrCreateChildrenCore</c>), and a peer looks for its
/// parent once (<c>EnsureConnected</c>): a panel of GraphAreaBody hidden while those children were
/// read (by a client's search, or by Avalonia's own first look for a parent of a new peer under them)
/// keeps no parent once it shows, so that the focus events of the peers already made under it end
/// their route there, below the window (inferred: on Windows they then reach no client).
/// </remarks>
public class AutomationRouteTests
{
    /// <summary>The history scenario's changed file in the working tree (<see cref="Scenarios.HistoryAsync"/>).</summary>
    private const string ReaderFile = "src/Reader.cs";

    private const string UnstagedListId = "UnstagedFileList";

    /// <summary>How long a fact waits for a focus that the app places after a step.</summary>
    private static readonly TimeSpan FocusWait = TimeSpan.FromSeconds(10);

    /// <summary>
    /// The main diff shown a second time: src/Reader.cs's diff opened from the working-changes row,
    /// the window searched by the client, F6 from the left panel into the diff, the diff closed by a
    /// click on its Close and the window searched again; then the diff opened again and F6 from the
    /// left panel into it, with no search between. That focus event reaches the window by its
    /// element's parents, and so do the focus given to the diff's Close as Tab gives it and a Tab from
    /// there, and every focus event the client followed.
    /// </summary>
    [AvaloniaFact]
    public async Task R1_the_diff_shown_again_tells_a_client_the_focus_F6_and_Tab_give_it()
    {
        using var repo = await Scenarios.HistoryAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        await SelectWorkingRowAsync(app, repository);
        client.Walk();

        var view = await ShowDiffAsync(app, repository);
        client.Walk();
        var mark = client.Count;
        F6IntoTheGraphArea(app, view, "the diff's first showing");
        client.AssertFocusReached(app, mark, "F6 into the diff at its first showing");
        app.Click(Close(view));
        await app.WaitForAsync(() => !repository.ShowsDiff, "the diff closed", FocusWait);
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        client.Walk();

        view = await ShowDiffAsync(app, repository);
        mark = client.Count;
        F6IntoTheGraphArea(app, view, "the diff's second showing");
        client.AssertFocusReached(app, mark, "F6 into the diff at its second showing");

        await client.AssertTabInsideReachesAsync(app, view, Close(view), "the diff's second showing");
        client.AssertEveryRouteReached(0, "the diff's second showing");
    }

    /// <summary>
    /// A page shown a second time, and the page's close (one of the callers of
    /// <c>GraphFocusRequested</c>): src/Reader.cs's file history opened from the stage panel's menu,
    /// its first row given the focus, the window searched by the client; Esc closes the page and the
    /// focus goes back to the working-changes row, whose focus event reaches the window; the window
    /// searched again; then the page opened again: the focus event onto its first row reaches the
    /// window, and so does a Tab inside the page, and every focus event the client followed.
    /// </summary>
    [AvaloniaFact]
    public async Task R2_a_page_closed_by_Esc_and_shown_again_tells_a_client_the_rows_focus_the_pages_focus_and_a_Tab_inside_it()
    {
        using var repo = await Scenarios.HistoryAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        await SelectWorkingRowAsync(app, repository);
        client.Walk();

        await ShowFileHistoryAsync(app);
        client.Walk();
        var mark = client.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => app.ShownPage is null && repository.ShowsGraph, "the page to close", FocusWait);
        await app.WaitForGraphFocusAsync("the focus back in the graph after the page's Esc", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();
        client.AssertFocusReached(app, mark, "Esc in the page");
        client.Walk();

        mark = client.Count;
        var view = await ShowFileHistoryAsync(app);
        client.AssertFocusReached(app, mark, "the page's second open");

        mark = client.Count;
        var from = app.FocusedElement;
        app.PressKey(Key.Tab);
        await app.WaitForIdleAsync();
        app.Settle();
        Assert.True(
            !ReferenceEquals(app.FocusedElement, from) && view.IsKeyboardFocusWithin,
            $"A Tab in the page at its second showing did not move the focus on inside it: {app.DescribeFocus()}.");
        client.AssertFocusReached(app, mark, "a Tab in the page at its second showing");
        client.AssertEveryRouteReached(0, "the page's second showing");
    }

    /// <summary>
    /// Find's close (one of the callers of <c>GraphFocusRequested</c>): a commit row selected by a click,
    /// the search opened, the window searched by the client; Esc in the search box closes it, and the
    /// focus event onto the row's cursor reaches the window, as does every focus event the client
    /// followed.
    /// </summary>
    [AvaloniaFact]
    public async Task R3_Esc_in_the_search_box_tells_a_client_the_rows_focus()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        app.Click(app.GraphRowPoint(3));
        app.MoveToNeutral();
        await app.WaitForGraphFocusAsync("the focus on the clicked row", FocusWait);
        repository.OpenSearch();
        await app.WaitForAsync(() => app.SearchBar() is { BoxHasFocus: true }, "the search box to take the focus");
        await app.WaitForIdleAsync();
        client.Walk();

        var mark = client.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => app.SearchBar() is null, "the search bar to close");
        await app.WaitForGraphFocusAsync("the focus back in the graph after the search's Esc", FocusWait);
        app.Settle();
        Assert.True(app.GraphFocusNow() == GraphFocus.Row, $"After Esc in the search box the focus should rest on the row. {app.DescribeGraphFocus()}");
        client.AssertFocusReached(app, mark, "Esc in the search box");
        client.AssertEveryRouteReached(0, "Esc in the search box");
    }

    /// <summary>
    /// With no client the app's focus changes make no peer: the working-changes row clicked, F6 round
    /// the regions, a diff opened, F6 into it and closed, a page opened and closed by Esc, each focus
    /// change passing through the app's own repair of the focused element's route; then no control of
    /// the window has a peer, the window none either: the repair acts only where peers exist.
    /// </summary>
    [AvaloniaFact]
    public async Task R4_with_no_client_the_focus_changes_make_no_peer()
    {
        using var repo = await Scenarios.HistoryAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        await SelectWorkingRowAsync(app, repository);
        foreach (var _ in Enumerable.Range(0, 3))
        {
            app.PressF6();
            app.Settle();
        }

        var view = await ShowDiffAsync(app, repository);
        F6IntoTheGraphArea(app, view, "the diff");
        app.Click(Close(view));
        await app.WaitForAsync(() => !repository.ShowsDiff, "the diff closed", FocusWait);
        await ShowFileHistoryAsync(app);
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => app.ShownPage is null && repository.ShowsGraph, "the page to close", FocusWait);
        await app.WaitForGraphFocusAsync("the focus back in the graph after the page's Esc", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();

        var withPeers = app.Window.GetVisualDescendants().OfType<Control>()
            .Where(control => ControlAutomationPeer.FromElement(control) is not null)
            .Select(control => control.GetType().Name + (string.IsNullOrEmpty(control.Name) ? string.Empty : " " + control.Name))
            .ToList();
        Assert.True(ControlAutomationPeer.FromElement(app.Window) is null, "The window has a peer with no client.");
        Assert.True(withPeers.Count == 0, $"With no client {withPeers.Count} controls have a peer: {string.Join(", ", withPeers.Take(20))}.");
    }

    /// <summary>
    /// The repair never breaks a focus change. A test-only host is added to the window with a button
    /// in it; its peer throws from <c>GetChildrenCore</c> once told to. The client searches the window,
    /// the button is hidden while the client searches it again (the host's children read again leave
    /// the button's peer with no parent, as a panel of the graph area is left) and shown again; then
    /// the host's peer throws, and the button takes the focus twice, another button between, so that
    /// each repair of the button's route reads the host's children again and meets the throw. Each
    /// <c>Focus()</c> returns without a throw, the button is the focused element, the window's peer
    /// tells the client of each focus change onto it (<see cref="ClientModel"/> follows it; its route
    /// ends at the button, which the repair could not mend), and the app's log holds one Warning of the
    /// failure, naming the button and the exception, and one Debug line for the second.
    /// </summary>
    /// <remarks>
    /// The Warning is written once per process (<c>AutomationRoute</c>), and this is the one fact of the
    /// test process whose repair meets a throw: the first failure in the process is this fact's.
    /// </remarks>
    [AvaloniaFact]
    public async Task R5_a_peer_that_throws_in_the_repair_leaves_the_focus_change_whole()
    {
        using var data = new TempDirectory("data");
        using var app = ShellDriver.Start(data.Path);
        await app.WaitUntilReadyAsync();
        var target = new Button { Name = "RouteTarget", Content = "Target" };
        var host = new ThrowingHost { Name = "ThrowingHost", Child = target, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        var away = new Button { Name = "RouteAway", Content = "Away", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top };
        var layer = Assert.IsAssignableFrom<Panel>(app.Window.Content);
        layer.Children.Add(host);
        layer.Children.Add(away);
        app.Settle();
        using var client = ClientModel.Of(app);
        var targetPeer = ControlAutomationPeer.FromElement(target);
        var hostPeer = Assert.IsType<ThrowingHostPeer>(ControlAutomationPeer.FromElement(host));
        Assert.True(targetPeer is not null && ReferenceEquals(targetPeer.GetParent(), hostPeer), "The client's search did not reach the button under the host.");

        target.IsVisible = false;
        client.Walk();
        target.IsVisible = true;
        app.Settle();
        Assert.True(targetPeer.GetParent() is null, "The button's peer kept its parent: the repair would read nothing.");

        hostPeer.Throws = true;
        var logMark = app.LogMark();
        try
        {
            for (var change = 1; change <= 2; change++)
            {
                Assert.True(away.Focus(NavigationMethod.Tab), $"The other button takes no focus before focus change {change}.");
                app.Settle();
                var mark = client.Count;

                var thrown = Record.Exception(() => target.Focus(NavigationMethod.Tab));

                Assert.True(thrown is null, $"Focus() on the button threw at focus change {change}: {thrown}");
                app.Settle();
                Assert.True(
                    target.IsFocused && ReferenceEquals(app.FocusedElement, target),
                    $"After focus change {change} the button is not the focused element: {app.DescribeFocus()}.");
                Assert.True(
                    client.Since(mark).Any(route => ReferenceEquals(route.Peer, targetPeer)),
                    $"After focus change {change} the window's peer told the client of no focus change onto the button.");
                Assert.True(hostPeer.Thrown == change, $"The repair met the host's throw {hostPeer.Thrown} times after focus change {change}: it did not read the host's children.");
            }

            var lines = app.LogLinesSince(logMark).Where(line => line.Contains("] automation: ", StringComparison.Ordinal)).ToList();
            Assert.True(lines.Count == 2, $"Two lines of the repair's failures are expected, {lines.Count} are: {string.Join(" / ", lines)}.");
            var warning = Assert.Single(lines, line => line.Contains("[WRN] automation: ", StringComparison.Ordinal));
            var debug = Assert.Single(lines, line => line.Contains("[DBG] automation: ", StringComparison.Ordinal));
            foreach (var line in new[] { warning, debug })
            {
                Assert.Contains("Button RouteTarget", line, StringComparison.Ordinal);
                Assert.Contains($"{nameof(InvalidOperationException)}: {ThrowingHostPeer.Message}", line, StringComparison.Ordinal);
            }
        }
        finally
        {
            hostPeer.Throws = false;
        }
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    private static RepositoryViewModel Repository(ShellDriver app) => app.Session.Shell.ActiveTab.Repository!;

    /// <summary>The scenario open in one tab, 1100×700, read, the watchers quiet, the pointer at rest.</summary>
    private static async Task<ShellDriver> OpenAsync(TempDirectory data, string path)
    {
        var app = ShellDriver.StartWithTabs(data.Path, [path], width: 1100, height: 700);
        try
        {
            await app.WaitForRepositoryAsync();
            await app.WaitForWatchersQuietAsync();
            app.MoveToNeutral();
            return app;
        }
        catch
        {
            app.Dispose();
            throw;
        }
    }

    /// <summary>The working-changes row clicked: selected, the focus on its row, the stage panel shown.</summary>
    private static async Task SelectWorkingRowAsync(ShellDriver app, RepositoryViewModel repository)
    {
        await app.WaitForAsync(() => app.GraphControl().ShowsWorkingRow && repository.Graph.IsComplete, "the graph with the working-changes row");
        app.Click(app.WorkingRowPoint());
        app.MoveToNeutral();
        await app.WaitForAsync(() => repository.IsWorkingRowSelected, "the working-changes row selected");
        await app.WaitForGraphFocusAsync("the focus on the working-changes row", FocusWait);
        await app.FileRowAsync(UnstagedListId, ReaderFile);
        await app.WaitForIdleAsync();
    }

    /// <summary>src/Reader.cs's unstaged diff shown in place of the graph, the app idle: the main diff's view.</summary>
    private static async Task<DiffView> ShowDiffAsync(ShellDriver app, RepositoryViewModel repository)
    {
        repository.OpenDiff(Assert.Single(repository.Status.Unstaged, file => file.Path == ReaderFile), staged: false);
        await app.WaitForAsync(() => repository.ShowsDiff, "the diff shown", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();
        return app.FindByAutomationId("CloseDiffButton").FindAncestorOfType<DiffView>()
            ?? throw new InvalidOperationException("The diff's Close is in no diff view.");
    }

    /// <summary>The diff's own Close button.</summary>
    private static Button Close(DiffView view) => (Button)view.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "CloseDiffButton");

    /// <summary>The left panel's filter box given the focus, then F6: the focus in the graph area, inside <paramref name="view"/>.</summary>
    private static void F6IntoTheGraphArea(ShellDriver app, Control view, string what)
    {
        app.FindByAutomationId("FilterBox").Focus();
        app.Settle();
        app.PressF6();
        app.Settle();
        Assert.True(
            app.FocusedRegion() == KeyRegionRole.GraphArea && view.IsKeyboardFocusWithin,
            $"F6 from the left panel did not give the focus to {what}: {app.DescribeFocus()}.");
    }

    /// <summary>src/Reader.cs's file history opened from the stage panel's menu, its rows read and its first row given the focus: the page's view.</summary>
    private static async Task<FileHistoryView> ShowFileHistoryAsync(ShellDriver app)
    {
        app.RightClick(await app.FileRowAsync(UnstagedListId, ReaderFile));
        app.ClickMenuItem("File history");
        var view = await app.WaitForPageAsync<FileHistoryView>();
        await app.WaitForFileHistoryRowsAsync(4);
        await app.WaitForAsync(() => app.FileHistorySnapshot().Selected?.HasFocus == true, "the page's first row with the focus");
        await app.WaitForIdleAsync();
        app.Settle();
        return view;
    }

    /// <summary>R5's host: a decorator whose peer is a <see cref="ThrowingHostPeer"/>.</summary>
    private sealed class ThrowingHost : Decorator
    {
        protected override AutomationPeer OnCreateAutomationPeer() => new ThrowingHostPeer(this);
    }

    /// <summary>R5's host's peer: its children read as a control's are, until <see cref="Throws"/> is set; from then on each read throws, and is counted.</summary>
    private sealed class ThrowingHostPeer(ThrowingHost owner) : ControlAutomationPeer(owner)
    {
        public const string Message = "R5's host's peer throws as it reads its children.";

        public bool Throws { get; set; }

        /// <summary>How many reads threw.</summary>
        public int Thrown { get; private set; }

        protected override IReadOnlyList<AutomationPeer>? GetChildrenCore()
        {
            if (Throws)
            {
                Thrown++;
                throw new InvalidOperationException(Message);
            }

            return base.GetChildrenCore();
        }
    }
}
