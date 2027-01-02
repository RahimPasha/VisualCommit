using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels;
using VisualCommit.App.ViewModels.Dialogs;
using VisualCommit.App.Views;
using VisualCommit.App.Views.Pages;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The graph row's keyboard focus in the whole app on real git (D474 (1), D478, D479, D480, D481;
/// docs/phase-8a-design.md 15.1.2's rules R1 to R8 and 15.2.10's facts S1 to S15): F6 into the graph
/// area, the returns of a menu, a dialog, the search, a page and another tab, Ctrl+Shift+M, the left
/// panel's and the search's moves with the focus elsewhere, and the reloads that keep, drop or change
/// the row, each as a client is told of it: the window's focus events
/// (<see cref="ShellDriver.RecordFocusEvents"/>) and, where a fact says so, the announcements of the
/// window's speech backend (<see cref="ShellDriver.RecordSpeech"/>).
/// </summary>
/// <remarks>
/// <para>
/// "One focus event" counts the events onto an element. Where the focused element is hidden or
/// removed first (a dialog's removal, the search bar's close, a page's close, a welcome page's Open
/// hidden by a switch of tabs), Avalonia first clears the focus to nothing, an event on no element
/// (15.2.9), which <see cref="OnElements"/> leaves out; everywhere else every event counts. S16, a
/// click whose selection hides the right panel that has the focus, asserts that event in its place
/// (the readers' first round added it, C-1, and counted S8 strictly, T-2). The
/// announcements are the graph's own, those of <see cref="SpeechActivities.GraphRow"/>: other
/// elements (the status bar of the speech package) announce through the same backend.
/// </para>
/// <para>
/// The facts were written before the rows package's code (15.5.3): on the contract commit, where the
/// cursors exist but are no children and the graph itself takes the focus, each fails by an
/// assertion or by a wait's time-out. Each fact that says what is not announced or not moved holds
/// it beside something that is (15.2.10: S6, S12, S15).
/// </para>
/// </remarks>
public class GraphRowFocusShellTests
{
    /// <summary>How long a fact waits for a focus that the app places after a step (a view's or a follower's placement).</summary>
    private static readonly TimeSpan FocusWait = TimeSpan.FromSeconds(10);

    /// <summary>README.md as part U's methods write it in "ops" before the start: the working-changes row shows.</summary>
    private const string ReadmeChanged = "# Operations\n\nA change for the screen readers' checks.\n";

    private const string GraphRowsId = "GraphRows";

    private const string SelectedRowId = CommitGraphControl.SelectedRowAutomationId;

    private const string SelectedRowClass = CommitGraphControl.SelectedRowClassName;

    // "ops"'s commit rows (Scenarios.OperationsAsync's summary): the stash, then the commits newest first.
    private const int StashRow = 0;
    private const int FastForwardMeRow = 2;
    private const int MainWorkRow = 3;
    private const int AlphaTwoRow = 4;

    /// <summary>The stash's row as 15.2.10's S15 names it, the entry row once the working-changes row has gone.</summary>
    private const string StashWords = "Stash: On main: Experiment, 2026-01-01 12:07, stash@{0}";

    // The history scenario's rows (SearchBarTests; docs/test-reports/phase-5.md, scenario facts 2.1).
    private const int CompareWholeLines = 6;
    private const int RenameTheParser = 7;
    private const int HandleEmptyInput = 10;

