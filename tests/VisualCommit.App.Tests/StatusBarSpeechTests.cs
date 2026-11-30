using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels;
using VisualCommit.App.ViewModels.Operations;
using VisualCommit.App.Views.Shell;
using VisualCommit.Core.Operations;
using VisualCommit.Core.Session;
using VisualCommit.Core.Workspaces;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The status bar's operation text in the window where the window announces (D474 (2);
/// docs/phase-8a-design.md 15.1.4's S1 to S5, 15.1.5, 15.3.2, 15.3.3; the facts of 15.3.6, numbered
/// as there): what the active tab's operation asks for is said once after its turn, through the
/// window's backend, a <see cref="RecordingSpeech"/> here; a switch of tabs says only what was
/// never heard; ssh's notice, the window's, is said once for the window. Headless, on phase 3's
/// "ops". The operations are the queue's own, held where an order is asserted, as
/// <c>StatusBarTests</c> runs them.
/// </summary>
public sealed class StatusBarSpeechTests
{
    private const string Presence = "Confirm user presence for key ED25519-SK SHA256:skokdAxs76eWz";

    /// <summary>Fact 1 (15.3.6; S1, S4): a fetch that reports twenty percentages is announced at its start and at its result, once each, MostRecent, not held.</summary>
    [AvaloniaFact]
    public async Task A_fetch_is_announced_at_its_start_and_its_result_once_each_and_its_progress_never()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path], speech: recorder);
        await app.WaitUntilReadyAsync();
        var repository = await GraphShownAsync(app);
        var status = StatusOf(app);
        var mark = recorder.Count;

        const int Steps = 20;
        var next = Enumerable.Range(0, Steps + 1).Select(_ => new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)).ToArray();
        var fetching = repository.Queue.RunAsync(new GitOperation("Fetch origin", "Fetching from origin…", OperationKind.Network, RefreshScope.None, async context =>
        {
            for (var step = 1; step <= Steps; step++)
            {
                await next[step - 1].Task.WaitAsync(context.CancellationToken);
                var percent = step * 100 / Steps;
                context.Progress.Report(new OperationProgress("Receiving objects", percent, $"Receiving objects: {percent}% ({step}/{Steps})"));
            }

            await next[Steps].Task.WaitAsync(context.CancellationToken);
            return OperationReport.Done("Fetched from origin");
        }));
        await app.WaitForAsync(() => status.Text == "Fetching from origin…", "the running text");
        app.Settle();
        Assert.Equal([Status("Fetching from origin…")], recorder.Since(mark));

        for (var step = 1; step <= Steps; step++)
        {
            next[step - 1].SetResult();
            var shown = $"Fetching from origin… Receiving objects {step * 100 / Steps}%";
            await app.WaitForAsync(() => status.Text == shown, $"\"{shown}\"");
        }

        app.Settle();
        Assert.Equal([Status("Fetching from origin…")], recorder.Since(mark));
        next[Steps].SetResult();
        await fetching;
        await app.WaitForAsync(() => status.Text == "Fetched from origin", "the result");
        app.Settle();

        Assert.Equal([Status("Fetching from origin…"), Status("Fetched from origin")], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 2 (15.3.6; 15.3.2): two tabs whose different last results were each heard; a switch
    /// between them says nothing; an operation in the tab not shown says nothing while it is not
    /// shown; one in the tab shown, its start and its result; a dashboard's run, its start and its
    /// result.
    /// </summary>
    [AvaloniaFact]
    public async Task A_switch_of_tabs_announces_nothing_heard_and_only_the_active_tabs_operations_are_announced()
    {
        using var repoA = await Scenarios.OperationsAsync();
        using var repoB = await Scenarios.OperationsAsync();
        using var repoC = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        var held = new HeldGitRunner();
        using var app = StartOn(data, [new TabState(repoA.Path), new TabState(repoB.Path), new TabState(null, "solo")], recorder, Solo(repoC), held.Probe);
        await app.WaitUntilReadyAsync();
        var a = await app.WaitForTabOpenedAsync(repoA.Path);
        var b = await app.WaitForTabOpenedAsync(repoB.Path);
        var shell = app.Session.Shell;

        // The strip puts the dashboard first: dashboard, A, B, with A shown.
        var (tabA, tabB, dashboard) = (TabOf(shell, a), TabOf(shell, b), DashboardTab(shell));
        Assert.Equal([dashboard, tabA, tabB], shell.Tabs);
        Assert.Same(tabA, shell.ActiveTab);
        var mark = recorder.Count;

        // Tab A's result, heard.
        await HeardRunAsync(app, a, "Fetching from origin…", "Fetched from origin");
        Assert.Equal([Status("Fetching from origin…"), Status("Fetched from origin")], recorder.Since(mark));

        // To B: nothing. B's result, heard.
        mark = recorder.Count;
        app.PressCtrlTab();
        Assert.Same(tabB, shell.ActiveTab);
        Assert.Empty(recorder.Since(mark));
        await HeardRunAsync(app, b, "Pushing main to origin/main…", "Pushed main to origin/main");
        Assert.Equal([Status("Pushing main to origin/main…"), Status("Pushed main to origin/main")], recorder.Since(mark));

        // Back to A, whose result was heard: nothing.
        mark = recorder.Count;
        app.PressCtrlTab(shift: true);
        Assert.Same(tabA, shell.ActiveTab);
        Assert.Equal("Fetched from origin", StatusOf(app).Text);
        Assert.Empty(recorder.Since(mark));

        // An operation in B, not shown: nothing at its start, nothing at its result.
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var inB = b.Queue.RunAsync(Held("Fetch origin", "Fetching from origin…", "Fetched from origin", gate));
        await app.WaitForAsync(() => b.OperationStatus.SpokenText == "Fetching from origin…", "B's running text");
        app.Settle();
        Assert.Empty(recorder.Since(mark));
        gate.SetResult();
        await inB;
        await app.WaitForAsync(() => b.OperationStatus.SpokenText == "Fetched from origin", "B's result");
        app.Settle();
        Assert.Empty(recorder.Since(mark));

        // One in A, shown: its start and its result.
        await HeardRunAsync(app, a, "Pulling origin/main into main…", "main is already up to date");
        Assert.Equal([Status("Pulling origin/main into main…"), Status("main is already up to date")], recorder.Since(mark));

        // To the dashboard (A's previous): nothing; its run's start, then its result.
        mark = recorder.Count;
        app.PressCtrlTab(shift: true);
        Assert.Same(dashboard, shell.ActiveTab);
        await app.WaitForDashboardReadAsync();
        app.Settle();
        Assert.Empty(recorder.Since(mark));
        var bulk = shell.ActiveTab.Dashboard!.Bulk;
        await app.WaitForAsync(() => bulk.CanFetchAll, "Fetch all to be enabled");
        held.HoldNext("fetch");
        var run = bulk.FetchAllAsync();
        await app.WaitForAsync(() => held.Started.IsCompleted, "the dashboard's fetch to be held");
        app.Settle();
        var start = bulk.SpokenText;
        Assert.StartsWith("Fetching ", start, StringComparison.Ordinal);
        Assert.Equal([Status(start)], recorder.Since(mark));
        held.Release();
        await run;
        await app.WaitForAsync(() => bulk.Current is { IsRunning: false }, "the run's end");
        app.Settle();
        var result = bulk.SpokenText;
        Assert.StartsWith("Fetched ", result, StringComparison.Ordinal);
        Assert.Equal([Status(start), Status(result)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 3 (15.3.6; 15.1.5): where the window announces, the operation text is no live region,
    /// its peer's and its property's live setting Off, and a client-made peer is still told of each
    /// spoken text's Name change, as <c>StatusBarTests</c> records them; without the backend it is a
    /// polite live region again, whose Name changes go on. (15.3.6's "the next fetch asks for nothing"
    /// cannot be seen once no backend is in: <c>UseBackend(window, null)</c> disposes the recorder and
    /// takes it out of the window, so nothing in the app can reach it any more.)
    /// </summary>
    [AvaloniaFact]
    public async Task Where_the_window_announces_the_operation_text_is_no_live_region_and_still_names_each_spoken_text()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path], speech: recorder);
        await app.WaitUntilReadyAsync();
        var repository = await GraphShownAsync(app);
        var text = (TextBlock)app.FindByAutomationId("OperationStatus");
        var peer = ControlAutomationPeer.CreatePeerForElement(text);
        Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(text));
        Assert.Equal(AutomationLiveSetting.Off, peer.GetLiveSetting());
        using var names = ShellDriver.RecordNameChanges(peer);
        var mark = recorder.Count;

        await HeardRunAsync(app, repository, "Fetching from origin…", "Fetched from origin");
        Assert.Equal([((string?)"Ready", (string?)"Fetching from origin…"), ("Fetching from origin…", "Fetched from origin")], names.Changes);
        Assert.Equal([Status("Fetching from origin…"), Status("Fetched from origin")], recorder.Since(mark));

        // The backend gone: polite again, its Name changes going on.
        Speech.UseBackend(app.Window, null);
        Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(text));
        Assert.Equal(AutomationLiveSetting.Polite, peer.GetLiveSetting());
        await HeardRunAsync(app, repository, "Pulling origin/main into main…", "main is already up to date");
        Assert.Equal(
            [((string?)"Ready", (string?)"Fetching from origin…"), ("Fetching from origin…", "Fetched from origin"), ("Fetched from origin", "Pulling origin/main into main…"), ("Pulling origin/main into main…", "main is already up to date")],
            names.Changes);
    }

    /// <summary>Fact 4 (15.3.6; 15.1.4's no client): while no client listens nothing is asked; once one listens, the next fetch's start and result are.</summary>
    [AvaloniaFact]
    public async Task With_no_client_listening_nothing_is_asked()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path], speech: recorder);
        await app.WaitUntilReadyAsync();
        var repository = await GraphShownAsync(app);
        var mark = recorder.Count;

        recorder.ClientsAreListening = false;
        await HeardRunAsync(app, repository, "Fetching from origin…", "Fetched from origin");
        Assert.Empty(recorder.Since(mark));

        recorder.ClientsAreListening = true;
        await HeardRunAsync(app, repository, "Pulling origin/main into main…", "main is already up to date");
        Assert.Equal([Status("Pulling origin/main into main…"), Status("main is already up to date")], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 5 (15.3.6; S4's untold news, 15.3.2): a fetch started in tab A is announced at its start;
    /// its result, which comes while tab B is shown, is announced once at the switch back to A, after
    /// the switch's focus moves (the focus in B's search bar, which the switch hides, given to the
    /// graph area first, where it rests on the row's cursor since the rows package, as the
    /// walk-through's step 18 has it); later switches say nothing.
    /// </summary>
    [AvaloniaFact]
    public async Task A_result_that_ends_while_its_tab_is_not_shown_is_announced_once_at_the_switch_back()
    {
        using var repoA = await Scenarios.OperationsAsync();
        using var repoB = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = ShellDriver.StartWithTabs(data.Path, [repoA.Path, repoB.Path]);
        await app.WaitUntilReadyAsync();
        var a = await app.WaitForTabOpenedAsync(repoA.Path);
        await app.WaitForTabOpenedAsync(repoB.Path);
        var shell = app.Session.Shell;
        using var focusEvents = app.RecordFocusEvents();
        var speech = new FocusNotingSpeech(app.Window, focusEvents);
        Speech.UseBackend(app.Window, speech);
        var mark = speech.Count;

        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetching = a.Queue.RunAsync(Held("Fetch origin", "Fetching from origin…", "Fetched from origin", gate));
        await app.WaitForAsync(() => StatusOf(app).Text == "Fetching from origin…", "the running text");
        app.Settle();
        Assert.Equal([Status("Fetching from origin…")], speech.Since(mark));

        mark = speech.Count;
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        gate.SetResult();
        await fetching;
        await app.WaitForAsync(() => a.OperationStatus.SpokenText == "Fetched from origin", "A's result");
        app.Settle();
        Assert.Empty(speech.Since(mark));

        // The focus in B's search bar, which A does not show: the switch takes it away.
        app.PressSearch();
        Assert.Equal(true, app.SearchBar()?.BoxHasFocus);
        Assert.Empty(speech.Since(mark));

        // Back to A: the result, once, after every focus move of the switch: the focus the switch
        // took away was given to A's graph area first.
        var atPress = focusEvents.Count;
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        app.Settle();
        var told = Assert.Single(speech.NotesSince(mark));
        Assert.Equal(Status("Fetched from origin"), told.Request);
        Assert.True(told.FocusEvents > atPress, "No focus event came between the switch's press and the result's request.");
        Assert.Equal(focusEvents.Count, told.FocusEvents);
        Assert.Same(app.FocusedElement, told.Focused);
        // The graph area's target is the graph, and a focus given to the graph rests on its row's
        // cursor (D474 (1), docs/phase-8a-design.md 15.1.2, R2): the cursor is the focused element
        // at the request, and the switch's last focus event is onto the cursor's peer.
        var graph = Assert.IsType<CommitGraphControl>(
            app.Window.GetVisualDescendants().OfType<CommitGraphView>().First(view => view.IsEffectivelyVisible).GraphAreaFocusTarget());
        Assert.Equal(GraphFocus.Row, ShellDriver.GraphFocusOf(graph));
        Assert.Same(graph.ActiveRowCursor, told.Focused);
        Assert.Same(ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor), focusEvents.Events[told.FocusEvents - 1].Peer);

        // To B and back to A: nothing.
        app.PressCtrlTab();
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        Assert.Equal([Status("Fetched from origin")], speech.Since(mark));
    }

    /// <summary>
    /// Fact 6 (15.3.6; 15.3.3): the shown tab's operation raises its news and the tab is switched in
    /// the same turn, before the dispatcher runs: nothing of the tab left is said, the slot being
    /// dropped, and its news, still untold, is said at the switch back.
    /// </summary>
    [AvaloniaFact]
    public async Task An_announcement_asked_in_the_turn_of_a_switch_is_not_said_for_the_tab_left()
    {
        using var repoA = await Scenarios.OperationsAsync();
        using var repoB = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [repoA.Path, repoB.Path], speech: recorder);
        await app.WaitUntilReadyAsync();
        var a = await app.WaitForTabOpenedAsync(repoA.Path);
        await app.WaitForTabOpenedAsync(repoB.Path);
        var shell = app.Session.Shell;
        var statusA = shell.Tabs[0].OperationStatus;
        Assert.Same(a.OperationStatus, statusA);
        var mark = recorder.Count;

        // The switch comes from the news's own raise: after the status bar has asked, before any job.
        var switched = false;
        void SwitchAway(object? sender, string text)
        {
            if (!switched)
            {
                switched = true;
                shell.ActivateTabCommand.Execute(shell.Tabs[1]);
            }
        }

        statusA.AnnouncementRequested += SwitchAway;
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<OperationResult> fetching;
        try
        {
            fetching = a.Queue.RunAsync(Held("Fetch origin", "Fetching from origin…", "Fetched from origin", gate));
            await app.WaitForAsync(() => statusA.SpokenText == "Fetching from origin…", "A's running text");
            app.Settle();
        }
        finally
        {
            statusA.AnnouncementRequested -= SwitchAway;
        }

        Assert.True(switched, "A's operation raised no AnnouncementRequested for its start.");
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.Empty(recorder.Since(mark));

        // Back to A: its news, still untold.
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        Assert.Equal([Status("Fetching from origin…")], recorder.Since(mark));

        gate.SetResult();
        await fetching;
        await app.WaitForAsync(() => StatusOf(app).Text == "Fetched from origin", "the result");
        app.Settle();
        Assert.Equal([Status("Fetching from origin…"), Status("Fetched from origin")], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 7 (15.3.6; S3, 15.3.3, the lead's ruling of 2026-11-30): ssh's notice, the window's, is
    /// announced once for the window and never at a switch of tabs, nor at its end over a text heard
    /// or "Ready"; shown in the turn of a switch, it is said once, after the switch.
    /// </summary>
    [AvaloniaFact]
    public async Task The_window_s_ssh_notice_is_announced_once_and_never_at_a_switch_of_tabs()
    {
        using var repoA = await Scenarios.OperationsAsync();
        using var repoB = await Scenarios.OperationsAsync();
        using var repoC = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = StartOn(data, [new TabState(repoA.Path), new TabState(repoB.Path), new TabState(null, "solo")], recorder, Solo(repoC));
        await app.WaitUntilReadyAsync();
        var a = await app.WaitForTabOpenedAsync(repoA.Path);
        var b = await app.WaitForTabOpenedAsync(repoB.Path);
        var shell = app.Session.Shell;
        var notices = shell.Dialogs.Notices;

        // The strip puts the dashboard first: dashboard, A, B, with A, the first repository tab, shown.
        var (tabA, tabB, dashboard) = (TabOf(shell, a), TabOf(shell, b), DashboardTab(shell));
        Assert.Equal([dashboard, tabA, tabB], shell.Tabs);
        Assert.Same(tabA, shell.ActiveTab);
        var mark = recorder.Count;

        // The first notice, the first tab shown: once.
        var first = notices.Show(Presence + " (1)");
        app.Settle();
        Assert.Equal([Status(Presence + " (1)")], recorder.Since(mark));

        // To the second tab, the dashboard and back to the first while it shows: nothing.
        app.PressCtrlTab();
        Assert.Same(tabB, shell.ActiveTab);
        app.PressCtrlTab();
        Assert.Same(dashboard, shell.ActiveTab);
        await app.WaitForDashboardReadAsync();
        app.PressCtrlTab();
        Assert.Same(tabA, shell.ActiveTab);
        Assert.Equal(Presence + " (1)", StatusOf(app).Text);
        Assert.Equal([Status(Presence + " (1)")], recorder.Since(mark));

        // Its end, each tab's text before it "Ready": nothing; to the dashboard after it: nothing.
        first.Dispose();
        app.Settle();
        app.PressCtrlTab(shift: true);
        Assert.Same(dashboard, shell.ActiveTab);
        Assert.Equal([Status(Presence + " (1)")], recorder.Since(mark));

        // A second notice while the second tab is shown: once, there; nothing at its end.
        app.PressCtrlTab();
        app.PressCtrlTab();
        Assert.Same(tabB, shell.ActiveTab);
        mark = recorder.Count;
        using (notices.Show(Presence + " (2)"))
        {
            app.Settle();
            Assert.Equal([Status(Presence + " (2)")], recorder.Since(mark));
        }

        app.Settle();
        Assert.Equal([Status(Presence + " (2)")], recorder.Since(mark));

        // On the dashboard, after a run whose result was heard: a third notice once, nothing at its end.
        app.PressCtrlTab();
        Assert.Same(dashboard, shell.ActiveTab);
        var bulk = dashboard.Dashboard!.Bulk;
        await app.WaitForAsync(() => bulk.CanFetchAll, "Fetch all to be enabled");
        mark = recorder.Count;
        await bulk.FetchAllAsync();
        await app.WaitForAsync(() => bulk.Current is { IsRunning: false }, "the run's end");
        app.Settle();
        var result = bulk.SpokenText;
        Assert.StartsWith("Fetched ", result, StringComparison.Ordinal);
        await app.WaitForSpeechAsync(recorder, mark, request => request == Status(result), "the dashboard run's result");
        mark = recorder.Count;
        var third = notices.Show(Presence + " (3)");
        app.Settle();
        Assert.Equal([Status(Presence + " (3)")], recorder.Since(mark));
        third.Dispose();
        app.Settle();
        Assert.Equal(result, bulk.SpokenText);
        Assert.Equal([Status(Presence + " (3)")], recorder.Since(mark));

        // A fourth, and a switch to A in the same turn (Ctrl+Tab's command), before the dispatcher
        // runs: once, after the switch.
        mark = recorder.Count;
        using var fourth = notices.Show(Presence + " (4)");
        shell.ActivateTabCommand.Execute(tabA);
        Assert.Same(tabA, shell.ActiveTab);
        Assert.Empty(recorder.Since(mark));
        app.Settle();
        Assert.Equal([Status(Presence + " (4)")], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 8 (15.3.6; S3, S4): a fetch in tab B ends while tab A is shown, unheard; ssh's notice
    /// shows (heard) and ends (nothing); the switch to B says B's result once, and later switches
    /// nothing.
    /// </summary>
    [AvaloniaFact]
    public async Task A_result_untold_behind_a_notice_is_announced_once_at_the_switch_to_its_tab()
    {
        using var repoA = await Scenarios.OperationsAsync();
        using var repoB = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [repoA.Path, repoB.Path], speech: recorder);
        await app.WaitUntilReadyAsync();
        await app.WaitForTabOpenedAsync(repoA.Path);
        var b = await app.WaitForTabOpenedAsync(repoB.Path);
        var shell = app.Session.Shell;
        var mark = recorder.Count;

        await b.Queue.RunAsync(new GitOperation("Fetch origin", "Fetching from origin…", OperationKind.Network, RefreshScope.None, _ =>
            Task.FromResult(OperationReport.Done("Fetched from origin"))));
        await app.WaitForAsync(() => b.OperationStatus.SpokenText == "Fetched from origin", "B's result");
        app.Settle();
        Assert.Empty(recorder.Since(mark));

        var notice = shell.Dialogs.Notices.Show(Presence);
        app.Settle();
        Assert.Equal([Status(Presence)], recorder.Since(mark));
        notice.Dispose();
        app.Settle();
        Assert.Equal([Status(Presence)], recorder.Since(mark));

        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.Equal([Status(Presence), Status("Fetched from origin")], recorder.Since(mark));

        app.PressCtrlTab();
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.Equal([Status(Presence), Status("Fetched from origin")], recorder.Since(mark));
    }

    /// <summary>
    /// Beyond 15.3.6's list (15.3.3's untold news; the readers' round 1, G-1): in the tab shown, a
    /// result asked for and then covered by ssh's notice in the same turn, before the turn's job, is
    /// not said there (the notice takes its place in the slot); it is said once the notice ends, in
    /// that tab, and not at a later switch away and back.
    /// </summary>
    [AvaloniaFact]
    public async Task A_result_covered_by_a_notice_in_its_own_turn_is_announced_at_the_notice_s_end()
    {
        using var repoA = await Scenarios.OperationsAsync();
        using var repoB = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [repoA.Path, repoB.Path], speech: recorder);
        await app.WaitUntilReadyAsync();
        var a = await app.WaitForTabOpenedAsync(repoA.Path);
        await app.WaitForTabOpenedAsync(repoB.Path);
        var shell = app.Session.Shell;
        Assert.Same(a, shell.ActiveTab.Repository);
        var mark = recorder.Count;

        // The result's own turn shows the notice: a job above Background, as git's prompt posts one,
        // that runs before the turn's job says the result.
        IDisposable? notice = null;
        void CoverTheResult(object? sender, string text)
        {
            if (text == "Fetched from origin" && notice is null)
            {
                Dispatcher.UIThread.Post(() => notice ??= shell.Dialogs.Notices.Show(Presence), DispatcherPriority.Normal);
            }
        }

        a.OperationStatus.AnnouncementRequested += CoverTheResult;
        try
        {
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var fetching = a.Queue.RunAsync(Held("Fetch origin", "Fetching from origin…", "Fetched from origin", gate));
            await app.WaitForAsync(() => a.OperationStatus.SpokenText == "Fetching from origin…", "A's running text");
            app.Settle();
            gate.SetResult();
            await fetching;
            await app.WaitForAsync(() => notice is not null && !a.OperationStatus.IsRunning, "the notice over A's result");
            app.Settle();
        }
        finally
        {
            a.OperationStatus.AnnouncementRequested -= CoverTheResult;
        }

        Assert.Equal(Presence, StatusOf(app).Text);
        Assert.Equal([Status("Fetching from origin…"), Status(Presence)], recorder.Since(mark));

        // The notice ends: the result, never said, is said now, in the tab shown.
        notice!.Dispose();
        app.Settle();
        Assert.Equal("Fetched from origin", StatusOf(app).Text);
        Assert.Equal([Status("Fetching from origin…"), Status(Presence), Status("Fetched from origin")], recorder.Since(mark));

        // Told: a switch away and back says nothing.
        app.PressCtrlTab();
        app.PressCtrlTab();
        Assert.Same(a, shell.ActiveTab.Repository);
        Assert.Equal([Status("Fetching from origin…"), Status(Presence), Status("Fetched from origin")], recorder.Since(mark));
    }

    /// <summary>The request of the status bar's text (15.1.4's S rows): <c>OperationStatus</c>, MostRecent, not held.</summary>
    private static SpeechRequest Status(string text) => new(text, SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    /// <summary>The tab that shows <paramref name="repository"/>.</summary>
    private static RepoTabViewModel TabOf(MainWindowViewModel shell, RepositoryViewModel repository) =>
        Assert.Single(shell.Tabs, tab => ReferenceEquals(tab.Repository, repository));

    /// <summary>The window's one dashboard tab.</summary>
    private static RepoTabViewModel DashboardTab(MainWindowViewModel shell) => Assert.Single(shell.Tabs, tab => tab.IsDashboard);

    /// <summary>The workspace "Solo" of <paramref name="repo"/> alone.</summary>
    private static WorkspaceList Solo(TempRepo repo) =>
        new() { Workspaces = [new Workspace("solo", "Solo", [new WorkspaceRepository(repo.Path)])] };

    /// <summary>
    /// Starts the app on these tabs, the first shown, with <paramref name="workspaces"/> written and
    /// <paramref name="speech"/> as the window's backend from its start: what the driver's
    /// <c>StartWithTabs</c> of <see cref="TabState"/>s does (it writes the session and calls
    /// <see cref="ShellDriver.Start"/>), with <see cref="ShellDriver.Start"/>'s backend and probe,
    /// which that overload does not take (docs/phase-8a-design.md 15.1.9, "As built").
    /// </summary>
    private static ShellDriver StartOn(TempDirectory data, IReadOnlyList<TabState> tabs, ISpeechBackend speech, WorkspaceList workspaces, VisualCommit.Core.Git.IGitSetupProbe? gitProbe = null)
    {
        ShellDriver.WriteWorkspaces(data.Path, workspaces);
        ShellDriver.WriteSession(data.Path, new SessionState { Tabs = [.. tabs], ActiveTab = 0 });
        return ShellDriver.Start(data.Path, gitProbe: gitProbe, speech: speech);
    }

    /// <summary>A network operation of the user's that shows <paramref name="running"/> until <paramref name="gate"/> completes or it is cancelled, then succeeds with <paramref name="result"/>.</summary>
    private static GitOperation Held(string title, string running, string result, TaskCompletionSource gate) =>
        new(title, running, OperationKind.Network, RefreshScope.None, async context =>
        {
            await gate.Task.WaitAsync(context.CancellationToken);
            return OperationReport.Done(result);
        });

    /// <summary>
    /// Runs a held operation in <paramref name="repository"/>'s queue: waits for its running text and
    /// lets the turn run, then lets it end with <paramref name="result"/>, waits for that and lets the
    /// turn run.
    /// </summary>
    private static async Task HeardRunAsync(ShellDriver app, RepositoryViewModel repository, string running, string result)
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var run = repository.Queue.RunAsync(Held("Fetch origin", running, result, gate));
        await app.WaitForAsync(() => repository.OperationStatus.SpokenText == running, $"\"{running}\"");
        app.Settle();
        gate.SetResult();
        await run;
        await app.WaitForAsync(() => repository.OperationStatus.SpokenText == result && !repository.OperationStatus.IsRunning, $"\"{result}\"");
        app.Settle();
    }

    private static async Task<RepositoryViewModel> GraphShownAsync(ShellDriver app)
    {
        var repository = app.Session.Shell.ActiveTab.Repository!;
        await app.WaitForAsync(() => repository.Graph.IsComplete && repository.Graph.Count > 0, "the graph");
        await app.WaitForIdleAsync(repository);
        return repository;
    }

    /// <summary>The status bar's operation text as drawn.</summary>
    private static TextBlock StatusOf(ShellDriver app) => (TextBlock)app.FindByAutomationId("OperationStatus");

    /// <summary>A backend of the test's that records each request with the window's focused element and the count of focus events a client was told of at that moment.</summary>
    private sealed class FocusNotingSpeech(TopLevel window, FocusEventRecorder focusEvents) : ISpeechBackend
    {
        private readonly List<Note> _notes = [];

        public int Count => _notes.Count;

        public bool ClientsAreListening => true;

        public bool IsBroken => false;

        public IReadOnlyList<SpeechRequest> Since(int mark) => [.. _notes.Skip(mark).Select(note => note.Request)];

        public IReadOnlyList<Note> NotesSince(int mark) => [.. _notes.Skip(mark)];

        public SpeechOutcome Announce(SpeechRequest request)
        {
            _notes.Add(new Note(request, window.FocusManager?.GetFocusedElement(), focusEvents.Count));
            return SpeechOutcome.Raised;
        }

        public void CameToFront()
        {
        }

        public void Dispose()
        {
        }

        public sealed record Note(SpeechRequest Request, IInputElement? Focused, int FocusEvents);
    }
}
