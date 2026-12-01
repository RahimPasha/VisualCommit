// Part U of phase 8a's walk-through, screen readers (docs/test-reports/phase-8a.md, "Part U";
// docs/phase-8a-design.md 9.5, 15.2.12; D411, D435, D450, D474): the graph's selected row as a
// client meets it on D474's route, each move with the focus in the graph one focus event onto one
// of the graph's two row cursors by turns, and a move with the focus elsewhere the active cursor's
// name change (U1), the sweep on the ops tab's busiest state (U2), the fixed names of 1.12's
// table read with every tooltip, help text and key as they were (U3), and what takes no focus,
// announced where the window has a backend, a recorder standing for Windows' (U4; design 15.4.8).
// Four methods, four starts, as the report's methods table has them; method 2 is the scripted
// counterpart of the real window's launch 13 (no twin: that launch takes no capture); method 4 takes
// no picture. Its helpers are at the end of this file.
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels;
using VisualCommit.App.ViewModels.Commands;
using VisualCommit.App.ViewModels.Dialogs;
using VisualCommit.App.ViewModels.Graph;
using VisualCommit.App.ViewModels.Operations;
using VisualCommit.App.ViewModels.Panels;
using VisualCommit.App.ViewModels.Shell;
using VisualCommit.App.Views.Commands;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.VisualTests.Phase8a;

/// <summary>Part U: screen readers (docs/test-reports/phase-8a.md; design 9.5).</summary>
public sealed class Phase8aChecksU : Phase8aChecks
{
    /// <summary>
    /// Method 1, U1 on a fresh "ops" with README.md changed: "Main work" by a click on its branch and
    /// F6, onto the row's cursor with the frame, a picture before and after the peers are made (the
    /// same bytes), then Down, Up, two Shift+Downs and six Ups to the working-changes row, each one
    /// focus event onto the graph's other row cursor and no name change, and a click on a branch in
    /// the left panel, the focus there, one name change of the active cursor (design 15.2.12).
    /// </summary>
    [AvaloniaFact]
    public async Task Check_U1_graph_row_by_keys()
    {
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        using var data = new TempDirectory("data");
        using var pictures = new TempDirectory("phase8a u1 frames");

        // Step 1.
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        await app.WaitForAsync(() => repository.Graph.IsComplete && app.GraphControl().ShowsWorkingRow, "the graph with the working-changes row");
        var exact = await repo.ExactStateAsync();

        // Step 2 (u1a): Main work by its branch, then F6 to the graph, onto the row's cursor.
        app.Click(await app.RefRowAsync(U.LocalBranches, U.Main));
        await app.WaitForAsync(() => repository.SelectedCommits is [{ Subject: "Main work" }] && TextOf(app, "DetailsSubject") == "Main work", "Main work selected with its details");
        app.PressF6();
        await app.WaitForGraphFocusAsync("the focus in the graph after F6");
        var first = Picture(app, U.U1aGraphRowHead);
        Assert.True(app.FocusVisible, "The graph shows no keyboard frame after F6.");
        Assert.Equal((GraphFocus.Row, U.GraphRowsId), (app.GraphFocusNow(), app.FocusedAutomationId()));
        Assert.True(((RefItemRow)app.RefRowModel(U.LocalBranches, U.Main)).IsSelected, "Local branches › main is not selected.");
        var control = app.GraphControl();
        Assert.Null(ControlAutomationPeer.FromElement(control));
        Assert.All(control.RowCursors, cursor => Assert.Null(ControlAutomationPeer.FromElement(cursor)));

        // Step 3: the peers made, the window's focus events and both cursors' name changes recorded;
        // the same frame again.
        var graph = app.GraphPeer();
        var row = app.GraphRowPeer();
        using var focusEvents = app.RecordFocusEvents();
        using var names = new CursorNames(control);
        app.MoveToNeutral();
        var again = Path.Combine(pictures.Path, U.U1aGraphRowHead + ".png");
        app.Capture().Save(again);
        Assert.Equal(File.ReadAllBytes(first), File.ReadAllBytes(again));
        AssertGraphPeer(graph);
        AssertExposedRow(app, graph, row, U.MainWork, U.MainWork.Hint, selected: 1, focus: U.GraphRowsId);
        await app.WaitForIdleAsync();
        Assert.Empty(focusEvents.Events);
        Assert.True(names.Count == 0, $"A cursor raised a name change before step 4: {names.Describe()}.");

        // Steps 4 to 7: each key one focus event onto the row, the two cursors by turns, no name change.
        var turns = new RowTurns(row);
        for (var step = 0; step < U.OpsMoves.Count; step++)
        {
            var move = U.OpsMoves[step];
            var (mark, nameMark) = (focusEvents.Count, names.Count);
            PressMove(app, move.Key);
            var moved = await AssertOneFocusEventAsync(app, focusEvents, mark, names, nameMark, turns, move.Row, move.Hint, $"{move.Key} (move {step + 1})");
            AssertExposedRow(app, graph, moved, move.Row, move.Hint, move.Selected, U.GraphRowsId);
            if (step == 3)
            {
                // Step 6 (u1b): three rows selected, the multi-selection panel.
                Picture(app, U.U1bGraphRowsThreeSelected);
                Assert.Equal(["Main work", "Alpha two", "Alpha one"], repository.SelectedCommits.Select(commit => commit.Subject));
                Assert.Contains(U.ThreeCommitsSelected, TextsIn(app.FindByAutomationId("RightPanel")));
                Assert.False(((RefItemRow)app.RefRowModel(U.LocalBranches, U.Main)).IsSelected, "Local branches › main keeps its selection with several selected.");
                Assert.True(app.FocusVisible, "The graph lost its keyboard frame.");
            }
        }

        // Step 7 (u1c): the working-changes row and the stage panel.
        await app.WaitForAsync(() => app.Session.Shell.ActiveTab.ShowsStagePanel && TextOf(app, "UnstagedTitle") == U.Unstaged1 && TextOf(app, "StagedTitle") == U.Staged0, "the stage panel");
        Picture(app, U.U1cGraphWorkingRow);
        Assert.True(repository.IsWorkingRowSelected, "The working-changes row is not selected.");
        Assert.Equal([U.Readme], repository.Changes.Unstaged.Rows.Select(changed => changed.Key));
        Assert.True(app.FocusVisible, "The graph lost its keyboard frame.");

        // Step 8: the folder's click gives no event onto a row and no name change; alpha's click moves
        // the row with the focus in the left panel: one name change of the active cursor's list item,
        // from the words the cursor was keyed with, the working-changes row's (15.2.7, D480), and no
        // focus event onto the row.
        var active = turns.Last;
        var (rowMark, before, activeBefore) = (focusEvents.Count, names.Count, names.Of(active).Count);
        app.Click(await app.RefRowAsync(U.LocalBranches, U.Feature));
        var alpha = await app.RefRowAsync(U.LocalBranches, U.Feature, U.Alpha);
        await app.WaitForIdleAsync();
        Assert.True(names.Count == before, $"The folder's click raised a name change: {names.Describe()}.");
        app.Click(alpha);
        await AssertOneNameChangeAsync(app, names, before, active, activeBefore, (U.WorkingRow.Name, U.AlphaTwo.Name), "the click on alpha");
        AssertExposedRow(app, graph, active, U.AlphaTwo, U.AlphaTwo.Hint, selected: 1, focus: U.RefItemId);
        Assert.Equal(U.Alpha, ControlAutomationPeer.CreatePeerForElement((Control)app.FocusedElement!).GetName());
        Assert.False(active.HasKeyboardFocus());
        Assert.DoesNotContain(focusEvents.Since(rowMark), focus => focus.AutomationId == U.SelectedRowId);

        // Step 9.
        Assert.Equal(exact, await repo.ExactStateAsync());
    }

