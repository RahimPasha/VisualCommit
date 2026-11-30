// The cold listener (the step before D474, 2026-11-29; D:/Projects/Personal/phase8-work/gate/narrator/found-prove.md
// sections 0 to 2): three real-window launches that listen to the app as a screen reader that never reads below what UI
// Automation hands it, which is how the owner's Narrator met the graph on 2026-11-29 and heard none of its rows. Each
// fact is a fresh process, since a node the bridge once made lives as long as the app: Cold_rows (part U's Narrator
// walk-through, steps 2 to 8), Cold_status_bar (step 14's fetch) and Cold_row_elsewhere (step 15's search, the graph
// never focused). Each cold part is followed in the same process by a warm control, which reads the element on purpose
// and moves it once more: on 750eb33's code the cold parts must fail and the controls pass, which is the listener's proof
// of worth; on a fix both pass. It is route-agnostic: (F) a focus event onto the row, (N) a notification and (L) a polite
// live region all count, by ColdHearing's rules.
//
// Opt-in. The three facts skip, and do no work, unless VISUALCOMMIT_COLD_LISTENER=1 is set, which only the lead does, with
// the owner told: without it a whole real-window pass (the gate's) neither fails in them by design nor empties this
// class's folder, which may hold a run.txt kept as proof (the fixture makes its folder at the first fact that runs).
// Run alone (Windows only; it takes the keyboard and starts the app three times, about 4 minutes on 750eb33's code):
//   VISUALCOMMIT_COLD_LISTENER=1 bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aColdListener"
// one fact alone with --filter-method "*Phase8aColdListener.Cold_rows" (Cold_status_bar, Cold_row_elsewhere). Its run.txt
// lands in artifacts/visual/phase-8a-cold/real-window/run.txt, a folder of its own that only this class empties, so the
// 8a pass's real-window folder is left alone. No picture is taken. The rules (ColdListenerRuleTests) run unconditionally.
//
// Reading a pass. Coldness is argued from the calls listed below, not observed while it runs: a UI Automation client
// elsewhere on the desktop that walks below the graph or tests a point over it, and that ColdHearing.WarmClientNames does
// not name, would warm the row and make a cold part pass. So a cold pass on a fix counts only beside a cold FAILURE of
// the base build (750eb33's code) run in the same desktop session just before it, with both run.txt files kept: the
// base's failure is the evidence that this desktop did not warm the app that hour. (A log line from the app's own
// peers when the bridge makes their node would observe it; that is app code, outside this class.)
//
// Outside the 8a pass's order: a class of its own, so Phase8aOrder and Phase8aOrderTests (which hold that the order names
// exactly Phase8aRealWindowPass's thirteen facts) and the thirteen launches are untouched.
//
// What stays cold. From the process's start to the end of each cold part the class makes no call that returns another
// element of the app's tree or reads the Selection pattern. What it calls, and why each is cold:
// - RealApp.Launch: Process.Start, FlaUI's Application.Attach (the process by its id) and GetMainWindow, which waits for
//   Process.MainWindowHandle and calls UIA3Automation.FromHandle (IUIAutomation::ElementFromHandle) on it; the window's
//   NativeWindowHandle read (its own property); SetWindowPos (Win32); WaitUntilIdle (FlaUI's Wait.UntilInputIsProcessed,
//   a pause, and Thread.Sleep). No search and no walk.
// - SetClientSize, NoteDisplay, HighContrastIsOn, ForegroundIsThis, ClickTitleBar, SetPointerOnTitleBar: Win32 alone
//   (ClickTitleBar a real click on the title bar after WindowFromPoint; SetPointerOnTitleBar SetCursorPos alone, made
//   before the listener starts, so that the pointer rests off the client area and no hit test, a background client's
//   or a tooltip's, lands on the graph).
// - Opened and the fetch's end: the app's log file (WaitForLogLine, LogLines).
// - Keys: SendInput by FlaUI's Keyboard (PressKeys, TypeText), each only while the window is the foreground window.
// - RealApp.ListenCold: GetRootElement and event registrations; the senders' own properties read by the listener's reader
//   thread as each event arrives, never in a handler, with FlaUI's own property ids (no id typed by hand but
//   PositionInSet's and SizeOfSet's, by their names in the Interop assembly).
// - FocusedId and FocusedInWords: GetFocusedElement and the focused element's own properties, as a screen reader reads them.
// Never called before a warm control: RealApp.Find, FindAll, ShownElements, ShownOne, NamesOnScreen, HasFocusOnScreen,
// WaitForButtonState, GraphRowsBounds, BannerBounds, GraphRowPoint, GraphRowsTop, StageFileRow, Texts, WaitForText,
// FindFirstChild, Parent, a TreeWalker, the Selection pattern, FromPoint. RealApp.Close (FlaUI's Window.Close, which looks
// for the title bar's close button) runs only at the end, after every part and after the verdict is written.
//
// What a fact always ends with. A cold part or a warm control that stops on an exception (a key refused because the
// window lost the foreground, a wait that ran out, the app gone, an element not found) is a problem of its part, written to
// run.txt as it is found like every other problem; the fact still builds its verdict, writes it, closes the app and fails
// with it. A warm control whose cold part never reached the place it tests is not run, and the verdict says why.
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels.Operations;
using VisualCommit.Core;
using VisualCommit.Core.Git;
using VisualCommit.Core.Operations;
using VisualCommit.Core.Session;
using VisualCommit.Testing;
using Xunit;
using Xunit.Sdk;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// One run of the cold listener, shared by its facts: one run.txt in a folder of its own (<see cref="Folder"/>). Its
/// constructor does nothing: the run, which empties the folder, is made by the first fact that notes a line, so that a
/// class whose facts all skip (<c>VISUALCOMMIT_COLD_LISTENER</c> unset) leaves the folder and a run.txt kept in
/// it as they were, as Phase8aPerformanceRun does.
/// </summary>
public sealed class Phase8aColdRun : IDisposable
{
    /// <summary>The run's folder's phase part: <c>artifacts/visual/phase-8a-cold/real-window/</c>.</summary>
    public const string Folder = "8a-cold";

    private RealWindowRun? _run;

    /// <summary>The run, made at the first use (the facts of a class run one after the other).</summary>
    public RealWindowRun Run => _run ??= new RealWindowRun(phase: Folder);

    /// <summary>Whether the display has been noted in run.txt yet (once, with the first launch).</summary>
    internal bool DisplayNoted { get; set; }

    public void Dispose() => _run?.Dispose();
}

/// <summary>
/// The cold listener's three launches (the file's head says what each holds, how it is run, how a pass is read and why
/// each call is cold). They skip unless <see cref="ListenerVariable"/> is <c>1</c>. Each fact collects its
/// problems, writes each to run.txt as it is found, and asserts them at its end, so that run.txt holds every step and the
/// warm control runs after a cold part that failed; the failure's message says what the cold part heard and what the
/// control heard (<see cref="ColdHearing.Verdict"/>).
/// </summary>
public sealed class Phase8aColdListener(Phase8aColdRun fixture) : IClassFixture<Phase8aColdRun>
{
    /// <summary>How long the app may take to open a scenario, or a fetch to end.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(60);