    /// <summary>
    /// S1 (R2's A4 through F6; 15.2.8's entry 0): with a row selected and nothing of the graph area
    /// remembered, the first F6 into the graph area gives its target, the graph, the focus, which the
    /// redirect hands to the row's cursor while <c>Focus()</c> answers false; F6 stops there, on the
    /// row, framed, with one focus event (the spike's fact).
    /// </summary>
    [AvaloniaFact]
    public async Task S1_The_first_F6_into_the_graph_area_with_a_row_selected_stops_on_the_row()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);

        // A row selected while the focus is elsewhere, as a ref clicked in the left panel does.
        repository.SelectedIndex = AlphaTwoRow;
        app.Settle();
        Assert.NotEqual(KeyRegionRole.GraphArea, app.FocusedRegion());
        app.PressF6();
        Assert.Equal(KeyRegionRole.Left, app.FocusedRegion());
        using var events = app.RecordFocusEvents();

        app.PressF6();

        Assert.True(app.FocusedRegion() == KeyRegionRole.GraphArea, $"The first F6 into the graph area did not stop there: the focus is on {app.DescribeFocus()}.");
        AssertRow(Single(events.Events, "the first F6 into the graph area"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "the first F6 into the graph area");
        Assert.True(app.FocusVisible, "F6 left the row without the keyboard's frame.");
    }

    /// <summary>
    /// S2 (D481; R2's A4 and B2; 15.2.8's entry 0; 15.1.2, the entry row): "ops" with README.md
    /// changed, nothing selected. The first F6 into the graph area, from the left panel, is one focus
    /// event onto the entry row, the working-changes row, not selected, and none onto the list; its
    /// target is the graph, whose <c>Focus()</c> answers false. Shift+F10 opens the empty graph area's
    /// menu, the selection unchanged, and its Esc gives the entry row back, one event. After a Down,
    /// F6 to the right panel and the selection cleared by the view model, Shift+F6 gives the focus
    /// back through the remembered cursor, onto the entry row, not selected, one event.
    /// </summary>
    [AvaloniaFact]
    public async Task S2_F6_into_the_graph_area_with_nothing_selected_stops_on_the_entry_row_also_through_a_remembered_cursor()
    {
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile("README.md", ReadmeChanged);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        await app.WaitForAsync(() => app.GraphControl().ShowsWorkingRow, "the working-changes row");
        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));
        app.PressF6();
        Assert.Equal(KeyRegionRole.Left, app.FocusedRegion());
        using var events = app.RecordFocusEvents();

        // The first F6 into the graph area, from the left panel.
        app.PressF6();

        Assert.True(app.FocusedRegion() == KeyRegionRole.GraphArea, $"The first F6 into the graph area did not stop there: the focus is on {app.DescribeFocus()}.");
        var entered = Single(events.Events, "the first F6 into the graph area");
        AssertRow(entered, WorkingWords(app), selected: false);
        AssertRowFocus(app, selected: false, "the first F6 into the graph area");
        Assert.DoesNotContain(events.Events, focus => focus.AutomationId == GraphRowsId);

        // Shift+F10 on the entry row: the empty graph area's menu, the selection unchanged.
        app.PressKey(Key.F10, RawInputModifiers.Shift);
        var menu = app.Menu();
        Assert.Equal(repository.Name, menu.Header);
        Assert.Equal(["Fetch all remotes", "Pull", "Push"], menu.Items.Take(3).Select(item => item.Label));
        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));

        // Its Esc: one focus event onto the entry row again, the same cursor (B2).
        var mark = events.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => !app.IsMenuOpen, "the menu to close");
        app.Settle();
        var back = Single(events.Since(mark), "the menu's Esc");
        AssertRow(back, WorkingWords(app), selected: false);
        Assert.Same(entered.Peer, back.Peer);
        AssertRowFocus(app, selected: false, "the menu's Esc");
        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));

        // Down selects the entry row; F6 to the right panel; the selection cleared meanwhile.
        app.PressKey(Key.Down);
        Assert.True(repository.IsWorkingRowSelected, "Down on the entry row did not select the working-changes row.");
        await app.WaitForIdleAsync();
        app.PressF6();
        Assert.Equal(KeyRegionRole.Right, app.FocusedRegion());
        repository.IsWorkingRowSelected = false;
        app.Settle();
        await app.WaitForIdleAsync();
        app.Settle();
        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));

        // Shift+F6 back: the remembered cursor, keyed to the entry row (B2).
        mark = events.Count;
        app.PressF6(shift: true);

        Assert.True(app.FocusedRegion() == KeyRegionRole.GraphArea, $"Shift+F6 did not come back to the graph area: the focus is on {app.DescribeFocus()}.");
        AssertRow(Single(events.Since(mark), "Shift+F6 back to the graph area"), WorkingWords(app), selected: false);
        AssertRowFocus(app, selected: false, "Shift+F6 back to the graph area");
    }

    /// <summary>
    /// S3 (R2's B2; 15.2.9, a dialog over the graph): Alpha two clicked, its menu by Shift+F10,
    /// "Create branch here…" by the keys, the dialog's Esc: D104 gives back the cursor the click
    /// focused, one focus event onto the row (the dialog's removal clears the focus first, an event on
    /// no element), and the Menu key then opens the row's menu (the spike's fact; DialogHostTests).
    /// </summary>
    [AvaloniaFact]
    public async Task S3_Shift_F10_a_dialog_and_Esc_give_the_focus_back_to_the_row_with_one_event_and_the_Menu_key_opens_its_menu()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        using var events = app.RecordFocusEvents();
        app.Click(app.GraphRowPoint(AlphaTwoRow));
        app.MoveToNeutral();
        var clicked = Single(events.Events, "the click on Alpha two");
        AssertRow(clicked, RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "the click on Alpha two");

        app.PressKey(Key.F10, RawInputModifiers.Shift);
        app.Menu();
        app.PressKey(Key.Down);
        Assert.Equal("Create branch here…", app.Menu().Highlighted?.Label);
        app.PressKey(Key.Enter);
        await app.WaitForDialogAsync<NameDialogViewModel>();
        var inDialog = events.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => app.Session.Services.DialogHost.Current is null, "the dialog to close");
        app.Settle();

        var back = Single(OnElements(events.Since(inDialog)), "the dialog's Esc");
        AssertRow(back, RowWords(app, AlphaTwoRow), selected: true);
        Assert.Same(clicked.Peer, back.Peer);
        AssertRowFocus(app, selected: true, "the dialog's Esc");
        app.PressKey(Key.Apps);
        Assert.Equal("ce5ea6a Alpha two", app.Menu().Header);
        app.PressKey(Key.Escape);
    }

    /// <summary>
    /// S4 (R2's A4: the search's Esc gives the graph the focus, <c>ISearchHost.CloseSearch</c>): with
    /// a row selected, Esc in the search box closes the bar and is one focus event onto the selected
    /// row.
    /// </summary>
    [AvaloniaFact]
    public async Task S4_Esc_in_the_search_box_gives_the_focus_to_the_selected_row_with_one_event()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        using var events = app.RecordFocusEvents();
        app.Click(app.GraphRowPoint(AlphaTwoRow));
        app.MoveToNeutral();
        AssertRow(Single(events.Events, "the click on Alpha two"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "the click on Alpha two");
        repository.OpenSearch();
        await app.WaitForAsync(() => app.SearchBar() is { BoxHasFocus: true }, "the search box to take the focus");

        var mark = events.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => app.SearchBar() is null, "the search bar to close");
        await app.WaitForGraphFocusAsync("the focus back in the graph after the search's Esc", FocusWait);
        app.Settle();

        AssertRow(Single(OnElements(events.Since(mark)), "Esc in the search box"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "Esc in the search box");
        Assert.Equal(AlphaTwoRow, repository.SelectedIndex);
    }

    /// <summary>
    /// S5 (R4, D478): two copies of "changes", each on its working-changes row, the focus on the
    /// first's by a click. Ctrl+Tab gives the shared graph the other tab's data context: its row has
    /// the same key, and the focus still moves to the other cursor, one focus event, so that a reader
    /// hears the new tab's row; and back, one event more, by turns.
    /// </summary>
    [AvaloniaFact]
    public async Task S5_Ctrl_Tab_between_two_tabs_on_the_working_row_with_the_focus_in_the_graph_is_one_event_on_the_other_cursor()
    {
        using var first = await Scenarios.ChangesAsync();
        using var second = await Scenarios.ChangesAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [first.Path, second.Path], activeTab: 1);
        await ShowStagePanelAsync(app);
        var other = Repository(app);
        app.PressCtrlTab();
        await app.WaitForAsync(() => Repository(app) is { } shown && !ReferenceEquals(shown, other), "the first tab");
        await app.WaitForRepositoryAsync();
        await app.WaitForWatchersQuietAsync();
        var mine = Repository(app);
        using var events = app.RecordFocusEvents();
        await ShowStagePanelAsync(app);
        var placed = Single(events.Events, "the click on the first tab's working-changes row");
        AssertRow(placed, WorkingWords(app), selected: true);
        AssertRowFocus(app, selected: true, "the click on the first tab's working-changes row");

        var mark = events.Count;
        app.PressCtrlTab();
        await app.WaitForAsync(() => ReferenceEquals(Repository(app), other) && app.StageRows("UnstagedFileList").Count > 0, "the second tab's stage panel");
        await app.WaitForIdleAsync();
        app.Settle();

        var switched = Single(events.Since(mark), "Ctrl+Tab to the second tab");
        AssertRow(switched, WorkingWords(app), selected: true);
        Assert.NotSame(placed.Peer, switched.Peer);
        AssertRowFocus(app, selected: true, "Ctrl+Tab to the second tab");

        mark = events.Count;
        app.PressCtrlTab();
        await app.WaitForAsync(() => ReferenceEquals(Repository(app), mine) && app.StageRows("UnstagedFileList").Count > 0, "the first tab's stage panel");
        await app.WaitForIdleAsync();
        app.Settle();

        var back = Single(events.Since(mark), "Ctrl+Tab back to the first tab");
        AssertRow(back, WorkingWords(app), selected: true);
        Assert.NotSame(switched.Peer, back.Peer);
        Assert.Same(placed.Peer, back.Peer);
        AssertRowFocus(app, selected: true, "Ctrl+Tab back to the first tab");
    }

    /// <summary>
    /// S6 (R4, R8): two copies of "ops", Alpha two selected in the second, the focus on main's branch
    /// in the first's left panel (Main work selected there). Ctrl+Tab moves no focus onto a row and,
    /// with the backend, asks for no announcement of the new tab's row, whose key differs; a ref then
    /// clicked in the new tab's left panel announces its commit's row once, so that the fact fails on
    /// a shell that announces nothing.
    /// </summary>
    [AvaloniaFact]
    public async Task S6_Ctrl_Tab_with_the_focus_in_the_left_panel_moves_no_focus_onto_a_row_and_asks_for_no_announcement()
    {
        using var first = await Scenarios.OperationsAsync();
        using var second = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [first.Path, second.Path], activeTab: 1);
        var other = Repository(app);
        other.SelectedIndex = AlphaTwoRow;
        app.Settle();
        app.PressCtrlTab();
        await app.WaitForAsync(() => Repository(app) is { } shown && !ReferenceEquals(shown, other), "the first tab");
        await app.WaitForRepositoryAsync();
        await app.WaitForWatchersQuietAsync();
        var mine = Repository(app);
        app.Click(await app.RefRowAsync("Local branches", "main"));
        await app.WaitForAsync(() => mine.SelectedIndex == MainWorkRow, "Main work selected by its branch");
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        Assert.Equal(KeyRegionRole.Left, app.FocusedRegion());
        var speech = app.RecordSpeech();
        using var events = app.RecordFocusEvents();

        app.PressCtrlTab();
        await app.WaitForAsync(() => ReferenceEquals(Repository(app), other), "the second tab");
        await app.WaitForIdleAsync();
        app.Settle();

        Assert.Equal(AlphaTwoRow, other.SelectedIndex);
        Assert.True(app.GraphFocusNow() == GraphFocus.Elsewhere, $"After Ctrl+Tab from the left panel the focus is in the graph: {app.DescribeGraphFocus()}");
        AssertNoGraphEvent(events.Events, "Ctrl+Tab from the left panel");
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));

        // A ref clicked in the new tab's left panel: its commit's row, announced once.
        app.Click(await app.RefRowAsync("Local branches", "main"));
        await app.WaitForAsync(() => other.SelectedIndex == MainWorkRow, "Main work selected by its branch in the second tab");
        await app.WaitForIdleAsync();
        app.Settle();

        var request = Single(speech.Of(SpeechActivities.GraphRow), "the click on main's branch in the second tab");
        Assert.Equal(new SpeechRequest(RowWords(app, MainWorkRow), SpeechActivities.GraphRow, SpeechProcessing.MostRecent), request);
        Assert.Equal(GraphFocus.Elsewhere, app.GraphFocusNow());
        AssertNoGraphEvent(events.Events, "the click on main's branch in the second tab");
    }

    /// <summary>
    /// S7 (R4, D478; F18 in the whole window): Alpha two clicked, Ctrl+T to a welcome tab, whose Open
    /// takes the focus, and Ctrl+Tab back: the window's placement after the switch focuses the graph,
    /// which hands the focus to the row (A4), and the row update finds that cursor keyed in the new
    /// generation: one focus event onto the row.
    /// </summary>
    [AvaloniaFact]
    public async Task S7_Ctrl_Tab_from_a_welcome_tab_to_a_tab_with_a_selected_row_is_one_event_on_the_row()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var mine = app.Session.Shell.ActiveTab;
        using var events = app.RecordFocusEvents();
        app.Click(app.GraphRowPoint(AlphaTwoRow));
        app.MoveToNeutral();
        AssertRow(Single(events.Events, "the click on Alpha two"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "the click on Alpha two");
        app.PressKey(Key.T, RawInputModifiers.Control);
        await app.WaitForAsync(() => app.Session.Shell.ActiveTab.ShowsWelcome, "the new tab's welcome page");
        await app.WaitForAsync(() => app.FocusedAutomationId() == "OpenRepoButton", $"the focus on the welcome page's Open (it is on {app.DescribeFocus()})");

        var mark = events.Count;
        app.PressCtrlTab();
        await app.WaitForAsync(() => ReferenceEquals(app.Session.Shell.ActiveTab, mine), "the repository's tab");
        await app.WaitForGraphFocusAsync("the focus in the graph after the switch", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();

        AssertRow(Single(OnElements(events.Since(mark)), "Ctrl+Tab from the welcome tab"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "Ctrl+Tab from the welcome tab");
    }

    /// <summary>
    /// S8 (R8, 15.2.7's Ctrl+Shift+M): "changes", HEAD's commit clicked, a recorder. Ctrl+Shift+M
    /// selects the working-changes row and gives the summary the focus at <c>Loaded</c>, before the
    /// row update at <c>Default</c>, which finds the focus outside the graph and announces the working
    /// row once, after the summary's focus event; no focus event onto a row.
    /// </summary>
    [AvaloniaFact]
    public async Task S8_Ctrl_Shift_M_from_the_row_gives_the_summary_the_focus_and_then_announces_the_working_row_once()
    {
        using var repo = await Scenarios.ChangesAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        using var events = app.RecordFocusEvents();
        app.Click(app.GraphRowPoint(0));
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        AssertRow(Single(events.Events, "the click on HEAD's commit"), RowWords(app, 0), selected: true);
        AssertRowFocus(app, selected: true, "the click on HEAD's commit");
        var speech = app.RecordSpeech();

        // How many of the graph's announcements had come when the summary's focus event went out.
        var window = (WindowBaseAutomationPeer)app.WindowPeer();
        var announcedAtTheSummary = new List<int>();
        void OnFocusChanged(object? sender, EventArgs e)
        {
            if (window.GetFocus()?.GetAutomationId() == "CommitSummary")
            {
                announcedAtTheSummary.Add(speech.Of(SpeechActivities.GraphRow).Count);
            }
        }

        window.FocusChanged += OnFocusChanged;
        try
        {
            var mark = events.Count;
            app.PressKey(Key.M, RawInputModifiers.Control | RawInputModifiers.Shift);
            await app.WaitForAsync(() => app.FocusedAutomationId() == "CommitSummary", $"the focus in the summary (it is on {app.DescribeFocus()})");
            await app.WaitForIdleAsync();
            app.Settle();

            Assert.True(repository.IsWorkingRowSelected, "Ctrl+Shift+M did not select the working-changes row.");

            // Every event counts: the row's cursor stays shown, so the focus goes from it to the
            // summary in one change, with no clearing to nothing between (the readers' T-2).
            Assert.Equal(["CommitSummary"], events.Since(mark).Select(focus => focus.AutomationId));
            var request = Single(speech.Of(SpeechActivities.GraphRow), "Ctrl+Shift+M");
            Assert.Equal(new SpeechRequest(WorkingWords(app), SpeechActivities.GraphRow, SpeechProcessing.MostRecent), request);
            Assert.Equal([0], announcedAtTheSummary);
            Assert.Equal(GraphFocus.Elsewhere, app.GraphFocusNow());
        }
        finally
        {
            window.FocusChanged -= OnFocusChanged;
        }
    }

    /// <summary>
    /// S9 (R8, D480): "ops", nothing selected, a recorder. main's branch clicked in the left panel
    /// selects Main work with the focus on the branch's row: the graph announces Main work's row once,
    /// a selection made from the entry row like any other, and no focus event goes onto the graph.
    /// </summary>
    [AvaloniaFact]
    public async Task S9_A_ref_clicked_in_the_left_panel_announces_its_commits_row_once_with_the_focus_on_the_ref()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        Assert.Equal(-1, repository.SelectedIndex);
        var speech = app.RecordSpeech();
        using var events = app.RecordFocusEvents();

        app.Click(await app.RefRowAsync("Local branches", "main"));
        await app.WaitForAsync(() => repository.SelectedIndex == MainWorkRow, "Main work selected by its branch");
        await app.WaitForIdleAsync();
        app.Settle();

        var request = Single(speech.Of(SpeechActivities.GraphRow), "the click on main's branch");
        Assert.Equal(new SpeechRequest(RowWords(app, MainWorkRow), SpeechActivities.GraphRow, SpeechProcessing.MostRecent), request);
        Assert.Equal("RefItem", app.FocusedAutomationId());
        Assert.Equal(GraphFocus.Elsewhere, app.GraphFocusNow());
        AssertNoGraphEvent(events.Events, "the click on main's branch");
    }

    /// <summary>
    /// S10 (R8): the history scenario, "tokenizer" searched, a recorder. Enter, Enter and Shift+Enter
    /// select the matches with the focus in the search box: each is one announcement of its row, and
    /// no focus event goes onto the graph.
    /// </summary>
    [AvaloniaFact]
    public async Task S10_The_searchs_Enter_and_Shift_Enter_announce_each_match_with_the_focus_in_the_box()
    {
        using var repo = await Scenarios.HistoryAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        Assert.Equal(-1, repository.SelectedIndex);
        repository.OpenSearch();
        await app.WaitForAsync(() => app.SearchBar() is { BoxHasFocus: true }, "the search box to take the focus");
        app.Type(Scenarios.HistoryFiles.BodyWord);
        await app.WaitForSearchAsync();
        var speech = app.RecordSpeech();
        using var events = app.RecordFocusEvents();

        foreach (var (modifiers, row, step) in new[]
        {
            (RawInputModifiers.None, CompareWholeLines, "the first Enter"),
            (RawInputModifiers.None, HandleEmptyInput, "the second Enter"),
            (RawInputModifiers.Shift, CompareWholeLines, "Shift+Enter"),
        })
        {
            var mark = speech.Of(SpeechActivities.GraphRow).Count;
            app.PressKey(Key.Enter, modifiers);

            Assert.Equal(row, repository.SelectedIndex);
            Assert.True(app.SearchBar() is { BoxHasFocus: true }, $"After {step} the focus left the search box: {app.DescribeFocus()}.");
            var request = Single(speech.Of(SpeechActivities.GraphRow).Skip(mark), step);
            Assert.Equal(new SpeechRequest(RowWords(app, row), SpeechActivities.GraphRow, SpeechProcessing.MostRecent), request);
        }

        AssertNoGraphEvent(events.Events, "the search's Enter and Shift+Enter");
    }

    /// <summary>
    /// S11 (R2's A4, R8's hidden graph): the history scenario, the file history of src/Reader.cs
    /// opened from the stage panel, a recorder. Down in the page selects the next commit behind it,
    /// the graph hidden: nothing announced. Esc closes the page and gives the graph the focus, one
    /// focus event onto the row the page selected, and nothing is announced.
    /// </summary>
    [AvaloniaFact]
    public async Task S11_A_page_closed_by_Esc_gives_the_focus_to_the_row_with_one_event_and_no_announcement()
    {
        using var repo = await Scenarios.HistoryAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        using var events = app.RecordFocusEvents();
        app.Click(app.WorkingRowPoint());
        AssertRow(Single(events.Events, "the click on the working-changes row"), WorkingWords(app), selected: true);
        AssertRowFocus(app, selected: true, "the click on the working-changes row");
        app.RightClick(await app.FileRowAsync("UnstagedFileList", "src/Reader.cs"));
        app.ClickMenuItem("File history");
        await app.WaitForPageAsync<FileHistoryView>();
        await app.WaitForFileHistoryRowsAsync(4);
        await app.WaitForAsync(() => app.FileHistorySnapshot().Selected?.HasFocus == true, "the page's first row with the focus");
        var speech = app.RecordSpeech();

        // Down in the page: the next commit, Rename the parser to reader, selected behind it.
        var mark = events.Count;
        app.PressKey(Key.Down);
        app.WaitForCommitDetails();
        Assert.Equal(RenameTheParser, repository.SelectedIndex);
        AssertNoGraphEvent(events.Since(mark), "Down in the page");

        mark = events.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => app.ShownPage is null && repository.ShowsGraph, "the page to close");
        await app.WaitForGraphFocusAsync("the focus in the graph after the page's Esc", FocusWait);
        await app.WaitForIdleAsync();
        app.Settle();

        AssertRow(Single(OnElements(events.Since(mark)), "Esc in the page"), RowWords(app, RenameTheParser), selected: true);
        AssertRowFocus(app, selected: true, "Esc in the page");
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));
    }

    /// <summary>
    /// S12 (R3, R8; 15.2.9, a reload that keeps the row): Alpha two focused by a click (one event),
    /// a recorder; F5 three times moves no focus and announces nothing; a Down then is one focus event
    /// onto the next row, so that the fact fails on a shell that moves nothing.
    /// </summary>
    [AvaloniaFact]
    public async Task S12_F5_with_the_focus_on_the_row_moves_no_focus_and_announces_nothing()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        using var events = app.RecordFocusEvents();
        app.Click(app.GraphRowPoint(AlphaTwoRow));
        app.MoveToNeutral();
        AssertRow(Single(events.Events, "the click on Alpha two"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "the click on Alpha two");
        var speech = app.RecordSpeech();
        var focused = app.FocusedElement;

        var mark = events.Count;
        for (var press = 0; press < 3; press++)
        {
            app.PressKey(Key.F5);
            await app.WaitForIdleAsync(repository);
        }

        app.Settle();
        Assert.True(events.Count == mark, $"F5 moved the focus: {Describe(events.Since(mark))}.");
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));
        Assert.Same(focused, app.FocusedElement);
        AssertRowFocus(app, selected: true, "F5 three times");

        app.PressKey(Key.Down);

        AssertRow(Single(events.Since(mark), "Down after F5"), RowWords(app, AlphaTwoRow + 1), selected: true);
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));
    }

    /// <summary>
    /// S13 (R8's menu clause, 15.2.7; 15.2.9, a menu over the graph): Alpha two focused by a click,
    /// a recorder, its menu by Shift+F10; the exposed row changed by code (Main work selected) while
    /// the menu's first item has the focus: no announcement and no focus event onto a row. The menu's
    /// Esc gives the focus back to the row shown then: one focus event, Main work's words.
    /// </summary>
    [AvaloniaFact]
    public async Task S13_A_reload_that_changes_the_row_while_the_graphs_menu_is_open_announces_nothing_and_the_menus_Esc_speaks_the_row()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        using var events = app.RecordFocusEvents();
        app.Click(app.GraphRowPoint(AlphaTwoRow));
        app.MoveToNeutral();
        AssertRow(Single(events.Events, "the click on Alpha two"), RowWords(app, AlphaTwoRow), selected: true);
        AssertRowFocus(app, selected: true, "the click on Alpha two");
        var speech = app.RecordSpeech();
        app.PressKey(Key.F10, RawInputModifiers.Shift);
        var menu = app.Menu();
        Assert.Equal("ce5ea6a Alpha two", menu.Header);
        Assert.NotNull(menu.Highlighted);

        // The exposed row changed by code while the menu has the focus.
        var mark = events.Count;
        repository.SelectedIndex = MainWorkRow;
        app.Settle();
        await app.WaitForIdleAsync();
        app.Settle();

        Assert.True(app.IsMenuOpen, "The menu closed when the selection changed.");
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));
        AssertNoGraphEvent(events.Since(mark), "the change of the row while the menu is open");

        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => !app.IsMenuOpen, "the menu to close");
        app.Settle();

        AssertRow(Single(events.Since(mark), "the menu's Esc"), RowWords(app, MainWorkRow), selected: true);
        AssertRowFocus(app, selected: true, "the menu's Esc");
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));
    }

    /// <summary>
    /// S14 (D481, D480; 15.2.9, a reload that drops the row): "ops" with README.md changed, a
    /// recorder; Fast-forward me, which feature/ff alone reaches, selected and focused by the keys
    /// (F6 onto the entry row, four Downs); <c>git branch -D feature/ff</c> outside the app and F5:
    /// once the reload has dropped the row, one focus event onto the other cursor, the working-changes
    /// row, not selected, and no announcement; a Down then is one focus event onto it, selected.
    /// </summary>
    [AvaloniaFact]
    public async Task S14_A_reload_that_drops_the_selected_commit_with_the_focus_on_it_is_one_focus_event_on_the_entry_row_and_no_announcement()
    {
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile("README.md", ReadmeChanged);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        var graph = app.GraphControl();
        await app.WaitForAsync(() => graph.ShowsWorkingRow, "the working-changes row");
        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));
        var speech = app.RecordSpeech();
        app.PressF6();
        Assert.Equal(KeyRegionRole.Left, app.FocusedRegion());
        using var events = app.RecordFocusEvents();
        app.PressF6();
        AssertRow(Single(events.Events, "F6 into the graph area"), WorkingWords(app), selected: false);
        AssertRowFocus(app, selected: false, "F6 into the graph area");

        // The working-changes row, the stash, Conflicting change, Fast-forward me.
        for (var down = 0; down < 4; down++)
        {
            app.PressKey(Key.Down);
        }

        await app.WaitForIdleAsync();
        app.Settle();
        Assert.Equal(FastForwardMeRow, repository.SelectedIndex);
        Assert.Equal("Fast-forward me", graph.Data!.CommitAt(FastForwardMeRow).Subject);
        var onTheRow = events.Last;
        AssertRow(onTheRow, RowWords(app, FastForwardMeRow), selected: true);
        AssertRowFocus(app, selected: true, "four Downs from the entry row");
        var sha = graph.Data.CommitAt(FastForwardMeRow).Sha;

        var mark = events.Count;
        await repo.GitAsync("branch", "-D", "feature/ff");
        app.PressKey(Key.F5);
        await app.WaitForAsync(() => graph.Data is { } shown && shown.IndexOf(sha) < 0, "the reload to drop Fast-forward me");
        await app.WaitForIdleAsync();
        await app.WaitForWatchersQuietAsync();
        app.Settle();

        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));
        var dropped = Single(events.Since(mark), "the reload that dropped the selected commit");
        AssertRow(dropped, WorkingWords(app), selected: false);
        Assert.NotSame(onTheRow.Peer, dropped.Peer);
        AssertRowFocus(app, selected: false, "the reload that dropped the selected commit");
        Assert.Empty(speech.Of(SpeechActivities.GraphRow));

        mark = events.Count;
        app.PressKey(Key.Down);

        var selected = Single(events.Since(mark), "Down after the reload");
        AssertRow(selected, WorkingWords(app), selected: true);
        Assert.NotSame(dropped.Peer, selected.Peer);
        Assert.True(repository.IsWorkingRowSelected, "Down on the entry row did not select the working-changes row.");
        AssertRowFocus(app, selected: true, "Down after the reload");
    }

    /// <summary>
    /// S15 (D481; 15.2.4's step 2, the re-key in place): "ops" with README.md changed, nothing
    /// selected, a recorder; F6 onto the entry row, the working-changes row (one event). README.md
    /// restored by git outside the app and F5: once the working-changes row has gone, no focus event,
    /// no announcement and no Name change on either cursor; the focused cursor is the same, its peer
    /// named by the stash's row, now the entry row, not selected. A Down then is one focus event onto
    /// the other cursor, the stash's row, selected, so that the fact fails on a shell that moves
    /// nothing.
    /// </summary>
    [AvaloniaFact]
    public async Task S15_A_reload_that_changes_the_entry_row_with_the_focus_on_it_moves_no_focus_and_announces_nothing()
    {
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile("README.md", ReadmeChanged);
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        var graph = app.GraphControl();
        await app.WaitForAsync(() => graph.ShowsWorkingRow, "the working-changes row");
        Assert.Equal((-1, false), (repository.SelectedIndex, repository.IsWorkingRowSelected));
        var speech = app.RecordSpeech();
        app.PressF6();
        Assert.Equal(KeyRegionRole.Left, app.FocusedRegion());
        using var events = app.RecordFocusEvents();
        app.PressF6();
        var entered = Single(events.Events, "F6 into the graph area");
        AssertRow(entered, WorkingWords(app), selected: false);
        AssertRowFocus(app, selected: false, "F6 into the graph area");
        var cursor = Assert.IsAssignableFrom<Control>(app.FocusedElement);
        var names = graph.RowCursors.Select(each => ShellDriver.RecordNameChanges(ControlAutomationPeer.CreatePeerForElement(each))).ToList();
        try
        {
            var mark = events.Count;
            await repo.GitAsync("checkout", "--", "README.md");
            app.PressKey(Key.F5);
            await app.WaitForAsync(() => !graph.ShowsWorkingRow, "the working-changes row to go");
            await app.WaitForIdleAsync();
            await app.WaitForWatchersQuietAsync();
            app.Settle();

            Assert.True(events.Count == mark, $"The entry row's change moved the focus: {Describe(events.Since(mark))}.");
            Assert.Empty(speech.Of(SpeechActivities.GraphRow));
            Assert.All(names, recorder => Assert.Empty(recorder.Changes));
            Assert.Same(cursor, app.FocusedElement);
            Assert.Same(cursor, graph.ActiveRowCursor);
            var peer = ControlAutomationPeer.CreatePeerForElement(cursor);
            Assert.Equal((StashWords, StashWords, (bool?)false), (RowWords(app, StashRow), peer.GetName(), peer.GetProvider<ISelectionItemProvider>()?.IsSelected));
            Assert.Equal(-1, repository.SelectedIndex);
            AssertRowFocus(app, selected: false, "the reload that took the working-changes row away");

            mark = events.Count;
            app.PressKey(Key.Down);

            var down = Single(events.Since(mark), "Down after the reload");
            AssertRow(down, StashWords, selected: true);
            Assert.NotSame(entered.Peer, down.Peer);
            Assert.Equal(StashRow, repository.SelectedIndex);
            AssertRowFocus(app, selected: true, "Down after the reload");
        }
        finally
        {
            foreach (var recorder in names)
            {
                recorder.Dispose();
            }
        }
    }

    /// <summary>
    /// S16 (D479; 15.2.2, the click's order; the readers' C-1): "changes". A click, and then a
    /// right-click, on HEAD's commit row while the stage panel's summary has the focus, and a click on
    /// the working-changes row while an element of the commit's details has it. The press selects
    /// first, and its selection hides the right panel that holds the focus, which clears the focus to
    /// nothing (15.2.9, the graph hidden: <c>InputElement.cs:988-1001</c>); then the press gives the row
    /// the focus. A client is told one focus event onto an element, the row, and none onto the list;
    /// the event on no element comes first, as where a dialog or a page closes (the class's remarks).
    /// The right-click's menu then takes the focus and its Esc gives the same row back, one event.
    /// </summary>
    [AvaloniaFact]
    public async Task S16_A_click_whose_selection_hides_the_focused_panel_is_one_event_onto_an_element_the_row()
    {
        using var repo = await Scenarios.ChangesAsync();
        using var data = new TempDirectory("data");
        using var app = await OpenAsync(data, [repo.Path]);
        var repository = Repository(app);
        using var events = app.RecordFocusEvents();

        // A click on HEAD's commit with the focus in the stage panel's summary.
        await FocusTheSummaryAsync(app);
        var mark = events.Count;
        app.Click(app.GraphRowPoint(0));
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        var clicked = events.Since(mark);
        Assert.Equal(["(nothing)", SelectedRowId], clicked.Select(IdOf));
        AssertRow(clicked[^1], RowWords(app, 0), selected: true);
        AssertRowFocus(app, selected: true, "the click on HEAD's commit from the summary");
        Assert.False(repository.IsWorkingRowSelected);

        // A right-click on HEAD's commit with the focus in the summary: the row's event before the menu's.
        await FocusTheSummaryAsync(app);
        mark = events.Count;
        app.RightClick(app.GraphRowPoint(0));
        await app.WaitForAsync(() => app.IsMenuOpen, "the row's menu");
        app.Settle();
        var rightClicked = events.Since(mark);
        Assert.True(rightClicked.Count >= 3, $"After the right-click from the summary the clearing, the row's event and the menu's are expected: {Describe(rightClicked)}.");
        Assert.Equal(["(nothing)", SelectedRowId], rightClicked.Take(2).Select(IdOf));
        AssertRow(rightClicked[1], RowWords(app, 0), selected: true);
        AssertNoGraphEvent(rightClicked.Skip(2), "the menu's opening");
        Assert.DoesNotContain(rightClicked.Skip(2), focus => focus.Peer is null);
        var rowPeer = rightClicked[1].Peer;
        mark = events.Count;
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => !app.IsMenuOpen, "the menu to close");
        app.Settle();
        var back = Single(events.Since(mark), "the menu's Esc");
        AssertRow(back, RowWords(app, 0), selected: true);
        Assert.Same(rowPeer, back.Peer);

        // A click on the working-changes row with the focus in the commit's details, once they have
        // loaded (their content shows only with the commit read, HasCommit).
        var flat = app.Find<Button>("FlatFilesButton");
        await app.WaitForAsync(() => flat.IsEffectivelyVisible, "the commit's details with their Flat button");
        await app.WaitForIdleAsync();
        flat.Focus();
        app.Settle();
        Assert.Equal("FlatFilesButton", app.FocusedAutomationId());
        mark = events.Count;
        app.Click(app.WorkingRowPoint());
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        var toWorking = events.Since(mark);
        Assert.Equal(["(nothing)", SelectedRowId], toWorking.Select(IdOf));
        AssertRow(toWorking[^1], WorkingWords(app), selected: true);
        AssertRowFocus(app, selected: true, "the click on the working-changes row from the details");
        Assert.True(repository.IsWorkingRowSelected);
    }

    // ---- Helpers ---------------------------------------------------------------------------------

    private static RepositoryViewModel Repository(ShellDriver app) => app.Session.Shell.ActiveTab.Repository!;

    /// <summary>The working-changes row clicked and its summary given the focus by Ctrl+Shift+M, the app idle.</summary>
    private static async Task FocusTheSummaryAsync(ShellDriver app)
    {
        await ShowStagePanelAsync(app);
        app.PressKey(Key.M, RawInputModifiers.Control | RawInputModifiers.Shift);
        await app.WaitForAsync(() => app.FocusedAutomationId() == "CommitSummary", $"the focus in the summary (it is on {app.DescribeFocus()})");
        await app.WaitForIdleAsync();
        app.Settle();
    }

    /// <summary>The focused element's automation id, or <c>(nothing)</c> for an event on no element.</summary>
    private static string IdOf(RecordedFocus focus) => focus.Peer is null ? "(nothing)" : focus.AutomationId ?? "(no id)";

    /// <summary>The app on <paramref name="tabs"/>, <paramref name="activeTab"/> active, its repository read and the watchers quiet, the pointer at rest.</summary>
    private static async Task<ShellDriver> OpenAsync(TempDirectory data, IReadOnlyList<string?> tabs, int activeTab = 0)
    {
        var app = ShellDriver.StartWithTabs(data.Path, tabs, activeTab: activeTab);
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

    /// <summary>The working-changes row clicked, its stage panel's rows shown, the app idle and the pointer at rest.</summary>
    private static async Task ShowStagePanelAsync(ShellDriver app)
    {
        app.Click(app.WorkingRowPoint());
        await app.WaitForAsync(() => app.StageRows("UnstagedFileList").Count + app.StageRows("StagedFileList").Count > 0, "the stage panel's rows");
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
    }

    /// <summary>What the row's cursor should say for commit row <paramref name="row"/> of the active tab's graph, from the words' own class and the graph's dates.</summary>
    private static string RowWords(ShellDriver app, int row)
    {
        var graph = app.GraphControl();
        var data = graph.Data ?? throw new InvalidOperationException("The graph shows no history.");
        var dates = graph.Dates ?? throw new InvalidOperationException("The graph has no dates bound.");
        return GraphRowSpeech.Name(data.CommitAt(row), data.LabelsAt(row), dates.Format);
    }

    /// <summary>What the working-changes row's cursor should say: its text, read with <c>, </c>.</summary>
    private static string WorkingWords(ShellDriver app) =>
        GraphRowSpeech.WorkingRowName(app.GraphControl().WorkingRowText ?? CommitGraphControl.DefaultWorkingRowText);

    /// <summary>The focus event is onto a row's cursor, the list item <c>GraphSelectedRow</c> of class <c>CommitGraphRow</c>, with <paramref name="words"/>, selected or not.</summary>
    private static void AssertRow(RecordedFocus focus, string words, bool selected) =>
        Assert.Equal(
            (SelectedRowId, SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem, words, (bool?)selected),
            (focus.AutomationId, focus.ClassName, focus.ControlType, focus.Name, focus.IsSelected));

    /// <summary>R1's shape: the focus on the active cursor, the exposed row selected or the entry row, not selected.</summary>
    private static void AssertRowFocus(ShellDriver app, bool selected, string after) =>
        Assert.True(
            app.GraphFocusNow() == GraphFocus.Row && app.GraphControl().ExposedRowIsSelected == selected,
            $"After {after} the focus should rest on the row's cursor, {(selected ? "the row selected" : "the entry row, not selected")}. {app.DescribeGraphFocus()}");

    /// <summary>No focus event went onto the graph or one of its cursors.</summary>
    private static void AssertNoGraphEvent(IEnumerable<RecordedFocus> events, string during)
    {
        var list = events.ToList();
        Assert.True(
            !list.Any(focus => focus.AutomationId is GraphRowsId or SelectedRowId),
            $"During {during} a focus event went onto the graph: {Describe(list)}.");
    }

    /// <summary>The events onto an element: an event on no element (the focus cleared as its element is hidden or removed) left out.</summary>
    private static List<RecordedFocus> OnElements(IEnumerable<RecordedFocus> events) => [.. events.Where(focus => focus.Peer is not null)];

    /// <summary>The one item of <paramref name="items"/>; the failure lists them.</summary>
    private static T Single<T>(IEnumerable<T> items, string after)
    {
        var list = items.ToList();
        Assert.True(list.Count == 1, $"After {after} one is expected, {list.Count} came: {string.Join(" / ", list.Select(item => item is RecordedFocus focus ? Describe([focus]) : item?.ToString()))}.");
        return list[0];
    }

    private static string Describe(IEnumerable<RecordedFocus> events) =>
        string.Join(" / ", events.Select(focus => focus.Peer is null ? "(nothing)" : $"{focus.AutomationId} {focus.ControlType} \"{focus.Name}\" selected={focus.IsSelected?.ToString() ?? "-"}"));
}