    /// <summary>
    /// Method 2, U1 and U3 on a fresh stopped merge with u-untracked.txt (launch 13's session): "Ours
    /// edits" clicked, one focus event onto its row (D479), its row's peer made, Up, Down, Down, each
    /// one focus event onto the graph's other row cursor and no name change (design 15.2.12); then the
    /// resolver of notes.txt and its five names.
    /// </summary>
    [AvaloniaFact]
    public async Task Check_U1_U3_stopped_merge_rows_and_resolver()
    {
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        repo.WriteFile(U.Untracked, U.UntrackedContent);
        using var data = new TempDirectory("data");

        // Step 1.
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        await app.WaitForAsync(() => IsShown(app, ShellDriver.BannerContinueId), "the merge's banner");
        await app.WaitForAsync(() => repository.Graph.IsComplete && app.GraphControl().ShowsWorkingRow, "the graph with the working-changes row");
        var exact = await repo.ExactStateAsync();
        using var focusEvents = app.RecordFocusEvents();

        // Step 2: Ours edits clicked. Nothing was selected, so the active cursor stood for the entry
        // row, the working-changes row, keyed in silence; the press selects before it focuses, so the
        // row takes the focus in one event with Ours edits' words, selected, and none goes onto the
        // list itself (15.2.2, 15.2.3, D479). Then the peers made, both cursors' name changes recorded.
        Assert.True(IsShown(app, ShellDriver.BannerContinueId), "The merge's banner does not show.");
        var mark = focusEvents.Count;
        app.Click(app.GraphRowPoint(0));
        await app.WaitForAsync(() => repository.SelectedCommits is [{ Subject: "Ours edits" }], "Ours edits selected");
        await app.WaitForGraphFocusAsync("the focus in the graph after the click on Ours edits");
        await app.WaitForIdleAsync();
        var clicks = focusEvents.Since(mark);
        Assert.True(clicks.Count == 1, $"The click on Ours edits gave {clicks.Count} focus events: {string.Join(" | ", clicks.Select(DescribeFocusEvent))}.");
        AssertRowFocusEvent(clicks[0], U.OursEdits, U.OursEdits.Hint, "the click on Ours edits");
        Assert.Equal((GraphFocus.Row, U.GraphRowsId), (app.GraphFocusNow(), app.FocusedAutomationId()));
        var graph = app.GraphPeer();
        var row = app.GraphRowPeer();
        Assert.Same(clicks[0].Peer, row);
        using var names = new CursorNames(app.GraphControl());
        AssertGraphPeer(graph);
        AssertExposedRow(app, graph, row, U.OursEdits, U.OursEdits.Hint, selected: 1, focus: U.GraphRowsId);

        // Step 3: Up, Down, Down: each one focus event onto the row, the two cursors by turns, no name change.
        var turns = new RowTurns(row);
        foreach (var move in U.MergeMoves)
        {
            var (moveMark, nameMark) = (focusEvents.Count, names.Count);
            PressMove(app, move.Key);
            var moved = await AssertOneFocusEventAsync(app, focusEvents, moveMark, names, nameMark, turns, move.Row, move.Hint, move.Key);
            AssertExposedRow(app, graph, moved, move.Row, move.Hint, move.Selected, U.GraphRowsId);
        }

        // Step 4 (u3a): the stage panel, then the resolver by a double-click on notes.txt.
        app.Click(app.WorkingRowPoint());
        var notes = await app.FileRowAsync(U.UnstagedListId, U.Notes);
        _ = await app.FileRowAsync(U.UnstagedListId, U.Untracked);
        AssertTip(notes, U.ConflictToolTip);
        app.MoveToNeutral();
        app.DoubleClick(notes);
        await app.WaitForResolverAsync(U.Notes);
        await app.WaitForIdleAsync();
        app.MoveToNeutral();
        Picture(app, U.U3aResolverNames);

        // Step 5: the five names; the sweep.
        foreach (var id in U.ResolverIds)
        {
            var control = app.FindByAutomationId(id);
            Assert.Equal(AutomationControlType.Button, ControlAutomationPeer.CreatePeerForElement(control).GetAutomationControlType());
            AssertNamed(app, U.FixedNames.Single(named => named.Id == id));
        }

        AutomationSweep.AssertNamed(app.Window, U.SweepResolver);

        // Step 6: Esc, then the close button. The double-click leaves the keyboard focus in the
        // result, where the resolver takes Esc for itself and closes nothing (phase 4's 11.10), so
        // the resolver stays; its close button closes it, as phase 4's checks do; its result is
        // unchanged, so nothing asks.
        app.PressKey(Key.Escape);
        await app.WaitForIdleAsync();
        Assert.True(app.ShownResolver is not null, "Esc in the resolver's result closed the resolver.");
        app.ClickResolverButton("ResolverCloseButton");

        await app.WaitForResolverClosedAsync();
        Assert.Equal(exact, await repo.ExactStateAsync());
    }

    /// <summary>
    /// Method 3, U2 and U3 on a fresh "ops" with three changes: the search's names, the comparison's,
    /// feature/alpha hidden, the activity log, README.md's diff and u-untracked.txt hovered (u2a, the
    /// sweep), the rows' and eyes' names, feature/ff soloed and src/core.txt hovered (u3b), then a
    /// discard of README.md and the restore bar's name.
    /// </summary>
    [AvaloniaFact]
    public async Task Check_U2_U3_sweep_and_names_on_the_ops_tab()
    {
        using var repo = await AccessibleNameSweepTests.OpsWithThreeChangesAsync();
        using var data = new TempDirectory("data");

        // Step 1.
        using var app = await OpenAsync(data, repo.Path);
        var repository = Repository(app);
        var exact = await repo.ExactStateAsync();
        app.MoveToNeutral();

        // Step 2: the search bar's three names.
        app.PressSearch();
        await app.WaitForAsync(() => repository.Search is not null && app.FindByAutomationId("SearchBox").IsFocused, "the search bar with its box focused");
        Assert.Equal(U.CommitsMode, repository.Search!.ModeLabel);
        foreach (var id in U.SearchIds)
        {
            AssertNamed(app, U.FixedNames.Single(named => named.Id == id));
        }

        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => repository.Search is null, "the search bar to close");

        // Step 3: the comparison's two names.
        app.Click(await app.RefRowAsync(U.LocalBranches, U.Feature));
        app.RightClick(await app.RefRowAsync(U.LocalBranches, U.Feature, U.Conflict));
        app.ClickMenuItem(U.CompareConflictWithMain);
        await app.WaitForAsync(() => app.FindByAutomationId("CompareSwap").IsEffectivelyVisible && app.FindByAutomationId("CompareClose").IsEffectivelyVisible, "the comparison's two buttons");
        var comparison = app.Compare()!;
        Assert.Equal((U.CompareFrom, U.CompareTo), (comparison.From, comparison.To));
        Assert.True(repository.Comparison is { IsBranches: true }, "The comparison is not one of branches.");
        foreach (var id in U.CompareIds)
        {
            AssertNamed(app, U.FixedNames.Single(named => named.Id == id));
        }

        app.Click(app.FindByAutomationId("CompareClose"));
        await app.WaitForAsync(() => app.Compare() is null, "the comparison to close");

        // Step 4: feature/alpha hidden, its upstream with it.
        app.RightClick(await app.RefRowAsync(U.LocalBranches, U.Feature, U.Alpha));
        app.ClickMenuItem(U.HideFeatureAlpha);
        await app.WaitForAsync(
            () => app.RefRowMarks(U.LocalBranches, U.Feature, U.Alpha).ShowsHiddenToggle && !GraphSubjects(repository).Contains("Alpha one") && !GraphSubjects(repository).Contains("Alpha two"),
            "feature/alpha hidden and out of the graph");

        // A hide is no operation of the queue either (step 9's note): its graph reloads through a
        // refresh, and the steps that follow press rows of panels that refresh with it.
        await app.WaitForGraphReloadAsync();
        app.Click(await app.RefRowAsync(U.Remotes, U.Origin, U.Feature));
        await app.WaitForAsync(() => app.RefRowMarks(U.Remotes, U.Origin, U.Feature, U.Alpha).ShowsHiddenToggle, "origin/feature/alpha's eye");

        // Step 5: the activity log.
        app.PressKey(Key.J, RawInputModifiers.Control);
        await app.WaitForAsync(() => app.FindByAutomationId("ActivityLogClose").IsEffectivelyVisible, "the activity log");

        // Step 6: the working-changes row; README.md's diff.
        app.Click(app.WorkingRowPoint());
        await app.WaitForAsync(() => TextOf(app, "UnstagedTitle") == U.Unstaged2 && TextOf(app, "StagedTitle") == U.Staged1, "the stage panel's two lists");
        app.Click(await app.FileRowAsync(U.UnstagedListId, U.Readme));
        await app.WaitForAsync(() => repository.Diff is { ShowsText: true } diff && diff.Target.Path == U.Readme && app.FindByAutomationId("CloseDiffButton").IsEffectivelyVisible, "README.md's diff");
        await app.WaitForIdleAsync();
        Assert.Equal([U.Readme, U.Untracked], repository.Changes.Unstaged.Rows.Select(changed => changed.Key));
        Assert.Equal([U.Core], repository.Changes.Staged.Rows.Select(changed => changed.Key));

        // Step 7 (u2a): u-untracked.txt hovered until its tooltip shows; the sweep.
        var tip = await app.RestPointerOnAsync(RowOwnButton(app, U.UnstagedListId, U.Untracked));
        Assert.Equal(U.Untracked, tip);
        Picture(app, U.U2aSweepOpsTab, keepPointer: true);
        AssertTwoRowsButtonsInUiAutomation(app);
        AutomationSweep.AssertNamed(app.Window, U.SweepOpsTab);

        // Step 8: the names of the rows, the diff's close, the log's two, the splitters and the eyes.
        foreach (var named in U.RowNames.Where(named => named.List == U.UnstagedListId))
        {
            AssertRowNamed(app, named);
        }

        foreach (var id in new[] { "CloseDiffButton" }.Concat(U.LogAndSplitterIds))
        {
            AssertNamed(app, U.FixedNames.Single(named => named.Id == id));
        }

        AssertRowNamed(app, U.RowNames.Single(named => named.Row == "feature/alpha"));
        AssertRowNamed(app, U.RowNames.Single(named => named.Row == "origin/feature/alpha"));

        // The two alpha rows through their own peers: the help text the ref's full name, from the
        // row's ToolTip, and no tooltip on the row's button (D456 (3)).
        foreach (var help in U.RefRowHelpTexts)
        {
            var refRow = RefItemButton(app, help.Path);
            var what = string.Join(" › ", help.Path);
            var helpText = ControlAutomationPeer.CreatePeerForElement(refRow).GetHelpText();
            Assert.True(help.HelpText == helpText, $"{what}'s peer reads the help text \"{helpText}\", not \"{help.HelpText}\".");
            Assert.True(ToolTip.GetTip(refRow) is null, $"{what}'s button has the tooltip \"{ToolTip.GetTip(refRow)}\".");
        }