    /// <summary>How long a change that follows an input may take to show: the 8a pass's.</summary>
    private static readonly TimeSpan StepTimeout = TimeSpan.FromSeconds(30);

    /// <summary>After a counted event, or after the wait for one ran out: a quiet half second, for a second event of the same move.</summary>
    private static readonly TimeSpan Quiet = TimeSpan.FromMilliseconds(500);

    /// <summary>How often a wait looks at what the listener's reader has read.</summary>
    private static readonly TimeSpan DrainInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>
    /// How long the search's Enter may take to select its match: Enter starts the search at once and selects the match
    /// once git has searched the rows before it (SearchViewModel.GoWhenKnown), so it waits for git, which the moves do
    /// not. A guess, three times <c>U.EventWait</c>.
    /// </summary>
    private static readonly TimeSpan SearchWait = TimeSpan.FromSeconds(15);

    /// <summary>How long the events of the typed word are listened to, from the first character's key.</summary>
    private static readonly TimeSpan TypedWait = TimeSpan.FromSeconds(1.5);

    /// <summary>The most F6 presses step 2 makes to reach the graph (from the tab strip the walk-through needs two).</summary>
    private const int MostF6 = 6;

    /// <summary>The search box's automation id.</summary>
    private const string SearchBoxId = "SearchBox";

    /// <summary>The status bar's operation text's automation id, a polite live region (D435).</summary>
    private const string StatusId = "OperationStatus";

    /// <summary>run.txt's line and the failure when the window cannot be brought in front before the first key.</summary>
    private const string NotForeground = "The app's window is not the foreground window, even after a click on its title bar: a real key would reach another window, so none is sent.";

    /// <summary>The dates as the app shows them with VISUALCOMMIT_TIME_ZONE=UTC, which every launch sets (RealApp's StartInfoFor).</summary>
    private static readonly DateDisplay Utc = new(TimeZoneInfo.Utc);

    /// <summary>The method under way, which every line of run.txt from <see cref="Note"/> starts with.</summary>
    private string _method = "(no method)";

    private RealWindowRun Run => fixture.Run;

