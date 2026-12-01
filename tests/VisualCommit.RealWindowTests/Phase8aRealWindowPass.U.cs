// Part U's launch of the 8a pass (docs/test-reports/phase-8a.md, U1, U3 and "The real window (part U)";
// docs/phase-8a-design.md 1.12, 9.3, 12.3.4 launch 13, 12.3.5, 15.4.6, 15.4.7; D411, D435, D445, D474 (1), D479, D481):
// the graph's row as a screen reader meets it on a stopped merge, by UI Automation's focus events onto the row's list
// item, the two row cursors by turns, and the fixed names of the resolver, the activity log, the splitters, the search
// bar and a stage row's buttons, each read through UI Automation with its key. The row's events are recorded by the cold
// listener's recorder (RealApp.ColdListener), used warm here: the launch searches the window and reads below the graph,
// and its rows part does not depend on coldness, which Phase8aColdListener holds; the class keeps its name for this use,
// since renaming it would touch every line of the listener's. No capture: part U's real-window steps have no twin.
// Nothing is pressed that leaves the app; the resolver is closed by its own button, since Esc in its result closes
// nothing.
using System.Drawing;
using System.Globalization;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.WindowsAPI;
using VisualCommit.Testing;
using Xunit;
using Xunit.Sdk;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;
using GraphFocus = VisualCommit.Testing.Headless.GraphFocus;

namespace VisualCommit.RealWindowTests;

public partial class Phase8aRealWindowPass
{
    /// <summary>The lanes of the stopped merge's graph (GC-M): its Message column starts at x 486.</summary>
    private const int ConflictsLanes = VisualCommit.VisualTests.Phase4.Phase4Expectations.PartC2.ConflictsLanes;

    /// <summary>How far, in logical pixels, the exposed row's height may lie from a display row's (<c>WindowLayout.RowHeight</c>).</summary>
    private const double RowHeightTolerance = 1;

    /// <summary>
    /// Launch 13's failure, and run.txt's line, when the app's window is not the foreground window before the click on
    /// "Ours edits", even after a click on its title bar: a click that activates the window gives two focus events (design
    /// 15.2.9), so the click is not made.
    /// </summary>
    private const string RowClickNotInFront = "The app's window is not the foreground window, even after a click on its title bar: a click on \"Ours edits\" would activate the window, which gives two focus events (design 15.2.9), so it is not made.";

    /// <summary>How long launch 13 listens on after the focus event it waited for, for any event that follows it (the cold listener's quiet half second).</summary>
    private static readonly TimeSpan RowQuiet = TimeSpan.FromMilliseconds(500);

