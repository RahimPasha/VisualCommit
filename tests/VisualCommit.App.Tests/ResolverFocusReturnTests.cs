using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels;
using VisualCommit.App.ViewModels.Dialogs;
using VisualCommit.App.ViewModels.Operations;
using VisualCommit.App.ViewModels.Rebase;
using VisualCommit.App.Views;
using VisualCommit.App.Views.Rebase;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// Where the keyboard focus goes when the conflict resolver or the interactive rebase's list closes
/// (docs/phase-4-design.md 2.2, 11.1; docs/phase-8a-design.md 15.4.6; the report's part U, step 19
/// and row A4), and whether a screen reader is told of it: the banner's Continue when it can take
/// it, otherwise the graph, which hands the focus to its exposed row's cursor (D474 (1), R2), with
/// one focus event onto an element that a client can reach. The app never leaves the focus on
/// nothing after the list or the resolver closes, whether a click, Esc or the keys on a button
/// closed it.
/// </summary>
/// <remarks>
/// <para>
/// Launch 13 of the real-window pass (2026-11-30, on <c>bab03e2</c>) closed the resolver by a real
/// click on <c>ResolverCloseButton</c>: the press gave the button the focus, the resolver closed, and
/// no focus event followed in five seconds, where one onto the working-changes row was expected.
/// </para>
/// <para>
/// A focus event reaches a client on Windows only through the focused peer's route to the window:
/// Avalonia 12.1.3's bridge raises it on the focused peer's node (<c>RootAutomationNode.OnRootFocusChanged</c>),
/// and UI Automation asks that node for its fragment root, which <c>AutomationNode.GetRoot</c> finds by
/// following the peer's parents up to the window's peer (<c>AutomationPeer.GetAutomationRoot</c>). A
/// peer whose parents end below the window has no fragment root (inferred: its event reaches no
/// client). Avalonia 12.1.3 drops a peer's parent when its parent's children are read again while its
/// control is hidden, and a peer looks for its parent once: the graph's panel loses its parent whenever
/// GraphAreaBody's children are read again while that panel is hidden, by a client's search or by
/// Avalonia's own first look for a parent of any new peer under GraphAreaBody, and so do the
/// resolver's and the list's panels while the graph shows, and the stage panel while the resolver
/// spans its column. The app mends the route of every control that takes the focus, and the graph's
/// peer its own (<c>AutomationRoute</c>).
/// </para>
/// <para>
/// Each fact here therefore runs a <see cref="ClientModel"/>, which walks the window's tree as UI
/// Automation's search does through the bridge (launch 13 searches the window at every step) and
/// follows every focus change up its parents as the bridge does, and holds that the focus event the
/// fact is about, and every focus event the client followed, reach the window's peer by that route.
/// The resolver's close hides the focused button, which clears the focus to nothing first (an event on
/// no element, which <see cref="OnElements"/> leaves out); every event onto an element counts. The
/// frame after a close by the keys is phase 4's (the graph takes the focus with
/// <c>NavigationMethod.Unspecified</c>), and no fact here holds it either way.
/// </para>
/// </remarks>
public class ResolverFocusReturnTests
{
    private const string NotesFile = "notes.txt";

    private const string UnstagedListId = "UnstagedFileList";

    private const string CloseButtonId = "ResolverCloseButton";

    private const string GraphRowsId = "GraphRows";

    private const string SelectedRowId = CommitGraphControl.SelectedRowAutomationId;

    private const string SelectedRowClass = CommitGraphControl.SelectedRowClassName;

    /// <summary>The working-changes row's words on the stopped merge with one conflict, as launch 13 hears them.</summary>
    private const string WorkingOneConflict = "Working changes, 1 conflict";

    /// <summary>How long a fact waits for a focus that the app places after a step.</summary>
    private static readonly TimeSpan FocusWait = TimeSpan.FromSeconds(10);