    /// <summary>
    /// Part U's Narrator walk-through, steps 2 to 8, cold (docs/test-reports/phase-8a.md, "The Narrator walk-through by
    /// hand (part U)"): one tab on a copy of "ops" with README.md changed and not staged; the pointer put on the title bar;
    /// the listener registered before the first key; F6 until a focus event from the app names <c>GraphRows</c> (step 2:
    /// that event from a List named "Commit graph", and no counted event with a row's words); then steps 3 to 8, one key at
    /// a time (<see cref="ColdHearing.Steps3To8"/>), each waited for up to <c>U.EventWait</c> from its key and a quiet half
    /// second: every move that lands on a new row heard with that row's words, by (F), (N) or (L), and PageDown on the last
    /// row heard with none. Then the warm control (not run when the focus never reached the graph): <c>GraphRows</c> found in
    /// the window and its first child read on purpose, then Down: a counted event with the next row's words must come (on
    /// 750eb33's code a LiveRegionChanged from <c>GraphSelectedRow</c>, the spike's S2). The app closed by its window.
    /// </summary>
    [Fact]
    public async Task Cold_rows()
    {
        SkipUnlessTurnedOn();
        using var notes = NoteLaunch(nameof(Cold_rows));
        AssertNoWarmClient("before the start");
        AssertDesktopReady();
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        var rows = await OpsRowWordsAsync(repo);
        var moves = ColdHearing.Steps3To8(rows.Count - 1, U.MainWork.DisplayRow);
        Note($"the walk's rows, display row by display row: {string.Join(" | ", rows.Select((words, row) => string.Create(CultureInfo.InvariantCulture, $"{row} \"{words}\"")))}");
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
        PointerAside(app);
        using var ears = app.ListenCold();
        NoteListening(app, ears);
        EnsureForeground(app);

        // Step 2, then steps 3 to 8: the cold part.
        List<string> cold = [];
        var walk = new WalkState();
        TryPart(cold, "the cold part", () =>
        {
            if (FocusTheGraphByF6(app, ears, rows, cold))
            {
                walk.Reached = true;
                WalkCold(app, ears, rows, moves, walk, cold);
            }
        });
        ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

        // The warm control: the row read on purpose, then one more Down.
        List<string> warm = [];
        var control = WarmControl(
            app,
            warm,
            walk.Reached ? null : $"the focus never reached {U.GraphRowsId}, so a Down would not move the graph's selection",
            () => WarmRowControl(app, ears, rows, walk.At, warm));

        End(app, ears, ColdHearing.Verdict("the graph's rows, steps 2 to 8", cold, warm, control.Heard, control.NotRun));
    }

    /// <summary>
    /// Step 14's fetch, cold (the walk-through's "Ctrl+Shift+F: the start … and the result … are read"): one tab on a copy
    /// of "ops", whose origin is the bare <c>origin.git</c> beside it; the pointer put on the title bar; the listener
    /// registered before the first key; a real Ctrl+Shift+F; the fetch's end waited for in the log, never through UI
    /// Automation: one counted (N) or (L) event with the start's spoken text (<c>OperationTexts.FetchAll.RunningText</c>)
    /// and one with the result's (<c>OperationTexts.FetchedAll</c>), each sender's name read as its event arrived. Then the
    /// warm control (not run when the cold fetch's end never came): <c>OperationStatus</c> found in the window on purpose and
    /// a second fetch: the same two must come. The app closed by its window.
    /// </summary>
    [Fact]
    public async Task Cold_status_bar()
    {
        SkipUnlessTurnedOn();
        using var notes = NoteLaunch(nameof(Cold_status_bar));
        AssertNoWarmClient("before the start");
        AssertDesktopReady();
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        var name = NameOf(repo);
        Note($"the copy's remotes: {(await repo.GitAsync("remote", "-v")).StandardOutput.Replace('\n', ';').Replace("\r", string.Empty, StringComparison.Ordinal)}");
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), name);
        PointerAside(app);
        using var ears = app.ListenCold();
        NoteListening(app, ears);
        EnsureForeground(app);

        var start = OperationTexts.FetchAll.RunningText;
        var result = OperationTexts.FetchedAll;
        var ended = AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title);
        var succeeded = AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title, OperationOutcome.Succeeded, result);
        Note($"the texts listened for: the start \"{start}\", the result \"{result}\" (OperationTexts)");

        List<string> cold = [];
        var coldEnded = TryPart(cold, "the cold part", () => FetchHeard(app, ears, ended, succeeded, 1, start, result, "the cold fetch", cold));
        ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

        // The warm control: the status text found on purpose (its node made), then a second fetch.
        List<string> warm = [];
        var control = WarmControl(
            app,
            warm,
            coldEnded ? null : "the cold fetch's end never came, so a second fetch's end could not be told in the log",
            () =>
            {
                var status = app.Find(StatusId);
                Note($"warm control: {StatusId} found in the window on purpose: {Describe(status)}, live setting {RealApp.ReadOr(() => status.Properties.LiveSetting.ValueOrDefault.ToString(), RealApp.NotReadable)}");
                return FetchHeard(app, ears, ended, succeeded, 2, start, result, "the warm control's fetch", warm);
            });

        End(app, ears, ColdHearing.Verdict("the status bar's fetch, step 14", cold, warm, control.Heard, control.NotRun));
    }

    /// <summary>
    /// Step 15's search, cold, in a process whose graph never had the focus: one tab on a copy of "ops" with README.md
    /// changed; the pointer put on the title bar; the listener registered before the first key; a real Ctrl+F, waited for
    /// until UI Automation's focused element is <c>SearchBox</c>; the word <c>alpha</c> typed; a real Enter: from no
    /// selection the first match in row order, "Alpha two" (SearchViewModel.GoWhenKnown), must be heard with its words by
    /// (N) or (L) within the search's wait while the focus stays in <c>SearchBox</c>; a focus event onto
    /// <c>GraphSelectedRow</c> is a failure here, as it takes the focus from the box. Then a warm control, beyond step 15
    /// (not run when the focus never reached the box): <c>GraphRows</c> found and its first child read on purpose, a second
    /// Enter: the next match, "Alpha one", heard the same way. The app closed by its window.
    /// </summary>
    [Fact]
    public async Task Cold_row_elsewhere()
    {
        SkipUnlessTurnedOn();
        using var notes = NoteLaunch(nameof(Cold_row_elsewhere));
        AssertNoWarmClient("before the start");
        AssertDesktopReady();
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
        PointerAside(app);
        using var ears = app.ListenCold();
        NoteListening(app, ears);
        EnsureForeground(app);

        List<string> cold = [];
        var inBox = false;
        TryPart(cold, "the cold part", () =>
        {
            // Ctrl+F: the search bar with its box focused, waited for through UI Automation's focused element alone.
            var mark = ears.Now;
            Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F);
            app.WaitFor(() => app.FocusedId() == SearchBoxId, $"UI Automation's focused element {SearchBoxId} after Ctrl+F", StepTimeout);
            inBox = true;
            var opened = Listen(app, ears, mark, _ => false, TimeSpan.Zero);
            NoteEvents("Ctrl+F", null, opened, mark, _ => false);
            FocusOntoRow(cold, "Ctrl+F", opened);

            // The word, typed into the box: it marks the matches and selects none (SearchViewModel.Restart).
            mark = ears.Now;
            TypeKeys(app, U.Alpha);
            var typed = Listen(app, ears, mark, _ => false, TypedWait);
            NoteEvents($"\"{U.Alpha}\" typed", null, typed, mark, _ => false);
            FocusOntoRow(cold, $"\"{U.Alpha}\" typed", typed);

            // Enter: the first match, Alpha two, selected with the focus in the box.
            SearchEnter(app, ears, U.AlphaTwo.Name, "the cold Enter", cold);
        });
        ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

        // The warm control: the row read on purpose, then Enter again: the next match, Alpha one.
        List<string> warm = [];
        var control = WarmControl(
            app,
            warm,
            inBox ? null : $"the keyboard focus never reached {SearchBoxId}",
            () =>
            {
                WarmTheRow(app);
                var before = warm.Count;
                SearchEnter(app, ears, U.AlphaOne.Name, "the warm control's Enter", warm);
                return warm.Count == before ? $"after {U.GraphRowsId}'s first child was read on purpose, Enter in {SearchBoxId} gave \"{U.AlphaOne.Name}\" with the focus kept in the box." : string.Empty;
            });

        End(app, ears, ColdHearing.Verdict("a row moved with the focus in the search box, step 15", cold, warm, control.Heard, control.NotRun));
    }

    // ---- Cold_rows' steps ----

    /// <summary>
    /// Step 2: real F6 presses, at most <see cref="MostF6"/>, each waited for until a focus event from the app came (at
    /// most <c>U.EventWait</c> from the key) and a quiet half second, until one names <c>GraphRows</c>. That event must come
    /// from a List named "Commit graph", and its step's events must speak no
    /// row's words (no row is selected at the start: the graph exposes none). Returns whether the focus reached the graph;
    /// none reaching <c>GraphRows</c> is a problem, and the walk is not made.
    /// </summary>
    private bool FocusTheGraphByF6(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, List<string> problems)
    {
        for (var press = 1; press <= MostF6; press++)
        {
            var label = string.Create(CultureInfo.InvariantCulture, $"step 2, F6 {press}");
            var mark = ears.Now;
            Keys(app, VirtualKeyShort.F6);
            var heard = Listen(app, ears, mark, events => events.Any(item => item.Kind == ColdEventKind.Focus && item.FromApp), U.EventWait);
            NoteEvents(label, null, heard, mark, item => rows.Any(words => ColdHearing.Counts(item, words)));
            Note($"{label}: UI Automation's focused element after it: {app.FocusedInWords()}");
            if (heard.Events.FirstOrDefault(item => ColdHearing.IsFocusOnto(item, U.GraphRowsId)) is not { } onto)
            {
                continue;
            }

            Note($"{label}: a focus event from the app onto {U.GraphRowsId}: the graph has the focus");
            if (!(onto.ControlType == nameof(FlaUI.Core.Definitions.ControlType.List) && ColdHearing.WordsEqual(onto.Name, U.GraphName)))
            {
                Problem(problems, $"{label}: the focus event onto {U.GraphRowsId} came from a {onto.ControlType} named \"{onto.Name}\", not a List named \"{U.GraphName}\" (step 2's \"{U.GraphName}, list\").");
            }

            var spoken = heard.Events.Where(item => rows.Any(words => ColdHearing.Counts(item, words))).ToList();
            if (spoken.Count > 0)
            {
                Problem(problems, $"{label}: the focus came to {U.GraphRowsId} with no row selected, and {spoken.Count} counted event(s) spoke a row's words: {ColdHearing.Briefly(spoken)}.");
            }

            return true;
        }

        Problem(problems, string.Create(CultureInfo.InvariantCulture, $"step 2: {MostF6} F6 presses gave no focus event from the app onto {U.GraphRowsId}; UI Automation's focused element is {app.FocusedInWords()}. The walk cannot go on, and steps 3 to 8 were not made."));
        return false;
    }

    /// <summary>
    /// Steps 3 to 8, one key at a time, each waited for until a counted event with the move's words came (at most
    /// <c>U.EventWait</c> from the key) and a quiet half second; run.txt gets every move's key, words, events, counted events
    /// and focused element. A move that lands on a new row and is heard with nothing, and PageDown on the last row heard
    /// with a row's words, are problems. An (F) counts only while UI Automation's focus is in the graph after the move
    /// (<c>GraphRows</c> or <c>GraphSelectedRow</c>). <paramref name="walk"/> holds the display row of the last key sent, so
    /// that a walk stopped by a refused key (<see cref="TryPart"/>) still gives the warm control its row.
    /// </summary>
    private void WalkCold(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, IReadOnlyList<ColdMove> moves, WalkState walk, List<string> problems)
    {
        string? lastFocusRuntime = null;
        for (var index = 0; index < moves.Count; index++)
        {
            var move = moves[index];
            var label = string.Create(CultureInfo.InvariantCulture, $"step {move.Step}, move {index + 1} of {moves.Count}, {move.Key}");
            var expected = move.Row is { } row ? rows[row] : null;
            var mark = ears.Now;
            Keys(app, KeysOf(move.Key));
            walk.At = move.Row ?? walk.At;
            var heard = Listen(app, ears, mark, events => expected is not null && events.Any(item => ColdHearing.Counts(item, expected)), U.EventWait);
            var focusedId = app.FocusedId();
            bool CountsHere(ColdEvent item, string words) => ColdHearing.CountsInGraph(item, words, focusedId);
            NoteEvents(label, expected, heard, mark, item => expected is null ? rows.Any(words => CountsHere(item, words)) : CountsHere(item, expected));
            Note($"{label}: UI Automation's focused element after it: {app.FocusedInWords()}");

            if (expected is null)
            {
                var spoken = heard.Events.Where(item => rows.Any(words => CountsHere(item, words))).ToList();
                if (spoken.Count > 0)
                {
                    Problem(problems, $"{label}: the key moves nothing, yet {spoken.Count} counted event(s) spoke a row's words: {ColdHearing.Briefly(spoken)}.");
                }

                continue;
            }

            var counted = heard.Events.Where(item => CountsHere(item, expected)).ToList();
            if (counted.Count == 0)
            {
                Problem(problems, string.Create(
                    CultureInfo.InvariantCulture,
                    $"{label}: no event a screen reader speaks carried \"{expected}\" within {U.EventWait.TotalSeconds:0} s of the key; the events seen: {ColdHearing.Briefly(heard.Events)}; UI Automation's focus on {focusedId ?? "nothing"}."));
                continue;
            }

            if (counted.Count > 1)
            {
                Note($"{label}: {counted.Count} counted events for one move ({string.Join(", ", counted.Select(item => ColdHearing.Letter(ColdHearing.Speaks(item))))}): a screen reader may speak only one of two that come together; recorded, not judged here");
            }

            foreach (var focus in counted.Where(item => ColdHearing.Speaks(item) == ColdHeard.Focus))
            {
                Note($"{label}: (F) from runtime id {focus.RuntimeId}, {(lastFocusRuntime is null ? "the first (F) of the walk" : focus.RuntimeId == lastFocusRuntime ? "the SAME runtime id as the (F) before it" : $"a different runtime id from the (F) before it ({lastFocusRuntime})")}");
                lastFocusRuntime = focus.RuntimeId;
            }
        }
    }

    /// <summary>
    /// Cold_rows' warm control: <c>GraphRows</c> found in the window and its first child read on purpose (<see cref="WarmTheRow"/>),
    /// then a real Down from the walk's last row <paramref name="at"/>: a counted event with the next row's words must come
    /// within <c>U.EventWait</c> of the key. Returns what it heard, for the verdict; a problem when it heard nothing.
    /// </summary>
    private string WarmRowControl(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, int at, List<string> problems)
    {
        WarmTheRow(app);
        var expected = rows[Math.Min(at + 1, rows.Count - 1)];
        var label = "warm control, Down";
        var mark = ears.Now;
        Keys(app, VirtualKeyShort.DOWN);
        var heard = Listen(app, ears, mark, events => events.Any(item => ColdHearing.Counts(item, expected)), U.EventWait);
        NoteEvents(label, expected, heard, mark, item => ColdHearing.Counts(item, expected));
        Note($"{label}: UI Automation's focused element after it: {app.FocusedInWords()}");
        var counted = heard.Events.Where(item => ColdHearing.Counts(item, expected)).ToList();
        if (counted.Count == 0)
        {
            Problem(problems, string.Create(
                CultureInfo.InvariantCulture,
                $"{label}: no event a screen reader speaks carried \"{expected}\" within {U.EventWait.TotalSeconds:0} s of the key; the events seen: {ColdHearing.Briefly(heard.Events)}."));
            return string.Empty;
        }

        return $"after {U.GraphRowsId}'s first child was read on purpose, Down gave {ColdHearing.Briefly(counted)}.";
    }

    /// <summary>The real keys of a move of <see cref="ColdHearing.Steps3To8"/>.</summary>
    private static VirtualKeyShort[] KeysOf(string key) => key switch
    {
        ColdHearing.Down => [VirtualKeyShort.DOWN],
        ColdHearing.Up => [VirtualKeyShort.UP],
        ColdHearing.Home => [VirtualKeyShort.HOME],
        ColdHearing.End => [VirtualKeyShort.END],
        ColdHearing.PageDown => [VirtualKeyShort.NEXT],
        ColdHearing.ShiftDown => [VirtualKeyShort.SHIFT, VirtualKeyShort.DOWN],
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "The walk moves by Down, Up, Home, End, PageDown and Shift+Down alone."),
    };

    /// <summary>
    /// The words of the copy's nine display rows, by display row (docs/test-reports/phase-8a.md's walk-through: the
    /// working-changes row, the stash, then the seven commits newest first, "Initial commit" last). Part U's rows give the
    /// words of all but the last two, "Add core" (<c>main~1</c>) and "Initial commit" (<c>main~2</c>), whose words are the
    /// report's own (<see cref="ColdHearing.AddCoreWords"/>, <see cref="ColdHearing.InitialCommitWords"/>), not the app's
    /// code under test. As a check that the copy is the report's, those two are also built by <c>GraphRowSpeech</c> from the
    /// copy's own commits and refs, read through git (<see cref="DerivedWordsAsync"/>), and must equal the report's; the
    /// same derivation is first checked against part U's words for its five commits.
    /// </summary>
    private async Task<IReadOnlyList<string>> OpsRowWordsAsync(TempRepo repo)
    {
        var head = (await repo.GitAsync("symbolic-ref", "--quiet", "--short", "HEAD")).StandardOutput.Trim();
        (U.Row Row, string Rev)[] known =
        [
            (U.ConflictingChange, "refs/heads/feature/conflict"),
            (U.FastForwardMe, "refs/heads/feature/ff"),
            (U.MainWork, "refs/heads/main"),
            (U.AlphaTwo, "refs/heads/feature/alpha"),
            (U.AlphaOne, "refs/heads/feature/alpha~1"),
        ];
        foreach (var (row, rev) in known)
        {
            var derived = await DerivedWordsAsync(repo, rev, head);
            if (!ColdHearing.WordsEqual(derived, row.Name))
            {
                throw new XunitException($"The words built from the copy's {rev} through git are \"{derived}\", part U's for \"{row.Subject}\" are \"{row.Name}\": the derivation of the last two rows' words cannot be trusted.");
            }
        }

        var commits = (await repo.GitAsync("rev-list", "--count", "--branches", "--tags", "--remotes")).StandardOutput.Trim();
        if (commits != "7")
        {
            throw new XunitException($"The copy of \"ops\" holds {commits} commits on its branches, tags and remote branches, not 7: the walk's rows are not the report's.");
        }

        var addCore = await DerivedWordsAsync(repo, "refs/heads/main~1", head);
        var initial = await DerivedWordsAsync(repo, "refs/heads/main~2", head);
        if (!ColdHearing.WordsEqual(addCore, ColdHearing.AddCoreWords) || !ColdHearing.WordsEqual(initial, ColdHearing.InitialCommitWords))
        {
            throw new XunitException($"The words built from the copy's main~1 and main~2 through git are \"{addCore}\" and \"{initial}\"; the report's are \"{ColdHearing.AddCoreWords}\" and \"{ColdHearing.InitialCommitWords}\": the app's words and the report's differ, or the copy is not the report's.");
        }

        string[] rows = [U.WorkingRow.Name, U.Stash.Name, U.ConflictingChange.Name, U.FastForwardMe.Name, U.MainWork.Name, U.AlphaTwo.Name, U.AlphaOne.Name, ColdHearing.AddCoreWords, ColdHearing.InitialCommitWords];
        foreach (var row in new[] { U.WorkingRow, U.Stash, U.ConflictingChange, U.FastForwardMe, U.MainWork, U.AlphaTwo, U.AlphaOne })
        {
            Assert.Equal(row.Name, rows[row.DisplayRow]);
        }

        Note($"the rows' words: part U's for display rows 0 to 6 and the report's for 7 and 8, these two also built from git and equal to it, the derivation checked against part U's for its five commits; HEAD on {head}");
        return rows;
    }

    /// <summary>
    /// The graph row's words of the commit <paramref name="rev"/> names, as <c>GraphRowSpeech</c> builds them: its id, author,
    /// e-mail, dates and subject read by <c>git log</c>, its labels from the refs that point at it
    /// (<c>git for-each-ref --points-at</c>, an annotated tag through its target; <see cref="ColdHearing.LabelsOf"/>), its date
    /// in UTC.
    /// </summary>
    private static async Task<string> DerivedWordsAsync(TempRepo repo, string rev, string headBranch)
    {
        var line = (await repo.GitAsync("log", "-1", "--format=%H%x1f%an%x1f%ae%x1f%aI%x1f%cI%x1f%s", rev)).StandardOutput.TrimEnd('\r', '\n');
        var parts = line.Split('\u001f');
        if (parts.Length != 6)
        {
            throw new XunitException($"git log gave \"{line}\" for {rev}, not six fields.");
        }

        var commit = new CommitInfo(
            parts[0],
            [],
            parts[1],
            parts[2],
            DateTimeOffset.Parse(parts[3], CultureInfo.InvariantCulture),
            DateTimeOffset.Parse(parts[4], CultureInfo.InvariantCulture),
            parts[5]);
        var refs = (await repo.GitAsync("for-each-ref", "--points-at", parts[0], "--format=%(refname)")).StandardOutput
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return GraphRowSpeech.Name(commit, ColdHearing.LabelsOf(refs, headBranch), Utc.Format);
    }

    // ---- Cold_status_bar's steps ----

    /// <summary>
    /// A real Ctrl+Shift+F, the fetch's <paramref name="occurrence"/>th end waited for in the log (<see cref="WaitForFetchEnd"/>;
    /// meanwhile the listener's reader reads each sender's name as its event arrives), then up to <c>U.EventWait</c> from the
    /// end for a counted event with the result and a quiet half second: the start and the result each heard by (N) or (L)
    /// (<see cref="ColdHearing.CountsAwayFromFocus"/>), else a problem; a fetch that did not succeed with the result's text is
    /// a problem too. Returns what it heard.
    /// </summary>
    private string FetchHeard(RealApp app, RealApp.ColdListener ears, Regex ended, Regex succeeded, int occurrence, string start, string result, string what, List<string> problems)
    {
        var mark = ears.Now;
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_F);
        var line = WaitForFetchEnd(app, ended, occurrence, LoadTimeout, what);
        var endSeen = ears.Now;
        Note($"{what}: the fetch's end in the log: {line}");
        if (!succeeded.IsMatch(line))
        {
            Problem(problems, $"{what}: the fetch did not end with \"{result}\": {line}");
        }

        var heard = Listen(app, ears, mark, events => events.Any(item => ColdHearing.CountsAwayFromFocus(item, result)), U.EventWait, limitFrom: endSeen);
        NoteEvents(what, $"{start}\" and \"{result}", heard, mark, item => ColdHearing.CountsAwayFromFocus(item, start) || ColdHearing.CountsAwayFromFocus(item, result));
        Note($"{what}: UI Automation's focused element after it: {app.FocusedInWords()}");
        var startHeard = heard.Events.Where(item => ColdHearing.CountsAwayFromFocus(item, start)).ToList();
        var resultHeard = heard.Events.Where(item => ColdHearing.CountsAwayFromFocus(item, result)).ToList();
        var fromApp = heard.Events.Where(item => item.FromApp || item.ProcessId is null).ToList();
        if (startHeard.Count == 0)
        {
            Problem(problems, $"{what}: no (N) or (L) event carried the start, \"{start}\"; the events seen: {ColdHearing.Briefly(fromApp)}.");
        }

        if (resultHeard.Count == 0)
        {
            Problem(problems, $"{what}: no (N) or (L) event carried the result, \"{result}\"; the events seen: {ColdHearing.Briefly(fromApp)}.");
        }

        return startHeard.Count == 0 || resultHeard.Count == 0
            ? string.Empty
            : $"after {StatusId} was found on purpose, a second fetch gave the start as {ColdHearing.Briefly(startHeard)} and the result as {ColdHearing.Briefly(resultHeard)}.";
    }

    /// <summary>
    /// Waits until the app's log holds <paramref name="occurrence"/> lines like <paramref name="pattern"/> and returns the
    /// last, as <see cref="RealApp.WaitForLogLine"/> does; the listener's reader goes on reading the events meanwhile. Fails
    /// the method (an <see cref="XunitException"/>, noted) when the line does not come within <paramref name="timeout"/> or
    /// the app exits.
    /// </summary>
    private string WaitForFetchEnd(RealApp app, Regex pattern, int occurrence, TimeSpan timeout, string what)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            var matches = app.LogLines().Where(line => pattern.IsMatch(line)).ToList();
            if (matches.Count >= occurrence)
            {
                return matches[occurrence - 1];
            }

            if (app.HasExited || clock.Elapsed >= timeout)
            {
                var message = string.Create(
                    CultureInfo.InvariantCulture,
                    $"{what}: {(app.HasExited ? "the app exited" : $"no fetch's end within {timeout.TotalSeconds:0} s")} while waiting for log line {occurrence} like /{pattern}/; {matches.Count} came. Did Ctrl+Shift+F reach the app?");
                Note(message);
                throw new XunitException(message);
            }

            Thread.Sleep(DrainInterval);
        }
    }

    // ---- Cold_row_elsewhere's steps ----

    /// <summary>
    /// A real Enter in <c>SearchBox</c> (sent only while UI Automation's focused element is <c>SearchBox</c>), waited for up
    /// to <see cref="SearchWait"/> from the key until an (N) or (L) with <paramref name="expected"/> came, and a quiet half
    /// second. Problems, each added to <paramref name="problems"/>: none such came; a focus event onto
    /// <c>GraphSelectedRow</c> came (it takes the focus from the box); the focus is not in <c>SearchBox</c> after it.
    /// </summary>
    private void SearchEnter(RealApp app, RealApp.ColdListener ears, string expected, string what, List<string> problems)
    {
        var mark = ears.Now;
        KeysOn(app, SearchBoxId, VirtualKeyShort.RETURN);
        var heard = Listen(app, ears, mark, events => events.Any(item => ColdHearing.CountsAwayFromFocus(item, expected)), SearchWait);
        var focusedId = app.FocusedId();
        NoteEvents(what, expected, heard, mark, item => ColdHearing.CountsAwayFromFocus(item, expected));
        Note($"{what}: UI Automation's focused element after it: {app.FocusedInWords()}");
        if (!heard.Events.Any(item => ColdHearing.CountsAwayFromFocus(item, expected)))
        {
            Problem(problems, string.Create(
                CultureInfo.InvariantCulture,
                $"{what}: no (N) or (L) event carried \"{expected}\" within {SearchWait.TotalSeconds:0} s of the key while the focus was in {SearchBoxId}; the events seen: {ColdHearing.Briefly(heard.Events)}."));
        }

        FocusOntoRow(problems, what, heard);
        if (focusedId != SearchBoxId)
        {
            Problem(problems, $"{what}: UI Automation's focused element is {focusedId ?? "nothing"} after the Enter, not {SearchBoxId}: the focus left the box.");
        }
    }

    /// <summary>A problem for each step whose events hold a focus event onto <c>GraphSelectedRow</c>: a move made with the focus elsewhere must not take it.</summary>
    private void FocusOntoRow(List<string> problems, string what, Listened heard)
    {
        var onto = heard.Events.Where(item => ColdHearing.IsFocusOnto(item, U.SelectedRowId)).ToList();
        if (onto.Count > 0)
        {
            Problem(problems, $"{what}: {onto.Count} focus event(s) onto {U.SelectedRowId} ({ColdHearing.Briefly(onto)}): an (F) onto the row takes the focus from where it was.");
        }
    }

    // ---- What the facts share ----

    /// <summary>
    /// The variable that still turns these three facts on until they are rewritten for one channel (design 15.4.3 removes
    /// the opt-in with that rewrite; ColdHearing no longer holds it): <c>VISUALCOMMIT_COLD_LISTENER=1</c>.
    /// </summary>
    private const string ListenerVariable = "VISUALCOMMIT_COLD_LISTENER";

    /// <summary>Why the facts skip without <see cref="ListenerVariable"/>.</summary>
    private const string SkipReason = "VISUALCOMMIT_COLD_LISTENER=1 turns on the cold listener; only the lead sets it, with the owner told: it takes the keyboard and starts the app three times.";

    /// <summary>Skips the fact, before it does anything, unless <see cref="ListenerVariable"/> is <c>1</c>.</summary>
    private static void SkipUnlessTurnedOn() =>
        Assert.SkipUnless(Environment.GetEnvironmentVariable(ListenerVariable) == "1", SkipReason);

    /// <summary>
    /// Runs a part of a fact (a cold part, made of keys and waits) and returns whether it ran to its end. A part stopped by
    /// an exception a key or a wait gives (<see cref="Stops"/>: a key refused because the window is not in front, a wait
    /// that ran out, the app gone, a read or a search that failed) adds a problem saying where it stopped, written to run.txt
    /// with the whole exception, so that the fact goes on to its warm control and its verdict.
    /// </summary>
    private bool TryPart(List<string> problems, string what, Action part)
    {
        try
        {
            part();
            return true;
        }
        catch (Exception ex) when (Stops(ex))
        {
            Note($"{what} stopped by {ex}");
            Problem(problems, $"{what} stopped before its end: {Brief(ex)}");
            return false;
        }
    }

    /// <summary>
    /// A warm control, run unless <paramref name="notRun"/> gives a reason, or the app has exited, or its window is not in
    /// front (no key would reach it); an exception that stops it (<see cref="Stops"/>, the element not found among them) is
    /// a problem of the control, written to run.txt. Returns what it heard and, when it was not run, why.
    /// </summary>
    private WarmOutcome WarmControl(RealApp app, List<string> warm, string? notRun, Func<string> control)
    {
        var reason = notRun
            ?? (app.HasExited ? "the app has exited" : null)
            ?? (app.ForegroundIsThis ? null : "the app's window is not the foreground window, so no key is sent");
        if (reason is not null)
        {
            Note($"warm control: not run: {reason}");
            return new WarmOutcome(string.Empty, reason);
        }

        try
        {
            return new WarmOutcome(control(), null);
        }
        catch (Exception ex) when (Stops(ex))
        {
            Note($"warm control stopped by {ex}");
            Problem(warm, $"the warm control stopped before its end: {Brief(ex)}");
            return new WarmOutcome(string.Empty, null);
        }
    }

    /// <summary>
    /// A fact's end: the listener stopped, the verdict written to run.txt, the app closed by its window (after the verdict,
    /// so that a close that fails cannot lose it), then the verdict asserted, then the exit code.
    /// </summary>
    private void End(RealApp app, RealApp.ColdListener ears, string verdict)
    {
        ears.Dispose();
        Note(verdict.Length == 0 ? "verdict: the cold part and the warm control both held" : "verdict:\n" + verdict);
        var code = CloseNoted(app);
        Assert.True(verdict.Length == 0, verdict);
        Assert.True(code == 0, code is { } exit ? string.Create(CultureInfo.InvariantCulture, $"The app exited with code {exit}, not 0.") : "The app could not be closed by its window; run.txt says why.");
    }

    /// <summary>Whether <paramref name="exception"/> is one a key, a wait or a read gives, which ends a part, not the fact: an assertion's or the class's own (<see cref="XunitException"/>), or a failed read through UI Automation (<see cref="RealApp.IsReadFailure"/>, a time-out and the app's exit among them).</summary>
    private static bool Stops(Exception exception) => exception is XunitException || RealApp.IsReadFailure(exception);

    /// <summary>An exception in one line for a problem: its type and the first line of its message.</summary>
    private static string Brief(Exception exception) => $"{exception.GetType().Name}: {exception.Message.Split('\n')[0].TrimEnd('\r')}";

    /// <summary>Adds <paramref name="text"/> to a part's problems and writes it to run.txt at once.</summary>
    private void Problem(List<string> problems, string text)
    {
        problems.Add(text);
        Note($"problem: {text}");
    }

    /// <summary>Adds each of <paramref name="texts"/> as a problem (<see cref="Problem"/>).</summary>
    private void ProblemsOf(List<string> problems, IEnumerable<string> texts)
    {
        foreach (var text in texts)
        {
            Problem(problems, text);
        }
    }

    /// <summary>
    /// A warm control's read, made on purpose after a cold part: <c>GraphRows</c> found in the window (a search below the
    /// window) and its first child read (D455's read), which makes the row's node; both noted in run.txt. An element not
    /// found throws, which stops the control (<see cref="WarmControl"/>).
    /// </summary>
    private void WarmTheRow(RealApp app)
    {
        var graph = app.Find(U.GraphRowsId);
        var child = RealApp.ReadOr<AutomationElement?>(() => graph.FindFirstChild(), null);
        Note($"warm control: {U.GraphRowsId} found in the window and its first child read on purpose: {(child is null ? "none" : Describe(child))}");
    }

    /// <summary>
    /// Looks at what the listener's reader has read every <see cref="DrainInterval"/> until <paramref name="done"/> holds for
    /// the events since <paramref name="mark"/>, or until <paramref name="limit"/> has passed since <paramref name="limitFrom"/>
    /// (the mark, the key's time, when not given), then for a quiet half second more; returns the events since
    /// <paramref name="mark"/> and how long after the mark <paramref name="done"/> was seen to hold. Fails the method when the
    /// app exits.
    /// </summary>
    private Listened Listen(RealApp app, RealApp.ColdListener ears, TimeSpan mark, Func<IReadOnlyList<ColdEvent>, bool> done, TimeSpan limit, TimeSpan? limitFrom = null)
    {
        var from = limitFrom ?? mark;
        TimeSpan? metAfter = null;
        while (true)
        {
            if (done(ears.Since(mark)))
            {
                metAfter = ears.Now - mark;
                break;
            }

            if (app.HasExited)
            {
                const string exited = "The app exited while the listener waited.";
                Note(exited);
                throw new XunitException(exited);
            }

            if (ears.Now - from >= limit)
            {
                break;
            }

            Thread.Sleep(DrainInterval);
        }

        var quietEnd = ears.Now + Quiet;
        while (ears.Now < quietEnd)
        {
            Thread.Sleep(DrainInterval);
        }

        return new Listened(ears.Since(mark), metAfter, ears.Unread);
    }

    /// <summary>
    /// run.txt's lines of one step: its expected words, every event since <paramref name="mark"/> in words
    /// (<see cref="ColdHearing.Describe"/>), each marked when <paramref name="counts"/> takes it, the count of the counted
    /// ones by kind, and the events the reader had not read yet, when there are any.
    /// </summary>
    private void NoteEvents(string label, string? expected, Listened heard, TimeSpan mark, Func<ColdEvent, bool> counts)
    {
        var met = heard.MetAfter is { } after
            ? string.Create(CultureInfo.InvariantCulture, $"; the wait saw a counted event {after.TotalMilliseconds:0} ms after the key (each event's own time is its +N ms)")
            : string.Empty;
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: expected {(expected is null ? "no row's words" : $"\"{expected}\"")}; {heard.Events.Count} event(s) since the key{met}"));
        foreach (var item in heard.Events)
        {
            Note($"{label}:   {ColdHearing.Describe(item, mark, counts(item))}");
        }

        var counted = heard.Events.Where(counts).ToList();
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"{label}: counted {counted.Count}{(counted.Count == 0 ? string.Empty : $" ({string.Join(", ", counted.Select(item => ColdHearing.Letter(ColdHearing.Speaks(item))))})")}"));
        if (heard.Unread > 0)
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: {heard.Unread} event(s) had arrived and were not read yet when the step was taken in: the listener's reader is held up (a sender that does not answer), and they are missing above"));
        }
    }

    /// <summary>run.txt's lines of the listener's start: what it registered, the window's handle and the app's process.</summary>
    private void NoteListening(RealApp app, RealApp.ColdListener ears)
    {
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"listening as a screen reader that never reads below what it is handed: the window taken by its handle 0x{app.Handle.ToInt64():X} alone, the app's process {app.ProcessId}; registered {string.Join("; ", ears.Registered)}; dates in UTC (VISUALCOMMIT_TIME_ZONE=UTC, as every launch sets it)"));
    }

    /// <summary>
    /// Before the listener starts: the real pointer put on the title bar's middle, in one jump and with no click
    /// (<see cref="RealApp.SetPointerOnTitleBar"/>, SetCursorPos alone), so that it rests off the client area, as the 8a
    /// pass rests it: no control under it is hovered, no tooltip opens, and no hit test at the pointer (a background
    /// client's) lands on the graph. Where it went is noted.
    /// </summary>
    private void PointerAside(RealApp app)
    {
        app.SetPointerOnTitleBar();
        var at = Mouse.Position;
        Note(string.Create(CultureInfo.InvariantCulture, $"the pointer put on the title bar's middle, at ({at.X}, {at.Y}) on the screen, with no click (SetCursorPos alone), before the listener starts"));
    }

    /// <summary>
    /// Before the first key: the window the foreground window, by Win32 alone; when it is not, one real click on its title
    /// bar (<see cref="RealApp.ClickTitleBar"/>) and a wait of at most <c>I.ForegroundAgainWithin</c>, else the method fails
    /// with <see cref="NotForeground"/>. UI Automation's focused element is read and noted only once the window is in front,
    /// so that no other program is asked.
    /// </summary>
    private void EnsureForeground(RealApp app)
    {
        if (app.ForegroundIsThis)
        {
            Note($"before the first key: the app's window the foreground window, with no click; UI Automation's focused element {app.FocusedInWords()}");
            return;
        }

        Note("before the first key: the app's window is not the foreground window; one real click on its title bar");
        try
        {
            app.ClickTitleBar();
        }
        catch (InvalidOperationException ex)
        {
            var refused = $"{NotForeground} {ex.Message}";
            Note(refused);
            throw new XunitException(refused);
        }

        try
        {
            app.WaitFor(() => app.ForegroundIsThis, "the app's window the foreground window", I.ForegroundAgainWithin);
        }
        catch (TimeoutException)
        {
            Note(NotForeground);
            throw new XunitException(NotForeground);
        }

        Note($"before the first key: the app's window the foreground window after the click; UI Automation's focused element {app.FocusedInWords()}");
    }

    /// <summary>Fails the method, before anything starts, while a warm UI Automation client runs (<see cref="WarmClientsNow"/>).</summary>
    private void AssertNoWarmClient(string when)
    {
        var problems = WarmClientsNow(when);
        if (problems.Count > 0)
        {
            throw new XunitException(problems[0]);
        }
    }

    /// <summary>
    /// The running processes' names read (Win32), the warm clients among them (<see cref="ColdHearing.WarmClientsAmong"/>)
    /// noted in run.txt with the list looked for; a problem's text when one runs, since it voids a cold listen.
    /// </summary>
    private List<string> WarmClientsNow(string when)
    {
        List<string> names = [];
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    names.Add(process.ProcessName);
                }
                catch (InvalidOperationException)
                {
                    // It ended between the list and the read.
                }
            }
        }

        var found = ColdHearing.WarmClientsAmong(names);
        Note($"{when}: UI Automation clients looked for, any of which voids a cold listen: {string.Join(", ", ColdHearing.WarmClientNames)}; running: {(found.Count == 0 ? "none" : string.Join(", ", found))}");
        return found.Count == 0
            ? []
            : [$"{when}: {string.Join(", ", found)} running: a UI Automation client on the desktop may read below the graph and warm the app's tree, which voids a cold listen. Close it and run again."];
    }

    /// <summary>A key or a combination on the real keyboard: never F1 (it opens the guide in the browser), never an Enter or a Space (<see cref="KeysOn"/>), and nothing while the window is not the foreground window.</summary>
    private static void Keys(RealApp app, params VirtualKeyShort[] keys)
    {
        Assert.DoesNotContain(VirtualKeyShort.F1, keys);
        Assert.False(keys[^1] is VirtualKeyShort.RETURN or VirtualKeyShort.SPACE, "An Enter or a Space goes by KeysOn, to the element it is meant for.");
        Assert.True(app.ForegroundIsThis, $"The app's window is not the foreground window: {string.Join("+", keys)} would reach another window.");
        app.PressKeys(keys);
    }

    /// <summary>As <see cref="Keys"/>, for a key meant for one element: UI Automation's focused element, read right before the key, must be <paramref name="automationId"/>, else nothing is sent.</summary>
    private static void KeysOn(RealApp app, string automationId, params VirtualKeyShort[] keys)
    {
        Assert.DoesNotContain(VirtualKeyShort.F1, keys);
        var focused = app.FocusedId();
        if (focused != automationId)
        {
            throw new XunitException($"The keyboard focus is on {focused ?? "nothing"}, not {automationId}: {string.Join("+", keys)} is not sent.");
        }

        Assert.True(app.ForegroundIsThis, $"The app's window is not the foreground window: {string.Join("+", keys)} would reach another window.");
        app.PressKeys(keys);
    }

    /// <summary>Text typed on the real keyboard, only while the window is the foreground window.</summary>
    private static void TypeKeys(RealApp app, string text)
    {
        Assert.True(app.ForegroundIsThis, $"The app's window is not the foreground window: typing \"{text}\" would reach another window.");
        app.TypeText(text);
    }

    /// <summary>An element in words for run.txt, read in a warm control: its id, control type, class and name, each <see cref="RealApp.NotReadable"/> where its read fails.</summary>
    private static string Describe(AutomationElement element) =>
        $"{RealApp.ReadOr(() => element.Properties.AutomationId.ValueOrDefault, RealApp.NotReadable) ?? "(no id)"} ({RealApp.ReadOr(() => element.Properties.ControlType.ValueOrDefault.ToString(), RealApp.NotReadable)}, class {RealApp.ReadOr(() => element.Properties.ClassName.ValueOrDefault, RealApp.NotReadable) ?? "none"}) \"{RealApp.ReadOr(() => element.Properties.Name.ValueOrDefault, RealApp.NotReadable)}\"";

    // ---- Launches and run.txt, as the 8a pass's (Phase8aRealWindowPass.cs), which keeps them private ----

    /// <summary>Notes the method's start in run.txt and makes it the prefix of <see cref="Note"/>'s lines; the result notes its end when disposed. Declare it first, after the skip.</summary>
    private LaunchNotes NoteLaunch(string method)
    {
        _method = method;
        Note(string.Create(CultureInfo.InvariantCulture, $"start {DateTimeOffset.Now:HH:mm:ss.fff}"));
        return new LaunchNotes(this);
    }

    /// <summary>Adds a line to run.txt, prefixed with the method under way.</summary>
    private void Note(string line) => Run.Note($"{_method}: {line}");

    /// <summary>Reads Windows' high contrast first and only (D224), notes it, and fails while it is on; never changes it.</summary>
    private void AssertDesktopReady()
    {
        var on = RealApp.HighContrastIsOn();
        Note($"Windows' high contrast is {(on ? "on" : "off")} (read only, D224)");
        if (on)
        {
            const string message = "Windows' high contrast is on. The pass needs it off and never changes it (D224): turn it off and run again.";
            Note(message);
            throw new XunitException(message);
        }
    }

    /// <summary>Starts the real app on <paramref name="data"/> with <paramref name="session"/> as its session, sized 1100×700, the display noted once. Disposes the app when sizing fails.</summary>
    private RealApp Launch(string data, SessionState session)
    {
        var app = RealApp.Launch(data, session);
        try
        {
            app.SetClientSize(DefaultSize.Width, DefaultSize.Height);
            if (!fixture.DisplayNoted)
            {
                Run.NoteDisplay(app);
                fixture.DisplayNoted = true;
            }

            return app;
        }
        catch
        {
            app.Dispose();
            throw;
        }
    }

    /// <summary>Waits, by the app's log alone, until <paramref name="repository"/> has loaded its history and read its working tree. Disposes the app when that fails.</summary>
    private static RealApp Opened(RealApp app, string repository)
    {
        try
        {
            app.WaitForLogLine(AppLogFile.Containing($"] {repository}: loaded "), LoadTimeout);
            app.WaitForLogLine(AppLogFile.WorkingTreeRead(repository), LoadTimeout);
            return app;
        }
        catch
        {
            app.Dispose();
            throw;
        }
    }

    /// <summary>A session of one tab on <paramref name="repository"/>, active.</summary>
    private static SessionState OneTab(string repository) => new() { Tabs = [new TabState(repository)], ActiveTab = 0 };

    /// <summary>The name the app gives a scenario's copy: its folder's.</summary>
    private static string NameOf(TempRepo repo) => Path.GetFileName(repo.Path);

    /// <summary>
    /// Closes the app by its window and notes the exit code and after how long; returns the code, or null, noted with why,
    /// when the close fails (a time-out, a window already gone), so that the fact still asserts its verdict first.
    /// </summary>
    private int? CloseNoted(RealApp app)
    {
        var clock = Stopwatch.StartNew();
        try
        {
            var code = app.Close();
            Note(string.Create(CultureInfo.InvariantCulture, $"the app exited with code {code} after {clock.Elapsed.TotalSeconds:0.0} s"));
            return code;
        }
        catch (Exception ex) when (RealApp.IsReadFailure(ex))
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"the close failed after {clock.Elapsed.TotalSeconds:0.0} s: {ex}"));
            return null;
        }
    }

    /// <summary>What <see cref="Listen"/> took in: the events since its mark, how long after the mark its condition was seen to hold (null when it did not), and the events not read yet.</summary>
    private sealed record Listened(IReadOnlyList<ColdEvent> Events, TimeSpan? MetAfter, int Unread);

    /// <summary>What a warm control heard, for the verdict, and why it was not run, when it was not.</summary>
    private sealed record WarmOutcome(string Heard, string? NotRun);

    /// <summary>Cold_rows' walk as far as it went: whether the focus reached the graph, and the display row of the last key sent (-1 before the first).</summary>
    private sealed class WalkState
    {
        public bool Reached { get; set; }

        public int At { get; set; } = -1;
    }

    /// <summary>run.txt's start and end of one method (<see cref="NoteLaunch"/>).</summary>
    private sealed class LaunchNotes(Phase8aColdListener listener) : IDisposable
    {
        private readonly Stopwatch _clock = Stopwatch.StartNew();

        public void Dispose() =>
            listener.Note(string.Create(CultureInfo.InvariantCulture, $"end {DateTimeOffset.Now:HH:mm:ss.fff}, after {_clock.Elapsed.TotalSeconds:0.0} s"));
    }
}