    /// <summary>How often launch 13 looks at what the listener's reader has read.</summary>
    private static readonly TimeSpan RowLookInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>The words of every row the rows part lands on (<c>U.MergeMoves</c>' rows): any of them on a second channel, or carried by another event, fails a step.</summary>
    private static readonly string[] MergeRowWords = [U.ConflictWorkingRow.Name, U.OursEdits.Name, U.KindsEdits.Name];

    /// <summary>
    /// Launch 13 (design 12.3.4, 15.4.6; method 2 of part U, <c>Check_U1_U3_stopped_merge_rows_and_resolver</c>, is the
    /// scripted counterpart of its rows and its resolver; no twin), one tab on a copy of the stopped merge
    /// (<c>Scenarios.ConflictsStoppedAsync(ConflictsStop.Merge)</c>) with <c>u-untracked.txt</c> written into its work
    /// tree before the start, dark, 1100×700, no capture:
    /// <list type="number">
    /// <item>The graph's rows below the merge's banner. The listener started (<see cref="RealApp.ListenCold"/>, the cold
    /// listener's recorder, which replaces the recording of the row's Name and LiveRegionChanged events), the window in
    /// front (a click that activates it gives two focus events, design 15.2.9). A real click on display row 1, "Ours
    /// edits": the focus in the graph on the row (<see cref="RealApp.WaitForGraphFocus"/>, <see cref="GraphFocus.Row"/>);
    /// exactly one focus event from the app since the click, onto <c>GraphSelectedRow</c> with "Ours edits"'s words,
    /// selected, its live setting Off, none onto <c>GraphRows</c> and none with the entry row's words (D479, D481); then
    /// <c>GraphRows</c>' children read once: exactly one, <c>GraphSelectedRow</c>, UI Automation's focused element (by
    /// runtime id), its name and help text "Ours edits"'s, its live setting Off.</item>
    /// <item>Real Up, then Down twice (<c>U.MergeMoves</c>), one at a time: after each, within <c>U.EventWait</c>, one
    /// channel, exactly one focus event onto <c>GraphSelectedRow</c>, a ListItem of class <c>CommitGraphRow</c>, selected,
    /// its live setting Off, with the row's words, and no live region's event or notification with a row's words
    /// (<see cref="ColdHearing.OneChannelProblems"/>); then the graph's one child named and hinted as method 2's table has
    /// it, a ListItem, <c>GraphRows</c>' Selection pattern that one element, its height a display row's ±1 inside
    /// <c>GraphRowsBounds()</c>, and UI Automation's focused element that child, <c>GraphSelectedRow</c>, of the move's
    /// focus event's runtime id (ruling 35 as D474 (1) changes it: the focus on the row, no longer the list). The click's
    /// focus event and the three moves' come from the two runtime ids by turns (<see cref="ColdHearing.TurnsProblems"/>).
    /// Each step's events in run.txt in the cold listener's words.</item>
    /// <item>The names (1.12), each read through UI Automation, noted with its <c>AcceleratorKey</c> and compared with U3's
    /// table: the resolver's five (a real click on display row 0, a real double-click on <c>notes.txt</c>, then a real
    /// click on <c>ResolverCloseButton</c> and a wait until the resolver has closed, after which, listened to for the
    /// whole of <c>U.EventWait</c>, exactly one focus event from the app onto <c>GraphSelectedRow</c> with "Working changes,
    /// 1 conflict", one channel (selected, its live setting Off, nothing else spoken with a row's words), none onto
    /// <c>GraphRows</c>, and UI Automation's focused element that row after it: the focus given back to the graph area
    /// lands on the row and rests there; when not exactly one such event came, UI Automation's focused element after the
    /// listen is noted in run.txt, its id, control type, name and runtime id, where "none" or "not readable" may mean either
    /// that the focus was not placed or that the read failed on a route broken elsewhere); a real Ctrl+J,
    /// the activity log's two and the three splitters; a real Ctrl+F, the search bar's three, a real Esc; the real pointer
    /// onto <c>u-untracked.txt</c>'s row, its Stage and Discard (each the one on that row, D425), a real click on its Stage,
    /// the real pointer onto its staged row, its Unstage.</item>
    /// </list>
    /// Every problem is noted in run.txt as it is found and asserted after the app has closed by its window, exit code 0,
    /// so that run.txt holds every move and every name.
    /// </summary>
    [Fact]
    public async Task Check_U_graph_row_and_names()
    {
        using var notes = NoteLaunch(nameof(Check_U_graph_row_and_names));
        AssertDesktopReady();
        using var repo = await Scenarios.ConflictsStoppedAsync(Scenarios.ConflictsStop.Merge);
        repo.WriteFile(U.GraphRowLaunch.File, U.GraphRowLaunch.FileContent);
        var name = NameOf(repo);
        var before = await StatusAsync(repo);
        Note($"git status --porcelain before the start: {before}");
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), name);
        app.WaitFor(
            () => app.BannerBounds() is not null && app.ShownElements(U.GraphRowsId).Count == 1,
            "the graph's rows below the merge's banner",
            LoadTimeout);
        Note($"the merge's banner at {app.BannerBounds()}; the graph's rows at {app.GraphRowsBounds()}");
        List<string> problems = [];

        // The row (design 15.4.6): the listener first, then the window in front, so that the click is no activation;
        // a real click on display row 1, "Ours edits", the click from outside the graph; then Up, Down, Down.
        using (var ears = Listening(app, "the rows"))
        {
            if (EnsureForegroundBeforeFirstKey(app, (foreground, _) => foreground, "the app's window the foreground window", RowClickNotInFront, "before the click on Ours edits"))
            {
                WaitForQuiet(app, ears, "after the click on the title bar");
            }

            Note($"before the click on Ours edits: UI Automation's focused element {app.FocusedInWords()}");
            var start = ears.Now;
            var ours = app.GraphRowPoint(U.OursEdits.DisplayRow, ConflictsLanes);
            app.ClickAt(ours.X, ours.Y);
            try
            {
                app.WaitForGraphFocus("the clicked row", StepTimeout, GraphFocus.Row);
                Note($"the click on Ours edits: {app.DescribeGraphFocus()}");
            }
            catch (TimeoutException ex)
            {
                // Noted and judged with the rest, so that run.txt still gets the click's events and the moves.
                AddNoted(problems, [$"the click on Ours edits: {ex.Message}"]);
            }

            app.WaitFor(() => app.NamesOnScreen("DetailsSubject").Contains(U.OursEdits.Subject), $"the details of \"{U.OursEdits.Subject}\"", StepTimeout);
            var click = Heard(app, ears, "the click on Ours edits", start, start, U.OursEdits.Name);
            var clicked = AddNoted(problems, RowFocusProblems("the click on Ours edits", click, U.OursEdits.Name, isClick: true));
            AddNoted(problems, ExposedRowProblems(app, "the click on Ours edits", U.OursEdits, U.OursEdits.Hint, clicked));

            var from = click.End;
            foreach (var (move, index) in U.MergeMoves.Select((move, index) => (move, index)))
            {
                // Labelled by its place, so that the two Downs are told apart in run.txt and in a failure's message. The last
                // move, which no step follows, is listened to for the whole of U.EventWait after its key.
                var label = string.Create(CultureInfo.InvariantCulture, $"move {index + 1} of {U.MergeMoves.Count}, {move.Key}");
                var last = index == U.MergeMoves.Count - 1;
                var key = ears.Now;
                Keys(app, KeyOf(move.Key));
                var heard = Heard(app, ears, label, from, key, move.Row.Name, listenUntil: last ? key + U.EventWait : null);
                from = heard.End;
                var focus = AddNoted(problems, RowFocusProblems(label, heard, move.Row.Name, isClick: false));
                AddNoted(problems, ExposedRowProblems(app, label, move.Row, move.Hint, focus));
            }

            List<ColdEvent> walk = [.. ears.Since(start).Where(heard => heard.At < from)];
            NoteCounts("the click and the three moves", walk);
            AddNoted(problems, ColdHearing.TurnsProblems("the click and the three moves", walk));
        }