    /// <summary>
    /// (a) The resolver opened from notes.txt by a double-click (phase 4's way), then closed by a press
    /// and a release of the mouse on its Close button, each its own input with the dispatcher run
    /// between them, as a real click is: the press focuses the button, as a mouse does. Once the
    /// resolver has closed, the focus rests on the working-changes row in D474 (1)'s shape, a client
    /// is told exactly one focus event onto an element after the press's, onto the row's cursor, with
    /// the row's words, selected, and that event's element reaches the window by its parents.
    /// </summary>
    [AvaloniaFact]
    public async Task A1_a_click_on_the_resolvers_Close_gives_the_focus_to_the_working_changes_row_in_one_event_a_client_hears()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        using var events = app.RecordFocusEvents();
        var close = app.FindByAutomationId(CloseButtonId);
        var at = app.BoundsOf(close).Center;

        app.PressMouse(at);
        Assert.True(close.IsFocused, $"The press on the resolver's Close did not focus it, as a mouse does: the focus is on {app.DescribeFocus()}.");
        var (mark, routes) = (events.Count, client.Count);
        app.ReleaseMouse(at);

        await AssertBackOnTheRowAsync(app, events, mark, client, routes, "a click on the resolver's Close");
    }

    /// <summary>
    /// (a) The same click reached as launch 13 reaches it: <c>u-untracked.txt</c> written before the
    /// start, Ours edits clicked, then Up, Down and Down (the two row cursors by turns, the client
    /// following each focus event), the working-changes row clicked and notes.txt double-clicked; then a
    /// press and a release on the resolver's Close.
    /// </summary>
    [AvaloniaFact]
    public async Task A2_after_launch_13s_rows_a_click_on_the_resolvers_Close_gives_the_focus_to_the_working_changes_row_in_one_event_a_client_hears()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        repo.WriteFile("u-untracked.txt", "untracked\n");
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        await app.WaitForAsync(() => repository.Status.Conflicts.Count == 1 && app.GraphControl().ShowsWorkingRow && repository.Graph.IsComplete, "the conflict read and the graph with the working-changes row");
        using var client = ClientModel.Of(app);
        app.Click(app.GraphRowPoint(0));
        await app.WaitForAsync(() => repository.SelectedCommits is [{ Subject: "Ours edits" }], "Ours edits selected");
        await app.WaitForGraphFocusAsync("the focus in the graph after the click on Ours edits");
        foreach (var key in new[] { Key.Up, Key.Down, Key.Down })
        {
            app.PressKey(key);
            await app.WaitForIdleAsync();
            client.Walk();
        }

        Assert.Equal(["Kinds edits"], repository.SelectedCommits.Select(commit => commit.Subject));
        await OpenResolverByDoubleClickAsync(app, client);
        using var events = app.RecordFocusEvents();
        var at = app.BoundsOf(app.FindByAutomationId(CloseButtonId)).Center;

        app.PressMouse(at);
        var (mark, routes) = (events.Count, client.Count);
        app.ReleaseMouse(at);

        await AssertBackOnTheRowAsync(app, events, mark, client, routes, "a click on the resolver's Close after launch 13's rows");
    }

    /// <summary>
    /// (b) The resolver closed by Esc. The double-click leaves the focus in the result, where Esc is the
    /// resolver's own and closes nothing (phase 4's 11.10), so a click in the ours pane takes the focus
    /// out of it first, as a mouse does; then Esc closes the resolver, and the focus rests on the
    /// working-changes row: one focus event onto an element after the pane's, the row's cursor, which a
    /// client reaches.
    /// </summary>
    [AvaloniaFact]
    public async Task B_Esc_outside_the_result_closes_the_resolver_and_gives_the_focus_to_the_working_changes_row_in_one_event_a_client_hears()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        using var events = app.RecordFocusEvents();
        var ours = app.BoundsOf(app.FindByAutomationId("ConflictOurs"));
        app.Click(new Avalonia.Point(ours.Center.X, ours.Bottom - 10));
        app.MoveToNeutral();
        Assert.False(app.ResultEditor.IsKeyboardFocusWithin, $"The click in the ours pane left the focus in the result: {app.DescribeFocus()}.");
        Assert.True(app.ResolverView.IsKeyboardFocusWithin, $"The click in the ours pane took the focus out of the resolver: {app.DescribeFocus()}.");
        var (mark, routes) = (events.Count, client.Count);

        app.PressKey(Key.Escape);

        await AssertBackOnTheRowAsync(app, events, mark, client, routes, "Esc in the ours pane");
    }

    /// <summary>
    /// (c) The resolver closed by the keys on its Close button: the button given the focus as Tab gives
    /// it, with the keyboard's frame, then Enter; the focus rests on the working-changes row, one focus
    /// event onto an element after the button's, the row's cursor, which a client reaches.
    /// </summary>
    [AvaloniaFact]
    public async Task C_Enter_on_the_resolvers_Close_gives_the_focus_to_the_working_changes_row_in_one_event_a_client_hears()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        using var events = app.RecordFocusEvents();
        var close = app.FindByAutomationId(CloseButtonId);
        Assert.True(close.Focus(NavigationMethod.Tab), "The resolver's Close takes no focus.");
        app.Settle();
        Assert.True(close.IsFocused && app.FocusVisible, $"The resolver's Close is not focused with the keyboard's frame: {app.DescribeFocus()}.");
        var (mark, routes) = (events.Count, client.Count);

        app.PressKey(Key.Enter);

        await AssertBackOnTheRowAsync(app, events, mark, client, routes, "Enter on the resolver's Close");
    }

    /// <summary>
    /// (d) The conflict resolved in the resolver, Take ours then Mark resolved, each by a click: the
    /// resolver closes itself with no conflicted file left, the banner's Continue is enabled, and the
    /// focus goes to it (phase 4's 11.1): the last focus event onto an element is Continue's, which a
    /// client reaches, and none goes onto the graph.
    /// </summary>
    [AvaloniaFact]
    public async Task D1_the_last_conflict_marked_resolved_by_a_click_gives_the_focus_to_the_banners_Continue()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        using var events = app.RecordFocusEvents();
        await TakeOursAsync(app);
        var (mark, routes) = (events.Count, client.Count);

        app.ClickResolverButton("ResolverMarkResolved");

        await AssertOnContinueAsync(app, events, mark, client, routes, "a click on Mark resolved");
    }

    /// <summary>(d) The same Mark resolved pressed by the keys (given the focus as Tab gives it, then Enter): the focus on the banner's Continue.</summary>
    [AvaloniaFact]
    public async Task D2_the_last_conflict_marked_resolved_by_the_keys_gives_the_focus_to_the_banners_Continue()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        using var events = app.RecordFocusEvents();
        await TakeOursAsync(app);
        var markResolved = app.FindByAutomationId("ResolverMarkResolved");
        Assert.True(markResolved.Focus(NavigationMethod.Tab), "Mark resolved takes no focus.");
        app.Settle();
        var (mark, routes) = (events.Count, client.Count);

        app.PressKey(Key.Enter);

        await AssertOnContinueAsync(app, events, mark, client, routes, "Enter on Mark resolved");
    }

    /// <summary>
    /// (d) The conflict resolved outside the app while the resolver shows its result modified, so that
    /// the resolver stays ("resolved elsewhere", phase 4's 11.11) and the banner's Continue is enabled;
    /// then the resolver's Close by a click, its question answered by a click on its confirm button: the
    /// focus goes to the banner's Continue.
    /// </summary>
    [AvaloniaFact]
    public async Task D3_a_click_on_the_resolvers_Close_with_the_conflict_resolved_gives_the_focus_to_the_banners_Continue()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        await ResolveOutsideWithTheResultChangedAsync(app, repo, repository);
        using var events = app.RecordFocusEvents();
        var (mark, routes) = (events.Count, client.Count);

        app.ClickResolverButton(CloseButtonId);
        await ConfirmByClickAsync(app);

        await AssertOnContinueAsync(app, events, mark, client, routes, "a click on the resolver's Close, its question confirmed");
    }

    /// <summary>(d) The same Close pressed by the keys (given the focus as Tab gives it, then Enter), its question confirmed by a click: the focus on the banner's Continue.</summary>
    [AvaloniaFact]
    public async Task D4_Enter_on_the_resolvers_Close_with_the_conflict_resolved_gives_the_focus_to_the_banners_Continue()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        await ResolveOutsideWithTheResultChangedAsync(app, repo, repository);
        using var events = app.RecordFocusEvents();
        var close = app.FindByAutomationId(CloseButtonId);
        Assert.True(close.Focus(NavigationMethod.Tab), "The resolver's Close takes no focus.");
        app.Settle();
        var (mark, routes) = (events.Count, client.Count);

        app.PressKey(Key.Enter);
        await ConfirmByClickAsync(app);

        await AssertOnContinueAsync(app, events, mark, client, routes, "Enter on the resolver's Close, its question confirmed");
    }

    /// <summary>
    /// (e) The interactive rebase's list, opened with the focus on a row of the graph, closed by a press
    /// and a release of the mouse on its Cancel: the focus rests on the graph's exposed row, one focus
    /// event onto an element after the press's, the row's cursor, which a client reaches, and none onto
    /// the list itself.
    /// </summary>
    [AvaloniaFact]
    public async Task E_a_click_on_the_lists_Cancel_gives_the_focus_to_the_graphs_row_in_one_event_a_client_hears()
    {
        using var repo = await Scenarios.InteractiveAsync();
        var baseSha = (await repo.GitAsync("rev-parse", "main~6")).StandardOutput.Trim();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        app.Click(app.GraphRowPoint(0));
        await app.WaitForGraphFocusAsync("the focus on the graph's first row");
        var list = await repository.Repository.ReadRebaseListAsync(baseSha, "refs/heads/main", fromCommit: true, cancellationToken: TestContext.Current.CancellationToken);
        var request = new InteractiveRebaseRequest(new RebaseTarget(baseSha, baseSha[..7]), "refs/heads/main", FromHere: true, CheckoutFirst: false);
        await repository.ShowInteractiveRebaseAsync(request, list);
        await app.WaitForRebaseListAsync();
        await app.WaitForIdleAsync();
        client.Walk();
        using var events = app.RecordFocusEvents();
        var at = app.RebaseListSnapshot().CancelBounds.Center;

        app.PressMouse(at);
        var (mark, routes) = (events.Count, client.Count);
        app.ReleaseMouse(at);
        await app.WaitForAsync(() => !repository.IsInteractiveRebaseOpen, "the list closed", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();

        var back = OnElements(events.Since(mark));
        Assert.True(
            app.GraphFocusNow() == GraphFocus.Row,
            $"After a click on the list's Cancel the focus should rest on the graph's row. {app.DescribeGraphFocus()} The focus events onto elements since: {Describe(back)}.");
        Assert.True(back.Count == 1, $"After a click on the list's Cancel one focus event onto an element is expected, onto the row: {Describe(back)}.");
        var row = Assert.Single(back, focus => focus.AutomationId == SelectedRowId);
        Assert.Equal((SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem), (row.ClassName, row.ControlType));
        Assert.DoesNotContain(back, focus => focus.AutomationId == GraphRowsId);
        AssertReached(client, routes, row, "a click on the list's Cancel");
        client.AssertEveryRouteReached(0, "a click on the list's Cancel");
    }

    /// <summary>
    /// (a) with a dialog over the place: one conflict left, so that the banner's Continue cannot take
    /// the focus; a line typed into the result, the resolver's Close clicked, its question shown and
    /// read by the client, and its confirm button pressed and released by the mouse. Once the resolver
    /// has closed, the focus rests on the working-changes row, exactly one focus event onto an element
    /// after the press on confirm, onto the row's cursor, and its route reaches the window.
    /// </summary>
    [AvaloniaFact]
    public async Task F_the_resolvers_question_confirmed_by_a_click_with_a_conflict_left_gives_the_focus_to_the_working_changes_row_in_one_event_a_client_hears()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        app.ResultEditor.TextArea.Caret.Offset = 0;
        app.Type("changed\n");
        await app.WaitForAsync(() => app.ResolverModel.IsModified, "the result changed");
        Assert.True(repository.Status.Conflicts.Count == 1, $"One conflicted file is expected, {repository.Status.Conflicts.Count} are.");
        Assert.False(app.BannerContinueButton.IsEffectivelyEnabled, "The banner's Continue is enabled with a conflict left.");
        using var events = app.RecordFocusEvents();
        app.ClickResolverButton(CloseButtonId);
        var question = await app.WaitForDialogAsync<ConfirmationViewModel>();
        await app.WaitForIdleAsync();
        client.Walk();
        var at = app.BoundsOf(app.Find<Button>("ConfirmButton")).Center;

        app.PressMouse(at);
        var (mark, routes) = (events.Count, client.Count);
        app.ReleaseMouse(at);
        await app.WaitForAsync(() => question.IsClosed, "the question to close");

        await AssertBackOnTheRowAsync(app, events, mark, client, routes, "the resolver's question confirmed by a click with a conflict left");
    }

    /// <summary>
    /// The resolver shown a second time: opened from notes.txt, closed by a click on its Close (the
    /// focus back on the working-changes row), the window searched by the client, then opened again by
    /// a double-click. The result's focus event at the second open reaches the window by its
    /// element's parents, and so do the focus given to the resolver's Close as Tab gives it and a Tab
    /// from there, and every focus event the client followed. While the resolver is hidden its panel
    /// loses its parent whenever GraphAreaBody's children are read again (the graph's own mend of its
    /// route reads them at the close), and a peer made before keeps no parent of its own when the
    /// panel shows again.
    /// </summary>
    [AvaloniaFact]
    public async Task G1_the_resolver_shown_again_after_its_close_tells_a_client_the_results_focus_and_a_Tab_inside_it()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        app.ClickResolverButton(CloseButtonId);
        await app.WaitForResolverClosedAsync(FocusWait);
        await app.WaitForGraphFocusAsync("the focus back on the working-changes row", FocusWait);
        await app.WaitForIdleAsync();
        client.Walk();

        var mark = client.Count;
        var notes = await app.FileRowAsync(UnstagedListId, NotesFile);
        app.MoveToNeutral();
        app.DoubleClick(notes);
        await app.WaitForResolverAsync(NotesFile);
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        Assert.True(app.ResultEditor.IsKeyboardFocusWithin, $"The second double-click did not leave the focus in the resolver's result: {app.DescribeFocus()}.");
        client.AssertFocusReached(app, mark, "the resolver's second open");

        await client.AssertTabInsideReachesAsync(app, app.ResolverView, app.FindByAutomationId(CloseButtonId), "the resolver's second showing");
        client.AssertEveryRouteReached(0, "the resolver's second showing");
    }

    /// <summary>
    /// G1 with no search of the window between the resolver's close and its second opening: the client
    /// only follows the focus events there, as a client that listens does. The one read of
    /// GraphAreaBody's children in between is then the app's own: at the close the graph's peer mends
    /// its route (<c>CommitGraphAutomationPeer.GetParentCore</c>, called by the repair at the row's
    /// focus change and by the client as it follows the row's focus event), which reads them while the
    /// resolver's panel is hidden and leaves that panel's peer with no parent; the repair at the
    /// result's focus change gives it back. The result's focus event at the second open reaches the
    /// window by its element's parents, and so do the focus given to the resolver's Close as Tab gives
    /// it and a Tab from there, and every focus event the client followed.
    /// </summary>
    [AvaloniaFact]
    public async Task G1b_the_resolver_shown_again_with_no_search_after_its_close_tells_a_client_the_results_focus_and_a_Tab_inside_it()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        app.ClickResolverButton(CloseButtonId);
        await app.WaitForResolverClosedAsync(FocusWait);
        await app.WaitForGraphFocusAsync("the focus back on the working-changes row", FocusWait);
        await app.WaitForIdleAsync();

        var mark = client.Count;
        var notes = await app.FileRowAsync(UnstagedListId, NotesFile);
        app.MoveToNeutral();
        app.DoubleClick(notes);
        await app.WaitForResolverAsync(NotesFile);
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        Assert.True(app.ResultEditor.IsKeyboardFocusWithin, $"The second double-click did not leave the focus in the resolver's result: {app.DescribeFocus()}.");
        client.AssertFocusReached(app, mark, "the resolver's second open with no search after its close");

        await client.AssertTabInsideReachesAsync(app, app.ResolverView, app.FindByAutomationId(CloseButtonId), "the resolver's second showing with no search after its close");
        client.AssertEveryRouteReached(0, "the resolver's second showing with no search after its close");
    }

    /// <summary>
    /// The interactive list shown a second time: opened with the focus on a graph row, closed by a click
    /// on its Cancel (the focus back on the row), the window searched by the client, then opened again.
    /// The focus event onto the list's top row at the second open reaches the window by its element's
    /// parents, and so do the focus given to the list's Cancel as Tab gives it and a Tab from there,
    /// and every focus event the client followed.
    /// </summary>
    [AvaloniaFact]
    public async Task G2_the_interactive_list_shown_again_after_its_close_tells_a_client_its_rows_focus_and_a_Tab_inside_it()
    {
        using var repo = await Scenarios.InteractiveAsync();
        var baseSha = (await repo.GitAsync("rev-parse", "main~6")).StandardOutput.Trim();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        using var client = ClientModel.Of(app);
        app.Click(app.GraphRowPoint(0));
        await app.WaitForGraphFocusAsync("the focus on the graph's first row");
        var view = await ShowListAsync(app, repository, baseSha);
        client.Walk();
        app.ClickRebaseCancel();
        await app.WaitForAsync(() => !repository.IsInteractiveRebaseOpen, "the list closed", FocusWait);
        await app.WaitForGraphFocusAsync("the focus back on the graph's row", FocusWait);
        await app.WaitForIdleAsync();
        client.Walk();

        var mark = client.Count;
        view = await ShowListAsync(app, repository, baseSha);
        await app.WaitForAsync(() => view.IsKeyboardFocusWithin, $"the focus in the list at its second open (it is on {app.DescribeFocus()})", FocusWait);
        app.Settle();
        client.AssertFocusReached(app, mark, "the list's second open");

        await client.AssertTabInsideReachesAsync(app, view, app.FindByAutomationId("RebaseCancelButton"), "the list's second showing");
        client.AssertEveryRouteReached(0, "the list's second showing");
    }

    /// <summary>
    /// The right panel after the resolver's close: the stage panel was hidden while the resolver showed
    /// (the graph area spans its column) and the client searched the window then; once the resolver has
    /// closed by a click on its Close, F6 from the working-changes row gives the focus to the stage
    /// panel, and a Tab moves it on there. Each of the two focus events reaches the window by its
    /// element's parents, and so does every focus event the client followed.
    /// </summary>
    [AvaloniaFact]
    public async Task H_the_stage_panel_after_the_resolvers_close_tells_a_client_the_focus_F6_and_Tab_give_it()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, repo.Path);
        using var client = ClientModel.Of(app);
        await OpenResolverByDoubleClickAsync(app, client);
        app.ClickResolverButton(CloseButtonId);
        await app.WaitForResolverClosedAsync(FocusWait);
        await app.WaitForGraphFocusAsync("the focus back on the working-changes row", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();

        var mark = client.Count;
        app.PressF6();
        app.Settle();
        Assert.True(app.FocusedRegion() == KeyRegionRole.Right, $"F6 from the row after the resolver's close did not reach the right panel: {app.DescribeFocus()}.");
        client.AssertFocusReached(app, mark, "F6 from the row after the resolver's close");

        mark = client.Count;
        var from = app.FocusedElement;
        app.PressKey(Key.Tab);
        app.Settle();
        Assert.True(
            !ReferenceEquals(app.FocusedElement, from) && app.FocusedRegion() == KeyRegionRole.Right,
            $"A Tab in the stage panel after the resolver's close did not move the focus on inside it: {app.DescribeFocus()}.");
        client.AssertFocusReached(app, mark, "a Tab in the stage panel after the resolver's close");
        client.AssertEveryRouteReached(0, "the stage panel after the resolver's close");
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    /// <summary>The interactive list of main from main~6 shown in place of the graph, the app idle: its view.</summary>
    private static async Task<InteractiveRebaseView> ShowListAsync(ShellDriver app, RepositoryViewModel repository, string baseSha)
    {
        var list = await repository.Repository.ReadRebaseListAsync(baseSha, "refs/heads/main", fromCommit: true, cancellationToken: TestContext.Current.CancellationToken);
        var request = new InteractiveRebaseRequest(new RebaseTarget(baseSha, baseSha[..7]), "refs/heads/main", FromHere: true, CheckoutFirst: false);
        await repository.ShowInteractiveRebaseAsync(request, list);
        var view = await app.WaitForRebaseListAsync();
        await app.WaitForIdleAsync();
        return view;
    }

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

    /// <summary>
    /// As launch 13 and part U's method 2 do: the working-changes row clicked (the focus on its row,
    /// which the client follows), then notes.txt opened in the resolver by a double-click in the stage
    /// panel, and the window searched by the client while the resolver shows (launch 13's
    /// <c>WaitForResolver</c> and its reads of the resolver's names); the app idle, the pointer at
    /// rest, the focus in the result.
    /// </summary>
    private static async Task OpenResolverByDoubleClickAsync(ShellDriver app, ClientModel client)
    {
        var repository = Repository(app);
        await app.WaitForAsync(() => repository.Status.Conflicts.Count == 1 && app.GraphControl().ShowsWorkingRow, "the conflict read and the working-changes row");
        app.Click(app.WorkingRowPoint());
        await app.WaitForAsync(() => repository.IsWorkingRowSelected, "the working-changes row selected");
        await app.WaitForGraphFocusAsync("the focus on the working-changes row");
        client.Walk();
        var notes = await app.FileRowAsync(UnstagedListId, NotesFile);
        app.MoveToNeutral();
        app.DoubleClick(notes);
        await app.WaitForResolverAsync(NotesFile);
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        Assert.True(app.ResultEditor.IsKeyboardFocusWithin, $"The double-click did not leave the focus in the resolver's result: {app.DescribeFocus()}.");
        client.Walk();
    }

    /// <summary>Take ours by a click: the result becomes ours' file, no conflict left in it, and Mark resolved enabled.</summary>
    private static async Task TakeOursAsync(ShellDriver app)
    {
        app.ClickResolverButton("ResolverTakeOurs");
        await app.WaitForAsync(() => app.ResolverModel is { IsModified: true, ConflictsLeft: 0, IsParsePending: false, IsBusy: false }, "the result taken from ours, no conflict left");
        await app.WaitForAsync(() => app.FindByAutomationId("ResolverMarkResolved") is { IsEffectivelyEnabled: true }, "Mark resolved enabled");
    }

    /// <summary>A line typed into the result, then notes.txt resolved and staged outside the app: the resolver stays, resolved elsewhere, and the banner's Continue is enabled.</summary>
    private static async Task ResolveOutsideWithTheResultChangedAsync(ShellDriver app, TempRepo repo, RepositoryViewModel repository)
    {
        app.ResultEditor.TextArea.Caret.Offset = 0;
        app.Type("changed\n");
        await app.WaitForAsync(() => app.ResolverModel.IsModified, "the result changed");
        repo.WriteFile(NotesFile, "resolved outside\n");
        await repo.GitAsync("add", NotesFile);
        await app.WaitForAsync(() => repository.Status.Conflicts.Count == 0 && app.ResolverModel.IsResolvedElsewhere, "the conflict resolved outside the app");
        await app.WaitForAsync(() => app.BannerContinueButton.IsEffectivelyEnabled, "the banner's Continue enabled");
    }

    /// <summary>The leave question confirmed by a click on its confirm button.</summary>
    private static async Task ConfirmByClickAsync(ShellDriver app)
    {
        var question = await app.WaitForDialogAsync<ConfirmationViewModel>();
        app.Click(app.Find<Button>("ConfirmButton"));
        await app.WaitForAsync(() => question.IsClosed, "the question to close");
    }

    /// <summary>
    /// The resolver closed after <paramref name="after"/>: once the app is idle, the focus rests on the
    /// working-changes row's cursor in D474 (1)'s shape, selected; the focus events onto an element
    /// since <paramref name="mark"/> are exactly one, onto <c>GraphSelectedRow</c>, a list item of class
    /// <c>CommitGraphRow</c> with the row's words, selected, the active cursor's peer; and that event's
    /// element reached the window's peer by its parents when it came (<see cref="AssertReached"/>).
    /// </summary>
    private static async Task AssertBackOnTheRowAsync(ShellDriver app, FocusEventRecorder events, int mark, ClientModel client, int routes, string after)
    {
        await app.WaitForResolverClosedAsync(FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();
        var back = OnElements(events.Since(mark));
        Assert.True(
            app.GraphFocusNow() == GraphFocus.Row && app.GraphControl().ExposedRowIsSelected,
            $"After {after} the focus should rest on the working-changes row's cursor, selected. {app.DescribeGraphFocus()} The focus events onto elements since: {Describe(back)}.");
        Assert.True(back.Count == 1, $"After {after} one focus event onto an element is expected, onto the row: {Describe(back)}.");
        Assert.Equal(
            (SelectedRowId, SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem, WorkingOneConflict, (bool?)true),
            (back[0].AutomationId, back[0].ClassName, back[0].ControlType, back[0].Name, back[0].IsSelected));
        Assert.Same(ControlAutomationPeer.CreatePeerForElement(app.GraphControl().ActiveRowCursor), back[0].Peer);
        AssertReached(client, routes, back[0], after);
        client.AssertEveryRouteReached(0, after);
    }

    /// <summary>
    /// The resolver closed after <paramref name="after"/>: the banner's Continue has the focus; the last
    /// focus event onto an element since <paramref name="mark"/> is onto it, and reached the window's
    /// peer by its parents; none went onto the graph.
    /// </summary>
    private static async Task AssertOnContinueAsync(ShellDriver app, FocusEventRecorder events, int mark, ClientModel client, int routes, string after)
    {
        await app.WaitForResolverClosedAsync(FocusWait);
        await app.WaitForIdleAsync();
        await app.WaitForAsync(() => app.FocusedAutomationId() == ShellDriver.BannerContinueId, $"the focus on the banner's Continue (it is on {app.DescribeFocus()})", FocusWait);
        app.Settle();
        var back = OnElements(events.Since(mark));
        Assert.True(back.Count >= 1 && back[^1].AutomationId == ShellDriver.BannerContinueId, $"After {after} the last focus event should be onto the banner's Continue: {Describe(back)}.");
        Assert.DoesNotContain(back, focus => focus.AutomationId is GraphRowsId or SelectedRowId);
        AssertReached(client, routes, back[^1], after);
        client.AssertEveryRouteReached(0, after);
    }

    /// <summary>
    /// The focus event onto <paramref name="focus"/>'s element, among the client's routes since
    /// <paramref name="mark"/>, reached the window's peer by the element's parents when it came: the
    /// route by which the Windows bridge finds the event's fragment root (the class's remarks).
    /// </summary>
    private static void AssertReached(ClientModel client, int mark, RecordedFocus focus, string after) =>
        client.AssertReached(mark, focus.Peer!, $"{focus.AutomationId} \"{focus.Name}\"", after);

    /// <summary>The events onto an element: an event on no element (the focus cleared as its element is hidden or removed) left out.</summary>
    private static List<RecordedFocus> OnElements(IEnumerable<RecordedFocus> events) => [.. events.Where(focus => focus.Peer is not null)];

    private static string Describe(IEnumerable<RecordedFocus> events)
    {
        var list = events.ToList();
        return list.Count == 0
            ? "none"
            : string.Join(" / ", list.Select(focus => focus.Peer is null ? "(nothing)" : $"{focus.AutomationId} {focus.ControlType} \"{focus.Name}\" selected={focus.IsSelected?.ToString() ?? "-"}"));
    }

}