        // Step 9: feature/ff soloed.
        app.RightClick(await app.RefRowAsync(U.LocalBranches, U.Feature, U.Ff));
        app.ClickMenuItem(U.SoloFeatureFf);
        await app.WaitForAsync(() => app.RefRowMarks(U.LocalBranches, U.Feature, U.Ff).ShowsSoloToggle, "ff's solo button");
        Assert.True(app.RefRowMarks(U.LocalBranches, U.Feature, U.Alpha).ShowsHiddenToggle, "alpha's eye went in solo mode.");

        // A solo is no operation of the queue: its graph reloads through a refresh, which the
        // queue's idle does not wait for (docs/phase-5-design.md 8.2), and step 10's picture is of
        // the soloed graph.
        await app.WaitForGraphReloadAsync();

        // Step 10 (u3b): src/core.txt hovered until its tooltip shows; the names; the sweep.
        tip = await app.RestPointerOnAsync(RowOwnButton(app, U.StagedListId, U.Core));
        Assert.Equal(U.Core, tip);
        Picture(app, U.U3bStageRowNames, keepPointer: true);
        Assert.True(app.StageRow(U.UnstagedListId, U.Readme)!.Classes.Contains("selected"), "README.md's row is no longer selected.");
        AssertRowNamed(app, U.RowNames.Single(named => named.Id == "RowUnstageButton"));
        AssertRowNamed(app, U.RowNames.Single(named => named.Id == "RefSoloToggle"));
        AssertRowNamed(app, U.RowNames.Single(named => named.Row == "feature/alpha"));
        AssertRowNamed(app, U.RowNames.Single(named => named.Row == "origin/feature/alpha"));
        AutomationSweep.AssertNamed(app.Window, U.SweepSoloed);

        // Step 11: README.md discarded; the restore bar.
        var readme = app.StageRow(U.UnstagedListId, U.Readme)!;
        app.MoveMouse(readme);
        app.Settle();
        app.Click(ShellDriver.RowButton(readme, "RowDiscardButton"));
        var question = await app.WaitForDialogAsync<ConfirmationViewModel>();
        Assert.Equal(U.DiscardTitle, question.Title);
        var confirm = (Button)app.FindByAutomationId(app.TopDialogView!, "ConfirmButton");
        Assert.Equal(U.DiscardButton, confirm.Content as string);
        Assert.Contains("danger", confirm.Classes);
        app.Click(confirm);
        await app.WaitForAsync(() => TextOf(app, "RestoreBarText") == U.RestoreText, "the restore bar");
        await app.WaitForIdleAsync();
        Assert.Equal(U.Restore, ControlAutomationPeer.CreatePeerForElement(app.FindByAutomationId("RestoreDiscardButton")).GetName());
        Assert.DoesNotContain(U.Readme, repository.Changes.Unstaged.Rows.Select(changed => changed.Key));
        AssertNamed(app, U.FixedNames.Single(named => named.Id == "DismissRestoreButton"));
        AutomationSweep.AssertNamed(app.Window, U.SweepRestoreBar);