        // The resolver's five: the working-changes row by a real click, notes.txt by a real double-click
        // (phase 4's way), the resolver closed by its own button; the focus given back to the graph area lands on the row.
        var working = app.GraphRowPoint(0, ConflictsLanes);
        app.ClickAt(working.X, working.Y);
        _ = app.StageFileRow(U.UnstagedListId, U.Notes, StepTimeout);
        _ = app.StageFileRow(U.UnstagedListId, U.Untracked, StepTimeout);
        app.MoveToNeutral();
        var conflicted = app.StageFileRow(U.UnstagedListId, U.Notes, StepTimeout);
        AssertNeverPressed(conflicted);
        app.DoubleClickWithMouse(conflicted);
        app.WaitForResolver(U.Notes, StepTimeout);
        foreach (var id in U.ResolverIds)
        {
            AddNoted(problems, ReadFixedName(app, id), noted: true);
        }

        using (var ears = Listening(app, "the resolver's close"))
        {
            var start = ears.Now;
            Press(app, ShownOne(app, "ResolverCloseButton"));
            app.WaitForResolverClosed(StepTimeout);
            var closed = ears.Now;
            Note(string.Create(CultureInfo.InvariantCulture, $"the resolver closed by a real click on ResolverCloseButton, seen {(closed - start).TotalMilliseconds:0} ms after the click"));
            var back = Heard(app, ears, "the resolver's close", start, start, U.ConflictWorkingRow.Name, limitFrom: closed, listenUntil: closed + U.EventWait);
            AddNoted(problems, FocusBackProblems("the resolver's close", back, closed, U.ConflictWorkingRow.Name));

            // The one channel of the focus given back (selected, its live setting Off, its class, nothing else spoken with a
            // row's words, no live region), and the focus resting there: UI Automation's focused element that focus event's
            // row (launch 13 is warm, so these reads are allowed).
            var expected = new ColdExpectation(U.ConflictWorkingRow.Name, ColdHeard.Focus);
            AddNoted(problems, [.. ColdHearing.OneChannelProblems("the resolver's close", back.Events, expected, MergeRowWords)]);
            if (ColdHearing.ChannelEvents(back.Events, expected) is [var given])
            {
                var (focusedId, focusedRuntime) = app.FocusedIdAndRuntimeId();
                Note($"the resolver's close: UI Automation's focused element after it {focusedId ?? "none"} of runtime id {focusedRuntime ?? "none"}; the focus event's runtime id {given.RuntimeId}");
                if (focusedId != U.SelectedRowId || focusedRuntime != given.RuntimeId)
                {
                    AddNoted(problems, [$"the resolver's close: UI Automation's focused element is {focusedId ?? "nothing"} of runtime id {focusedRuntime ?? "none"} after it, not {U.SelectedRowId} of the focus event's runtime id {given.RuntimeId}: the focus did not rest on the row it was given back to."]);
                }
            }
            else
            {
                // Not exactly one focus event onto the row (none, or more): where UI Automation's focus rests after the listen
                // (2026-11-30's run had none). The row named tells a focus placed but not told of; "none" or "not readable" may
                // mean either that the focus was not placed or that the read failed on a route broken elsewhere (inferred: UI
                // Automation's GetFocusedElement may ask the element for its fragment root, by the same route as the event). A
                // note only: the one-channel rule above has judged the step.
                var (focusedId, focusedRuntime) = app.FocusedIdAndRuntimeId();
                Note($"the resolver's close: not exactly one focus event onto {U.SelectedRowId} with \"{U.ConflictWorkingRow.Name}\"; UI Automation's focused element after the listen {app.FocusedInWords()}, its id {focusedId ?? "none"}, its runtime id {focusedRuntime ?? "none"} (\"none\" or \"not readable\": the focus not placed, or the read failed on a route broken elsewhere)");
            }
        }

        // A real Ctrl+J: the activity log's two and the three splitters.
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_J);
        app.WaitForActivityLog(shown: true, StepTimeout);
        app.WaitFor(() => U.LogAndSplitterIds.All(id => app.ShownElements(id).Count == 1), "the activity log's buttons and the three splitters on screen", StepTimeout);
        foreach (var id in U.LogAndSplitterIds)
        {
            AddNoted(problems, ReadFixedName(app, id), noted: true);
        }

        // A real Ctrl+F: the search bar's three; a real Esc in its box.
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F);
        app.WaitFor(
            () => app.IsSearchBarShown && app.HasFocusOnScreen("SearchBox") && U.SearchIds.All(id => app.ShownElements(id).Count == 1),
            "the search bar with its box focused and its three buttons",
            StepTimeout);
        foreach (var id in U.SearchIds)
        {
            AddNoted(problems, ReadFixedName(app, id), noted: true);
        }

        Keys(app, VirtualKeyShort.ESCAPE);
        app.WaitFor(() => !app.IsSearchBarShown, "the search bar to close", StepTimeout);

        // The untracked row hovered: its Stage and Discard, each the one on that row (D425); Stage by a
        // real click; the staged row hovered: its Unstage.
        var (stage, discard, unstage) = (U.LaunchRowNames[0], U.LaunchRowNames[1], U.LaunchRowNames[2]);
        app.SetPointerOn(app.StageFileRow(stage.List, stage.Row, StepTimeout));
        var stageButton = RowButton(app, stage.List, stage.Row, stage.Id);
        AddNoted(problems, ReadRowName(app, stageButton, stage), noted: true);
        AddNoted(problems, ReadRowName(app, RowButton(app, discard.List, discard.Row, discard.Id), discard), noted: true);
        Press(app, stageButton);
        app.SetPointerOn(app.StageFileRow(unstage.List, unstage.Row, StepTimeout));
        AddNoted(problems, ReadRowName(app, RowButton(app, unstage.List, unstage.Row, unstage.Id), unstage), noted: true);

        Note($"git status --porcelain at the end: {await StatusAsync(repo)}");
        Assert.Equal(0, CloseNoted(app));
        Assert.True(problems.Count == 0, string.Join('\n', problems));
    }

    // ---- Part U's steps ----

    /// <summary>The real key of a move of <c>U.MergeMoves</c>: <c>Up</c> or <c>Down</c>.</summary>
    private static VirtualKeyShort KeyOf(string key) => key switch
    {
        "Up" => VirtualKeyShort.UP,
        "Down" => VirtualKeyShort.DOWN,
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Launch 13 moves by Up and Down alone."),
    };

    /// <summary>
    /// Starts the listener on the app (<see cref="RealApp.ListenCold"/>, with the app's own UI Automation, everything
    /// registered at once), the cold listener's recorder used warm (design 15.4.6), and notes what it registered. Dispose
    /// it before the app closes.
    /// </summary>
    private RealApp.ColdListener Listening(RealApp app, string what)
    {
        var ears = app.ListenCold();
        foreach (var registered in ears.Registered)
        {
            Note($"{what}: the listener registered {registered}");
        }

        return ears;
    }

    /// <summary>
    /// After the guard's click on the title bar, which activates the window (two focus events, design 15.2.9): waits until
    /// the listener has read no new event for <see cref="RowQuiet"/>, at most <c>U.EventWait</c>, so that the activation's
    /// events come before the click's mark. A time-out is noted, not failed: the click's step then counts what came, and
    /// says so.
    /// </summary>
    private void WaitForQuiet(RealApp app, RealApp.ColdListener ears, string what)
    {
        var count = ears.Drain().Count;
        var changed = ears.Now;
        try
        {
            app.WaitFor(
                () =>
                {
                    var now = ears.Drain().Count;
                    if (now != count)
                    {
                        (count, changed) = (now, ears.Now);
                    }

                    return ears.Now - changed >= RowQuiet;
                },
                $"{what}: no event for {RowQuiet.TotalSeconds:0.0} s",
                U.EventWait);
            Note(string.Create(CultureInfo.InvariantCulture, $"{what}: quiet, {count} events heard so far"));
        }
        catch (TimeoutException ex)
        {
            Note($"{what}: {ex.Message} The click's events are counted from the click on all the same.");
        }
    }

    /// <summary>
    /// One step's events, as the listener's reader read them: it looks every <see cref="RowLookInterval"/> until a focus
    /// event onto the row with <paramref name="words"/> is among the events since <paramref name="from"/> (the end of the
    /// step before, so that no event falls between two steps), at most <c>U.EventWait</c> from <paramref name="limitFrom"/>
    /// (the key's time, <paramref name="key"/>, when not given), then listens on for <see cref="RowQuiet"/>, or until
    /// <paramref name="listenUntil"/> when that is later (a step no other step follows, so that its whole <c>U.EventWait</c>
    /// is listened to); the step's events are those from <paramref name="from"/> to then. Notes in run.txt when launch 13's
    /// look first saw the awaited event (each event's own times are on its line), every event in
    /// <see cref="ColdHearing.Describe"/>'s words (its time after the key, <c>[COUNTED]</c> when it speaks the words), their
    /// counts, and what came before the step's end and the reader could not read within its catch-up
    /// (<see cref="RealApp.ColdListener.CatchUpBefore"/>), which fails the step (<see cref="RowFocusProblems"/>,
    /// <see cref="FocusBackProblems"/>). Fails the method when the app exits meanwhile.
    /// </summary>
    private RowHeard Heard(RealApp app, RealApp.ColdListener ears, string label, TimeSpan from, TimeSpan key, string words, TimeSpan? limitFrom = null, TimeSpan? listenUntil = null)
    {
        var expected = new ColdExpectation(words, ColdHeard.Focus);
        var waitFrom = limitFrom ?? key;
        TimeSpan? readAfter = null;
        while (true)
        {
            if (ColdHearing.ChannelEvents(ears.Since(from), expected).Count > 0)
            {
                readAfter = ears.Now - key;
                break;
            }

            if (app.HasExited)
            {
                var exited = $"{label}: the app exited while launch 13 listened.";
                Note(exited);
                throw new XunitException(exited);
            }

            if (ears.Now - waitFrom >= U.EventWait)
            {
                break;
            }

            Thread.Sleep(RowLookInterval);
        }

        var quietUntil = ears.Now + RowQuiet;
        if (listenUntil is { } until && until > quietUntil)
        {
            quietUntil = until;
        }

        while (ears.Now < quietUntil)
        {
            Thread.Sleep(RowLookInterval);
        }

        // Only what came before the step's end and is not read yet is missing from it; what comes later is the next step's.
        // The reader caught up to the end first, and the count after the taking kept only when larger, so that an event read
        // between the taking and the count is in one of the two (RealApp.ColdListener.CatchUpBefore).
        var end = ears.Now;
        var caughtUp = ears.CatchUpBefore(end);
        List<ColdEvent> events = [.. ears.Since(from).Where(heard => heard.At < end)];
        var unread = Math.Max(caughtUp, ears.UnreadBefore(end));
        Note(readAfter is { } after
            ? string.Create(CultureInfo.InvariantCulture, $"{label}: a focus event onto {U.SelectedRowId} with \"{words}\" seen by launch 13 {after.TotalMilliseconds:0} ms after the key (the event's own times are on its line); {events.Count} event(s) in the step")
            : string.Create(CultureInfo.InvariantCulture, $"{label}: no focus event onto {U.SelectedRowId} with \"{words}\" seen by launch 13 within {U.EventWait.TotalSeconds:0} s; {events.Count} event(s) in the step"));
        foreach (var heard in events)
        {
            Note($"{label}: {ColdHearing.Describe(heard, key, ColdHearing.Counts(heard, words))}");
        }

        NoteCounts(label, events);
        if (unread > 0)
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: {unread} event(s) that came before the step's end were not read when the step ended, after the listener's catch-up of a second (a sender that does not answer, or the reader's backlog; see the event lines' read-at times); the step fails"));
        }

        return new RowHeard(events, key, end, unread);
    }

    /// <summary>run.txt's line of a step's counts: (F), (N) and (L) by the cold listener's rules, the app's focus events by their sender's id, and other processes' events.</summary>
    private void NoteCounts(string label, IReadOnlyList<ColdEvent> events)
    {
        var spoken = events.GroupBy(ColdHearing.Speaks).Where(group => group.Key != ColdHeard.None)
            .Select(group => string.Create(CultureInfo.InvariantCulture, $"({ColdHearing.Letter(group.Key)}) {group.Count()}"));
        var focus = events.Where(heard => heard.Kind == ColdEventKind.Focus && heard.FromApp)
            .GroupBy(heard => string.IsNullOrEmpty(heard.AutomationId) ? "(no id)" : heard.AutomationId)
            .Select(group => string.Create(CultureInfo.InvariantCulture, $"{group.Key} {group.Count()}"));
        var others = events.Count(heard => !heard.FromApp);
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"{label}: counted {string.Join(", ", spoken.DefaultIfEmpty("nothing"))}; the app's focus events onto {string.Join(", ", focus.DefaultIfEmpty("nothing"))}; {others} event(s) of other processes or of none read"));
    }

    /// <summary>
    /// The row's focus event of one step (the click's or a move's), judged: the one-channel rule
    /// (<see cref="ColdHearing.OneChannelProblems"/>: exactly one focus event onto <c>GraphSelectedRow</c>, a ListItem of
    /// class <c>CommitGraphRow</c> from the app, with <paramref name="words"/>, selected, its raw live setting Off; no other
    /// focus event onto <c>GraphSelectedRow</c>; no other event a screen reader speaks with any row's words; no live
    /// region's event from the app); no focus event onto <c>GraphRows</c> itself (R1, D481); for the click, exactly one
    /// focus event from the app in all (D479: from outside the graph the row takes the focus in one change); for a move, the
    /// one within <c>U.EventWait</c> of the key. Returns the problems and the one focus event, null when the step had not
    /// exactly one.
    /// </summary>
    private static (List<string> Problems, ColdEvent? Focus) RowFocusProblems(string label, RowHeard heard, string words, bool isClick)
    {
        var expected = new ColdExpectation(words, ColdHeard.Focus);
        List<string> problems = [.. ColdHearing.OneChannelProblems(label, heard.Events, expected, MergeRowWords)];
        var channel = ColdHearing.ChannelEvents(heard.Events, expected);
        var focus = channel is [var one] ? one : null;
        var fromApp = heard.Events.Where(item => item.Kind == ColdEventKind.Focus && item.FromApp).ToList();
        var ontoList = fromApp.Where(item => item.AutomationId == U.GraphRowsId).ToList();

        // A second focus event onto the row, and the row's class, are the one-channel rule's (ColdHearing.OneChannelProblems).
        if (isClick && fromApp.Count != 1)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {fromApp.Count} focus events from the app since the click, not exactly one, onto {U.SelectedRowId} (a click from outside the graph gives the row the focus in one change, D479): {Briefs(fromApp)}."));
        }

        if (ontoList.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {ontoList.Count} focus event(s) onto {U.GraphRowsId} itself: while the graph has a row the focus rests on the row's list item, never on the list (R1, D481): {Briefs(ontoList)}."));
        }

        if (focus is not null)
        {
            if (!isClick && focus.At - heard.Key > U.EventWait)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: the focus event onto {U.SelectedRowId} \"{focus.Name}\" came {(focus.At - heard.Key).TotalMilliseconds:0} ms after the key, later than {U.EventWait.TotalSeconds:0} s."));
            }
        }

        if (heard.Unread > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {heard.Unread} event(s) came before the step's end that the listener's reader had not read within its catch-up when the step ended (a sender that does not answer, or the reader's backlog), so the step's events cannot be vouched for."));
        }

        return (problems, focus);
    }

    /// <summary>
    /// The focus given back after the resolver's close (the walk-through's step 19; design 15.4.6), beside the one-channel
    /// rule over the same events (<see cref="ColdHearing.OneChannelProblems"/>, which judges that exactly one focus event from
    /// the app onto <c>GraphSelectedRow</c> carries <paramref name="words"/> and none other comes onto it): that one at most
    /// <c>U.EventWait</c> after the resolver was seen closed (<paramref name="closed"/>), and none onto <c>GraphRows</c>: the
    /// focus given back to the graph area lands on the row (A4).
    /// </summary>
    private static List<string> FocusBackProblems(string label, RowHeard heard, TimeSpan closed, string words)
    {
        List<string> problems = [];
        var fromApp = heard.Events.Where(item => item.Kind == ColdEventKind.Focus && item.FromApp).ToList();
        var ontoRow = fromApp.Where(item => item.AutomationId == U.SelectedRowId).ToList();
        var ontoList = fromApp.Where(item => item.AutomationId == U.GraphRowsId).ToList();

        // A missing or a second focus event onto the row is the one-channel rule's (its rules 1 to 3), called after this.
        if (ontoRow is [var row] && ColdHearing.WordsEqual(row.Name, words) && row.At - closed > U.EventWait)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: the focus event onto {U.SelectedRowId} \"{row.Name}\" came {(row.At - closed).TotalMilliseconds:0} ms after the resolver was seen closed, later than {U.EventWait.TotalSeconds:0} s."));
        }

        if (ontoList.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {ontoList.Count} focus event(s) onto {U.GraphRowsId} itself: the focus given back to the graph area lands on the row, never on the list (A4, R1): {Briefs(ontoList)}."));
        }

        if (heard.Unread > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {heard.Unread} event(s) came before the step's end that the listener's reader had not read within its catch-up when the step ended (a sender that does not answer, or the reader's backlog), so the step's events cannot be vouched for."));
        }

        return problems;
    }

    /// <summary>
    /// After a step: <c>GraphRows</c>' children read once (<c>FindAllChildren</c>), exactly one; that child named as
    /// <paramref name="expected"/>'s row within <c>U.EventWait</c>, its help text <paramref name="hint"/>, its id
    /// <c>GraphSelectedRow</c>, a ListItem of class <c>CommitGraphRow</c>, its raw live setting Off; <c>GraphRows</c>'
    /// Selection pattern that one element; its height a display row's ±1 inside <c>GraphRowsBounds()</c>; UI Automation's
    /// focused element <c>GraphSelectedRow</c>, that child by runtime id, and of <paramref name="focus"/>'s runtime id, the
    /// step's focus event (ruling 35 as D474 (1) changes it). Everything read is noted in run.txt first. Every read is a
    /// current one and never throws (<see cref="RealApp.ReadOr{T}"/>): a read that fails is noted as
    /// <see cref="RealApp.NotReadable"/> and fails its check by name, so the method still judges the rest.
    /// </summary>
    private List<string> ExposedRowProblems(RealApp app, string label, U.Row expected, string hint, ColdEvent? focus)
    {
        List<string> problems = [];
        var rows = ShownOne(app, U.GraphRowsId);
        var children = RealApp.ReadOr<AutomationElement[]?>(() => rows.FindAllChildren(), null);
        if (children is not [var row])
        {
            var count = children is null ? RealApp.NotReadable : children.Length.ToString(CultureInfo.InvariantCulture);
            var listed = children is null ? string.Empty : string.Join("; ", children.Select(Describe));
            Note($"{label}: {U.GraphRowsId}' children read: {count}{(listed.Length == 0 ? string.Empty : ": " + listed)}");
            problems.Add($"{label}: {U.GraphRowsId} has {count} children in UI Automation, not exactly one, {U.SelectedRowId} (the active row cursor's peer, R1){(listed.Length == 0 ? string.Empty : ": " + listed)}.");
            return problems;
        }

        if (WaitForRowName(app, row, expected.Name, label) is { } unnamed)
        {
            problems.Add(unnamed);
        }

        var id = ReadText(() => row.Properties.AutomationId.ValueOrDefault);
        var help = ReadText(() => RealApp.HelpTextOf(row));
        var type = ReadText(() => row.Properties.ControlType.ValueOrDefault.ToString());
        var className = ReadText(() => row.Properties.ClassName.ValueOrDefault);
        var runtime = ReadText(() => ColdHearing.Words(row.Properties.RuntimeId.ValueOrDefault));
        var live = app.LiveSettingOf(row);
        var selection = RealApp.ReadOr<AutomationElement[]?>(() => rows.Patterns.Selection.PatternOrDefault?.Selection.ValueOrDefault ?? [], null);
        List<string?> selected = selection is null
            ? [RealApp.NotReadable]
            : [.. selection.Select(element => ReadText(() => element.Properties.AutomationId.ValueOrDefault ?? "(no id)"))];
        var bounds = RealApp.ReadOr<RectangleF?>(() => app.BoundsOf(row), null);
        var graph = app.GraphRowsBounds();
        var (focusedId, focusedRuntime) = app.FocusedIdAndRuntimeId();
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"{label}: {U.GraphRowsId}' one child {Describe(row)}, help text \"{help}\", runtime id {runtime}, live setting {live}; {U.GraphRowsId}' selection [{string.Join(", ", selected)}]; its bounds {bounds?.ToString() ?? RealApp.NotReadable} in the graph's {graph}, display row {expected.DisplayRow}'s centre at y {app.GraphRowCentreY(expected.DisplayRow):0.#}; UI Automation's focused element {focusedId ?? "nothing"} of runtime id {focusedRuntime ?? "none"}, the step's focus event's {focus?.RuntimeId ?? "none (the step had not exactly one)"}"));

        Expect(problems, id == U.SelectedRowId, $"{label}: {U.GraphRowsId}' one child is {id ?? "(no id)"}, not {U.SelectedRowId}.");
        Expect(problems, help == hint, $"{label}: {U.SelectedRowId}'s help text is \"{help}\", not \"{hint}\".");
        Expect(problems, type == ControlType.ListItem.ToString(), $"{label}: {U.SelectedRowId} is a {type}, not a {ControlType.ListItem}.");
        Expect(problems, className == U.SelectedRowClass, $"{label}: {U.SelectedRowId}'s class is {className ?? "none"}, not {U.SelectedRowClass}.");
        Expect(problems, live == "Off", $"{label}: {U.SelectedRowId}'s live setting, read raw, is {live}, not Off: with the app's backend the row's live region is Off, or a client that reached it hears the row twice.");
        Expect(problems, selected is [U.SelectedRowId], $"{label}: {U.GraphRowsId}' Selection pattern holds [{string.Join(", ", selected)}], not [{U.SelectedRowId}].");
        if (bounds is not { } exposed)
        {
            problems.Add($"{label}: the exposed row's bounds could not be read through UI Automation.");
        }
        else
        {
            Expect(
                problems,
                Math.Abs(exposed.Height - WindowLayout.RowHeight) <= RowHeightTolerance,
                string.Create(CultureInfo.InvariantCulture, $"{label}: the exposed row is {exposed.Height:0.##} high, not {WindowLayout.RowHeight} ± {RowHeightTolerance}."));
            Expect(problems, RectangleF.Inflate(graph, 0.5f, 0.5f).Contains(exposed), $"{label}: the exposed row at {exposed} does not lie inside {U.GraphRowsId} at {graph}.");
        }

        Expect(
            problems,
            focusedId == U.SelectedRowId && focusedRuntime == runtime && !string.IsNullOrEmpty(runtime) && runtime != RealApp.NotReadable,
            $"{label}: UI Automation's focused element is {focusedId ?? "nothing"} of runtime id {focusedRuntime ?? "none"}, not {U.GraphRowsId}' one child, {U.SelectedRowId} of runtime id {runtime} (R1; ruling 35 as D474 (1) changes it: the focus on the row).");
        if (focus is not null)
        {
            Expect(problems, focusedRuntime == focus.RuntimeId, $"{label}: UI Automation's focused element has the runtime id {focusedRuntime ?? "none"}, not {focus.RuntimeId}, the step's focus event's.");
        }

        return problems;
    }

    /// <summary>Adds <paramref name="problem"/> when <paramref name="holds"/> is false.</summary>
    private static void Expect(List<string> problems, bool holds, string problem)
    {
        if (!holds)
        {
            problems.Add(problem);
        }
    }

    /// <summary>
    /// Waits, at most <c>U.EventWait</c>, until <paramref name="row"/>'s name is <paramref name="expected"/>; a read that
    /// fails (<see cref="RealApp.ReadOr{T}"/>) counts as not yet and the wait looks again. Null when it came; else the
    /// problem, which quotes the name read last.
    /// </summary>
    private static string? WaitForRowName(RealApp app, AutomationElement row, string expected, string when)
    {
        var seen = string.Empty;
        try
        {
            app.WaitFor(() => (seen = ReadText(() => row.Properties.Name.ValueOrDefault) ?? string.Empty) == expected, $"{when}: {U.SelectedRowId} named \"{expected}\"", U.EventWait);
            return null;
        }
        catch (TimeoutException ex)
        {
            return $"{ex.Message} It is named \"{seen}\".";
        }
    }

    /// <summary>Adds <paramref name="found"/> to <paramref name="problems"/>, each written to run.txt as a <c>problem:</c> line unless <paramref name="noted"/> says run.txt has it already.</summary>
    private void AddNoted(List<string> problems, IEnumerable<string> found, bool noted = false)
    {
        foreach (var problem in found)
        {
            if (!noted)
            {
                Note($"problem: {problem}");
            }

            problems.Add(problem);
        }
    }

    /// <summary>As <see cref="AddNoted(List{string}, IEnumerable{string}, bool)"/> for a step's problems and its one focus event, which it returns.</summary>
    private ColdEvent? AddNoted(List<string> problems, (List<string> Problems, ColdEvent? Focus) step)
    {
        AddNoted(problems, step.Problems);
        return step.Focus;
    }

    /// <summary>Events in the cold listener's brief words, for a problem: each by <see cref="ColdHearing.Brief"/>, <c>none</c> for none.</summary>
    private static string Briefs(IReadOnlyCollection<ColdEvent> events) =>
        events.Count == 0 ? "none" : string.Join("; ", events.Select(ColdHearing.Brief));

    /// <summary>An element in words for run.txt: its id, control type, class and name, each <see cref="RealApp.NotReadable"/> where its read fails.</summary>
    private static string Describe(AutomationElement element) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{ReadText(() => element.Properties.AutomationId.ValueOrDefault) ?? "(no id)"} ({ReadText(() => element.Properties.ControlType.ValueOrDefault.ToString())}, class {ReadText(() => element.Properties.ClassName.ValueOrDefault) ?? "none"}) \"{ReadText(() => element.Properties.Name.ValueOrDefault)}\"");

    /// <summary>A text read through UI Automation that never throws (<see cref="RealApp.ReadOr{T}"/>): <see cref="RealApp.NotReadable"/> when the read fails.</summary>
    private static string? ReadText(Func<string?> read) => RealApp.ReadOr(read, RealApp.NotReadable);

    /// <summary>
    /// The one control <paramref name="id"/> on screen, read through UI Automation: its name and its
    /// <c>AcceleratorKey</c> noted in run.txt beside U3's table's; returns a problem when the name is not
    /// the table's (the key is noted, as the report asks, not asserted). A read that fails gives
    /// <see cref="RealApp.NotReadable"/>, and so a problem, never an exception.
    /// </summary>
    private IEnumerable<string> ReadFixedName(RealApp app, string id)
    {
        var expected = U.FixedNames.Single(named => named.Id == id);
        var control = ShownOne(app, id);
        var name = ReadText(() => control.Name);
        var key = ReadText(() => RealApp.AcceleratorKeyOf(control));
        Note($"{id}: name \"{name}\", AcceleratorKey \"{key}\" (U3's table: \"{expected.Name}\", key {Quoted(expected.Key)})");
        return name == expected.Name ? [] : [$"{id} is named \"{name}\", not \"{expected.Name}\"."];
    }

    /// <summary>
    /// A row's button found on its row (<see cref="RowButton"/>), read through UI Automation as
    /// <see cref="ReadFixedName"/> reads a fixed name, never found by it: its name and key noted, a problem
    /// when the name is not U3's.
    /// </summary>
    private IEnumerable<string> ReadRowName(RealApp app, AutomationElement button, U.RowNamed expected)
    {
        var name = ReadText(() => button.Name);
        var key = ReadText(() => RealApp.AcceleratorKeyOf(button));
        Note($"{expected.Row}'s {expected.Id} in {expected.List}: name \"{name}\", AcceleratorKey \"{key}\" (U3's table: \"{expected.Name}\", no key)");
        return name == expected.Name ? [] : [$"{expected.Row}'s {expected.Id} in {expected.List} is named \"{name}\", not \"{expected.Name}\"."];
    }

    /// <summary><c>git status --porcelain</c> of the copy, without the optional locks, its lines joined by <c> | </c>.</summary>
    private static async Task<string> StatusAsync(TempRepo repo) =>
        string.Join(" | ", (await repo.GitAsync("--no-optional-locks", "status", "--porcelain", "--untracked-files=all")).StandardOutput
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.TrimEnd('\r')));

    /// <summary>
    /// One step's events as launch 13 heard them (<see cref="Heard"/>): in the order the listener's reader read them, the
    /// key's time (the click's, or the move's), the end of the step's listen, which the next step's events start from, and
    /// how many events had arrived unread when it ended.
    /// </summary>
    private sealed record RowHeard(IReadOnlyList<ColdEvent> Events, TimeSpan Key, TimeSpan End, int Unread);
}