        // Step 12: README.md as committed (its file and its status line), one backup ref more, whose
        // commit holds README.md as it was (D67); nothing else.
        var after = (await repo.ExactStateAsync()).Split('\n').ToList();
        var backup = Assert.Single(after, line => line.StartsWith(U.BackupRefPrefix, StringComparison.Ordinal));
        var backupCommit = backup[(backup.LastIndexOf(' ') + 1)..];
        Assert.Equal(U.ReadmeChanged, (await repo.GitAsync("show", backupCommit + ":" + U.Readme)).StandardOutput);
        after.Remove(backup);
        var expected = exact.Replace(U.Readme + ": " + U.ReadmeChanged, U.Readme + ": " + U.ReadmeCommitted, StringComparison.Ordinal)
            .Split('\n')
            .Where(line => !(line.StartsWith("1 ", StringComparison.Ordinal) && line.EndsWith(" " + U.Readme, StringComparison.Ordinal)));
        Assert.Equal(expected, after);
        Assert.Equal("M  " + U.Core, (await repo.GitAsync("status", "--porcelain", "--", U.Core)).StandardOutput.TrimEnd('\r', '\n'));
        Assert.Equal("?? " + U.Untracked, (await repo.GitAsync("status", "--porcelain", "--", U.Untracked)).StandardOutput.TrimEnd('\r', '\n'));
    }

    /// <summary>
    /// Method 4, U4 on a fresh "ops" with README.md changed, a <see cref="RecordingSpeech"/> the
    /// window's backend from its start (behind <see cref="SpeechStamps"/>, which times each request),
    /// as Windows' backend stands for it (D474 (2); design 15.4.8):
    /// the palette's opening, Down, Down, Up, "fet" and "zz" typed, and Esc; the search's Enter, F3,
    /// Shift+F3 and Esc; main, the folder feature and alpha clicked in the left panel; a fetch by its
    /// key. After each input the requests since it are exactly the report's, their words, activity
    /// and processing, none held for the front, or none where the report says none (a palette move's
    /// at once, a typed word's no sooner than the report's 300 ms after the letter whose text the box
    /// held at it, in the ordinary case its last letter: <see cref="TypeLetterByLetter"/>); the focus
    /// where the report has it; no focus event onto the row but at the search's Esc, and no name
    /// change of either row cursor (one channel). At the end, after the typing pause and a second
    /// more, the method's thirteen requests exactly, in order. One start, no picture.
    /// </summary>
    [AvaloniaFact]
    public async Task Check_U4_what_takes_no_focus_is_announced()
    {
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        using var data = new TempDirectory("data");
        var speech = new RecordingSpeech();
        var stamps = new SpeechStamps(speech);

        // Step 1: the recorder from the start, behind the stamps; the focus events and both cursors'
        // name changes recorded. Nothing is asked at a start with git, no row selected and no operation run.
        using var app = await OpenAsync(data, repo.Path, speech: stamps);
        stamps.App = app;
        var repository = Repository(app);
        using var ears = new Ears(app, speech);
        await app.WaitForAsync(() => repository.Graph.IsComplete && app.GraphControl().ShowsWorkingRow, "the graph with the working-changes row");
        await app.WaitForIdleAsync();
        await app.WaitForWatchersQuietAsync();
        var exact = await repo.ExactStateAsync();
        Assert.True(speech.Count == 0, $"The start asked to say {DescribeRequests(speech.Requests)}.");
        Assert.True(ears.Names.Count == 0, $"A cursor raised a name change at the start: {ears.Names.Describe()}.");

        // The left panel's sections by the id the real window's listener knows them by (Cold_tab_switch's Shift+F6).
        _ = app.FindByAutomationId(U.SectionId);

        // Every request of the method, in order, for the end's check that nothing else was asked.
        List<SpeechRequest> all = [];

        // Step 2: the palette's opening, after the focus moved to its box. Headless nothing has the focus at
        // the start (the window's focus events are recorded from Ears' making, once the repository is open), so
        // the Esc below holds that the focus goes back to nothing, not onto the graph's row; a start with the
        // focus elsewhere is FocusReturn's own tests', and the real window's Cold_palette notes where it was.
        var focusedBefore = app.FocusedElement;
        var mark = ears.Mark();
        app.PressPalette();
        await app.WaitForAsync(() => app.IsPaletteOpen && app.PaletteBox.IsFocused, "the palette with its box focused");
        _ = Assert.IsAssignableFrom<ListBox>(app.FindByAutomationId(U.PaletteListId));
        var focus = await AssertHeardAsync(app, ears, mark, "Ctrl+Shift+P", all, Said(SpokenHere(U.PaletteOpening), U.Activities.Palette, U.Processings.MostRecent));
        var ontoBox = focus.Select((each, index) => (each, index)).FirstOrDefault(pair => pair.each.AutomationId == U.PaletteBoxId);
        Assert.True(ontoBox.each is not null, $"Ctrl+Shift+P gave no focus event onto {U.PaletteBoxId}: {string.Join(" | ", focus.Select(DescribeFocusEvent))}.");
        Assert.True(
            ears.RequestsBefore(mark.Focus + ontoBox.index) == mark.Requests,
            "The palette's opening was asked for before the focus event onto its box, not after it.");
        AssertPaletteHighlight(app, U.PaletteOpening, 0, "Ctrl+Shift+P");
        AssertFocusOnlyOntoPaletteBox(focus, "Ctrl+Shift+P");

        // Step 2: Down, Down, Up, each heard at once (the move asks in the key's own turn, before the
        // next input); the focus stays on the box, no row of the palette takes it (phase 6's 5.8).
        foreach (var move in U.PaletteMoves)
        {
            mark = ears.Mark();
            app.PressKey(move.Key == "Down" ? Key.Down : Key.Up);
            Assert.True(speech.Count == mark.Requests + 1, $"{move.Key} in the palette was not heard at once: when the key had been handled the window had been asked to say {DescribeRequests(speech.Since(mark.Requests))}.");
            focus = await AssertHeardAsync(app, ears, mark, $"{move.Key} in the palette", all, Said(SpokenHere(move), U.Activities.Palette, U.Processings.ImportantMostRecent));
            AssertPaletteHighlight(app, move, null, move.Key);
            AssertFocusOnlyOntoPaletteBox(focus, $"{move.Key} in the palette");
        }

        // Step 2: "fet" typed, nothing between the letters; one request once the typing has paused,
        // not before the report's 300 ms after the last letter. A letter whose handling took the pause
        // lets it run out by the app's own clock: "Fetch all remotes" then, which the later letters keep.
        mark = ears.Mark();
        var letters = TypeLetterByLetter(app, ears, stamps, mark, U.PaletteQuery);
        await app.WaitForAsync(
            () => app.Palette.Shown.Select(entry => entry.Label).SequenceEqual(U.PaletteQueryLabels) && app.Palette.HighlightedIndex == 0,
            $"the palette listing {string.Join(" and ", U.PaletteQueryLabels)}, the first highlighted");
        await AssertAfterTheTypingPauseAsync(app, ears, stamps, mark, letters, U.PaletteQuery, $"\"{U.PaletteQuery}\" typed");
        focus = await AssertHeardAsync(app, ears, mark, $"\"{U.PaletteQuery}\" typed", all, Said(SpokenHere(U.PaletteOpening), U.Activities.Palette, U.Processings.MostRecent));
        AssertPaletteHighlight(app, U.PaletteOpening, 0, $"\"{U.PaletteQuery}\" typed");
        AssertFocusOnlyOntoPaletteBox(focus, $"\"{U.PaletteQuery}\" typed");

        // Step 2: "zz" typed, the box holding "fetzz", which lists nothing: "No matches" once the
        // typing has paused. A pause run out after the first "z" says it then, and the second's nothing more.
        mark = ears.Mark();
        letters = TypeLetterByLetter(app, ears, stamps, mark, U.PaletteNoMatchLetters);
        Assert.Equal((U.PaletteQuery + U.PaletteNoMatchLetters, true), (app.PaletteBox.Text, app.Palette.ShowsNothing));
        await app.WaitForAsync(() => TextOf(app, "CommandPaletteEmpty") == U.PaletteNoMatches, $"the palette showing \"{U.PaletteNoMatches}\"");
        await AssertAfterTheTypingPauseAsync(app, ears, stamps, mark, letters, U.PaletteNoMatchLetters, $"\"{U.PaletteNoMatchLetters}\" typed");
        focus = await AssertHeardAsync(app, ears, mark, $"\"{U.PaletteNoMatchLetters}\" typed", all, Said(U.PaletteNoMatches, U.Activities.Palette, U.Processings.MostRecent));
        Assert.Equal(U.PaletteBoxId, app.FocusedAutomationId());
        AssertFocusOnlyOntoPaletteBox(focus, $"\"{U.PaletteNoMatchLetters}\" typed");

        // Step 2: Esc: nothing; the focus where it was before the palette.
        mark = ears.Mark();
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => !app.IsPaletteOpen, "the palette to close");
        focus = await AssertHeardAsync(app, ears, mark, "Esc in the palette", all);
        Assert.True(ReferenceEquals(focusedBefore, app.FocusedElement), $"After the palette's Esc the focus is on {DescribeFocused(app)}, not where it was before the palette ({DescribeElement(focusedBefore)}).");
        AssertNoFocusOntoRow(focus, "Esc in the palette");

        // Step 3: the search, "alpha" typed: nothing until its keys.
        mark = ears.Mark();
        app.PressSearch();
        await app.WaitForAsync(() => repository.Search is not null && app.FindByAutomationId(U.SearchBoxId).IsFocused, "the search bar with its box focused");
        app.Type(U.Alpha);
        await app.WaitForSearchAsync();
        Assert.Equal(2, repository.Search!.MatchRows.Count);
        focus = await AssertHeardAsync(app, ears, mark, $"Ctrl+F and \"{U.Alpha}\" typed", all);
        AssertNoFocusOntoRow(focus, $"Ctrl+F and \"{U.Alpha}\" typed");

        // Step 3: Enter, F3, Shift+F3: each the row it lands on, the focus kept in the box (R8).
        foreach (var (key, modifiers, landing, what) in new[]
        {
            (Key.Enter, RawInputModifiers.None, U.AlphaTwo, "Enter in the search box"),
            (Key.F3, RawInputModifiers.None, U.AlphaOne, "F3 in the search box"),
            (Key.F3, RawInputModifiers.Shift, U.AlphaTwo, "Shift+F3 in the search box"),
        })
        {
            mark = ears.Mark();
            app.PressKey(key, modifiers);
            focus = await AssertHeardAsync(app, ears, mark, what, all, Said(landing.Name, U.Activities.GraphRow, U.Processings.MostRecent));
            Assert.Equal([landing.Subject], repository.SelectedCommits.Select(commit => commit.Subject));
            Assert.Equal((U.SearchBoxId, GraphFocus.Elsewhere), (app.FocusedAutomationId(), app.GraphFocusNow()));
            AssertNoFocusOntoRow(focus, what);
        }

        // Step 3: Esc: no request; one focus event onto the row instead, Alpha two's words (the
        // events onto elements: the search box leaves the window first).
        mark = ears.Mark();
        app.PressKey(Key.Escape);
        await app.WaitForAsync(() => repository.Search is null, "the search bar to close");
        await app.WaitForGraphFocusAsync("the focus in the graph after the search's Esc");
        focus = await AssertHeardAsync(app, ears, mark, "Esc in the search bar", all);
        var ontoElements = focus.Where(each => each.Peer is not null).ToList();
        Assert.True(ontoElements.Count == 1, $"The search's Esc gave {ontoElements.Count} focus events onto elements: {string.Join(" | ", focus.Select(DescribeFocusEvent))}.");
        Assert.True(
            (U.SelectedRowId, U.SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem, (bool?)true, U.AlphaTwo.Name)
                == (ontoElements[0].AutomationId, ontoElements[0].ClassName, ontoElements[0].ControlType, ontoElements[0].IsSelected, ontoElements[0].Name),
            $"The search's Esc gave a focus event that is not onto Alpha two's row: {DescribeFocusEvent(ontoElements[0])}.");
        Assert.Equal((GraphFocus.Row, U.GraphRowsId), (app.GraphFocusNow(), app.FocusedAutomationId()));

        // Step 4: main clicked: its commit's row; the folder feature: nothing, the selection the
        // same; alpha: its commit's row. The focus on each clicked row.
        mark = ears.Mark();
        app.Click(await app.RefRowAsync(U.LocalBranches, U.Main));
        focus = await AssertHeardAsync(app, ears, mark, "the click on main", all, Said(U.MainWork.Name, U.Activities.GraphRow, U.Processings.MostRecent));
        Assert.Equal([U.MainWork.Subject], repository.SelectedCommits.Select(commit => commit.Subject));
        AssertFocusOnRefRow(app, U.Main, "the click on main");
        AssertNoFocusOntoRow(focus, "the click on main");

        mark = ears.Mark();
        app.Click(await app.RefRowAsync(U.LocalBranches, U.Feature));
        var alpha = await app.RefRowAsync(U.LocalBranches, U.Feature, U.Alpha);
        focus = await AssertHeardAsync(app, ears, mark, "the click on the folder feature", all);
        Assert.Equal([U.MainWork.Subject], repository.SelectedCommits.Select(commit => commit.Subject));
        AssertFocusOnRefRow(app, U.Feature, "the click on the folder feature");
        AssertNoFocusOntoRow(focus, "the click on the folder feature");

        mark = ears.Mark();
        app.Click(alpha);
        focus = await AssertHeardAsync(app, ears, mark, "the click on alpha", all, Said(U.AlphaTwo.Name, U.Activities.GraphRow, U.Processings.MostRecent));
        Assert.Equal([U.AlphaTwo.Subject], repository.SelectedCommits.Select(commit => commit.Subject));
        AssertFocusOnRefRow(app, U.Alpha, "the click on alpha");
        AssertNoFocusOntoRow(focus, "the click on alpha");
        Assert.Equal(exact, await repo.ExactStateAsync());

        // Step 5: a fetch by its key: its start and its result, in order, and nothing else of the
        // status bar; the focus where it was. The status text's and the exposed row's live setting Off.
        mark = ears.Mark();
        app.PressKey(Key.F, Command(app) | RawInputModifiers.Shift);
        await app.WaitForAsync(() => app.Session.Shell.ActiveTab.OperationStatus.Text == U.FetchedAll, "the fetch's result in the status bar");
        focus = await AssertHeardAsync(
            app,
            ears,
            mark,
            "Ctrl+Shift+F",
            all,
            Said(U.FetchRunning, U.Activities.OperationStatus, U.Processings.MostRecent),
            Said(U.FetchedAll, U.Activities.OperationStatus, U.Processings.MostRecent));
        AssertFocusOnRefRow(app, U.Alpha, "Ctrl+Shift+F");
        AssertNoFocusOntoRow(focus, "Ctrl+Shift+F");
        var status = ControlAutomationPeer.CreatePeerForElement(app.FindByAutomationId(U.OperationStatusId));
        var row = app.GraphRowPeer();
        Assert.Equal((AutomationLiveSetting.Off, AutomationLiveSetting.Off), (status.GetLiveSetting(), row.GetLiveSetting()));
        Assert.Equal((U.SelectedRowId, U.AlphaTwo.Name), (row.GetAutomationId(), row.GetName()));

        // After every step, the last one's included: the window let run for the typing pause and a
        // second more, then the whole method's requests exactly the thirteen the steps expected, in
        // order (a late request after the fetch would be heard by no step); one focus event onto the
        // row, the search's Esc's; no request held for the front; no name change of either cursor.
        var quiet = Stopwatch.StartNew();
        await app.WaitForAsync(() => quiet.Elapsed >= U.TypingPause + TimeSpan.FromSeconds(1), "the typing pause and a second more after the fetch");
        Assert.Equal(13, all.Count);
        Assert.True(speech.Requests.SequenceEqual(all), $"Over the method the window was asked to say {DescribeRequests(speech.Requests)}, not {DescribeRequests(all)}.");
        Assert.Single(ears.Focus.Events, each => each.AutomationId == U.SelectedRowId);
        Assert.DoesNotContain(speech.Requests, request => request.WaitsForFront);
        Assert.True(ears.Names.Count == 0, $"A cursor raised a name change: {ears.Names.Describe()}.");
    }

    // ---- Helpers ------------------------------------------------------------------------------

    private static RepositoryViewModel Repository(ShellDriver app) => app.Session.Shell.ActiveTab.Repository!;

    /// <summary><see cref="Phase8aChecks.Shot"/>, then no clipped text in the window (the report's conventions); returns the saved file.</summary>
    private static string Picture(ShellDriver app, string name, bool keepPointer = false)
    {
        Shot(app, name, keepPointer);
        AssertNoClippedText(app);
        return Path.Combine(VisualRun.FolderFor(Phase), name + ".png");
    }

    /// <summary>The text of the shown control whose automation id is <paramref name="automationId"/>, or null while none shows.</summary>
    private static string? TextOf(ShellDriver app, string automationId) =>
        app.Window.GetVisualDescendants().OfType<Control>().FirstOrDefault(control => control.IsEffectivelyVisible && AutomationProperties.GetAutomationId(control) == automationId) switch
        {
            TextBlock block => block.Text,
            TextBox box => box.Text,
            _ => null,
        };

    /// <summary>Whether a control whose automation id is <paramref name="automationId"/> shows; false while none is in the window.</summary>
    private static bool IsShown(ShellDriver app, string automationId) =>
        app.Window.GetVisualDescendants().OfType<Control>().Any(control => control.IsEffectivelyVisible && AutomationProperties.GetAutomationId(control) == automationId);

    private static List<string> GraphSubjects(RepositoryViewModel repository) =>
        [.. Enumerable.Range(0, repository.Graph.Count).Select(index => repository.Graph.CommitAt(index).Subject)];

    /// <summary>Presses a move of the report's tables: <c>Down</c>, <c>Up</c> or <c>Shift+Down</c>.</summary>
    private static void PressMove(ShellDriver app, string key)
    {
        switch (key)
        {
            case "Down":
                app.PressKey(Key.Down);
                break;
            case "Up":
                app.PressKey(Key.Up);
                break;
            case "Shift+Down":
                app.PressKey(Key.Down, RawInputModifiers.Shift);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(key), key, "No such move in part U.");
        }
    }

    /// <summary>
    /// Waits for a focus event after <paramref name="what"/> (<paramref name="mark"/> and
    /// <paramref name="nameMark"/> the counts before the key), lets the dispatcher settle, and asserts
    /// it alone (design 15.2.12): exactly one focus event since the key, onto the row's list item with
    /// the move's words and hint as read at the event, selected; its peer by turns with the events
    /// before (<paramref name="turns"/>); no name change of either cursor. Returns the event's peer.
    /// </summary>
    private static async Task<AutomationPeer> AssertOneFocusEventAsync(
        ShellDriver app, FocusEventRecorder events, int mark, CursorNames names, int nameMark, RowTurns turns, U.Row expected, string hint, string what)
    {
        await app.WaitForAsync(() => events.Count > mark, $"a focus event onto the graph's row after {what}");
        await app.WaitForIdleAsync();
        var since = events.Since(mark);
        Assert.True(since.Count == 1, $"After {what} {since.Count} focus events came: {string.Join(" | ", since.Select(DescribeFocusEvent))}.");
        var moved = since[0];
        AssertRowFocusEvent(moved, expected, hint, what);
        turns.Next(moved.Peer!, what);
        Assert.True(names.Count == nameMark, $"After {what} a cursor raised a name change: {names.Describe()}.");
        return moved.Peer!;
    }

    /// <summary>A focus event onto the graph's row: <c>GraphSelectedRow</c>, class <c>CommitGraphRow</c>, a list item, selected, with <paramref name="expected"/>'s words and <paramref name="hint"/>.</summary>
    private static void AssertRowFocusEvent(RecordedFocus focus, U.Row expected, string hint, string what)
    {
        Assert.True(focus.Peer is not null, $"After {what} the focus event went onto no element.");
        Assert.True(
            (U.SelectedRowId, U.SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem, (bool?)true) == (focus.AutomationId, focus.ClassName, focus.ControlType, focus.IsSelected),
            $"After {what} the focus event is not onto the selected row's list item: {DescribeFocusEvent(focus)}.");
        Assert.Equal((expected.Name, hint), (focus.Name, focus.HelpText));
    }

    /// <summary>A focus event in words, for a failure's message.</summary>
    private static string DescribeFocusEvent(RecordedFocus focus) =>
        focus.Peer is null
            ? "onto no element"
            : $"{focus.AutomationId ?? "(no id)"} {focus.ControlType} \"{focus.Name}\" class {focus.ClassName ?? "(none)"}, help \"{focus.HelpText}\", selected {focus.IsSelected?.ToString() ?? "(no pattern)"}";

    /// <summary>
    /// Waits for a name change of a cursor after <paramref name="what"/> (<paramref name="before"/>
    /// both cursors' count and <paramref name="activeBefore"/> <paramref name="active"/>'s before the
    /// input), lets the dispatcher settle, and asserts it alone: exactly one name change of either
    /// cursor, of <paramref name="active"/>'s peer, its old and new value <paramref name="expected"/>.
    /// </summary>
    private static async Task AssertOneNameChangeAsync(ShellDriver app, CursorNames names, int before, AutomationPeer active, int activeBefore, (string? Old, string? New) expected, string what)
    {
        await app.WaitForAsync(() => names.Count > before, $"a name change of the graph's row after {what}");
        await app.WaitForIdleAsync();
        Assert.True(names.Count == before + 1 && names.Of(active).Count == activeBefore + 1, $"After {what} the cursors raised {names.Count - before} name changes, not one of the active cursor: {names.Describe()}.");
        Assert.Equal(expected, names.Of(active)[^1]);
    }

    /// <summary>The graph's peer: <c>GraphRows</c>, a list named <c>Commit graph</c>, that may select several rows and needs none.</summary>
    private static void AssertGraphPeer(AutomationPeer graph)
    {
        Assert.Equal((U.GraphRowsId, AutomationControlType.List, U.GraphName), (graph.GetAutomationId(), graph.GetAutomationControlType(), graph.GetName()));
        var selection = graph.GetProvider<ISelectionProvider>()!;
        Assert.True(selection.CanSelectMultiple);
        Assert.False(selection.IsSelectionRequired);
    }

    /// <summary>
    /// The exposed row after a step: the graph's one child, read again, and its selection is
    /// <paramref name="peer"/>, the active row cursor's peer (D474 (1); the focus event's peer after a
    /// move with the focus in the graph); its id, class, type, live setting, selection, name, help
    /// text and bounds (the display row's, 26 high, inside the graph); the number of commits
    /// selected; the keyboard focus on <paramref name="focus"/>, in R1's shape on the row while that is
    /// the graph; no control carrying the row's id.
    /// </summary>
    private static void AssertExposedRow(ShellDriver app, AutomationPeer graph, AutomationPeer peer, U.Row expected, string hint, int selected, string focus)
    {
        var row = Assert.Single(graph.GetChildren());
        Assert.Same(peer, row);
        Assert.Same(row, Assert.Single(graph.GetProvider<ISelectionProvider>()!.GetSelection()));
        Assert.Equal(
            (U.SelectedRowId, U.SelectedRowClass, AutomationControlType.ListItem, AutomationLiveSetting.Polite),
            (row.GetAutomationId(), row.GetClassName(), row.GetAutomationControlType(), row.GetLiveSetting()));
        var item = row.GetProvider<ISelectionItemProvider>()!;
        Assert.True(item.IsSelected);
        Assert.Same(graph, item.SelectionContainer);
        Assert.Equal((expected.Name, hint), (row.GetName(), row.GetHelpText()));

        var control = app.GraphControl();
        var bounds = row.GetBoundingRectangle();
        var drawn = expected.DisplayRow == 0 ? control.WorkingRowBounds : control.RowBounds(expected.DisplayRow - (control.ShowsWorkingRow ? 1 : 0));
        var centre = control.TranslatePoint(drawn.Center, app.Window)!.Value;
        var graphBounds = app.BoundsOf(control);
        Assert.Equal(U.RowHeight, bounds.Height, 0.5);
        Assert.Equal(centre.Y, bounds.Center.Y, 0.5);
        Assert.True(graphBounds.Inflate(0.5).Contains(bounds), $"The row's bounds {bounds} lie outside the graph's {graphBounds}.");
        Assert.False(row.IsOffscreen());

        var repository = Repository(app);
        Assert.Equal(selected, repository.IsWorkingRowSelected ? 0 : repository.SelectedCommits.Count);
        Assert.Equal(focus, app.FocusedAutomationId());
        Assert.True(
            app.GraphFocusNow() == (focus == U.GraphRowsId ? GraphFocus.Row : GraphFocus.Elsewhere),
            $"The focus is not where the step leaves it ({focus}): {app.DescribeGraphFocus()}");
        Assert.Equal(focus == U.GraphRowsId, row.HasKeyboardFocus());
        Assert.DoesNotContain(app.Window.GetVisualDescendants().OfType<Control>(), each => AutomationProperties.GetAutomationId(each) == U.SelectedRowId);
    }

    /// <summary>
    /// The rule "by turns" for the focus events onto the row (design 15.2.12; D474 (1)): each onto
    /// another peer than the one focused before it, and from the second on onto the one two before:
    /// the graph's two row cursors.
    /// </summary>
    private sealed class RowTurns(AutomationPeer focused)
    {
        private AutomationPeer? _beforeLast;

        /// <summary>The peer of the last focus event onto the row: the active cursor's.</summary>
        public AutomationPeer Last { get; private set; } = focused;

        public void Next(AutomationPeer peer, string what)
        {
            Assert.False(ReferenceEquals(peer, Last), $"After {what} the focus event is onto the peer focused before it: the focus did not move to the other cursor.");
            if (_beforeLast is not null)
            {
                Assert.True(ReferenceEquals(peer, _beforeLast), $"After {what} the focus event is onto a third peer, not the cursor focused two events before.");
            }

            (_beforeLast, Last) = (Last, peer);
        }
    }

    /// <summary>
    /// Both row cursors' peers, made as a client's first read makes them, each with a recorder of its
    /// name changes (<see cref="ShellDriver.RecordNameChanges"/>; design 15.2.12). Dispose it to stop.
    /// </summary>
    private sealed class CursorNames : IDisposable
    {
        private readonly List<(AutomationPeer Peer, NameChangeRecorder Names)> _cursors;

        public CursorNames(CommitGraphControl graph) =>
            _cursors = [.. graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)).Select(peer => (peer, ShellDriver.RecordNameChanges(peer)))];

        /// <summary>The name changes of both cursors so far.</summary>
        public int Count => _cursors.Sum(cursor => cursor.Names.Count);

        /// <summary>The name changes of the cursor whose peer is <paramref name="peer"/>, the oldest first.</summary>
        public IReadOnlyList<(string? Old, string? New)> Of(AutomationPeer peer) =>
            _cursors.Single(cursor => ReferenceEquals(cursor.Peer, peer)).Names.Changes;

        /// <summary>Every cursor's name changes, for a failure's message.</summary>
        public string Describe() =>
            string.Join("; ", _cursors.Select((cursor, index) => $"cursor {index + 1}: " + (cursor.Names.Count == 0 ? "none" : string.Join(" | ", cursor.Names.Changes.Select(change => $"\"{change.Old}\" → \"{change.New}\"")))));

        public void Dispose()
        {
            foreach (var cursor in _cursors)
            {
                cursor.Names.Dispose();
            }
        }
    }

    /// <summary>
    /// A control of 1.12's table as a client reads it through its own peer: its name, its tooltip
    /// (the app's constant in this platform's words), its help text as the table says it is given,
    /// and its key.
    /// </summary>
    private static void AssertNamed(ShellDriver app, U.Named expected)
    {
        var control = app.FindByAutomationId(expected.Id);
        Assert.True(control.IsEffectivelyVisible, $"{expected.Id} does not show.");
        var (tip, key) = CurrentTipAndKey(expected);
        AssertRead(control, expected.Id, expected.Name, tip, expected.HelpText, key);
    }

    /// <summary>A row's button or a branch row's toggle (U3's table), found by its id within its row, read as <see cref="AssertNamed(ShellDriver, U.Named)"/> reads.</summary>
    private static void AssertRowNamed(ShellDriver app, U.RowNamed expected)
    {
        var button = RowControl(app, expected);
        AssertRead(button, $"{expected.Row}'s {expected.Id}", expected.Name, expected.ToolTip, U.HelpTextSource.PeerFallback, null);
    }

    private static void AssertRead(Control control, string what, string name, string? tip, U.HelpTextSource helpText, string? key)
    {
        var peer = ControlAutomationPeer.CreatePeerForElement(control);
        Assert.True(name == peer.GetName(), $"{what} is named \"{peer.GetName()}\", not \"{name}\".");
        Assert.True(tip == ToolTip.GetTip(control) as string, $"{what}'s tooltip is \"{ToolTip.GetTip(control)}\", not \"{tip}\".");
        Assert.True(key == peer.GetAcceleratorKey(), $"{what}'s key is \"{peer.GetAcceleratorKey()}\", not \"{key}\".");
        var own = AutomationProperties.GetHelpText(control);
        switch (helpText)
        {
            case U.HelpTextSource.ToolTip:
                Assert.True((tip, tip) == (own, peer.GetHelpText()), $"{what}'s help text is \"{own}\" set and \"{peer.GetHelpText()}\" read, not its tooltip \"{tip}\".");
                break;
            case U.HelpTextSource.PeerFallback:
                Assert.True(own is null, $"{what} sets the help text \"{own}\" of its own.");
                Assert.True(tip == peer.GetHelpText(), $"{what}'s peer reads the help text \"{peer.GetHelpText()}\", not its tooltip \"{tip}\".");
                break;
            default:
                Assert.True(own is null && string.IsNullOrEmpty(peer.GetHelpText()), $"{what} has the help text \"{own}\" set and \"{peer.GetHelpText()}\" read; none is expected.");
                break;
        }
    }

    /// <summary>
    /// The tooltip and key of a control of 1.12's table as the app gives them on this platform (the
    /// report's conventions: the platform's words, the same constants the expectations quote in
    /// Windows' words).
    /// </summary>
    private static (string? ToolTip, string? Key) CurrentTipAndKey(U.Named named) => named.Id switch
    {
        "ResolverPreviousConflict" => (ShellToolTips.PreviousConflict, ShellToolTips.PreviousConflictKey),
        "ResolverNextConflict" => (ShellToolTips.NextConflict, ShellToolTips.NextConflictKey),
        "ResolverPreviousFile" => (ShellToolTips.PreviousFile, ShellToolTips.PreviousFileKey),
        "ResolverNextFile" => (ShellToolTips.NextFile, ShellToolTips.NextFileKey),
        "ResolverCloseButton" => (ShellToolTips.CloseResolver, ShellToolTips.CloseResolverKey),
        "SearchPrevious" => (SearchViewModel.PreviousToolTip, SearchViewModel.PreviousKey),
        "SearchNext" => (SearchViewModel.NextToolTip, SearchViewModel.NextKey),
        "SearchClose" => (SearchViewModel.CloseToolTip, null),
        "ActivityLogToggle" => (ShellToolTips.HideActivityLog, KeyTexts.Current.Of(AppCommand.ToggleActivityLog)),
        _ => (named.ToolTip, named.Key),
    };

    /// <summary>A file row's own button (<c>StageFileRow</c>), the row realised in its list.</summary>
    private static Button RowOwnButton(ShellDriver app, string list, string path) =>
        ShellDriver.RowButton(app.StageRow(list, path) ?? throw new InvalidOperationException($"{path} has no row in {list}."), "StageFileRow");

    /// <summary>The button of U3's table in its row: a file row's action in its list, or a branch row's toggle by the ref's full name.</summary>
    private static Button RowControl(ShellDriver app, U.RowNamed expected)
    {
        if (expected.List != U.RefListId)
        {
            return ShellDriver.RowButton(app.StageRow(expected.List, expected.Row) ?? throw new InvalidOperationException($"{expected.Row} has no row in {expected.List}."), expected.Id);
        }

        var list = app.Find<ItemsControl>(U.RefListId);
        return list.GetVisualDescendants().OfType<Button>()
            .FirstOrDefault(button => button.IsEffectivelyVisible && AutomationProperties.GetAutomationId(button) == expected.Id
                && button.DataContext is RefItemRow { ToolTip: var full } && full == expected.Row)
            ?? throw new InvalidOperationException($"No {expected.Id} shows on the row of {expected.Row}.");
    }

    /// <summary>The left panel's branch row (<c>RefItem</c>) at <paramref name="path"/>, laid out; found without scrolling the list.</summary>
    private static Button RefItemButton(ShellDriver app, IReadOnlyList<string> path)
    {
        var model = app.RefRowModel([.. path]);
        return app.Find<ItemsControl>(U.RefListId).GetVisualDescendants().OfType<Button>()
            .FirstOrDefault(button => ReferenceEquals(button.DataContext, model) && AutomationProperties.GetAutomationId(button) == U.RefItemId && button.IsEffectivelyVisible)
            ?? throw new InvalidOperationException($"The left panel's row {string.Join(" › ", path)} is not laid out.");
    }

    /// <summary>
    /// U2's step 7: README.md's (selected) and u-untracked.txt's (hovered) Stage and Discard are each
    /// in UI Automation under <c>UnstagedFileList</c>, each pair named apart, and no other row's.
    /// </summary>
    private static void AssertTwoRowsButtonsInUiAutomation(ShellDriver app)
    {
        var list = ControlAutomationPeer.CreatePeerForElement(app.FindByAutomationId(U.UnstagedListId));
        var buttons = Descendants(list)
            .Where(peer => peer.GetAutomationId() is "RowStageButton" or "RowDiscardButton" && peer is ControlAutomationPeer { Owner.IsEffectivelyVisible: true })
            .Select(peer => (peer.GetAutomationId(), peer.GetName()))
            .OrderBy(pair => pair.Item2, StringComparer.Ordinal)
            .ToList();
        Assert.Equal(
            [("RowDiscardButton", U.DiscardReadme), ("RowDiscardButton", U.DiscardUntracked), ("RowStageButton", U.StageReadme), ("RowStageButton", U.StageUntracked)],
            buttons);
    }

    private static IEnumerable<AutomationPeer> Descendants(AutomationPeer peer)
    {
        foreach (var child in peer.GetChildren())
        {
            yield return child;
            foreach (var below in Descendants(child))
            {
                yield return below;
            }
        }
    }

    // ---- Method 4's helpers (U4) --------------------------------------------------------------

    /// <summary>A request as the report writes it: the words, the activity, the processing by its name (<see cref="U.Processings"/>), not held for the front.</summary>
    private static SpeechRequest Said(string words, string activity, string processing) =>
        new(words, activity, Enum.Parse<SpeechProcessing>(processing));

    /// <summary>
    /// What the palette speaks of <paramref name="move"/>'s entry on this platform: its label and its
    /// key in the platform's words (<see cref="KeyTexts.Current"/>, the report's conventions), which are
    /// <see cref="U.PaletteMove.Words"/>, Windows' words, wherever the command modifier is Control.
    /// </summary>
    private static string SpokenHere(U.PaletteMove move) => U.PaletteWords(move.Label, KeyTexts.Current.Of(move.Label switch
    {
        OperationTexts.MenuTexts.FetchAllRemotes => AppCommand.Fetch,
        OperationTexts.MenuTexts.ToolbarPull => AppCommand.Pull,
        OperationTexts.MenuTexts.ToolbarPush => AppCommand.Push,
        _ => throw new ArgumentOutOfRangeException(nameof(move), move.Label, "No such entry among U4's."),
    }));

    /// <summary>The platform's command modifier (Control headless), as <see cref="ShellDriver.PressPalette"/> and <see cref="ShellDriver.PressSearch"/> press it.</summary>
    private static RawInputModifiers Command(ShellDriver app) =>
        app.CommandModifier.HasFlag(KeyModifiers.Meta) ? RawInputModifiers.Meta : RawInputModifiers.Control;

    /// <summary>How early, by the dispatcher's clock, a timer may tick against this check's own clock (PaletteSpeechTests' leeway).</summary>
    private static readonly TimeSpan ClockLeeway = TimeSpan.FromMilliseconds(20);

    /// <summary>
    /// Types <paramref name="letters"/> into the open palette's box one letter at a time, a turn apart, as a user types
    /// (<see cref="ShellDriver.Type"/>, the dispatcher settled after each), notes each letter's send (the time on
    /// <paramref name="stamps"/>' clock just before it and the text it left in the box), and judges each request that comes
    /// meanwhile by stamp and bound (<see cref="LetterBefore"/>). The settling runs the dispatcher's jobs, the input's own
    /// before its change among them, and a typing pause that has run out is promoted to a job among them (Avalonia's
    /// <c>Dispatcher.ExecuteJob</c> promotes due timers after every job). So a request that comes sooner than the pause less
    /// the dispatcher's clock leeway (<see cref="ClockLeeway"/>, as PaletteSpeechTests' fact 10 allows a correct tick) after
    /// the start of the letter that left the text the box held at it is the app's, which did not wait for the typing to
    /// pause, and fails; one that comes no sooner ran out by the app's own clock, after a letter whose handling took that
    /// long or longer, and is the step's one request, come early and rightly (its words, activity and processing are
    /// <see cref="AssertHeardAsync"/>'s, the method's thirteen the end's). A letter that took that long, from the start of
    /// the letter before it to the end of its own, is noted in the test's output with the requests that came at it. Returns
    /// the letters' sends, for the pause after the last (<see cref="AssertAfterTheTypingPauseAsync"/>).
    /// </summary>
    private static List<TypedLetter> TypeLetterByLetter(ShellDriver app, Ears ears, SpeechStamps stamps, Mark mark, string letters)
    {
        Assert.Equal(U.PaletteBoxId, app.FocusedAutomationId());
        var bound = CommandPaletteView.TypingPause - ClockLeeway;
        List<TypedLetter> sent = [];
        var judged = mark.Requests;
        for (var index = 0; index < letters.Length; index++)
        {
            var start = stamps.Clock.Elapsed;
            app.Type(letters[index].ToString());
            var end = stamps.Clock.Elapsed;
            sent.Add(new TypedLetter(start, app.Palette.Query));

            // A request judged here came after the letter before this one had ended, so the box then held that letter's
            // text or this one's: no request is accepted at a letter shorter than this span.
            var span = end - sent[Math.Max(0, index - 1)].Start;
            List<string> came = [];
            for (; judged < ears.Speech.Count; judged++)
            {
                var (request, letter, after) = LetterBefore(ears, stamps, judged, sent, letters);
                var heard = string.Create(CultureInfo.InvariantCulture, $"{DescribeRequests([request])}, {after.TotalMilliseconds:0} ms after the start of letter {letter + 1}'s send (\"{sent[letter].Typed}\" in the box)");
                if (after < bound)
                {
                    Assert.Fail(string.Create(CultureInfo.InvariantCulture, $"A request came while the letters of \"{letters}\" were typed, the typing not paused: after letter {index + 1}, {heard}, sooner than the typing pause ({CommandPaletteView.TypingPause.TotalMilliseconds:0} ms) less the dispatcher's clock leeway ({ClockLeeway.TotalMilliseconds:0} ms). Letters: {DescribeLetters(sent)}."));
                }

                came.Add(heard);
            }

            if (span >= bound)
            {
                TestContext.Current.TestOutputHelper?.WriteLine(string.Create(CultureInfo.InvariantCulture, $"U4, \"{letters}\" typed: letter {index + 1} took {span.TotalMilliseconds:0} ms from the start of letter {Math.Max(1, index)}'s send to the end of its own, the palette's typing pause ({CommandPaletteView.TypingPause.TotalMilliseconds:0} ms) less the dispatcher's clock leeway ({ClockLeeway.TotalMilliseconds:0} ms) or longer, so the pause could run out by the app's own clock there. {(came.Count == 0 ? "No request came at it." : "Came at it, early and rightly, the step's one request: " + string.Join("; ", came) + ".")} Letters: {DescribeLetters(sent)}."));
            }
        }

        return sent;
    }

    /// <summary>
    /// After letters typed into the palette (<see cref="TypeLetterByLetter"/>, whose sends are <paramref name="sent"/>):
    /// waits for the request, and asserts that every request since <paramref name="mark"/> came no sooner than the report's
    /// typing pause (<c>U.TypingPause</c>, 300 ms, less the dispatcher's clock leeway) after the start of the letter that left
    /// the text the box held at it (<see cref="LetterBefore"/>): in the ordinary case the last letter, whose send started
    /// before its change of the box's text, so a palette that waits its pause always meets it; a request that came early,
    /// at a letter that took the pause or longer, was judged by <see cref="TypeLetterByLetter"/> and is held to its letter
    /// here too.
    /// </summary>
    private static async Task AssertAfterTheTypingPauseAsync(ShellDriver app, Ears ears, SpeechStamps stamps, Mark mark, List<TypedLetter> sent, string letters, string what)
    {
        await app.WaitForAsync(() => ears.Speech.Count > mark.Requests, $"the palette's request after {what}, once the typing has paused");
        for (var index = mark.Requests; index < ears.Speech.Count; index++)
        {
            var (request, letter, after) = LetterBefore(ears, stamps, index, sent, letters);
            Assert.True(
                after >= U.TypingPause - ClockLeeway,
                string.Create(CultureInfo.InvariantCulture, $"After {what} the palette asked {DescribeRequests([request])} {after.TotalMilliseconds:0} ms after letter {letter + 1} was sent (\"{sent[letter].Typed}\" in the box), before the report's typing pause of {U.TypingPause.TotalMilliseconds:0} ms had passed: {DescribeRequests(ears.Speech.Since(mark.Requests))}. Letters: {DescribeLetters(sent)}."));
        }
    }

    /// <summary>
    /// Request <paramref name="index"/> of the recorder, with the letter of <paramref name="sent"/> whose change of the box's
    /// text came last before it, and the time from that letter's send to the request. That letter is the last one begun no
    /// later than the request that left the text the box held at it (<see cref="SpeechStamps"/>): a pause that ran out may be
    /// said inside the next letter's send before that letter's own change (its input runs the jobs already queued first), and
    /// the letter begun last is then not the one the pause ran from. Fails when the box held a text that no letter of the step
    /// had left: no typing pause of the step can have run out for it, and the request is the app's.
    /// </summary>
    private static (SpeechRequest Request, int Letter, TimeSpan After) LetterBefore(Ears ears, SpeechStamps stamps, int index, List<TypedLetter> sent, string letters)
    {
        var request = ears.Speech.Requests[index];
        var (at, typed) = stamps.Of(index);
        var letter = sent.FindLastIndex(each => each.Start <= at && string.Equals(each.Typed, typed, StringComparison.Ordinal));
        Assert.True(
            letter >= 0,
            string.Create(CultureInfo.InvariantCulture, $"While \"{letters}\" was typed the palette asked {DescribeRequests([request])} with the box holding \"{typed}\", a text no letter of the step had left before it, so no typing pause of the step can have run out for it. Letters: {DescribeLetters(sent)}."));
        return (request, letter, at - sent[letter].Start);
    }

    /// <summary>The letters' sends in words, for a failure's message and the test's output: each text left and its send's start on the stamps' clock.</summary>
    private static string DescribeLetters(List<TypedLetter> sent) =>
        string.Join(", ", sent.Select(each => string.Create(CultureInfo.InvariantCulture, $"\"{each.Typed}\" from {each.Start.TotalMilliseconds:0} ms")));

    /// <summary>One letter typed by <see cref="TypeLetterByLetter"/>: its send's start on the stamps' clock, and the text it left in the box.</summary>
    private readonly record struct TypedLetter(TimeSpan Start, string Typed);

    /// <summary>
    /// After an input made at <paramref name="mark"/>: waits until as many requests as
    /// <paramref name="expected"/> holds have come (none to wait for when it is empty), then until the
    /// app is idle and its watchers quiet, the dispatcher settled; asserts that the requests since the
    /// mark are exactly <paramref name="expected"/>, in order (the words, the activity, the processing,
    /// not held for the front), and that neither cursor raised a name change; adds them to
    /// <paramref name="all"/>, the method's requests in order. Returns the focus events since the mark.
    /// </summary>
    private static async Task<IReadOnlyList<RecordedFocus>> AssertHeardAsync(ShellDriver app, Ears ears, Mark mark, string what, List<SpeechRequest> all, params SpeechRequest[] expected)
    {
        all.AddRange(expected);
        if (expected.Length > 0)
        {
            try
            {
                await app.WaitForAsync(() => ears.Speech.Count - mark.Requests >= expected.Length, $"{expected.Length} request(s) after {what}");
            }
            catch (TimeoutException timedOut)
            {
                throw new TimeoutException($"{timedOut.Message} Heard since the input: {DescribeRequests(ears.Speech.Since(mark.Requests))}; expected {DescribeRequests(expected)}.", timedOut);
            }
        }

        await app.WaitForIdleAsync();
        await app.WaitForWatchersQuietAsync();
        app.Settle();
        var heard = ears.Speech.Since(mark.Requests);
        Assert.True(heard.SequenceEqual(expected), $"After {what} the window was asked to say {DescribeRequests(heard)}, not {DescribeRequests(expected)}.");
        Assert.True(ears.Names.Count == mark.Names, $"After {what} a cursor raised a name change: {ears.Names.Describe()}.");
        return ears.Focus.Since(mark.Focus);
    }

    /// <summary>Requests in words, for a failure's message.</summary>
    private static string DescribeRequests(IEnumerable<SpeechRequest> requests)
    {
        var list = requests.ToList();
        return list.Count == 0
            ? "nothing"
            : string.Join("; ", list.Select(request => $"\"{request.Text}\" ({request.ActivityId}, {request.Processing}{(request.WaitsForFront ? ", held for the front" : string.Empty)}{(request.SaidUntilConsulted ? ", said until consulted" : string.Empty)})"));
    }

    /// <summary>No focus event of <paramref name="focus"/> onto the graph's row: what takes no focus is announced, and the focus stays where it was (one channel, D474 (2)).</summary>
    private static void AssertNoFocusOntoRow(IReadOnlyList<RecordedFocus> focus, string what) =>
        Assert.True(
            !focus.Any(each => each.AutomationId == U.SelectedRowId),
            $"After {what} the focus went onto the graph's row: {string.Join(" | ", focus.Select(DescribeFocusEvent))}.");

    /// <summary>
    /// While the palette is open every focus event goes onto its box, none onto a row of the palette,
    /// which takes none (phase 6's 5.8), nor onto the graph's row (U4's "After step 2").
    /// </summary>
    private static void AssertFocusOnlyOntoPaletteBox(IReadOnlyList<RecordedFocus> focus, string what) =>
        Assert.True(
            focus.All(each => each.AutomationId == U.PaletteBoxId),
            $"After {what} the focus went elsewhere than the palette's box: {string.Join(" | ", focus.Select(DescribeFocusEvent))}.");

    /// <summary>The palette's highlighted entry after <paramref name="what"/>: <paramref name="expected"/>'s label, enabled (no entry U4 meets is disabled), at <paramref name="index"/> when given; the focus on the box.</summary>
    private static void AssertPaletteHighlight(ShellDriver app, U.PaletteMove expected, int? index, string what)
    {
        var palette = app.Palette;
        Assert.True(palette.Highlighted is { } entry && entry.Label == expected.Label && entry.IsEnabled, $"After {what} the palette highlights \"{palette.Highlighted?.Label}\" (enabled {palette.Highlighted?.IsEnabled}), not \"{expected.Label}\", enabled.");
        if (index is { } at)
        {
            Assert.Equal(at, palette.HighlightedIndex);
        }

        Assert.Equal(U.PaletteBoxId, app.FocusedAutomationId());
    }

    /// <summary>The focus on the left panel's row named <paramref name="name"/> (<c>RefItem</c>), outside the graph.</summary>
    private static void AssertFocusOnRefRow(ShellDriver app, string name, string what)
    {
        Assert.True(app.FocusedAutomationId() == U.RefItemId, $"After {what} the focus is on {DescribeFocused(app)}, not a row of the left panel.");
        Assert.Equal(name, ControlAutomationPeer.CreatePeerForElement((Control)app.FocusedElement!).GetName());
        Assert.Equal(GraphFocus.Elsewhere, app.GraphFocusNow());
    }

    private static string DescribeFocused(ShellDriver app) => DescribeElement(app.FocusedElement);

    private static string DescribeElement(IInputElement? element) => element switch
    {
        null => "nothing",
        Control control => $"{control.GetType().Name} {AutomationProperties.GetAutomationId(control) ?? control.Name ?? "(no id)"} \"{AutomationProperties.GetName(control)}\"",
        _ => element.GetType().Name,
    };

    /// <summary>The counts of what <see cref="Ears"/> holds at a moment: a mark before an input.</summary>
    private readonly record struct Mark(int Requests, int Focus, int Names);

    /// <summary>
    /// Method 4's window backend: passes each request on to the recorder that <see cref="Ears"/> reads, and keeps with the
    /// n-th the time it came, on <see cref="Clock"/>, and the open palette's typed text at that moment (null with no palette
    /// open, or before <see cref="App"/> is set), so that the typing's checks can tell which letter's change of the box's
    /// text came last before a request (<see cref="LetterBefore"/>). A request is passed on in its turn's job, after the tick
    /// that asked it and before the next input, so the text is the one the pause ran from.
    /// </summary>
    private sealed class SpeechStamps(RecordingSpeech recorder) : ISpeechBackend
    {
        private readonly List<(TimeSpan At, string? Typed)> _stamps = [];

        public Stopwatch Clock { get; } = Stopwatch.StartNew();

        public ShellDriver? App { get; set; }

        public bool IsBroken => recorder.IsBroken;

        public bool IsWaitingForClient => recorder.IsWaitingForClient;

        /// <summary>The recorder's own (D487).</summary>
        public event Action? FrontGained
        {
            add => recorder.FrontGained += value;
            remove => recorder.FrontGained -= value;
        }

        /// <summary>The time and the typed text of the recorder's request at <paramref name="index"/>.</summary>
        public (TimeSpan At, string? Typed) Of(int index) => _stamps[index];

        public SpeechOutcome Announce(SpeechRequest request)
        {
            var stamp = (Clock.Elapsed, App?.Session.Shell.OpenPalette?.Query);
            var outcome = recorder.Announce(request);
            _stamps.Add(stamp);
            return outcome;
        }

        public void CameToFront() => recorder.CameToFront();

        public void TryAgain() => recorder.TryAgain();

        public void Withdraw(IReadOnlyList<string> activityIds) => recorder.Withdraw(activityIds);

        public void Dispose() => recorder.Dispose();
    }

    /// <summary>
    /// What a client of method 4's window is told (design 15.4.8): the window's announcements (the
    /// <see cref="RecordingSpeech"/> given at the start), its focus events (<see cref="FocusEventRecorder"/>)
    /// with the number of announcements heard before each, so that a check can tell a request's order
    /// against a focus event, and both row cursors' name changes. Dispose it to stop.
    /// </summary>
    private sealed class Ears : IDisposable
    {
        private readonly WindowBaseAutomationPeer _window;
        private readonly List<int> _requestsBefore = [];

        public Ears(ShellDriver app, RecordingSpeech speech)
        {
            Speech = speech;
            Focus = app.RecordFocusEvents();

            // After the recorder's own handler, which runs first, so that its count holds the event.
            _window = (WindowBaseAutomationPeer)ControlAutomationPeer.CreatePeerForElement(app.Window);
            _window.FocusChanged += OnFocusChanged;
            Names = new CursorNames(app.GraphControl());
        }

        public RecordingSpeech Speech { get; }

        public FocusEventRecorder Focus { get; }

        public CursorNames Names { get; }

        public Mark Mark() => new(Speech.Count, Focus.Count, Names.Count);

        /// <summary>How many requests had come when the focus event at <paramref name="index"/> (of <see cref="FocusEventRecorder.Events"/>) came.</summary>
        public int RequestsBefore(int index) => _requestsBefore[index];

        public void Dispose()
        {
            _window.FocusChanged -= OnFocusChanged;
            Names.Dispose();
            Focus.Dispose();
        }

        private void OnFocusChanged(object? sender, EventArgs e)
        {
            while (_requestsBefore.Count < Focus.Count)
            {
                _requestsBefore.Add(Speech.Count);
            }
        }
    }
}
