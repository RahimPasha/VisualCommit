// The cold listener (D474 (3), D477; docs/phase-8a-design.md 15.4; docs/test-reports/phase-8a.md, "The real window (part U)"):
// twelve real-window launches; eleven listen to the app as a screen reader that never reads below what UI Automation hands it,
// which is how the owner's Narrator met the graph on 2026-11-29 and heard none of its rows (Cold_first_run_unconsulted, with
// no listener, reads the first-run screen's start texts from the app's log alone). A screen reader hears events:
// a focus change, a notification, a live region's change. It reads the sender an event hands it, and the focused element,
// and nothing below them. A check that reads an element before it listens makes the bridge build that element's node,
// after which events arrive that such a reader would never get: it proves nothing. So every fact keeps that discipline,
// and says where it reads on purpose.
//
// What each fact requires, on Windows with the app's backend (ColdHearing.OneChannelProblems): one channel per step. A row
// moved with the focus in the graph is heard by exactly one focus event onto the row's list item (F), selected (not for the
// graph's entry row, D481), its live setting Off, from the other of the two cursors than the (F) before it when no other
// focus event came between (ColdHearing.TurnsProblems); a text that takes no focus by exactly one notification (N) from the
// app's speech window, with its activity and processing (design 15.1.4), and no focus event of the app's within U.EventWait
// after it; no live region's event (L) from the app anywhere. Fallback_live_regions alone runs without the backend
// (VISUALCOMMIT_SPEECH=off) and requires an (L) where the others require an (N) (ColdRoute.LiveRegions). Each fact but the
// fallback's, the unconsulted start's (no listener: it ends through EndUnconsulted), the start kept behind's and the start
// met while a client registers ends with a one-channel control (design 15.4.5): the element read on purpose, its
// live setting Off, the same move once more, exactly one event of the expected kind and no (L). Each fact copies the app's
// "speech: " log lines into run.txt after the app's exit, and none may hold a word the fact expected (D475's log rule,
// checked before the verdict and again on the whole copy; a failure of the speech front among them is a problem of the fact,
// D487). Cold_first_run, Cold_first_run_behind and Cold_first_run_registering also read, from those lines, how each start
// text ended (D486; design 15.8.6), its first line and its partial phase (D488's "not delivered" lines; design 15.10.6),
// and the bound's Warning as a problem. The four first-run facts start the app in one of the lead's two kinds
// (RealApp.FrontStart, RealApp.Front.cs; the ruling R1 of D487): in front as soon as the window exists, or kept behind at
// the start, by Win32 alone before any UI Automation call of the test's but Cold_first_run_registering's listener's.
//
// The facts, in Phase8aColdOrder's order (ColdHearing.FactOrder; design 15.4.4's table): Cold_rows (the walk-through's steps
// 1 to 9 and 12, two and five Downs in one input; the listener registered before the start), Cold_tab_switch (R4),
// Cold_row_elsewhere (step 15), Cold_ref_click (step 10, by the real mouse: not cold, the rows found through UI
// Automation), Cold_status_bar (step 14), Cold_palette (step 16), Cold_first_run (steps 20 to 21a; the listener registered
// before the start; the start in front; Choose confirms Windows' Open dialog, found through UI Automation),
// Cold_first_run_unconsulted (design 15.8.6: the first-run screen's start texts with no listener at all, read from the app's
// log alone; the start in front), Cold_first_run_behind (D475's release at the front: the start kept behind, its texts held,
// then released at a click on the title bar; the listener registered before the start; no control of its own, D487),
// Cold_first_run_registering (D488, the lead's ruling 10.9 of ruling 125: the start in front, the listener's registration
// begun at the window's first sight on a thread of its own, so that the start texts are raised while a client registers,
// the spike's arm C; no control of its own), Cold_notice_status (the notice's status after an unanswered try; the listener registered before the start) and
// Fallback_live_regions (warm by design).
//
// In every real-window pass: the class runs whenever tests/VisualCommit.RealWindowTests runs whole, as a class of its own
// outside Phase8aOrder; no variable turns it on or off (D477: a gate check that skips unless a variable is set can pass a
// gate unrun). Run alone (Windows only; it takes the keyboard and the mouse and starts the app twelve times: 6 min 33 s at
// its first whole run with twelve facts, on 2026-12-03, 448 s with the heavy-run lock and the build):
//   bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aColdListener"
// one fact alone with --filter-method "*Phase8aColdListener.Cold_rows". Its run.txt lands in
// artifacts/visual/phase-8a-cold/real-window/run.txt, a folder of its own that only this class empties. No picture is taken.
// It refuses to run beside a screen reader or an inspector (ColdHearing.WarmClientNames), and before Windows 10 1709.
//
// Reading a pass. A focus event onto an element the app did not focus, and a notification the app did not raise, cannot be
// made by any client on the desktop (design 15.4.3): the (F) is raised by the window's peer's FocusChanged, the (N) by the
// app's own provider. What a warm client could add is an (L), which every fact but the fallback's forbids. So a pass on the
// fix needs no failure of the old build beside it; base-run.txt (outside the repository) stays the proof that these rules
// fail on 750eb33's code and that the listener hears a warm live region. A failure of Cold_rows, Cold_tab_switch or
// Fallback_live_regions after an upgrade of Avalonia sends the reader to AvaloniaPinTests' list of what to read again.
//
// What stays cold. From the process's start to the end of each cold part the class makes no call that returns another
// element of the app's tree or reads the Selection pattern. What it calls, and why each is cold:
// - RealApp.Launch and RealApp.LaunchHeard: Process.Start, FlaUI's Application.Attach (the process by its id) and
//   GetMainWindow, which waits for Process.MainWindowHandle and calls UIA3Automation.FromHandle on it; the window's
//   NativeWindowHandle and AutomationId read (its own properties); SetWindowPos (Win32); WaitUntilIdle. No search, no walk.
// - SetClientSize, NoteDisplay, HighContrastIsOn, ForegroundIsThis, ClickTitleBar, SetPointerOnTitleBar: Win32 alone.
// - A start of the two kinds (RealApp.FrontStart), inside the launch before FlaUI: Process.MainWindowHandle polled,
//   SetWindowPos without activation, GetForegroundWindow and GetAncestor, GetClassName, GetWindowThreadProcessId,
//   WindowFromPoint, LockSetForegroundWindow, SetCursorPos and SendInput (FlaUI's Mouse), the app's log file: Win32 alone;
//   ClickTitleBarTimed the same.
// - The waits for a repository, a fetch's end and a search: the app's log file (WaitForLogLine, LogLines).
// - Keys: SendInput by FlaUI's Keyboard (PressKeys, Keyboard.Type) and RealApp.PressInOneInput, each only while the window
//   is the foreground window.
// - The listener (RealApp.ColdListener): GetRootElement, ElementFromHandle on the app's window, and event registrations;
//   the senders' own properties read by the listener's reader thread as each event arrives, never in a handler. In
//   Cold_first_run_registering the same registrations are made during the start, from the window's first sight, on a
//   thread of their own (RealApp.ColdRegistration): what a screen reader started with the app does, on purpose.
// - FocusedId, FocusedInWords and FocusedIdAndRuntimeId: GetFocusedElement and the focused element's own properties, as a
//   screen reader reads them.
// Called only after a fact's cold part, in its control, or in a fact warm by design, each commented where it is:
// RealApp.Find, FindAll, ShownElements, RefRow, HasRefRow, FindFirstChild, ChooseFileInDialogGuarded (a tree outside
// Avalonia's), RealApp.LiveSettingOf. RealApp.Close (FlaUI's Window.Close, which looks for the title bar's close button) runs
// only at the end, after the verdict is written.
//
// What a fact always ends with: a verdict in run.txt, "verdict: PASS" or "verdict: FAIL" with every problem in words, also
// when a step stopped on an exception (a key refused because the window lost the foreground, a wait that ran out, the app
// gone): such a stop is a problem of its part, the fact goes on to its control and its verdict, and a fact that stops before
// its first step writes its verdict too.
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels.Operations;
using VisualCommit.App.Views.Commands;
using VisualCommit.Core;
using VisualCommit.Core.Git;
using VisualCommit.Core.Operations;
using VisualCommit.Core.Session;
using VisualCommit.Git;
using VisualCommit.Testing;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// One run of the cold listener, shared by its facts: one run.txt in a folder of its own (<see cref="Folder"/>). Its
/// constructor does nothing: the run, which empties the folder, is made by the first fact that notes a line, so that a fact
/// run alone with <c>--filter-method</c> empties it no sooner than its own first line, as Phase8aPerformanceRun does.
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

    /// <summary>
    /// Whether run.txt says how many of <c>RealApp.Problems</c> (the test process's, never drained) were queued when the
    /// class's first fact began: the run's <c>PROBLEM:</c> lines at its end hold those of the classes that ran before it.
    /// </summary>
    internal bool QueuedProblemsNoted { get; set; }

    public void Dispose() => _run?.Dispose();
}

/// <summary>
/// The cold listener's facts in their order (design 15.4.3; D477): <see cref="ColdHearing.FactOrder"/>, design 15.4.4's
/// table, so that two run.txt files compare line by line. ColdListenerRuleTests holds that the order names exactly the
/// class's <c>[Fact]</c>s, each once, and that the class is ordered by this orderer, as Phase8aOrderTests holds Phase8aOrder.
/// A fact the order does not name would run last, by name.
/// </summary>
public sealed class Phase8aColdOrder : ITestCaseOrderer
{
    public IReadOnlyCollection<TTestCase> OrderTestCases<TTestCase>(IReadOnlyCollection<TTestCase> testCases)
        where TTestCase : notnull, ITestCase
    {
        ArgumentNullException.ThrowIfNull(testCases);
        return [.. testCases.OrderBy(test => Rank(test.TestMethodName)).ThenBy(test => test.TestMethodName, StringComparer.Ordinal)];
    }

    private static int Rank(string? method)
    {
        var index = method is null ? -1 : ColdHearing.FactOrder.ToList().IndexOf(method);
        return index < 0 ? int.MaxValue : index;
    }
}

/// <summary>
/// The cold listener's twelve launches (the file's head says what each requires, how it is run, how a pass is read and why
/// each call is cold; design 15.4.4). Each fact is a fresh process; it collects its problems, writes each to run.txt as it
/// is found, and asserts them at its end, so that run.txt holds every step, the control runs after a cold part that failed,
/// and the verdict says what the cold part and the control heard (<see cref="ColdHearing.Verdict"/>).
/// </summary>
[TestCaseOrderer(typeof(Phase8aColdOrder))]
public sealed class Phase8aColdListener(Phase8aColdRun fixture) : IClassFixture<Phase8aColdRun>
{
    /// <summary>How long the app may take to open a scenario, a fetch to end, the first-run screen to be told or Check again's search to end.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(60);

    /// <summary>How long a change that follows an input may take to show: the 8a pass's.</summary>
    private static readonly TimeSpan StepTimeout = TimeSpan.FromSeconds(30);

    /// <summary>After a step's wait ended: a quiet half second, for a second event of the same step.</summary>
    private static readonly TimeSpan Quiet = TimeSpan.FromMilliseconds(500);

    /// <summary>How often a wait looks at what the listener's reader has read.</summary>
    private static readonly TimeSpan DrainInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>
    /// How long the search's Enter may take to select its match: Enter starts the search at once and selects the match
    /// once git has searched the rows before it (SearchViewModel.GoWhenKnown), so it waits for git, which the moves do
    /// not. A guess, three times <c>U.EventWait</c>.
    /// </summary>
    private static readonly TimeSpan SearchWait = TimeSpan.FromSeconds(15);

    /// <summary>The most F6 presses that reach the graph (from the window with nothing focused the walk-through needs two).</summary>
    private const int MostF6 = 6;

    /// <summary>The most Tab or Shift+Tab presses that reach a button of the first-run screen (design 15.4.4 fact 7).</summary>
    private const int MostTabs = 12;

    /// <summary>
    /// How long <c>Cold_first_run_unconsulted</c> waits, from the wait's own begin (after the check before the first key), for
    /// the body's "dropped" line (design 15.8.6): twice the app's wait of 10 s in front for a client, and its last try. The
    /// fact's note times the wait and that line from the start's first read that found the window in front (F3).
    /// </summary>
    private static readonly TimeSpan UnconsultedWait = TimeSpan.FromSeconds(20);

    /// <summary>The line the stand-in <c>none</c> makes the app log at each search for git (part F's launch 7's).</summary>
    private const string NotLookedForLine = "Git was not looked for on this computer: " + GitLocator.StandInVariable + " names no git program (" + F.MissingLaunchStandIn + ").";

    /// <summary>The label of Cold_first_run's Choose, which is not cold by design: its problems say so where the verdict lists them.</summary>
    private const string ChooseLabel = "Choose (not cold by design: Windows' Open dialog found through UI Automation)";

    /// <summary>run.txt's line and the failure when the window cannot be brought in front before the first key.</summary>
    private const string NotForeground = "The app's window is not the foreground window, even after a click on its title bar: a real key would reach another window, so none is sent.";

    /// <summary>The dates as the app shows them with VISUALCOMMIT_TIME_ZONE=UTC, which every launch sets (RealApp's StartInfoFor).</summary>
    private static readonly DateDisplay Utc = new(TimeZoneInfo.Utc);

    /// <summary>A step that must give no counted event with its other words, of any kind, and no (L): the words null.</summary>
    private static readonly ColdExpectation Nothing = new(null, ColdHeard.None);

    /// <summary>Every word a fact expected some step to give, for the log rule (D475): none may be in the app's speech lines.</summary>
    private readonly HashSet<string> _expectedWords = new(StringComparer.Ordinal);

    /// <summary>Every activity a fact expected a notification of, for run.txt's count of the app's raised, dropped and held lines.</summary>
    private readonly List<string> _expectedActivities = [];

    /// <summary>The method under way, which every line of run.txt from <see cref="Note"/> starts with.</summary>
    private string _method = "(no method)";

    /// <summary>
    /// How many of the listener's events earlier steps took: a step's events are the listener's from there to its end, so
    /// that none falls between two steps and none is in two (a late event is judged in the step it came in).
    /// </summary>
    private int _ledger;

    /// <summary>Whether the fact wrote its verdict: a fact that stops before writes one saying where it stopped.</summary>
    private bool _verdictNoted;

    /// <summary>
    /// Whether the fact judged its start texts (<see cref="StartTextsHeard"/>), whose problems name the bound's Warning
    /// (<see cref="ColdHearing.StartTextProblems"/>): the log rule then does not name it again (<see cref="LogRule"/>).
    /// </summary>
    private bool _startTextsJudged;

    /// <summary>
    /// The failures of the speech front the log rule named before the verdict (<see cref="LogRule"/>): the log rule after the
    /// exit names only the others (<see cref="LogRuleAfterTheExit"/>, <see cref="ColdHearing.FrontFailuresAfterTheVerdict"/>).
    /// </summary>
    private IReadOnlyList<string> _frontFailuresBeforeTheVerdict = [];

    private RealWindowRun Run => fixture.Run;

    // ---- 1. Cold_rows ----

    /// <summary>
    /// The walk-through's steps 1 to 9 and 12, then two and five Downs in one input (design 15.4.4 fact 1): the listener
    /// registered before the start; one tab on a copy of "ops" with README.md changed; the pointer on the title bar; the
    /// window in front. Step 1: no (N) and no (L) from the app before the first key. Step 2: F6 until a focus event from the
    /// app is an (F): one channel, the entry row "Working changes", not selected, its help text empty, UI Automation's focus
    /// on it, and no focus event onto <c>GraphRows</c>. Steps 3 to 8 (<see cref="ColdHearing.Steps3To8"/>): each move that
    /// lands on a row one channel (F) with its words, UI Automation's focus on the row by the (F)'s runtime id, the help text
    /// at step 4's HEAD row and step 6's Alpha one the row's hint; PageDown on the last row nothing. Step 9: Shift+F10 a
    /// focus event onto <c>Stage all</c>, Esc one channel (F) "Working changes". Step 12: Down to the stash's row, F6 to the
    /// right panel, Ctrl+Shift+M a focus event onto <c>CommitSummary</c> and after it one channel (N) "Working changes"
    /// (<c>GraphRow</c>, <c>MostRecent</c>), Shift+F6 one channel (F) "Working changes". Two Downs in one input: exactly two
    /// (F)s in row order; five: in row order, none twice, the last on "Add core". The turns rule over the walk. The control:
    /// <c>GraphRows</c>' first child read on purpose, its live setting Off, then Up: one channel (F) "Alpha one".
    /// </summary>
    [Fact]
    public async Task Cold_rows()
    {
        using var notes = Begin(nameof(Cold_rows));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            repo.WriteFile(U.Readme, U.ReadmeChanged);
            var rows = await OpsRowWordsAsync(repo);
            var moves = ColdHearing.Steps3To8(rows.Count - 1, U.MainWork.DisplayRow);
            Note($"the walk's rows, display row by display row: {string.Join(" | ", rows.Select((words, row) => string.Create(CultureInfo.InvariantCulture, $"{row} \"{words}\"")))}");
            using var ears = RealApp.ColdListener.BeforeLaunch();
            Note($"the listener registered before the start: {string.Join("; ", ears.Registered)}");
            using var app = Opened(LaunchHeard(ears, Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
            ears.Attach(app);
            NoteListening(app, ears);
            PointerAside(app);
            EnsureForeground(app, ears);

            List<string> cold = [];
            var walk = new WalkState();
            TryPart(cold, "the cold part", () => RowsCold(app, ears, rows, moves, walk, cold));
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                walk.Done ? null : "the cold part stopped before its five Downs, so the selection does not rest on \"Add core\"",
                () => RowsControl(app, ears, rows, walk, control));
            EndFact(app, ears, "the graph's rows, the walk-through's steps 1 to 9 and 12 and keys in one input", cold, control, outcome);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 2. Cold_tab_switch ----

    /// <summary>
    /// R4, a switch of tabs (design 15.4.4 fact 2): two tabs, A and B, each on its own copy of "ops" with README.md changed
    /// (B's working tree's folder renamed, so that the log names each), A active; before any key B's history loaded and its
    /// working tree read, by the log alone; the listener after the start. 1: F6 into the graph, A's entry row; Ctrl+Tab to B
    /// and back, each one channel (F) "Working changes" not selected; Down, selected. 2: Ctrl+Tab to B, its entry row, not
    /// selected, and no focus event onto <c>GraphRows</c>; Down. 3: Ctrl+Tab to A and to B, "Working changes" selected, the
    /// same key, each one channel. 4: in B Down four times to "Main work", Ctrl+Tab to A, Down four times, Ctrl+Tab to B:
    /// one channel (F) "Main work". 5: Shift+F6 to the left panel's first section; Ctrl+Tab to A: the focus on A's section,
    /// and within <c>U.EventWait</c> no counted event with a row's words and no (N) of <c>OperationStatus</c>. The turns rule
    /// over the fact. The control: <c>GraphRows</c>' first child read on purpose, its live setting Off; F6 into the graph
    /// (A's "Main work"), then Ctrl+Tab to B, each one channel (F) "Main work", by turns.
    /// </summary>
    [Fact]
    public async Task Cold_tab_switch()
    {
        using var notes = Begin(nameof(Cold_tab_switch));
        try
        {
            using var first = await Scenarios.OperationsAsync();
            first.WriteFile(U.Readme, U.ReadmeChanged);
            using var second = await Scenarios.OperationsAsync();
            second.WriteFile(U.Readme, U.ReadmeChanged);
            var rows = await OpsRowWordsAsync(first);
            var tabA = first.Path;
            var tabB = RenamedWorkingFolder(second.Path, "-b");
            Note($"tab A on {NameOf(tabA)}, tab B on {NameOf(tabB)} (a second copy of \"ops\", its working tree's folder renamed so that the log names each tab)");
            using var app = Opened(Opened(Launch(Run.NewDataDirectory(), new SessionState { Tabs = [new TabState(tabA), new TabState(tabB)], ActiveTab = 0 }), NameOf(tabA)), NameOf(tabB));
            PointerAside(app);
            using var ears = app.ListenCold();
            NoteListening(app, ears);
            EnsureForeground(app, ears);
            NoteBeforeTheFirstKey(ears);

            List<string> cold = [];
            var walk = new WalkState();
            TryPart(cold, "the cold part", () => TabSwitchCold(app, ears, rows, walk, cold));
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                walk.Done ? null : "the cold part stopped before its last switch, so the focus is not in A's left panel with \"Main work\" exposed in both tabs",
                () => TabSwitchControl(app, ears, rows, control));
            EndFact(app, ears, "a switch of tabs, R4", cold, control, outcome);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 3. Cold_row_elsewhere ----

    /// <summary>
    /// The walk-through's step 15 (design 15.4.4 fact 3), in a process whose graph never had the focus: one tab on a copy of
    /// "ops" with README.md changed; the listener after the start; Ctrl+F, waited for until UI Automation's focused element is
    /// <c>SearchBox</c>; <c>alpha</c> typed, no counted event; then Enter, F3 and Shift+F3, each sent onto <c>SearchBox</c>:
    /// one channel (N) <c>GraphRow</c>, <c>MostRecent</c>, "Alpha two", "Alpha one", "Alpha two", no focus event onto
    /// <c>GraphSelectedRow</c>, the focus still in <c>SearchBox</c>. The control: <c>GraphRows</c>' first child read on purpose,
    /// its live setting Off; F3: one channel (N) "Alpha one".
    /// </summary>
    [Fact]
    public async Task Cold_row_elsewhere()
    {
        using var notes = Begin(nameof(Cold_row_elsewhere));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            repo.WriteFile(U.Readme, U.ReadmeChanged);
            var rows = await OpsRowWordsAsync(repo);
            using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
            PointerAside(app);
            using var ears = app.ListenCold();
            NoteListening(app, ears);
            EnsureForeground(app, ears);
            NoteBeforeTheFirstKey(ears);

            List<string> cold = [];
            var inBox = false;
            TryPart(cold, "the cold part", () =>
            {
                inBox = SearchBoxOpened(app, ears, rows, cold);
                SearchKey(app, ears, rows, cold, "Enter", [VirtualKeyShort.RETURN], U.AlphaTwo.Name, SearchWait);
                SearchKey(app, ears, rows, cold, "F3", [VirtualKeyShort.F3], U.AlphaOne.Name, U.EventWait);
                SearchKey(app, ears, rows, cold, "Shift+F3", [VirtualKeyShort.SHIFT, VirtualKeyShort.F3], U.AlphaTwo.Name, U.EventWait);
            });
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                inBox ? null : $"the keyboard focus never reached {U.SearchBoxId}",
                () =>
                {
                    // On purpose, the cold part over: the row's node made (the warm control of 2026-11-29).
                    var child = WarmTheRow(app);
                    ReadLiveSetting(app, child, $"{U.GraphRowsId}' first child", "Off", control);
                    return SearchKey(app, ears, rows, control, "the control's F3", [VirtualKeyShort.F3], U.AlphaOne.Name, U.EventWait)
                        ? ColdHearing.ControlHeld($"{U.GraphRowsId}' first child", $"F3 in {U.SearchBoxId}", ColdHeard.Notification)
                        : string.Empty;
                });
            EndFact(app, ears, "a row moved with the focus in the search box, step 15", cold, control, outcome);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 4. Cold_ref_click ----

    /// <summary>
    /// The walk-through's step 10 by the real mouse (design 15.4.4 fact 4), not cold by design: the left panel's rows are
    /// found through UI Automation (<see cref="RealApp.RefRow"/>, a search that may make any node). One tab on a copy of
    /// "ops" with README.md changed; the listener after the start; the window in front, so that no click is its activation.
    /// A click on <c>Local branches › main</c>: one channel (N) "Main work" (<c>GraphRow</c>, <c>MostRecent</c>), the focus
    /// event onto <c>RefItem</c> "main" before it, no focus event onto the row; on the folder <c>feature</c>: within
    /// <c>U.EventWait</c> no counted event with a row's words; on <c>alpha</c>: one channel (N) "Alpha two". The control: the
    /// graph's first child read, its live setting Off, and a click on <c>main</c> again: one channel (N) "Main work".
    /// </summary>
    [Fact]
    public async Task Cold_ref_click()
    {
        using var notes = Begin(nameof(Cold_ref_click));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            repo.WriteFile(U.Readme, U.ReadmeChanged);
            var rows = await OpsRowWordsAsync(repo);
            using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
            PointerAside(app);
            using var ears = app.ListenCold();
            NoteListening(app, ears);
            EnsureForeground(app, ears);
            NoteBeforeTheFirstKey(ears);

            List<string> cold = [];
            var clicked = false;
            TryPart(cold, "the clicks", () =>
            {
                RefClick(app, ears, rows, cold, [U.LocalBranches, U.Main], U.MainWork.Name);
                RefClick(app, ears, rows, cold, [U.LocalBranches, U.Feature], null);
                RefClick(app, ears, rows, cold, [U.LocalBranches, U.Feature, U.Alpha], U.AlphaTwo.Name);
                clicked = true;
            });
            ProblemsOf(cold, WarmClientsNow("at the end of the clicks"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                clicked ? null : "the clicks stopped before alpha's, so a click on main would not change the selection as the fact's does",
                () =>
                {
                    // On purpose: the cursor, likely warm after the searches, read and its live setting judged.
                    var child = WarmTheRow(app);
                    ReadLiveSetting(app, child, $"{U.GraphRowsId}' first child", "Off", control);
                    return RefClick(app, ears, rows, control, [U.LocalBranches, U.Main], U.MainWork.Name, "the control's click")
                        ? ColdHearing.ControlHeld($"{U.GraphRowsId}' first child", $"a click on {U.Main}", ColdHeard.Notification)
                        : string.Empty;
                });
            EndFact(app, ears, "a branch clicked in the left panel, step 10", cold, control, outcome, ColdVerdictKind.WarmStepsWithControl);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 5. Cold_status_bar ----

    /// <summary>
    /// The walk-through's step 14 (design 15.4.4 fact 5): one tab on a copy of "ops", whose origin is the bare
    /// <c>origin.git</c> beside it (auto-fetch is off in every launch, <c>GitIsolation.ApplyMachineIndependence</c>, so the
    /// fetch never waits behind one and D483's <c>Ready</c> never comes); the listener after the start; a real Ctrl+Shift+F,
    /// its end waited for in the log: the start and the result each one channel (N) <c>OperationStatus</c>,
    /// <c>MostRecent</c>, the start's before the result's, and no (N) of another activity. The control:
    /// <c>OperationStatus</c> found on purpose, its live setting Off; a second fetch: the same two, each one channel.
    /// </summary>
    [Fact]
    public async Task Cold_status_bar()
    {
        using var notes = Begin(nameof(Cold_status_bar));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            repo.WriteFile(U.Readme, U.ReadmeChanged);
            var name = NameOf(repo.Path);
            using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), name);
            PointerAside(app);
            using var ears = app.ListenCold();
            NoteListening(app, ears);
            EnsureForeground(app, ears);
            NoteBeforeTheFirstKey(ears);
            Note($"the texts listened for: the start \"{U.FetchRunning}\", the result \"{U.FetchedAll}\"");

            List<string> cold = [];
            var coldEnded = TryPart(cold, "the cold part", () => Fetch(app, ears, name, 1, "the cold fetch", cold));
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                coldEnded ? null : "the cold fetch's end never came, so a second fetch's end could not be told in the log",
                () =>
                {
                    // On purpose, the cold part over: the status text's node made.
                    var status = app.Find(U.OperationStatusId);
                    Note($"control: {U.OperationStatusId} found in the window on purpose: {Describe(status)}");
                    ReadLiveSetting(app, status, U.OperationStatusId, "Off", control);
                    return Fetch(app, ears, name, 2, "the control's fetch", control)
                        ? ColdHearing.ControlHeld(U.OperationStatusId, "a second fetch", ColdHeard.Notification)
                        : string.Empty;
                });
            EndFact(app, ears, "the status bar's fetch, step 14", cold, control, outcome);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 6. Cold_palette ----

    /// <summary>
    /// The walk-through's step 16 (design 15.4.4 fact 6): one tab on "ops"; the listener after the start; the window in
    /// front. Ctrl+Shift+P, waited for until UI Automation's focused element is <c>CommandPaletteBox</c>: one channel (N)
    /// <c>Palette</c>, <c>MostRecent</c>, "Fetch all remotes, Ctrl+Shift+F", after the box's focus event. Down, Down, Up: each
    /// one channel (N) <c>ImportantMostRecent</c>, "Pull, Ctrl+Shift+L", "Push, Ctrl+Shift+K", "Pull, Ctrl+Shift+L", the focus
    /// kept on the box, no focus event onto anything else. <c>fet</c> typed: within the palette's typing pause and
    /// <c>U.EventWait</c> after the last letter exactly one (N) of <c>Palette</c>, <c>MostRecent</c>, "Fetch all remotes,
    /// Ctrl+Shift+F", none before the last letter; <c>zz</c>: the same with "No matches". Esc, waited for until the palette has
    /// gone. The control: Ctrl+Shift+P again, the opening's one channel; <c>CommandPaletteList</c> found on purpose and its
    /// first item read, its live setting Off; Down: one channel (N) "Pull, Ctrl+Shift+L".
    /// </summary>
    [Fact]
    public async Task Cold_palette()
    {
        using var notes = Begin(nameof(Cold_palette));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            repo.WriteFile(U.Readme, U.ReadmeChanged);
            using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo.Path));
            PointerAside(app);
            using var ears = app.ListenCold();
            NoteListening(app, ears);
            EnsureForeground(app, ears);
            NoteBeforeTheFirstKey(ears);
            Note(string.Create(CultureInfo.InvariantCulture, $"the palette's typing pause, the app's CommandPaletteView.TypingPause: {CommandPaletteView.TypingPause.TotalMilliseconds:0} ms"));

            List<string> cold = [];
            var closed = false;
            TryPart(cold, "the cold part", () =>
            {
                OpenPalette(app, ears, cold, "Ctrl+Shift+P");
                foreach (var (move, index) in U.PaletteMoves.Select((move, index) => (move, index)))
                {
                    MoveInPalette(app, ears, cold, string.Create(CultureInfo.InvariantCulture, $"move {index + 1}, {move.Key}"), move);
                }

                TypeInPalette(app, ears, cold, U.PaletteQuery, Said(U.PaletteOpening.Words, U.Activities.Palette, U.Processings.MostRecent));
                TypeInPalette(app, ears, cold, U.PaletteNoMatchLetters, Said(U.PaletteNoMatches, U.Activities.Palette, U.Processings.MostRecent));
                ClosePalette(app, ears, cold, "Esc");
                closed = true;
            });
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                closed ? null : "the cold part stopped before the palette closed",
                () =>
                {
                    var before = control.Count;
                    OpenPalette(app, ears, control, "the control's Ctrl+Shift+P");

                    // On purpose: the palette's list and its first item read (its row's node made).
                    var item = RealApp.ReadOr<AutomationElement?>(() => app.Find(U.PaletteListId).FindFirstChild(), null)
                        ?? throw new InvalidOperationException($"{U.PaletteListId} gives no first item to read on purpose.");
                    Note($"control: {U.PaletteListId} found and its first item read on purpose: {Describe(item)}");
                    ReadLiveSetting(app, item, $"{U.PaletteListId}' first item", "Off", control);
                    MoveInPalette(app, ears, control, "the control's Down", U.PaletteMoves[0]);
                    ClosePalette(app, ears, control, "the control's Esc");
                    return control.Count == before
                        ? ColdHearing.ControlHeld($"{U.PaletteListId}' first item", "Down", ColdHeard.Notification)
                        : string.Empty;
                });
            EndFact(app, ears, "the command palette, step 16", cold, control, outcome);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 7. Cold_first_run ----

    /// <summary>
    /// The walk-through's steps 20 to 21a (design 15.4.4 fact 7, 15.8.6): the listener registered before the start, as a
    /// screen reader running before the app is, and never after it (a listener registered once the window exists meets the
    /// same race and would hide whether the start texts' fix is needed); two restored tabs, each a copy of "ops", the
    /// stand-in <c>none</c> (no git), so that both come back as <c>New tab</c> on the first-run screen; the start in front
    /// (<see cref="RealApp.StartKind.InFront"/>, the lead's ruling R1 of D487: at the window's first sight, by Win32 alone,
    /// topmost without activation and, when another window is in front, one click on its title bar), its steps in run.txt
    /// and, after the listen, when the window came in front against the app's first speech line of <c>GitSetup</c>; Attach
    /// right after the launch, its span on the wall clock noted in run.txt beside the app's speech lines; the check before
    /// the first key kept, which clicks only when the window left the front after the start. At start, before any key, within
    /// the load's time: one channel (N) <c>GitSetup</c>, <c>All</c>, the title, and one with the body, the title's first,
    /// each once for the two tabs, no focus event of the app's within <c>U.EventWait</c> after the body's, and after the
    /// click and the activation's focus event when the window came to the front only by the click; from the app's speech
    /// lines, exactly two start texts of <c>GitSetup</c> ended by a consulted raise, none dropped or withdrawn, none raised
    /// and not consulted, no guard's or bound's Warning (and, by the log rule, no failure of the speech front), and each text
    /// noted (its length; its first line, ended at its first raise, "not consulted at try 1" or "not delivered at try 1", with
    /// its letters; its "not delivered" lines and the time from the first to the last; its try, the time after the wait
    /// began, the letters, an "asked for" line after it), with the fix and the amendment exercised counted (D488, design
    /// 15.10.6); a text consulted and not heard whose raise
    /// fell inside Attach's span is limit 1, met during the test's own registration. Tab until <c>Check again</c> (its help
    /// text the title); Enter: no counted <c>Checking…</c>, no (N) of <c>GitSetup</c>, the focus back on it, its help text the
    /// title. Shift+Tab until <c>Choose git.exe…</c>; Enter; Windows' Open dialog given <c>whoami.exe</c> (found through UI
    /// Automation, not cold); then the focus back on Choose, its help text the refusal, and one or two (N) of
    /// <c>GitSetupError</c>, <c>MostRecent</c>, a <c>Checking…</c> allowed before the focus event, the last after it, the
    /// refusal, one channel. The control: <c>GitSetupTitle</c> and <c>GitSetupError</c> found on purpose, their live settings
    /// Off, the error line's name the refusal; Choose and whoami.exe again: the same. The control runs after a client has
    /// reached the app, so its verdict does not say whose a failure at the start is (<see cref="ColdVerdictKind.ColdWithLateControl"/>).
    /// </summary>
    [Fact]
    public async Task Cold_first_run()
    {
        using var notes = Begin(nameof(Cold_first_run));
        try
        {
            using var first = await Scenarios.OperationsAsync();
            using var second = await Scenarios.OperationsAsync();
            var whoami = Path.Combine(Environment.SystemDirectory, U.ChooseRefusedProgram);
            Note($"two restored tabs, on {first.Path} and {second.Path}; the stand-in {F.MissingLaunchStandIn}; the program Choose is given: {whoami} (present: {File.Exists(whoami)})");
            using var ears = RealApp.ColdListener.BeforeLaunch();
            Note($"the listener registered before the start: {string.Join("; ", ears.Registered)}");
            var started = ears.Now;

            // In front as soon as the window exists (the lead's ruling R1 of D487): its steps by Win32 alone inside the launch,
            // before any UI Automation call of the test's (a click on the title bar only when another window is in front).
            using var start = new RealApp.FrontStart(RealApp.StartKind.InFront);
            using var app = LaunchHeard(
                ears,
                Run.NewDataDirectory(),
                new SessionState { Tabs = [new TabState(first.Path), new TabState(second.Path)], ActiveTab = 0 },
                RealApp.StandInEnvironment(F.MissingLaunchStandIn),
                start);

            // Attach right after the launch, as in the runs that found the start texts lost (the lead's ruling 10.10): its
            // registrations on the window's subtree take about a second, and a raise consulted inside them may be lost (limit
            // 1 of design 15.8.8). Its span on the wall clock, which the app's log's time stamps are on too.
            var attachBegan = DateTimeOffset.Now;
            ears.Attach(app);
            var attach = new AttachSpan(attachBegan, DateTimeOffset.Now);
            Note(string.Create(CultureInfo.InvariantCulture, $"Attach (the window's record-only events registered on its subtree): from {attach.Began.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} to {attach.Ended.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, {(attach.Ended - attach.Began).TotalMilliseconds:0} ms, on the wall clock the app's log's time stamps are on"));
            NoteListening(app, ears);
            PointerAside(app);

            // The check before the first key stays: it clicks only when the window left the front after the start. The click
            // the texts are judged against is the start's when the window came in front by it, else this check's.
            var ensured = EnsureForeground(app, ears);
            var front = start.InFrontByTheClick == true && start.Click?.HeardAt is { } startClick ? (Clicked: true, ClickAt: startClick) : ensured;

            List<string> cold = [];
            var atChoose = false;
            TryPart(cold, "the cold part", () =>
            {
                FirstRunShown(app, ears, cold, started, front, attach);
                NoteFrontAgainstTheLog(app, start, "at start");
                TabTo(app, ears, cold, "Check again", F.CheckAgainId, backwards: false);
                CheckAgain(app, ears, cold);
                TabTo(app, ears, cold, "Choose", F.ChooseId, backwards: true);
                atChoose = true;
            });
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            // Choose: Windows' Open dialog is found through UI Automation (a tree outside Avalonia's), so this part is not
            // cold by design (design 15.4.4, 15.4.12); its (N)s do not depend on nodes. Its problems say so in their label.
            string? refusal = null;
            if (atChoose)
            {
                TryPart(cold, ChooseLabel, () => refusal = Choose(app, ears, cold, whoami, ChooseLabel));
            }

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                refusal is null ? "Choose gave no refusal to read again" : null,
                () =>
                {
                    var before = control.Count;

                    // On purpose: the screen's title and error line found in the window.
                    var title = app.ShownElements(F.TitleId) is [var shownTitle] ? shownTitle : throw new InvalidOperationException($"{app.ShownElements(F.TitleId).Count} elements {F.TitleId} are on screen, not one.");
                    var error = app.ShownElements(F.ErrorId) is [var shownError] ? shownError : throw new InvalidOperationException($"{app.ShownElements(F.ErrorId).Count} elements {F.ErrorId} are on screen, not one.");
                    Note($"control: {F.TitleId} and {F.ErrorId} found on purpose: {Describe(title)}; {Describe(error)}");
                    ReadLiveSetting(app, title, F.TitleId, "Off", control);
                    ReadLiveSetting(app, error, F.ErrorId, "Off", control);
                    var shown = RealApp.ReadOr(() => error.Properties.Name.ValueOrDefault, RealApp.NotReadable);
                    if (!string.Equals(shown, refusal, StringComparison.Ordinal))
                    {
                        Problem(control, $"control: {F.ErrorId}'s name is \"{shown}\", not the refusal the last notification said, \"{refusal}\".");
                    }

                    var again = Choose(app, ears, control, whoami, "the control's Choose");
                    return control.Count == before && again is not null
                        ? $"after {F.TitleId} and {F.ErrorId} were read on purpose, their live settings read Off and the error line's name the refusal, and Choose with whoami.exe again gave the refusal on one channel (its notification (N), a \"{F.Checking}\" allowed before the focus event onto {F.ChooseId}) and no live region."
                        : string.Empty;
                });
            EndFact(app, ears, "the first-run screen, steps 20 to 21a", cold, control, outcome, ColdVerdictKind.ColdWithLateControl);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 7, with no client: Cold_first_run_unconsulted (design 15.8.6, the lead's ruling 10.4) ----

    /// <summary>
    /// The first-run screen's start texts with no client at all (design 15.8.6, the lead's ruling 10.4; D486): no listener,
    /// neither before the start nor after it; one restored tab, a copy of "ops", the stand-in <c>none</c>; the start in front
    /// (<see cref="RealApp.StartKind.InFront"/>, the lead's ruling R1 of D487), then the window brought to the front as the
    /// other facts bring it (<see cref="EnsureForeground"/>: a click on its title bar only when still needed; its reads of UI
    /// Automation's focus stay, the harness's own); then no key until the app's log holds the body's
    /// "dropped" line, at most <see cref="UnconsultedWait"/> from the wait's begin, the note giving the wait's begin and end and
    /// the "dropped" line's stamp on the wall clock from the start's first read that found the window in front (from the check
    /// before the first key when no read of the start found it so); then the close. From the app's log
    /// alone, after its exit (<see cref="ColdHearing.UnconsultedStartProblems"/>): the title's "not consulted at try 1", then
    /// its "dropped" line with at least 10,000 ms in front and 2 tries; the body's "dropped" with 0 tries; no raise of
    /// <c>GitSetup</c> consulted, none consulted in part (no "not delivered" line, D488); no guard's or bound's Warning, no
    /// failure of the speech front; the speech window's "is destroyed" line with 0 WM_GETOBJECT answered.
    /// It proves on the app's own code, at every run, what <c>Cold_first_run</c> proves only when its run meets the race: that
    /// a raise on the UI thread with no client is reported not consulted, that the timer tries, and that the cap ends the
    /// wait; and it notes the cost. A "consulted" line here means that a client reached the speech window: the harness's own
    /// UI Automation reads (a client that only reads makes raises consulted, which reopens limit 3, design 15.8.8), a
    /// listener's handler still registered in the test process, or another program. Each look of the wait also reads the
    /// foreground, its time measured from that same read: a wait that runs out with the app's window out of the front, or
    /// after it left the front, is a problem that says so with the last read (<see cref="ColdHearing.FrontDuringTheWait"/>),
    /// since the app's wait counts time in front only. With no listener its end is its own (<see cref="EndUnconsulted"/>):
    /// the close, its instant noted, the speech lines after the exit, the rules on them, the verdict, the exit code.
    /// </summary>
    [Fact]
    public async Task Cold_first_run_unconsulted()
    {
        using var notes = Begin(nameof(Cold_first_run_unconsulted));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            Note($"one restored tab, on {repo.Path}; the stand-in {F.MissingLaunchStandIn}; no listener at all, neither before the start nor after it (design 15.8.6)");

            // In front as soon as the window exists (the lead's ruling R1 of D487), by Win32 alone inside the launch.
            using var start = new RealApp.FrontStart(RealApp.StartKind.InFront);
            using var app = Launch(Run.NewDataDirectory(), OneTab(repo.Path), RealApp.StandInEnvironment(F.MissingLaunchStandIn), start);
            PointerAside(app);
            EnsureForeground(app, ears: null);
            var ensuredAt = DateTimeOffset.Now;
            var title = Said(F.MissingTitle, U.Activities.GitSetup, U.Processings.All);
            var body = Said(F.MissingBodyWindows, U.Activities.GitSetup, U.Processings.All);
            Remember(title);
            Remember(body);

            // Every time of the wait is measured on the wall clock from the start's first read of the foreground that found the
            // window in front (the front's review, F3), the clock of the app's log's stamps; when no read of the start found it
            // in front, from the moment the check before the first key had it in front.
            var origin = start.InFrontAt ?? ensuredAt;
            var originWords = start.InFrontAt is { } frontAt && start.FirstInFront is { } firstRead
                ? string.Create(CultureInfo.InvariantCulture, $"the start's first read of the foreground that found the window in front (the read {firstRead.When}, at {frontAt.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)})")
                : string.Create(CultureInfo.InvariantCulture, $"the check before the first key, which had the window in front at {ensuredAt.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} (no read of the start found it in front)");

            // No key: the app is left alone in front while its start texts wait for a client that never comes. Each look of the
            // wait also reads the foreground (Win32 alone), and once more at its end: the app's wait counts time in front only,
            // so a wait that runs out with the window out of the front, or after it left the front, says so.
            List<string> problems = [];
            var bodyLength = F.MissingBodyWindows.Length;
            var front = new ColdFrontReads();
            var waitBegan = DateTimeOffset.Now;
            var dropSeen = TryPart(problems, "the wait for the body's drop", () => app.WaitFor(
                () =>
                {
                    front.Add(app.ForegroundIsThis, DateTimeOffset.Now - origin);
                    return BodyDropped(app, bodyLength);
                },
                string.Create(CultureInfo.InvariantCulture, $"the app's log to hold the body's \"dropped\" line ({bodyLength} characters) of {U.Activities.GitSetup}"),
                UnconsultedWait));
            var waitEnded = DateTimeOffset.Now;
            front.Add(app.ForegroundIsThis, waitEnded - origin);
            var dropAt = BodyDroppedAt(app, bodyLength);
            var drop = dropAt is { } droppedAt
                ? string.Create(CultureInfo.InvariantCulture, $"the body's \"dropped\" line logged at {droppedAt.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, {(droppedAt - origin).TotalSeconds:0.0} s after that read (the log cuts its stamps to whole milliseconds)")
                : "no \"dropped\" line of the body in the app's log";
            Note(string.Create(CultureInfo.InvariantCulture, $"the wait for the body's drop, every time measured from {originWords}: it began {(waitBegan - origin).TotalSeconds:0.0} s and ended {(waitEnded - origin).TotalSeconds:0.0} s after that read, no key sent; {drop}; the foreground read {front.Reads} times during it, {front.NotInFront} of them another window's{(front.FirstNotInFrontAt is { } firstOut ? string.Create(CultureInfo.InvariantCulture, $", the first {firstOut.TotalSeconds:0.0} s after that read") : string.Empty)}; the app's window the foreground window at its end: {front.LastInFront}"));
            if (!RealApp.ReadOr(() => app.HasExited, false) && ColdHearing.FrontDuringTheWait(front, dropSeen, waitEnded - origin) is { } outOfFront)
            {
                Problem(problems, outOfFront);
            }

            ProblemsOf(problems, WarmClientsNow("at the end of the wait"));
            EndUnconsulted(app, problems, title, body);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 7, kept behind: Cold_first_run_behind (D475's release at the front; the lead's ruling R2 of D487) ----

    /// <summary>
    /// D475's release at the front, never proven before (the lead's ruling R2 of D487): the first-run screen's start texts
    /// held while the window is not the foreground window, and released when a click on its title bar brings it in front.
    /// The stand-in <c>none</c>, one restored tab, a copy of "ops"; the listener registered before the start, Attach right
    /// after the launch, as in <c>Cold_first_run</c>; the start kept behind (<see cref="RealApp.StartKind.KeptBehind"/>:
    /// LockSetForegroundWindow(LSFW_LOCK) before Process.Start, the window made topmost without activation at its first
    /// sight, no click, the foreground read at its first sight and at +100, +500, +1,000 and +3,000 ms, the app's log read at
    /// the last; when that log does not hold the two "held until the window is in front" lines of <c>GitSetup</c>, a look
    /// every 100 ms until 15,000 ms after the first sight, each one read of the foreground and one of the log, until it
    /// does), the window not sized. The start's condition (<see cref="ColdHearing.BehindConditionProblems"/>, with the
    /// foreground and the log read once more just before the click, and no notification from the app heard before it): the
    /// window not the foreground window at any read, each look of the wait among them, and the app's log as the start last
    /// read it holding the two "held until the window is in front" lines of <c>GitSetup</c> and no line that says a start
    /// text was raised or the window in front; a condition not met fails the fact with problems that say so and what was
    /// read, and nothing is clicked. Then one real click on the title bar (<see cref="RealApp.ClickTitleBarTimed"/>, the
    /// class's check of the point); within the load's
    /// time (<see cref="LoadTimeout"/>, as <c>Cold_first_run</c>'s start) one channel (N) <c>GitSetup</c>, <c>All</c>, the
    /// title, and one with the body, the title's first, each once, no other notification of the app's, after the click and
    /// after the activation's focus event when one came (<see cref="TextsAfterTheActivation"/>), and no focus event of the
    /// app's within <c>U.EventWait</c> after the body's. From the app's speech lines after the listen
    /// (<see cref="ColdHearing.BehindStartProblems"/>): the first "the window is in front; {n} held raised." line after the
    /// click says 2, or 1 when the activity's first raise line after the click is "not consulted at try 1"; later "in front"
    /// lines are allowed when any text of the activity was kept at try 1 after the click, and each is a problem otherwise;
    /// each text ended by a consulted raise, none dropped or withdrawn, no raise not consulted, no guard's Warning; the
    /// milliseconds from the click's end to the first "in front" line noted. No control of its own
    /// (<see cref="ColdVerdictKind.ColdWithoutControl"/>). In a finally at its end, whatever happened,
    /// LockSetForegroundWindow(LSFW_UNLOCK) when LSFW_LOCK succeeded, its result noted, or that no lock was held
    /// (<see cref="RealApp.FrontStart.Release"/>).
    /// </summary>
    [Fact]
    public async Task Cold_first_run_behind()
    {
        using var notes = Begin(nameof(Cold_first_run_behind));
        using var start = new RealApp.FrontStart(RealApp.StartKind.KeptBehind, U.Activities.GitSetup);
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            Note($"one restored tab, on {repo.Path}; the stand-in {F.MissingLaunchStandIn}; the start kept behind (LockSetForegroundWindow(LSFW_LOCK) before Process.Start, the window made topmost without activation at its first sight, no click until the start's condition is read)");
            using var ears = RealApp.ColdListener.BeforeLaunch();
            Note($"the listener registered before the start: {string.Join("; ", ears.Registered)}");
            using var app = LaunchHeard(ears, Run.NewDataDirectory(), OneTab(repo.Path), RealApp.StandInEnvironment(F.MissingLaunchStandIn), start);

            // Attach right after the launch, as in Cold_first_run, its span noted.
            var attachBegan = DateTimeOffset.Now;
            ears.Attach(app);
            var attach = new AttachSpan(attachBegan, DateTimeOffset.Now);
            Note(string.Create(CultureInfo.InvariantCulture, $"Attach (the window's record-only events registered on its subtree): from {attach.Began.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} to {attach.Ended.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, {(attach.Ended - attach.Began).TotalMilliseconds:0} ms, on the wall clock the app's log's time stamps are on"));
            NoteListening(app, ears);

            var title = Said(F.MissingTitle, U.Activities.GitSetup, U.Processings.All);
            var body = Said(F.MissingBodyWindows, U.Activities.GitSetup, U.Processings.All);
            Remember(title);
            Remember(body);

            List<string> cold = [];
            TryPart(cold, "the cold part", () => ReleasedAtTheClick(app, ears, cold, start, title, body, attach));
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));
            EndFact(
                app,
                ears,
                "the first-run screen's start texts held behind and released at the click on the title bar",
                cold,
                [],
                new ControlOutcome("the release at the click happens once per start, and a control would run after a client had reached the app; Cold_first_run's control (same class, when run) is the listener's hearing of the first-run screen's notifications.", null),
                ColdVerdictKind.ColdWithoutControl);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
        finally
        {
            Note(start.Release());
        }
    }

    // ---- 7, a client registering at the start: Cold_first_run_registering (D488; the lead's ruling 10.9 of ruling 125) ----

    /// <summary>
    /// The first-run screen's start texts met by a client that is still registering (D488; design 15.10.6, "How the lead
    /// exercises the race", point 3; the lead's ruling 10.9 of ruling 125; the spike's arm C, whose registration at the
    /// window's first sight took 1,029.5 ms in C-1, the raises made during it consulted with four calls and lost): the race by
    /// construction. The stand-in <c>none</c>, one restored tab, a copy of "ops"; the start in front
    /// (<see cref="RealApp.StartKind.InFront"/>, Win32 alone, a click on the title bar only when another window is in front);
    /// no listener before the start: the listener's registration (FocusChanged system-wide, LiveRegionChanged and Notification
    /// on the desktop's subtree, as <see cref="RealApp.ColdListener.BeforeLaunch"/> makes them, the app's process known)
    /// begins at the main window's first sight, on a thread of its own (<see cref="RealApp.FrontStart.AtFirstSight"/>,
    /// <see cref="RealApp.ColdRegistration"/>), while the start's steps go on; the fact takes the listener once its
    /// registration has ended, at most <see cref="LoadTimeout"/> after the launch; no Attach (the window's record-only
    /// registrations would be a second registration of their own). Then, before any key, within <see cref="LoadTimeout"/> of
    /// the listener's start, the class's one-channel rule as at every step: exactly one (N) <c>GitSetup</c>, <c>All</c>, with
    /// the title's words and exactly one with the body's, the title's first, no other notification of the app's, no focus
    /// event of the app's within <c>U.EventWait</c> after the body's; a text heard twice is the rule's failure and fails the
    /// fact, one not heard fails it too. From the app's speech lines after the listen (<see cref="StartTextsHeard"/>,
    /// <see cref="ColdHearing.StartTextProblems"/> with two texts expected): two texts of <c>GitSetup</c> ended by a consulted
    /// raise, no "dropped", no "withdrawn", no raise not consulted that ended a text, no guard's Warning, no bound's Warning;
    /// by the log rule at its end, no failure of the speech front. Noted, never judged: each text's first line, its "not
    /// delivered" lines and its partial phase, the try at which it ended and its letters; the registration's begin and end on
    /// the wall clock against the app's first speech line of <c>GitSetup</c>; and whether this run exercised the fix (a first
    /// line "not consulted at try 1"), the amendment (a "not delivered" line), or neither, said in words, no failure. No
    /// control of its own (<see cref="ColdVerdictKind.ColdWithoutControl"/>).
    /// </summary>
    [Fact]
    public async Task Cold_first_run_registering()
    {
        using var notes = Begin(nameof(Cold_first_run_registering));
        using var registration = new RealApp.ColdRegistration();
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            Note($"one restored tab, on {repo.Path}; the stand-in {F.MissingLaunchStandIn}; no listener before the start: its registration begins at the main window's first sight, on a thread of its own, beside the start in front's steps (D488, the lead's ruling 10.9 of ruling 125)");

            // In front as soon as the window exists (the lead's ruling R1 of D487), by Win32 alone on this thread; the
            // listener's registration begun at the first sight, on its own thread, beside those steps.
            using var start = new RealApp.FrontStart(RealApp.StartKind.InFront) { AtFirstSight = registration.Begin };
            using var app = Launch(Run.NewDataDirectory(), OneTab(repo.Path), RealApp.StandInEnvironment(F.MissingLaunchStandIn), start);
            using var ears = TakeTheListener(registration, start);
            NoteListening(app, ears);
            PointerAside(app);

            var title = Said(F.MissingTitle, U.Activities.GitSetup, U.Processings.All);
            var body = Said(F.MissingBodyWindows, U.Activities.GitSetup, U.Processings.All);
            Remember(title);
            Remember(body);

            List<string> cold = [];
            TryPart(cold, "the cold part", () => TextsMetWhileRegistering(app, ears, cold, start, registration, title, body));
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));
            EndFact(
                app,
                ears,
                // Neutral: whether the texts met the registration is NoteTheRace's note, not a claim of the verdict (the
                // proof round's M5): a registration that ends before the texts are asked meets no race, and passes.
                "the first-run screen's start texts, the listener's registration begun at the window's first sight",
                cold,
                [],
                new ControlOutcome("the race with a client that registers happens once per start, and a control would run after it had registered; Cold_first_run's control (same class, when run) is the listener's hearing of the first-run screen's notifications.", null),
                ColdVerdictKind.ColdWithoutControl);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 8. Cold_notice_status ----

    /// <summary>
    /// The single-instance notice's status (design 15.4.4 fact 8): the data folder's <c>instance.lock</c> held by the test
    /// with <c>FileShare.None</c> and no <c>instance.json</c>, as part I's launch 5 holds it; the listener registered before
    /// the start; the start with no session, the process's main window the notice; before any key the notice in front with
    /// <c>InstanceNoticeTryAgain</c> focused, else one click on its title bar. No (N) of <c>InstanceNotice</c> before the
    /// try. Enter onto Try again: within <c>I.StatusShowsWithin</c> a focus event onto Try again, its help text the status, and
    /// after it one channel (N) <c>InstanceNotice</c>, <c>MostRecent</c>, "It still did not answer.". The control:
    /// <c>InstanceNoticeStatus</c> found on purpose, its live setting Off; a second Enter: no (N) and no (L) of the status, the
    /// focus back on Try again. Its end is its own: the verdict, then a real click on Close, exit code 2.
    /// </summary>
    [Fact]
    public void Cold_notice_status()
    {
        using var notes = Begin(nameof(Cold_notice_status));
        try
        {
            var data = Run.NewDataDirectory();
            var paths = new AppPaths(data);
            Assert.False(File.Exists(paths.InstanceFile), $"The new data folder already holds {Path.GetFileName(paths.InstanceFile)}.");
            using var held = new FileStream(paths.InstanceLockFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            Note($"the test holds {paths.InstanceLockFile} (FileShare.None), with no instance.json, as part I's launch 5");
            using var ears = RealApp.ColdListener.BeforeLaunch();
            Note($"the listener registered before the start: {string.Join("; ", ears.Registered)}");
            using var app = RealApp.LaunchHeard(ears, data, session: null);
            if (!fixture.DisplayNoted)
            {
                Run.NoteDisplay(app);
                fixture.DisplayNoted = true;
            }

            ears.Attach(app);
            var window = RealApp.ReadOr(() => app.Window.Properties.AutomationId.ValueOrDefault, RealApp.NotReadable);
            Note($"the process's main window, its own automation id read: {window}");
            Assert.Equal(I.NoticeId, window);
            NoteListening(app, ears);
            EnsureForeground(app, ears, (foreground, focused) => foreground && focused == I.TryAgainId, "the notice the foreground window with Try again UI Automation's focused element");

            List<string> cold = [];
            var tried = false;
            TryPart(cold, "the cold part", () =>
            {
                var before = TakeHeard(ears);
                NoteEvents("from the start to the first key", before, TimeSpan.Zero, []);
                NoteHeardFromTheStart("from the start to the first key", before);
                foreach (var early in before.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.Notification))
                {
                    Problem(cold, $"from the start to the first key: a notification from the app before any try, while the status line is empty: {ColdHearing.Brief(early)}.");
                }

                NoticeTry(app, ears, cold, "Enter on Try again", first: true);
                tried = true;
            });

            // Its record gains the letters of its raise, from the app's log (design 15.8.6): noted, not judged; the notice's
            // status is no start text (design 15.8.4), raised once whether or not it is consulted.
            NoteRaises(app, U.Activities.InstanceNotice, "Enter on Try again");
            ProblemsOf(cold, WarmClientsNow("at the end of the cold part"));

            List<string> control = [];
            var outcome = RunControl(
                app,
                control,
                tried ? null : "the cold part stopped before its try ended",
                () =>
                {
                    var before = control.Count;

                    // On purpose: the status line found in the notice.
                    var status = app.Find(I.StatusId);
                    Note($"control: {I.StatusId} found on purpose: {Describe(status)}");
                    ReadLiveSetting(app, status, I.StatusId, "Off", control);
                    NoticeTry(app, ears, control, "the control's Enter on Try again", first: false);
                    return control.Count == before
                        ? $"after {I.StatusId} was read on purpose, its live setting read Off, and a second unanswered try, whose status does not change, gave no notification and no live region's event, the focus back on {I.TryAgainId}."
                        : string.Empty;
                });

            // Its end is its own: the verdict, then Close by the real mouse, exit code 2. Its control expects no event, so a
            // held control does not vouch for the listener's hearing (ColdVerdictKind.ColdWithSilentControl).
            EndFact(app, ears, "the notice's status after an unanswered try", cold, control, outcome, ColdVerdictKind.ColdWithSilentControl, I.ClosedExitCode, () =>
            {
                var clock = Stopwatch.StartNew();
                try
                {
                    app.ClickWithMouse(app.Find(I.CloseId));
                    var code = app.WaitForExit(I.ClosedExitWithin);
                    Note(string.Create(CultureInfo.InvariantCulture, $"after a real click on {I.CloseId} the app exited with code {code} after {clock.Elapsed.TotalSeconds:0.0} s"));
                    return code;
                }
                catch (Exception ex) when (RealApp.IsReadFailure(ex))
                {
                    Note(string.Create(CultureInfo.InvariantCulture, $"the close by {I.CloseId} failed after {clock.Elapsed.TotalSeconds:0.0} s: {ex}"));
                    return null;
                }
            });
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- 9. Fallback_live_regions ----

    /// <summary>
    /// Without the backend (design 15.4.4 fact 9; <c>VISUALCOMMIT_SPEECH=off</c>), as on macOS and Linux, warm by design: one
    /// tab on a copy of "ops" with README.md changed; the log's Info line that the polite live regions speak; the listener
    /// after the start. <c>OperationStatus</c> found on purpose, its live setting Polite; a real Ctrl+Shift+F: one channel (L)
    /// from <c>OperationStatus</c> with the start, then one with the result, no (N). Ctrl+F, <c>alpha</c>, Enter ("Alpha two");
    /// <c>GraphRows</c>' first child read on purpose, its live setting Polite; F3: one channel (L) "Alpha one" from
    /// <c>GraphSelectedRow</c>, no focus event onto the row. Esc: one channel (F) "Alpha one", its live setting Polite. Down:
    /// one channel (F) "Add core" and no (L). Every step in <see cref="ColdRoute.LiveRegions"/>: no (N) from the app at all.
    /// </summary>
    [Fact]
    public async Task Fallback_live_regions()
    {
        using var notes = Begin(nameof(Fallback_live_regions));
        try
        {
            using var repo = await Scenarios.OperationsAsync();
            repo.WriteFile(U.Readme, U.ReadmeChanged);
            var rows = await OpsRowWordsAsync(repo);
            var name = NameOf(repo.Path);
            var environment = new Dictionary<string, string?>(StringComparer.Ordinal) { [U.SpeechVariable] = U.SpeechOff };
            using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path), environment), name);
            PointerAside(app);
            using var ears = app.ListenCold();
            NoteListening(app, ears);
            EnsureForeground(app, ears);
            NoteBeforeTheFirstKey(ears);

            List<string> cold = [];
            var off = app.LogLines().Any(line => line.Contains(U.SpeechOffLogLine, StringComparison.Ordinal));
            Note($"the app's log holds \"{U.SpeechOffLogLine}\": {off}");
            if (!off)
            {
                Problem(cold, $"the app's log does not hold \"{U.SpeechOffLogLine}\": the launch's {U.SpeechVariable}={U.SpeechOff} did not reach the app, and the facts below do not hold the fallback.");
            }

            TryPart(cold, "the fallback's steps", () => FallbackSteps(app, ears, rows, name, cold));
            ProblemsOf(cold, WarmClientsNow("at the end of the fallback's steps"));
            EndFact(
                app,
                ears,
                "the polite live regions without the backend",
                cold,
                [],
                new ControlOutcome($"the fact is warm by design ({U.OperationStatusId} and {U.GraphRowsId}' first child read on purpose before their steps, their live settings read Polite), and it is the listener's hearing of (L) in every pass.", null),
                ColdVerdictKind.WarmWithoutControl,
                route: ColdRoute.LiveRegions);
        }
        catch (Exception ex) when (!_verdictNoted)
        {
            NoteStopped(ex);
            throw;
        }
    }

    // ---- Cold_rows' steps ----

    /// <summary>Cold_rows' cold part: steps 1, 2, 3 to 8, 9 and 12, two and five Downs in one input, the turns rule over them all.</summary>
    private void RowsCold(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, IReadOnlyList<ColdMove> moves, WalkState walk, List<string> problems)
    {
        // Step 1: from the start to the first key, nothing announced and no live region (D480: the entry row comes in silence).
        var start = TakeHeard(ears);
        NoteEvents("step 1, from the start to the first key", start, TimeSpan.Zero, rows);
        NoteHeardFromTheStart("step 1", start);
        foreach (var heard in start.Where(heard => heard.FromApp && heard.Kind is ColdEventKind.Notification or ColdEventKind.LiveRegion))
        {
            Problem(problems, $"step 1: before the first key the app raised {ColdHearing.Brief(heard)}: nothing is announced at a start with git, no row selected and no operation run, and no live region's event may come.");
        }

        // Step 2: F6 into the graph, onto its entry row.
        var walkStart = _ledger;
        var entry = F6IntoTheGraph(app, ears, problems, "step 2", Row(U.WorkingRow.Name, selected: false), rows, checkEmptyHelp: true);
        if (entry is null)
        {
            return;
        }

        // Steps 3 to 8.
        for (var index = 0; index < moves.Count; index++)
        {
            var move = moves[index];
            var label = string.Create(CultureInfo.InvariantCulture, $"step {move.Step}, move {index + 1} of {moves.Count}, {move.Key}");
            var expected = move.Row is { } row ? Row(rows[row]) : Nothing;
            var heard = Step(app, ears, problems, label, () => Keys(app, KeysOf(move.Key)), [expected], rows, U.EventWait);
            NoFocusOntoTheList(problems, label, heard.Events);
            if (move.Row is null)
            {
                continue;
            }

            var focus = FocusIsTheRow(app, problems, label, heard, expected);
            var hint = (index + 1, move.Key) switch
            {
                (5, ColdHearing.Down) => U.MainWork.Hint,
                (14, ColdHearing.ShiftDown) => U.AlphaOneOfThree,
                _ => null,
            };
            if (hint is not null && focus is not null && focus.HelpText != hint)
            {
                Problem(problems, $"{label}: the focus event onto {U.SelectedRowId} \"{focus.Name}\" has the help text \"{focus.HelpText}\", not the row's hint \"{hint}\" (the walk-through's Narrator+0 at steps 4 and 6).");
            }
        }

        // Step 9: the menu key on the working-changes row, then Esc back onto it.
        var menu = Step(
            app,
            ears,
            problems,
            "step 9, Shift+F10",
            () => Keys(app, VirtualKeyShort.SHIFT, VirtualKeyShort.F10),
            [Nothing],
            rows,
            U.EventWait,
            done: events => events.Any(IsStageAll));
        if (!menu.Events.Any(IsStageAll))
        {
            Problem(problems, $"step 9, Shift+F10: no focus event from the app onto the menu's first item \"{U.StageAllItem}\" within {Seconds(U.EventWait)} s; the app's focus events: {ColdHearing.Briefly(menu.Events.Where(heard => heard.Kind == ColdEventKind.Focus).ToList())}.");
        }

        var back = Step(app, ears, problems, "step 9, Esc", () => Keys(app, VirtualKeyShort.ESCAPE), [Row(U.WorkingRow.Name)], rows, U.EventWait);
        FocusIsTheRow(app, problems, "step 9, Esc", back, Row(U.WorkingRow.Name));
        NoFocusOntoTheList(problems, "step 9", [.. menu.Events, .. back.Events]);

        // Step 12: Down to the stash's row, F6 to the right panel, Ctrl+Shift+M, Shift+F6 back into the graph.
        var stash = Step(app, ears, problems, "step 12, Down", () => Keys(app, VirtualKeyShort.DOWN), [Row(U.Stash.Name)], rows, U.EventWait);
        FocusIsTheRow(app, problems, "step 12, Down", stash, Row(U.Stash.Name));
        NoFocusOntoTheList(problems, "step 12, Down", stash.Events);
        Step(
            app,
            ears,
            problems,
            "step 12, F6 to the right panel",
            () => Keys(app, VirtualKeyShort.F6),
            [Nothing],
            rows,
            U.EventWait,
            done: events => events.Any(heard => heard.Kind == ColdEventKind.Focus && heard.FromApp));
        var working = Said(U.WorkingRow.Name, U.Activities.GraphRow, U.Processings.MostRecent);
        var summary = Step(
            app,
            ears,
            problems,
            "step 12, Ctrl+Shift+M",
            () => Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_M),
            [working],
            rows,
            U.EventWait,
            done: events => ColdHearing.ChannelEvents(events, working).Count > 0 && events.Any(IsCommitSummary));
        FocusedBefore(problems, "step 12, Ctrl+Shift+M", summary.Events, IsCommitSummary, $"{U.CommitSummaryId}", working);
        var again = Step(app, ears, problems, "step 12, Shift+F6", () => Keys(app, VirtualKeyShort.SHIFT, VirtualKeyShort.F6), [Row(U.WorkingRow.Name)], rows, U.EventWait);
        FocusIsTheRow(app, problems, "step 12, Shift+F6", again, Row(U.WorkingRow.Name));
        NoFocusOntoTheList(problems, "step 12, Shift+F6", again.Events);

        // R3: two Downs, then five, each in one input.
        KeysInOneInput(app, ears, problems, "two Downs in one input", 2, [U.Stash.Name, U.ConflictingChange.Name], everyRow: true);
        KeysInOneInput(app, ears, problems, "five Downs in one input", 5, [U.FastForwardMe.Name, U.MainWork.Name, U.AlphaTwo.Name, U.AlphaOne.Name, ColdHearing.AddCoreWords], everyRow: false);
        walk.Done = true;
        walk.ControlFrom = _ledger;

        // The turns rule over step 2 and the walk.
        ProblemsOf(problems, ColdHearing.TurnsProblems("the walk", Slice(ears, walkStart, _ledger)));
    }

    /// <summary>
    /// Cold_rows' control (design 15.4.4 fact 1's last bullet): <c>GraphRows</c> found and its first child read on purpose
    /// (<see cref="WarmTheRow"/>), its live setting Off; then Up from "Add core": one channel (F) "Alpha one", UI Automation's
    /// focus on it, and by turns with the five Downs' last (F).
    /// </summary>
    private string RowsControl(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, WalkState walk, List<string> problems)
    {
        var before = problems.Count;
        var child = WarmTheRow(app);
        ReadLiveSetting(app, child, $"{U.GraphRowsId}' first child", "Off", problems);
        var expected = Row(U.AlphaOne.Name);
        var heard = Step(app, ears, problems, "control, Up", () => Keys(app, VirtualKeyShort.UP), [expected], rows, U.EventWait);
        FocusIsTheRow(app, problems, "control, Up", heard, expected);
        // The turns from the five Downs' last (F) on, with any focus event after it, which starts the turns again.
        var earlier = Slice(ears, 0, walk.ControlFrom);
        var last = earlier.FindLastIndex(item => ColdHearing.Speaks(item) == ColdHeard.Focus);
        List<ColdEvent> turns = [.. earlier.Skip(last < 0 ? earlier.Count : last), .. heard.Events];
        ProblemsOf(problems, ColdHearing.TurnsProblems("control", turns));
        return problems.Count == before ? ColdHearing.ControlHeld($"{U.GraphRowsId}' first child", "Up", ColdHeard.Focus) : string.Empty;
    }

    /// <summary>
    /// Real F6 presses (Shift+F6 when <paramref name="backwards"/>), at most <see cref="MostF6"/>, each waited for until a
    /// focus event from the app came (at most <c>U.EventWait</c> from the key) and a quiet half second, until one gives an (F).
    /// That press is one channel <paramref name="expected"/>, UI Automation's focus on the row by the (F)'s runtime id, and
    /// with <paramref name="checkEmptyHelp"/> the (F)'s help text empty (the entry row has no hint); each press before it gives
    /// no counted event with a row's words; no press gives a focus event onto <c>GraphRows</c>. Returns the (F), or null when
    /// none came, which is a problem.
    /// </summary>
    private ColdEvent? F6IntoTheGraph(RealApp app, RealApp.ColdListener ears, List<string> problems, string step, ColdExpectation expected, IReadOnlyList<string> rows, bool checkEmptyHelp = false, bool backwards = false)
    {
        for (var press = 1; press <= MostF6; press++)
        {
            var label = string.Create(CultureInfo.InvariantCulture, $"{step}, {(backwards ? "Shift+F6" : "F6")} {press}");
            VirtualKeyShort[] keys = backwards ? [VirtualKeyShort.SHIFT, VirtualKeyShort.F6] : [VirtualKeyShort.F6];
            var key = ears.Now;
            Keys(app, keys);
            var heard = Listen(app, ears, key, events => events.Any(item => item.Kind == ColdEventKind.Focus && item.FromApp), U.EventWait);
            var reached = heard.Events.Any(item => ColdHearing.Speaks(item) == ColdHeard.Focus);

            // Noted with what the press is judged by: a press that gave no (F) (the first stop, Local branches) by nothing.
            NoteStep(problems, label, heard, [reached ? expected : Nothing], rows);
            NoFocusOntoTheList(problems, label, heard.Events);
            if (!reached)
            {
                Judge(problems, label, heard.Events, Nothing, rows);
                OthersSaid(problems, label, heard.Events, [Nothing], rows);
                continue;
            }

            Judge(problems, label, heard.Events, expected, rows);
            OthersSaid(problems, label, heard.Events, [expected], rows);
            var focus = FocusIsTheRow(app, problems, label, heard, expected);
            if (checkEmptyHelp && focus is not null && !string.IsNullOrEmpty(focus.HelpText))
            {
                Problem(problems, $"{label}: the focus event onto the entry row \"{focus.Name}\" has the help text \"{focus.HelpText}\", not an empty one (the working-changes row has no hint).");
            }

            return focus ?? heard.Events.First(item => ColdHearing.Speaks(item) == ColdHeard.Focus);
        }

        Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{step}: {MostF6} presses gave no focus event from the app onto {U.SelectedRowId}; UI Automation's focused element is {app.FocusedInWords()}. The steps after it were not made."));
        return null;
    }

    /// <summary>
    /// <paramref name="times"/> Downs in one input (<see cref="RealApp.PressInOneInput"/>; R3, D478), listened to for the whole
    /// of <c>U.EventWait</c>: <see cref="ColdHearing.KeysInOneInputProblems"/> over <paramref name="rowsInOrder"/>, no focus event
    /// onto <c>GraphRows</c>, the count noted, each (F) noted with when its name was read against the next (F)'s arrival (a name
    /// read after the next came is not judged by its words: the listener reads after the event, and the app was handling the
    /// next key), and UI Automation's focus on the row of the last (F) by its runtime id. The turns over the (F)s are the walk's
    /// (<see cref="RowsCold"/>), which runs over these events too, so that a broken turn is named once.
    /// </summary>
    private void KeysInOneInput(RealApp app, RealApp.ColdListener ears, List<string> problems, string label, int times, IReadOnlyList<string> rowsInOrder, bool everyRow)
    {
        var key = ears.Now;
        app.PressInOneInput(VirtualKeyShort.DOWN, times);
        var heard = Listen(app, ears, key, _ => false, U.EventWait);
        NoteStep(problems, label, heard, [], rowsInOrder);
        Remember(rowsInOrder);
        var focuses = heard.Events.Where(item => ColdHearing.Speaks(item) == ColdHeard.Focus).ToList();
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: {focuses.Count} focus event(s) onto {U.SelectedRowId}, onto {string.Join(" | ", focuses.Select(item => $"\"{item.Name}\""))}; {(everyRow ? "exactly one per row a key landed on is required" : "their count is recorded, and judged only by the rule that the last carries the row the selection rests on; that last one's words and IsSelected are read after the burst from the cursor that stays active, so a last key that raised no focus event of its own is not told apart by them (only values taken at the raise would: a cache request, the lead's decision)")}"));
        var told = ColdHearing.NameReadBeforeTheNext(focuses);
        for (var index = 0; index < focuses.Count; index++)
        {
            var focus = focuses[index];
            var nameAt = focus.NameReadAt ?? focus.ReadAt;
            var next = index + 1 < focuses.Count ? $"the next focus event came at {ColdHearing.SignedMilliseconds((focuses[index + 1].At - key).TotalMilliseconds)}" : "the last";
            var judged = index == focuses.Count - 1
                ? "its words and its IsSelected judged, read after the burst from the cursor that stays the active one, which answers the row the selection rests on: they do not show that the last key raised a focus event of its own"
                : told[index]
                    ? "its words judged; its IsSelected noted, not judged (read after the app may have moved on)"
                    : "read after the next focus event came: its words and its IsSelected noted, not judged; its count, turn and live setting judged";
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: focus event {index + 1} of {focuses.Count}, \"{focus.Name}\" from runtime id {focus.RuntimeId}, came at {ColdHearing.SignedMilliseconds((focus.At - key).TotalMilliseconds)}, its name read at {ColdHearing.SignedMilliseconds((nameAt - key).TotalMilliseconds)}, IsSelected {focus.IsSelected ?? "null"}; {next}: {judged}"));
        }

        ProblemsOf(problems, ColdHearing.KeysInOneInputProblems(label, heard.Events, rowsInOrder, everyRow));
        NoFocusOntoTheList(problems, label, heard.Events);
        if (focuses.Count > 0)
        {
            FocusIsOn(app, problems, label, focuses[^1]);
        }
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

    /// <summary>A focus event from the app onto the working-changes row's menu's first item, <c>Stage all</c>.</summary>
    private static bool IsStageAll(ColdEvent heard) => heard.Kind == ColdEventKind.Focus && heard.FromApp && string.Equals(heard.Name, U.StageAllItem, StringComparison.Ordinal);

    /// <summary>A focus event from the app onto the stage panel's summary box.</summary>
    private static bool IsCommitSummary(ColdEvent heard) => ColdHearing.IsFocusOnto(heard, U.CommitSummaryId);

    // ---- Cold_tab_switch's steps ----

    /// <summary>Cold_tab_switch's cold part, steps 1 to 5 of design 15.4.4 fact 2, and the turns rule over them.</summary>
    private void TabSwitchCold(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, WalkState walk, List<string> problems)
    {
        var start = _ledger;
        var entryA = Row(U.WorkingRow.Name, selected: false);
        var working = Row(U.WorkingRow.Name);
        var mainWork = Row(U.MainWork.Name);

        // 1. Into A's graph, onto its entry row; to B and back before any Down; Down.
        if (F6IntoTheGraph(app, ears, problems, "1, A", entryA, rows) is null)
        {
            return;
        }

        Switch(app, ears, problems, rows, "1, Ctrl+Tab to B before any Down", entryA);
        Switch(app, ears, problems, rows, "1, Ctrl+Tab back to A", entryA);
        Move(app, ears, problems, rows, "1, Down in A", VirtualKeyShort.DOWN, working);

        // 2. To B, which has no row selected; Down.
        Switch(app, ears, problems, rows, "2, Ctrl+Tab to B", entryA);
        Move(app, ears, problems, rows, "2, Down in B", VirtualKeyShort.DOWN, working);

        // 3. The same key in both tabs.
        Switch(app, ears, problems, rows, "3, Ctrl+Tab to A", working);
        Switch(app, ears, problems, rows, "3, Ctrl+Tab to B", working);

        // 4. "Main work" in both: the same SHA in two clones.
        U.Row[] down = [U.Stash, U.ConflictingChange, U.FastForwardMe, U.MainWork];
        foreach (var row in down)
        {
            Move(app, ears, problems, rows, $"4, Down in B to \"{row.Subject}\"", VirtualKeyShort.DOWN, Row(row.Name));
        }

        Switch(app, ears, problems, rows, "4, Ctrl+Tab to A", working);
        foreach (var row in down)
        {
            Move(app, ears, problems, rows, $"4, Down in A to \"{row.Subject}\"", VirtualKeyShort.DOWN, Row(row.Name));
        }

        Switch(app, ears, problems, rows, "4, Ctrl+Tab to B", mainWork);

        // 5. The focus in the left panel: a switch says nothing of a row and no status.
        var left = Step(
            app,
            ears,
            problems,
            "5, Shift+F6 to the left panel",
            () => Keys(app, VirtualKeyShort.SHIFT, VirtualKeyShort.F6),
            [Nothing],
            rows,
            U.EventWait,
            done: events => events.Any(IsLocalBranches));
        if (!left.Events.Any(IsLocalBranches))
        {
            Problem(problems, $"5, Shift+F6 to the left panel: no focus event from the app onto {U.SectionId} \"{U.LocalBranches}\" (the keyboard pass's TabSwitch rule).");
        }

        var key = ears.Now;
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.TAB);
        var switched = Listen(app, ears, key, _ => false, U.EventWait);
        NoteStep(problems, "5, Ctrl+Tab to A with the focus in the left panel", switched, [Nothing], rows);
        Judge(problems, "5, Ctrl+Tab to A with the focus in the left panel", switched.Events, Nothing, rows);

        // No notification at all (D476: nothing at a switch of tabs but what was never heard, and neither tab ran an
        // operation): one of a row's words is the one-channel rule's, any other, an OperationStatus text among them, this.
        OthersSaid(problems, "5, Ctrl+Tab to A with the focus in the left panel", switched.Events, [Nothing], rows);
        if (!switched.Events.Any(IsLocalBranches))
        {
            Problem(problems, $"5, Ctrl+Tab to A with the focus in the left panel: no focus event from the app onto A's first section, {U.SectionId} \"{U.LocalBranches}\".");
        }

        walk.Done = true;
        ProblemsOf(problems, ColdHearing.TurnsProblems("the switches", Slice(ears, start, _ledger)));
    }

    /// <summary>
    /// Cold_tab_switch's control: <c>GraphRows</c>' first child read on purpose (A's), its live setting Off; F6 into the graph
    /// area from A's left panel: one channel (F) "Main work"; Ctrl+Tab to B: the same, by turns.
    /// </summary>
    private string TabSwitchControl(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, List<string> problems)
    {
        var before = problems.Count;
        var start = _ledger;
        var child = WarmTheRow(app);
        ReadLiveSetting(app, child, $"{U.GraphRowsId}' first child", "Off", problems);
        Move(app, ears, problems, rows, "control, F6 into A's graph", VirtualKeyShort.F6, Row(U.MainWork.Name));
        Switch(app, ears, problems, rows, "control, Ctrl+Tab to B", Row(U.MainWork.Name));
        ProblemsOf(problems, ColdHearing.TurnsProblems("control", Slice(ears, start, _ledger)));
        return problems.Count == before ? ColdHearing.ControlHeld($"{U.GraphRowsId}' first child", "F6 into the graph and Ctrl+Tab", ColdHeard.Focus) : string.Empty;
    }

    /// <summary>Ctrl+Tab with the focus in the graph: one channel <paramref name="expected"/>, UI Automation's focus on the row, no focus event onto <c>GraphRows</c>.</summary>
    private void Switch(RealApp app, RealApp.ColdListener ears, List<string> problems, IReadOnlyList<string> rows, string label, ColdExpectation expected)
    {
        var heard = Step(app, ears, problems, label, () => Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.TAB), [expected], rows, U.EventWait);
        FocusIsTheRow(app, problems, label, heard, expected);
        NoFocusOntoTheList(problems, label, heard.Events);
    }

    /// <summary>A key that moves the row with the focus in the graph: one channel <paramref name="expected"/>, UI Automation's focus on the row.</summary>
    private void Move(RealApp app, RealApp.ColdListener ears, List<string> problems, IReadOnlyList<string> rows, string label, VirtualKeyShort key, ColdExpectation expected)
    {
        var heard = Step(app, ears, problems, label, () => Keys(app, key), [expected], rows, U.EventWait);
        FocusIsTheRow(app, problems, label, heard, expected);
        NoFocusOntoTheList(problems, label, heard.Events);
    }

    /// <summary>A focus event from the app onto the left panel's first section, <c>Local branches</c>.</summary>
    private static bool IsLocalBranches(ColdEvent heard) =>
        ColdHearing.IsFocusOnto(heard, U.SectionId) && string.Equals(heard.Name, U.LocalBranches, StringComparison.Ordinal);

    /// <summary>
    /// Moves tab B's working tree's folder to its name with <paramref name="suffix"/>, inside the copy's own temporary folder,
    /// so that the app's log names B apart from A (both copies of "ops" are named <c>ops</c>). The copy's remotes lie beside
    /// it, outside the folder moved, and the copy's temporary folder, which its disposal deletes, still holds it. A move that
    /// Windows refuses for a moment (a scanner holding a new file) is tried again for at most 5 s.
    /// </summary>
    private static string RenamedWorkingFolder(string path, string suffix)
    {
        var renamed = path + suffix;
        var clock = Stopwatch.StartNew();
        while (true)
        {
            try
            {
                Directory.Move(path, renamed);
                return renamed;
            }
            catch (Exception ex) when ((ex is IOException or UnauthorizedAccessException) && clock.Elapsed < TimeSpan.FromSeconds(5))
            {
                Thread.Sleep(200);
            }
        }
    }

    // ---- Cold_row_elsewhere's steps ----

    /// <summary>
    /// Ctrl+F, waited for until UI Automation's focused element is <c>SearchBox</c>, then <c>alpha</c> typed: each step gives no
    /// counted event with a row's words and no focus event onto the row (the one-channel rule's rule 3). Returns whether the
    /// focus reached the box.
    /// </summary>
    private bool SearchBoxOpened(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, List<string> problems)
    {
        Step(app, ears, problems, "Ctrl+F", () =>
        {
            Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F);
            app.WaitFor(() => app.FocusedId() == U.SearchBoxId, $"UI Automation's focused element {U.SearchBoxId} after Ctrl+F", StepTimeout);
        }, [Nothing], rows, TimeSpan.Zero);
        Step(app, ears, problems, $"\"{U.Alpha}\" typed", () => TypeKeys(app, U.Alpha), [Nothing], rows, TimeSpan.FromSeconds(1.5));
        return true;
    }

    /// <summary>
    /// A key sent onto <c>SearchBox</c> (<see cref="KeysOn"/>): one channel (N) <c>GraphRow</c>, <c>MostRecent</c>, with
    /// <paramref name="words"/>, waited for at most <paramref name="limit"/> from the key and listened to for <c>U.EventWait</c>
    /// after it; no focus event onto the row (the one-channel rule's rule 3); UI Automation's focus still in the box. Returns
    /// whether the step held.
    /// </summary>
    private bool SearchKey(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, List<string> problems, string label, VirtualKeyShort[] keys, string words, TimeSpan limit)
    {
        var before = problems.Count;
        Step(app, ears, problems, label, () => KeysOn(app, U.SearchBoxId, keys), [Said(words, U.Activities.GraphRow, U.Processings.MostRecent)], rows, limit);
        var focused = app.FocusedId();
        if (focused != U.SearchBoxId)
        {
            Problem(problems, $"{label}: UI Automation's focused element is {focused ?? "nothing"} after it, not {U.SearchBoxId}: the focus left the box.");
        }

        return problems.Count == before;
    }

    // ---- Cold_ref_click's steps ----

    /// <summary>
    /// A real click on the left panel's row at <paramref name="path"/> (found through UI Automation: not cold, by design).
    /// With <paramref name="words"/>: one channel (N) <c>GraphRow</c>, <c>MostRecent</c>, the focus event onto that
    /// <c>RefItem</c> before it (its time noted), no focus event onto the row (the one-channel rule's rule 3). Without: within
    /// <c>U.EventWait</c> no counted event with a row's words (the folder opens, the selection does not change). Returns
    /// whether the step held.
    /// </summary>
    private bool RefClick(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, List<string> problems, string[] path, string? words, string? what = null)
    {
        var before = problems.Count;
        var name = path[^1];
        var label = what ?? $"a click on {string.Join(" › ", path)}";

        // Not cold, by design: the row found through UI Automation, waited for while its folder opens.
        app.WaitFor(() => app.HasRefRow(path), $"the left panel's row {string.Join(" › ", path)}", StepTimeout);
        var row = app.RefRow(path);
        Note($"{label}: the row found through UI Automation: {Describe(row)}");
        var expected = words is null ? Nothing : Said(words, U.Activities.GraphRow, U.Processings.MostRecent);

        // The step's events from before the pointer moves; its wait counted from the click's end (FlaUI moves the pointer
        // to the row before it clicks, and the app is let idle after), so that the folder's "nothing" is listened to for the
        // whole of U.EventWait after the click.
        var clicked = TimeSpan.Zero;
        var heard = Step(app, ears, problems, label, () =>
        {
            app.ClickWithMouse(row);
            clicked = ears.Now;
        }, [expected], rows, U.EventWait, limitFrom: () => clicked);
        bool OntoTheRef(ColdEvent item) => ColdHearing.IsFocusOnto(item, U.RefItemId) && string.Equals(item.Name, name, StringComparison.Ordinal);
        if (words is not null)
        {
            FocusedBefore(problems, label, heard.Events, OntoTheRef, $"{U.RefItemId} \"{name}\"", expected);
        }
        else if (!heard.Events.Any(OntoTheRef))
        {
            Note($"{label}: no focus event onto {U.RefItemId} \"{name}\" (noted: the folder's row may have had the focus already)");
        }

        return problems.Count == before;
    }

    // ---- Cold_status_bar's steps ----

    /// <summary>
    /// A real Ctrl+Shift+F, the fetch's <paramref name="occurrence"/>th end waited for in the log, then up to
    /// <c>U.EventWait</c> from the end for both texts and <c>U.EventWait</c> after the last: the start and the result each one
    /// channel (N) <c>OperationStatus</c>, <c>MostRecent</c>, the start's first; no (N) of another activity; a fetch that did not
    /// succeed with the result's text is a problem too. Returns whether the step held.
    /// </summary>
    private bool Fetch(RealApp app, RealApp.ColdListener ears, string name, int occurrence, string what, List<string> problems)
    {
        var before = problems.Count;
        var start = Said(U.FetchRunning, U.Activities.OperationStatus, U.Processings.MostRecent);
        var result = Said(U.FetchedAll, U.Activities.OperationStatus, U.Processings.MostRecent);
        var ended = AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title);
        var succeeded = AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title, OperationOutcome.Succeeded, U.FetchedAll);
        var key = ears.Now;
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_F);
        var line = WaitForFetchEnd(app, ended, occurrence, LoadTimeout, what);
        var endSeen = ears.Now;
        Note($"{what}: the fetch's end in the log: {line}");
        if (!succeeded.IsMatch(line))
        {
            Problem(problems, $"{what}: the fetch did not end with \"{U.FetchedAll}\": {line}");
        }

        var heard = Listen(app, ears, key, AllHeard(ColdRoute.Backend, start, result), U.EventWait, endSeen, PastNotifications(start, result));
        NoteStep(problems, what, heard, [start, result], []);
        Judge(problems, $"{what}, the start", heard.Events, start, []);
        Judge(problems, $"{what}, the result", heard.Events, result, []);
        Order(problems, what, heard.Events, start, result);

        // Nothing else of the status bar, and no other activity (the report's U4): every other notification of the app's.
        OthersSaid(problems, what, heard.Events, [start, result], []);
        return problems.Count == before;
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

    // ---- Cold_palette's steps ----

    /// <summary>
    /// Ctrl+Shift+P, waited for until UI Automation's focused element is <c>CommandPaletteBox</c>: one channel (N) of the
    /// opening's entry, <c>MostRecent</c>, after the box's focus event (P3).
    /// </summary>
    private void OpenPalette(RealApp app, RealApp.ColdListener ears, List<string> problems, string label)
    {
        var opening = Said(U.PaletteOpening.Words, U.Activities.Palette, U.Processings.MostRecent);
        Note($"{label}: before it, UI Automation's focused element {app.FocusedInWords()} (where Esc gives the focus back)");
        var heard = Step(
            app,
            ears,
            problems,
            label,
            () =>
            {
                Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_P);
                app.WaitFor(() => app.FocusedId() == U.PaletteBoxId, $"UI Automation's focused element {U.PaletteBoxId} after Ctrl+Shift+P", StepTimeout);
            },
            [opening],
            PaletteWordsHeard(),
            U.EventWait);
        FocusedBefore(problems, label, heard.Events, item => ColdHearing.IsFocusOnto(item, U.PaletteBoxId), U.PaletteBoxId, opening);
    }

    /// <summary>
    /// A move by key in the palette (P1): one channel (N) of the entry it highlights, <c>ImportantMostRecent</c>; the focus
    /// kept on the box, no focus event from the app onto anything else.
    /// </summary>
    private void MoveInPalette(RealApp app, RealApp.ColdListener ears, List<string> problems, string label, U.PaletteMove move)
    {
        var key = move.Key switch
        {
            "Down" => VirtualKeyShort.DOWN,
            "Up" => VirtualKeyShort.UP,
            _ => throw new ArgumentOutOfRangeException(nameof(move), move.Key, "The palette moves by Down and Up here."),
        };
        var heard = Step(app, ears, problems, label, () => Keys(app, key), [Said(move.Words, U.Activities.Palette, U.Processings.ImportantMostRecent)], PaletteWordsHeard(), U.EventWait);
        PaletteKeepsTheFocus(app, problems, label, heard.Events);
    }

    /// <summary>
    /// Letters typed into the palette (P2, P4), the time of the last one's send kept: within the typing pause and
    /// <c>U.EventWait</c> after it exactly one (N) of <c>Palette</c>, <paramref name="expected"/> by the one-channel rule; none
    /// before the last letter; its delay after the last letter noted beside the typing pause.
    /// </summary>
    private void TypeInPalette(RealApp app, RealApp.ColdListener ears, List<string> problems, string letters, ColdExpectation expected)
    {
        var label = $"\"{letters}\" typed";
        var last = TimeSpan.Zero;
        var heard = Step(app, ears, problems, label, () => last = TypeMarked(app, ears, letters), [expected], PaletteWordsHeard(), CommandPaletteView.TypingPause + U.EventWait, limitFrom: () => last);
        var palette = heard.Events.Where(item => item.FromApp && item.Kind == ColdEventKind.Notification && item.ActivityId == U.Activities.Palette).ToList();
        if (palette.Count != 1)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: {palette.Count} notifications of {U.Activities.Palette}, not exactly one (P2 and P4 ask once the typing has paused): {ColdHearing.Briefly(palette)}."));
        }

        foreach (var early in palette.Where(item => item.At < last))
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: a notification came {(last - early.At).TotalMilliseconds:0} ms before the last letter was sent: {ColdHearing.Brief(early)}."));
        }

        foreach (var item in palette)
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: \"{item.DisplayString}\" came {(item.At - last).TotalMilliseconds:0} ms after the last letter was sent (the typing pause is {CommandPaletteView.TypingPause.TotalMilliseconds:0} ms)"));
        }

        PaletteKeepsTheFocus(app, problems, label, heard.Events);
    }

    /// <summary>
    /// Esc in the palette, waited for until UI Automation's focused element is no longer the box: no counted event with the
    /// palette's words, no notification of the app's at all (<see cref="Step"/>) and no (L); where the focus went noted.
    /// </summary>
    private void ClosePalette(RealApp app, RealApp.ColdListener ears, List<string> problems, string label)
    {
        Step(app, ears, problems, label, () =>
        {
            Keys(app, VirtualKeyShort.ESCAPE);
            app.WaitFor(() => app.FocusedId() != U.PaletteBoxId, "the palette to close (UI Automation's focused element no longer its box)", StepTimeout);
        }, [Nothing], PaletteWordsHeard(), TimeSpan.Zero);
        Note($"{label}: after it, UI Automation's focused element {app.FocusedInWords()}");
    }

    /// <summary>The palette keeps the focus in its box: UI Automation's focused element is the box, and no focus event from the app went onto anything else.</summary>
    private void PaletteKeepsTheFocus(RealApp app, List<string> problems, string label, IReadOnlyList<ColdEvent> events)
    {
        foreach (var focus in events.Where(item => item.Kind == ColdEventKind.Focus && item.FromApp && item.AutomationId != U.PaletteBoxId))
        {
            Problem(problems, $"{label}: a focus event from the app onto {ColdHearing.Brief(focus)}: the palette's rows take no focus, and the box keeps it (phase 6's 5.8).");
        }

        var focused = app.FocusedId();
        if (focused != U.PaletteBoxId)
        {
            Problem(problems, $"{label}: UI Automation's focused element is {focused ?? "nothing"} after it, not {U.PaletteBoxId}.");
        }
    }

    /// <summary>Every text the palette may speak in this fact: the opening's entry, the moves' entries and "No matches".</summary>
    private static string[] PaletteWordsHeard() => [U.PaletteOpening.Words, .. U.PaletteMoves.Select(move => move.Words), U.PaletteNoMatches];

    // ---- Cold_first_run's steps ----

    /// <summary>
    /// At start, before any key, within <see cref="LoadTimeout"/> of the start: one channel (N) <c>GitSetup</c>, <c>All</c>,
    /// the title, and one with the body, the title's first, each once although two tabs show the screen; after the body's no
    /// focus event of the app's within <c>U.EventWait</c> (the one-channel rule's); when the window came to the front only by
    /// the click, both after the click and after the activation's focus event (the foreground rule's hold, released after the
    /// focus is given back). From the app's speech lines read after the listen, the start texts noted and held
    /// (<see cref="StartTextsHeard"/>; design 15.8.6). run.txt notes whether the app's log held them for the front.
    /// </summary>
    private void FirstRunShown(RealApp app, RealApp.ColdListener ears, List<string> problems, TimeSpan started, (bool Clicked, TimeSpan ClickAt) front, AttachSpan attach)
    {
        const string label = "at start";
        var title = Said(F.MissingTitle, U.Activities.GitSetup, U.Processings.All);
        var body = Said(F.MissingBodyWindows, U.Activities.GitSetup, U.Processings.All);
        var heard = Listen(app, ears, started, AllHeard(ColdRoute.Backend, title, body), LoadTimeout, holdUntil: PastNotifications(title, body));
        NoteStep(problems, label, heard, [title, body], []);
        NoteHeardFromTheStart(label, heard.Events);
        Remember(title);
        Remember(body);
        Judge(problems, $"{label}, the title", heard.Events, title, []);
        Judge(problems, $"{label}, the body", heard.Events, body, []);
        Order(problems, label, heard.Events, title, body);
        OthersSaid(problems, label, heard.Events, [title, body], []);
        StartTextsHeard(app, problems, label, heard, title, body, attach, speech => ColdHearing.StartTextProblems(speech, U.Activities.GitSetup, expected: 2));
        var held = HeldLines(app, U.Activities.GitSetup);
        Note($"{label}: the window came to the front {(front.Clicked ? "only by the click on its title bar" : "by itself")}; the app's log's \"held until the window is in front\" lines of {U.Activities.GitSetup}: {held}");
        if (front.Clicked && held == 0)
        {
            // Raised with no line that says they were held: their times against the click, for the reader of run.txt (a
            // text raised while the window was not in front would be the foreground rule's fault, D475).
            foreach (var said in ColdHearing.ChannelEvents(heard.Events, title).Concat(ColdHearing.ChannelEvents(heard.Events, body)))
            {
                Note(string.Create(CultureInfo.InvariantCulture, $"{label}: \"{said.DisplayString}\" came {(said.At - front.ClickAt).TotalMilliseconds:0} ms after the click on the title bar ({(said.At < front.ClickAt ? "before it: raised while the window was not in front, with no line saying it was held" : "after it")})"));
            }
        }

        if (!front.Clicked || held == 0)
        {
            // In front by itself, or raised before the click (no line says they were held): no order against the click.
            return;
        }

        TextsAfterTheActivation(problems, label, heard, title, body, front.ClickAt);
    }

    /// <summary>
    /// For texts held for the front when the window came to the front only by a click on its title bar (at
    /// <paramref name="clickAt"/>, the listener's clock just before it): each (N) of <paramref name="title"/> and
    /// <paramref name="body"/> came after the click and after the activation's focus event, the first focus event from the
    /// app at or after the click, when one came (the foreground rule's hold, released after the focus is given back, design
    /// 15.1.3); each that did not is a problem. A focus event of the app's after an (N) is the one-channel rule's.
    /// </summary>
    private void TextsAfterTheActivation(List<string> problems, string label, Heard heard, ColdExpectation title, ColdExpectation body, TimeSpan clickAt)
    {
        var activation = heard.Events.FirstOrDefault(item => item.Kind == ColdEventKind.Focus && item.FromApp && item.At >= clickAt);
        foreach (var said in ColdHearing.ChannelEvents(heard.Events, title).Concat(ColdHearing.ChannelEvents(heard.Events, body)))
        {
            if (said.At < clickAt || (activation is not null && said.At < activation.At))
            {
                Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: the window came to the front only by the click, yet \"{said.DisplayString}\" came {(said.At - clickAt).TotalMilliseconds:0} ms after the click and before the activation's focus event ({(activation is null ? "none came" : ColdHearing.Brief(activation))}): held for the front, it is raised after the activation has given the focus back (design 15.1.3)."));
            }
        }
    }

    /// <summary>
    /// The first-run screen's start texts as the app's speech lines tell them, read after the listen (design 15.8.6; D486;
    /// D488, design 15.10.6). run.txt gets a note per text of <c>GitSetup</c> (<see cref="ColdHearing.StartTexts"/>, and
    /// <see cref="ColdHearing.FirstLines"/> in the same order): which it is by its length, its length, the try at which it
    /// ended, the milliseconds after the wait began, the letters, whether an "asked for" line followed its consulted raise
    /// within <see cref="ColdHearing.AskedForWithin"/>; its first line (ended at its first raise; "not consulted at try 1"; "not
    /// delivered at try 1"; each with its letters) and its "not delivered" lines (how many, the first and the last, the
    /// milliseconds between them: the partial phase as the looks show it); when its last line was logged and, for one
    /// consulted, whether inside Attach's span (with <paramref name="attach"/>); and how many times the listener heard its
    /// (N). Then the exercised counts, which design 15.8.6's and 15.10.6's pass conditions count across the runs: the fix
    /// (texts whose first line is "not consulted at try 1", ended consulted at a later try) and the amendment (texts with a
    /// "not delivered" line, ended consulted at a later try and heard once). The problems: <paramref name="judge"/>'s over the
    /// speech lines (<c>Cold_first_run</c>'s <see cref="ColdHearing.StartTextProblems"/> with two texts expected: not exactly
    /// two ended by a consulted raise, a "dropped" or "withdrawn" line, a raise not consulted, the guard's or the bound's
    /// Warning, a pairing that does not hold; <c>Cold_first_run_behind</c>'s <see cref="ColdHearing.BehindStartProblems"/>,
    /// which holds those too); and, with <paramref name="attach"/>, a text consulted and not heard whose consulted raise was
    /// logged inside Attach's span is limit 1, met during the test's own registration, a problem worded so, told apart from a
    /// failure of the rule (the one-channel rule's problem for the missing (N) stands beside it). Marks the start texts judged,
    /// so that the log rule does not name the bound's Warning again (<see cref="LogRule"/>). Returns the speech lines read, or
    /// null when the log could not be read (a problem).
    /// </summary>
    private IReadOnlyList<string>? StartTextsHeard(RealApp app, List<string> problems, string label, Heard heard, ColdExpectation title, ColdExpectation body, AttachSpan? attach, Func<IReadOnlyList<string>, IReadOnlyList<string>> judge)
    {
        IReadOnlyList<string> speech;
        try
        {
            speech = ColdHearing.SpeechLines(app.LogLines());
        }
        catch (IOException ex)
        {
            Problem(problems, $"{label}: the app's log could not be read for its start texts (design 15.8.6): {ex.Message}");
            return null;
        }

        var texts = ColdHearing.StartTexts(speech, U.Activities.GitSetup);
        var firsts = ColdHearing.FirstLines(speech, U.Activities.GitSetup);
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: the start texts of {U.Activities.GitSetup} in the app's speech lines read after the listen: {texts.Count}"));
        var fix = 0;
        var amendment = 0;
        for (var index = 0; index < texts.Count; index++)
        {
            var text = texts[index];
            var first = firsts[index];
            var expected = text.Length == title.Words!.Length ? title : text.Length == body.Words!.Length ? body : null;
            var which = expected == title ? "the title" : expected == body ? "the body" : "neither the title's length nor the body's";
            var consulted = text.Outcome == ColdHearing.Consulted;
            var inAttach = attach is not null && text.EndedAt is { } logged && attach.Holds(logged);
            var heardTimes = expected is null ? 0 : ColdHearing.ChannelEvents(heard.Events, expected).Count;
            var when = text.EndedAt is { } at ? at.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture) : "no time";
            var span = !consulted || attach is null ? string.Empty : inAttach ? ", inside Attach's span" : ", outside Attach's span";
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: start text {index + 1} of {texts.Count}, {which}: {ColdHearing.StartTextInWords(text)}; {ColdHearing.FirstLineInWords(first)}; its last line logged at {when}{span}; its (N) heard by the listener: {(heardTimes == 0 ? "no" : heardTimes == 1 ? "once" : string.Create(CultureInfo.InvariantCulture, $"{heardTimes} times"))}"));
            var endedLater = consulted && text.Tries > 1;
            if (endedLater && first.Kind == ColdSpeechLineKind.KeptAtTry1)
            {
                fix++;
            }

            if (endedLater && first.NotDelivered > 0 && heardTimes == 1)
            {
                amendment++;
            }

            if (!consulted || expected is null || heardTimes > 0)
            {
                continue;
            }

            if (inAttach)
            {
                Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: {which}, {text.Length} characters, consulted at try {text.Tries} ({text.Calls}), was not heard: limit 1, met during the test's own registration (Attach): its consulted raise was logged at {when}, inside Attach's span from {attach!.Began.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} to {attach.Ended.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} (design 15.8.8), not a failure of the rule."));
            }
            else
            {
                Note(attach is null
                    ? $"{label}: {which} was consulted and not heard: the one-channel rule's problem above names it"
                    : $"{label}: {which} was consulted and not heard, its consulted raise logged outside Attach's span: the one-channel rule's problem above names it (a failure of the rule, or limit 1 or 2 met elsewhere, design 15.8.8)");
            }
        }

        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: the fix exercised in this run: {fix} start text(s) whose first line is \"not consulted at try 1\", ended consulted at a later try (design 15.8.6's pass condition counts them across the runs)"));
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: the amendment exercised in this run: {amendment} start text(s) with a \"not delivered\" line, ended consulted at a later try and heard once (D488; design 15.10.6 counts them across the runs)"));
        _startTextsJudged = true;
        ProblemsOf(problems, judge(speech));
        return speech;
    }

    /// <summary>
    /// run.txt's note of when the window came in front against the app's first speech line of <c>GitSetup</c> (the lead's
    /// ruling R2 of D487, <c>Cold_first_run</c>; the front's review, F1): the wall clock of the start's first read of the
    /// foreground that found the app's window in front, which read it was and how long after the window's first sight it was
    /// made, and whether the window came in front by itself or by the click on its title bar; the app's first line of the
    /// activity, its kind (<see cref="ColdHearing.ReadSpeechLine"/>) and its time stamp; and that line's time from that read,
    /// with since when the window may have been in front (<see cref="ColdHearing.InFrontSince"/>: since its first sight when
    /// the read at it found it in front, no read being made between the first sight and the read at it; else since the last
    /// read that found it not in front, the proof round's M3), and from the window's first sight. Every time says what it is
    /// measured from. When the
    /// first line is a "not delivered" one (D488, F13), the note says that its stamp is the look's, about one period after the
    /// partial consult it reports. Noted, not judged.
    /// </summary>
    private void NoteFrontAgainstTheLog(RealApp app, RealApp.FrontStart start, string label)
    {
        IReadOnlyList<string> speech;
        try
        {
            speech = ColdHearing.SpeechLines(app.LogLines());
        }
        catch (IOException ex)
        {
            Note($"{label}: the app's log could not be read for its first line of {U.Activities.GitSetup}: {ex.Message}");
            return;
        }

        var line = speech.FirstOrDefault(each => each.Contains($"speech: {U.Activities.GitSetup}: ", StringComparison.Ordinal));
        var read = line is null ? null : ColdHearing.ReadSpeechLine(line);
        var at = line is null ? null : ColdHearing.TimeOf(line);
        var inFront = start.InFrontAt is { } frontAt && start.FirstInFront is { } firstRead
            ? string.Create(CultureInfo.InvariantCulture, $"in front at {frontAt.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} ({(start.InFrontByTheClick == true ? "by the click on its title bar" : "by itself")}; the start's first read of the foreground that found it so, the read {firstRead.When}, made {firstRead.AfterFirstSeenMs:0.0} ms after the window was first seen)")
            : "never in front by the start's reads";
        var look = read?.Kind == ColdSpeechLineKind.NotDelivered
            ? " (a \"not delivered\" line: its stamp is the look's, about one period after the partial consult it reports, which wrote no line of its own, so the text was first raised about one period before it)"
            : string.Empty;
        var first = line is null
            ? "none"
            : string.Create(CultureInfo.InvariantCulture, $"{(read is null ? "a line in no form of design 15.8.2's table" : read.Kind.ToString())}, logged at {(at is { } stamp ? stamp.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture) : "no time")}{look}");
        var between = at is { } lineAt && start.InFrontAt is { } front && start.FirstInFront is { } frontRead
            ? string.Create(CultureInfo.InvariantCulture, $"; the line {ColdHearing.SignedMilliseconds((lineAt - front).TotalMilliseconds)} from the first read that found it in front, made {frontRead.AfterFirstSeenMs:0.0} ms after the window was first seen {ColdHearing.InFrontSince(start.Reads, frontRead)}")
            : string.Empty;
        var fromSight = at is { } stampAt && start.FirstSeenAt is { } seen
            ? string.Create(CultureInfo.InvariantCulture, $"; the line {ColdHearing.SignedMilliseconds((stampAt - seen).TotalMilliseconds)} from the window's first sight at {seen.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}")
            : string.Empty;
        var cut = at is null ? string.Empty : " (the log cuts its stamps to whole milliseconds)";
        Note($"{label}: the window {inFront}; the app's first speech line of {U.Activities.GitSetup}: {first}{between}{fromSight}{cut}");
    }

    /// <summary>
    /// Tab (Shift+Tab when <paramref name="backwards"/>), at most <see cref="MostTabs"/> presses, each waited for until a focus
    /// event from the app and noted, until UI Automation's focused element is <paramref name="automationId"/>; each press gives
    /// no counted event and no (L). The focus event onto a button of the screen has the screen's title as its help text, or,
    /// once Choose has refused, the refusal (D463 (3)): noted.
    /// </summary>
    private void TabTo(RealApp app, RealApp.ColdListener ears, List<string> problems, string what, string automationId, bool backwards)
    {
        for (var press = 1; press <= MostTabs; press++)
        {
            var label = string.Create(CultureInfo.InvariantCulture, $"{(backwards ? "Shift+Tab" : "Tab")} {press} to {what}");
            VirtualKeyShort[] keys = backwards ? [VirtualKeyShort.SHIFT, VirtualKeyShort.TAB] : [VirtualKeyShort.TAB];
            var heard = Step(
                app,
                ears,
                problems,
                label,
                () => Keys(app, keys),
                [Nothing],
                [F.MissingTitle, F.MissingBodyWindows, F.Checking],
                U.EventWait,
                done: events => events.Any(item => item.Kind == ColdEventKind.Focus && item.FromApp));
            if (app.FocusedId() != automationId)
            {
                continue;
            }

            var onto = heard.Events.LastOrDefault(item => ColdHearing.IsFocusOnto(item, automationId));
            if (onto is null)
            {
                Problem(problems, $"{label}: UI Automation's focus is on {automationId}, but no focus event onto it came.");
            }
            else if (automationId == F.CheckAgainId && onto.HelpText != F.MissingTitle)
            {
                Problem(problems, $"{label}: the focus event onto {automationId} has the help text \"{onto.HelpText}\", not the screen's title \"{F.MissingTitle}\" (D463 (3)).");
            }

            return;
        }

        throw new XunitException(string.Create(CultureInfo.InvariantCulture, $"{MostTabs} presses of {(backwards ? "Shift+Tab" : "Tab")} did not reach {automationId}; UI Automation's focused element is {app.FocusedInWords()}."));
    }

    /// <summary>
    /// Enter on Check again (<see cref="KeysOn"/>): within <see cref="LoadTimeout"/>, one more search logged and a focus
    /// event onto Check again after it, its help text the title; no counted event with <c>Checking…</c>, the title or the
    /// body, and no (N) of <c>GitSetup</c> (the search ends on the same state, D476).
    /// </summary>
    private void CheckAgain(RealApp app, RealApp.ColdListener ears, List<string> problems)
    {
        const string label = "Enter on Check again";
        int Searches() => app.LogLines().Count(line => line.Contains(NotLookedForLine, StringComparison.Ordinal));
        var searches = Searches();

        // Done once the search is logged and the focus is back on the button; or, the search logged, U.EventWait after it
        // with no focus event onto the button, which is then a problem below (the wait does not run on to LoadTimeout).
        TimeSpan? logged = null;
        bool Ended(IReadOnlyList<ColdEvent> events)
        {
            if (logged is null && Searches() > searches)
            {
                logged = ears.Now;
            }

            return logged is { } at && (events.Any(item => ColdHearing.IsFocusOnto(item, F.CheckAgainId)) || ears.Now - at >= U.EventWait);
        }

        var heard = Step(
            app,
            ears,
            problems,
            label,
            () => KeysOn(app, F.CheckAgainId, VirtualKeyShort.RETURN),
            [Nothing],
            [F.Checking, F.MissingTitle, F.MissingBodyWindows],
            LoadTimeout,
            done: Ended);
        var after = Searches();
        Note($"{label}: searches for git logged {searches}, then {after}");
        if (after != searches + 1)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: {after - searches} searches for git logged, not one."));
        }

        var back = heard.Events.LastOrDefault(item => ColdHearing.IsFocusOnto(item, F.CheckAgainId));
        if (back is null)
        {
            Problem(problems, $"{label}: no focus event onto {F.CheckAgainId} after the search: the focus is not given back to the button (design 15.4.4 fact 7).");
        }
        else if (back.HelpText != F.MissingTitle)
        {
            Problem(problems, $"{label}: the focus event onto {F.CheckAgainId} after the search has the help text \"{back.HelpText}\", not the title \"{F.MissingTitle}\".");
        }

        foreach (var title in heard.Events.Where(item => item.FromApp && item.Kind == ColdEventKind.Notification && item.ActivityId == U.Activities.GitSetup))
        {
            Problem(problems, $"{label}: a notification of {U.Activities.GitSetup}, where the search ends on the same state (D476): {ColdHearing.Brief(title)}.");
        }

        var focused = app.FocusedId();
        if (focused != F.CheckAgainId)
        {
            Problem(problems, $"{label}: UI Automation's focused element is {focused ?? "nothing"} after the search, not {F.CheckAgainId}.");
        }
    }

    /// <summary>
    /// Enter on Choose (<see cref="KeysOn"/>), Windows' Open dialog given <paramref name="program"/> and confirmed while it is
    /// in front (<see cref="RealApp.ChooseFileInDialogGuarded"/>, through UI Automation: not cold), then within
    /// <c>U.EventWait</c> of the dialog's close: a focus event onto Choose, its help text the refusal; one or two (N) of
    /// <c>GitSetupError</c>, each <c>MostRecent</c>, a <c>Checking…</c> allowed before the focus event, the last after it, the
    /// refusal (<c>F.ChooseNoVersionFormat</c>'s text before <c>{0}</c> and longer), one channel; no (L). run.txt notes whether
    /// the log held the error line for the front. Returns the refusal heard, or null.
    /// </summary>
    private string? Choose(RealApp app, RealApp.ColdListener ears, List<string> problems, string program, string label)
    {
        var prefix = F.ChooseNoVersionFormat[..F.ChooseNoVersionFormat.IndexOf("{0}", StringComparison.Ordinal)];
        bool IsRefusal(ColdEvent item) => item.FromApp && item.Kind == ColdEventKind.Notification && item.ActivityId == U.Activities.GitSetupError
            && item.DisplayString is { } text && text.StartsWith(prefix, StringComparison.Ordinal) && text.Length > prefix.Length;
        var key = ears.Now;
        var heldBefore = HeldLines(app, U.Activities.GitSetupError);

        // The Enter goes to Choose while it has the focus, so a focus event onto Choose in this step is one after the dialog:
        // the window's activation as the dialog closes, or the focus given back when the run ends (FocusReturn.AfterRun).
        KeysOn(app, F.ChooseId, VirtualKeyShort.RETURN);

        // Not cold, by design: the dialog found and confirmed through UI Automation. The call returns once the dialog has
        // gone and the app has been idle a moment, so what the close gave may have come already: the step's events run
        // from before the Enter, and the wait counts its U.EventWait from the return.
        var guard = app.ChooseFileInDialogGuarded(F.NativePickerTitle, program, F.NativePickerWithin);
        var closed = ears.Now;
        Note($"{label}: Windows' Open dialog \"{F.NativePickerTitle}\" was given {program} and confirmed: {guard}");
        Note($"{label}: confirming Windows' Open dialog records {Path.GetFileName(program)} and its folder in the current user's lists of recent files, as part F's F4 records git: ComDlg32's OpenSavePidlMRU and LastVisitedPidlMRU, and possibly the shell's Recent Items (inferred, not read); per-user records outside the launch's data folder, left after the run");
        var heard = Listen(
            app,
            ears,
            key,
            events => events.Any(item => ColdHearing.IsFocusOnto(item, F.ChooseId)) && events.Any(IsRefusal),
            U.EventWait,
            closed,
            events => events.Where(IsRefusal).Select(item => (TimeSpan?)item.At).Max() + U.EventWait);

        // Windows' Open dialog runs in the app's process, so its own live regions' events and notifications come from the
        // app's process too: those that came while it was open (from the Enter to the call's return), from neither the
        // app's window (whose elements' runtime ids start with 42 and its handle, as run.txt's of 2026-11-29 read) nor the
        // speech window, are the dialog's, noted and not judged (ColdHearing.SplitTheDialog); those whose runtime id could
        // not be read are left out too, by the lead's ruling, and counted apart. Everything else of the step is judged.
        var appWindow = ColdHearing.WindowRuntimeId(app.Handle.ToInt64());
        var split = ColdHearing.SplitTheDialog(heard.Events, key, closed, appWindow);
        var events = split.Kept;
        var errors = events.Where(item => item.FromApp && item.Kind == ColdEventKind.Notification && item.ActivityId == U.Activities.GitSetupError).ToList();
        var refusal = errors.LastOrDefault(IsRefusal)?.DisplayString;
        var expected = refusal is null ? null : Said(refusal, U.Activities.GitSetupError, U.Processings.MostRecent);
        List<ColdExpectation> noted = [];
        noted.Add(expected ?? Nothing);
        NoteStep(problems, label, heard, noted, [F.Checking]);
        if (split.ByRuntimeId.Count > 0)
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: {split.ByRuntimeId.Count} live region's event(s) or notification(s) from the app's process while the Open dialog was open, from neither the app's window ({appWindow}) nor its speech window by their runtime ids: the dialog's own, not judged:"));
            foreach (var item in split.ByRuntimeId)
            {
                Note($"{label}:   {ColdHearing.Describe(item, key, counted: false)}");
            }
        }

        if (split.RuntimeIdNotRead.Count > 0)
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}: {split.RuntimeIdNotRead.Count} more live region's event(s) or notification(s) from the app's process while the Open dialog was open, not from its speech window, whose runtime id could not be read: left out as the dialog's and not judged, counted apart from those told by their runtime ids (the lead's ruling: Avalonia's own nodes answer their runtime id from any thread, so one unreadable there is far more likely an element of the dialog that has gone):"));
            foreach (var item in split.RuntimeIdNotRead)
            {
                Note($"{label}:   {ColdHearing.Describe(item, key, counted: false)}");
            }
        }

        Note($"{label}: the dialog's call returned at +{(closed - key).TotalMilliseconds.ToString("0", CultureInfo.InvariantCulture)} ms after the Enter; {errors.Count} notification(s) of {U.Activities.GitSetupError}; the app's log's \"held until the window is in front\" lines of {U.Activities.GitSetupError}: {heldBefore}, then {HeldLines(app, U.Activities.GitSetupError)}");

        var chooseFocus = events.LastOrDefault(item => ColdHearing.IsFocusOnto(item, F.ChooseId));
        if (chooseFocus is null)
        {
            Problem(problems, $"{label}: no focus event onto {F.ChooseId} after the dialog, within {Seconds(U.EventWait)} s of its close: the focus is not given back to the button.");
        }

        if (expected is null)
        {
            Problem(problems, $"{label}: no notification of {U.Activities.GitSetupError} with the refusal (\"{prefix}…\") within {Seconds(U.EventWait)} s of the dialog's close; those of {U.Activities.GitSetupError}: {ColdHearing.Briefly(errors)}.");
            return null;
        }

        Judge(problems, label, events, expected, []);
        OthersSaid(problems, label, events, [expected], [F.Checking]);
        if (errors.Count is < 1 or > 2)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: {errors.Count} notifications of {U.Activities.GitSetupError}, not one or two: {ColdHearing.Briefly(errors)}."));
        }

        foreach (var error in errors.Where(item => item.NotificationProcessing != U.Processings.MostRecent))
        {
            Problem(problems, $"{label}: the notification \"{error.DisplayString}\" has the processing {error.NotificationProcessing}, not {U.Processings.MostRecent}.");
        }

        foreach (var error in errors.Take(errors.Count - 1))
        {
            if (!string.Equals(error.DisplayString, F.Checking, StringComparison.Ordinal) || (chooseFocus is not null && error.At > chooseFocus.At))
            {
                Problem(problems, $"{label}: before the refusal only \"{F.Checking}\" may be announced, before the focus event onto {F.ChooseId}: {ColdHearing.Brief(error)}.");
            }
        }

        if (chooseFocus is not null)
        {
            if (chooseFocus.HelpText != refusal)
            {
                Problem(problems, $"{label}: the focus event onto {F.ChooseId} has the help text \"{chooseFocus.HelpText}\", not the refusal \"{refusal}\" (D463 (3)).");
            }

            FocusedBefore(problems, label, events, item => ReferenceEquals(item, chooseFocus), F.ChooseId, expected);
        }

        return refusal;
    }

    /// <summary>How many of the app's speech lines say that a request of <paramref name="activity"/> was held for the front (design 15.1.8).</summary>
    private static int HeldLines(RealApp app, string activity) =>
        app.LogLines().Count(line => line.Contains($"speech: {activity}: held until the window is in front", StringComparison.Ordinal));

    /// <summary>
    /// run.txt's record of <paramref name="activity"/>'s raises, from the app's log as it is now (design 15.8.6): each line
    /// that ended a request by a raise (<see cref="ColdHearing.ReadSpeechLine"/>), with its length, its processing, whether
    /// UI Automation consulted the speech window during it and the letters of its calls (design 15.8.2), and when it was
    /// logged. Noted, not judged; lengths only.
    /// </summary>
    private void NoteRaises(RealApp app, string activity, string label)
    {
        IReadOnlyList<string> lines;
        try
        {
            lines = app.LogLines();
        }
        catch (IOException ex)
        {
            Note($"{label}: the app's log could not be read for the letters of its raises of {activity}: {ex.Message}");
            return;
        }

        var raises = ColdHearing.SpeechLines(lines)
            .Select(ColdHearing.ReadSpeechLine)
            .OfType<ColdSpeechLine>()
            .Where(line => line.Activity == activity && line.Kind is ColdSpeechLineKind.RaisedConsulted or ColdSpeechLineKind.RaisedConsultedAfterWait or ColdSpeechLineKind.RaisedNotConsulted)
            .ToList();
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: the app's raises of {activity} in its log: {raises.Count}"));
        foreach (var raise in raises)
        {
            var consulted = raise.Kind == ColdSpeechLineKind.RaisedNotConsulted ? "not consulted" : "consulted";
            var wait = raise.Kind == ColdSpeechLineKind.RaisedConsultedAfterWait ? string.Create(CultureInfo.InvariantCulture, $" at try {raise.Tries}, {raise.Ms} ms after the wait began") : string.Empty;
            var when = raise.At is { } at ? at.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture) : "no time";
            Note(string.Create(CultureInfo.InvariantCulture, $"{label}:   {raise.Length} characters, {raise.Processing}, {consulted} ({raise.Calls}){wait}, logged at {when}"));
        }
    }

    // ---- Cold_first_run_behind's steps ----

    /// <summary>
    /// <c>Cold_first_run_behind</c>'s cold part (the lead's ruling R2 of D487). The events from the start to the click taken
    /// and noted, not judged by the one-channel rule. The start's condition, read before the click: the foreground once more
    /// (<see cref="RealApp.FrontStart.ReadForeground"/>, kept with the start's reads), the app's log now, and
    /// <see cref="ColdHearing.BehindConditionProblems"/> over the start's reads, its log as it last read it and the log now, with a
    /// notification from the app heard before the click breaking it too; not met, its problems are written and nothing is
    /// clicked. Met: one real click on the title bar (<see cref="RealApp.ClickTitleBarTimed"/>), then, from the listener's
    /// clock just before the button's down, within <see cref="LoadTimeout"/>: one channel (N) of the title and one of the
    /// body, the title's first, no other notification of the app's, both after the activation's focus event when one came
    /// (<see cref="TextsAfterTheActivation"/>; a focus event of the app's after the body's (N) within <c>U.EventWait</c> is
    /// the one-channel rule's); then the app's speech lines (<see cref="StartTextsHeard"/>, judged by
    /// <see cref="ColdHearing.BehindStartProblems"/> at the click's begin) and the release noted (<see cref="NoteTheRelease"/>).
    /// </summary>
    private void ReleasedAtTheClick(RealApp app, RealApp.ColdListener ears, List<string> problems, RealApp.FrontStart start, ColdExpectation title, ColdExpectation body, AttachSpan attach)
    {
        const string label = "at the click";
        var before = TakeHeard(ears);
        NoteEvents("from the start to the click", before, TimeSpan.Zero, []);
        NoteHeardFromTheStart("from the start to the click", before);

        // The start's condition, read before the click: the foreground once more, then the app's log.
        start.ReadForeground("just before the click");
        var last = start.Reads[^1];
        Note(string.Create(CultureInfo.InvariantCulture, $"the foreground read just before the click, {last.AfterFirstSeenMs:0.0} ms after the window was first seen: {last.Foreground}, front={last.InFront}"));
        IReadOnlyList<string> logNow;
        try
        {
            logNow = app.LogLines();
        }
        catch (IOException ex)
        {
            Problem(problems, $"{ColdHearing.BehindConditionNotMet}the app's log could not be read just before the click: {ex.Message}");
            Note("nothing was clicked: the start's condition could not be read, so the release at the click is not judged");
            return;
        }

        if (start.LogAtLastRead is not { } atTheStart || start.LogReadAfterFirstSeenMs is not { } atTheStartMs)
        {
            Problem(problems, $"{ColdHearing.BehindConditionNotMet}the app's log was never read by the start: {start.LogReadFailure ?? "the start's steps stopped before their read of it at +3,000 ms"}.");
            Note("nothing was clicked: the start's condition could not be read, so the release at the click is not judged");
            return;
        }

        List<string> condition = [.. ColdHearing.BehindConditionProblems(start.Reads, atTheStart, atTheStartMs, logNow, U.Activities.GitSetup)];
        var early = before.Where(item => item.FromApp && item.Kind == ColdEventKind.Notification).ToList();
        if (early.Count > 0)
        {
            condition.Add(string.Create(CultureInfo.InvariantCulture, $"{ColdHearing.BehindConditionNotMet}the listener heard {early.Count} notification(s) from the app before the click: {ColdHearing.Briefly(early)}."));
        }

        if (condition.Count > 0)
        {
            ProblemsOf(problems, condition);
            Note("nothing was clicked: with the start's condition not met, the release at the click is not judged");
            return;
        }

        Note(string.Create(CultureInfo.InvariantCulture, $"the start's condition met: the app's window not the foreground window at any of the {start.Reads.Count} reads after it was first seen, the last just before the click; the app's log as the start last read it, {atTheStartMs:0.0} ms after the window was first seen, held the two \"held until the window is in front\" lines of {U.Activities.GitSetup} and no line that says a start text was raised or the window in front, and just before the click neither; no notification from the app heard"));

        // The click: the class's check of the point, no wait after it, its times kept.
        var click = app.ClickTitleBarTimed(ears);
        if (click.Refused is { } refused)
        {
            Problem(problems, $"{label}: the click on the title bar was refused: {refused}.");
            return;
        }

        var clickAt = click.HeardAt ?? ears.Now;
        var sinceFirstSeen = start.FirstSeenAt is { } seen ? string.Create(CultureInfo.InvariantCulture, $", {(click.Began - seen).TotalMilliseconds:0} ms after the window was first seen") : string.Empty;
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: one real click on the title bar's middle at ({click.X}, {click.Y}): the left button's down about to be sent at {click.Began.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}{sinceFirstSeen}, the listener's clock {clickAt.TotalMilliseconds:0} ms; its up sent at {click.Ended.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, the click's end"));

        var heard = Listen(app, ears, clickAt, AllHeard(ColdRoute.Backend, title, body), LoadTimeout, holdUntil: PastNotifications(title, body));
        NoteStep(problems, label, heard, [title, body], []);
        Judge(problems, $"{label}, the title", heard.Events, title, []);
        Judge(problems, $"{label}, the body", heard.Events, body, []);
        Order(problems, label, heard.Events, title, body);
        OthersSaid(problems, label, heard.Events, [title, body], []);
        TextsAfterTheActivation(problems, label, heard, title, body, clickAt);
        Note($"{label}: the app's window the foreground window after the listen: {app.ForegroundIsThis}");
        var speech = StartTextsHeard(app, problems, label, heard, title, body, attach, lines => ColdHearing.BehindStartProblems(lines, U.Activities.GitSetup, click.Began));
        if (speech is not null)
        {
            NoteTheRelease(speech, click, label);
        }
    }

    /// <summary>
    /// run.txt's note of the release at the click (the lead's ruling R2 of D487): the app's "the window is in front; {n} held
    /// raised." lines stamped at or after the click's begin (cut to whole milliseconds, as the log cuts its stamps), and the
    /// milliseconds from the click's end to the first of them. Noted, not judged (<see cref="ColdHearing.BehindStartProblems"/>
    /// judges them).
    /// </summary>
    private void NoteTheRelease(IReadOnlyList<string> speech, RealApp.TitleBarClick click, string label)
    {
        var clickMark = click.Began.AddTicks(-(click.Began.Ticks % TimeSpan.TicksPerMillisecond));
        var fronts = speech.Select(ColdHearing.ReadSpeechLine).OfType<ColdSpeechLine>()
            .Where(line => line.Kind == ColdSpeechLineKind.FrontRaised && line.At is { } at && at >= clickMark)
            .ToList();
        if (fronts.Count == 0)
        {
            Note($"{label}: the release: no \"the window is in front; {{n}} held raised.\" line stamped at or after the click's begin");
            return;
        }

        var first = fronts[0];
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: the release: {fronts.Count} \"the window is in front\" line(s) stamped at or after the click's begin; the first, \"{first.Count} held raised.\", logged at {first.At!.Value.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, {(first.At!.Value - click.Ended).TotalMilliseconds:0} ms after the click's end (the log cuts its stamps to whole milliseconds)"));
    }

    // ---- Cold_first_run_registering's steps ----

    /// <summary>
    /// The listener made by the registration begun at the window's first sight (<see cref="RealApp.ColdRegistration.Take"/>),
    /// waited for at most <see cref="LoadTimeout"/>; its begin and end noted against the window's first sight, whether it was
    /// taken or not. A registration that failed, or did not end in time, stops the fact (its verdict says why). The listener
    /// is the fact's from <see cref="RealApp.ColdRegistration.Take"/> on, so a note that cannot be written disposes it before
    /// the failure leaves (the registration no longer disposes a listener taken): no handler of it stays registered in the
    /// test process (the proof round's N1).
    /// </summary>
    private RealApp.ColdListener TakeTheListener(RealApp.ColdRegistration registration, RealApp.FrontStart start)
    {
        RealApp.ColdListener ears;
        try
        {
            ears = registration.Take(LoadTimeout);
        }
        catch
        {
            Note(RegistrationInWords(registration, start));
            throw;
        }

        try
        {
            Note(RegistrationInWords(registration, start));
        }
        catch
        {
            ears.Dispose();
            throw;
        }

        return ears;
    }

    /// <summary>The registration's begin and end on the wall clock (the clock of the app's log's stamps), each from the window's first sight, and its length.</summary>
    private static string RegistrationInWords(RealApp.ColdRegistration registration, RealApp.FrontStart start)
    {
        static string Wall(DateTimeOffset? at) => at is { } wall ? wall.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture) : "no time";
        string FromSight(DateTimeOffset? at) => at is { } wall && start.FirstSeenAt is { } seen ? $" ({ColdHearing.SignedMilliseconds((wall - seen).TotalMilliseconds)} from the window's first sight)" : string.Empty;
        var ended = registration.EndedAt is null
            ? "not ended when the wait for it gave up"
            : string.Create(CultureInfo.InvariantCulture, $"ended at {Wall(registration.EndedAt)}{FromSight(registration.EndedAt)}, {registration.Milliseconds:0.0} ms after its begin");
        return $"the listener's registration: begun at {Wall(registration.BeganAt)}{FromSight(registration.BeganAt)}, {ended}; on the wall clock the app's log's stamps are on";
    }

    /// <summary>
    /// <c>Cold_first_run_registering</c>'s cold part: from the listener's start (the registration's own clock, its key), within
    /// <see cref="LoadTimeout"/>, one channel (N) of the title and one of the body, each exactly once, the title's first, no
    /// other notification of the app's (the class's rule at every step); how the window came in front and the app's "held"
    /// lines noted; the window's coming in front against the app's first speech line (<see cref="NoteFrontAgainstTheLog"/>);
    /// the app's speech lines judged (<see cref="StartTextsHeard"/> with <see cref="ColdHearing.StartTextProblems"/>, two texts)
    /// and the race noted (<see cref="NoteTheRace"/>).
    /// </summary>
    private void TextsMetWhileRegistering(RealApp app, RealApp.ColdListener ears, List<string> problems, RealApp.FrontStart start, RealApp.ColdRegistration registration, ColdExpectation title, ColdExpectation body)
    {
        const string label = "at start, the listener registering";
        var heard = Listen(app, ears, TimeSpan.Zero, AllHeard(ColdRoute.Backend, title, body), LoadTimeout, holdUntil: PastNotifications(title, body));
        NoteStep(problems, label, heard, [title, body], [], mark: "the listener's start");
        Judge(problems, $"{label}, the title", heard.Events, title, []);
        Judge(problems, $"{label}, the body", heard.Events, body, []);
        Order(problems, label, heard.Events, title, body);
        OthersSaid(problems, label, heard.Events, [title, body], []);
        Note($"{label}: the window came to the front {(start.InFrontByTheClick == true ? "by the start's click on its title bar" : "by itself")}; the app's log's \"held until the window is in front\" lines of {U.Activities.GitSetup}: {HeldLines(app, U.Activities.GitSetup)}");
        NoteFrontAgainstTheLog(app, start, label);
        var speech = StartTextsHeard(app, problems, label, heard, title, body, attach: null, lines => ColdHearing.StartTextProblems(lines, U.Activities.GitSetup, expected: 2));
        if (speech is not null)
        {
            NoteTheRace(speech, registration, heard, title, body, label);
        }
    }

    /// <summary>
    /// run.txt's note of the race (D488, the lead's ruling 10.9): the registration's begin and end against the app's first
    /// speech line of <c>GitSetup</c>, on the wall clock, and, when that line is a "not delivered" one, stamped at its look,
    /// against the first raise it reports too, dated by the text's ending line (<see cref="ColdHearing.FirstRaiseAt"/>; the
    /// proof round's N4), said late by up to a period when that line has no delivery's calls
    /// (<see cref="ColdHearing.HasDeliveryCalls"/>; the proof round's NF2); and whether this run exercised the fix (a text
    /// whose first line is "not consulted at try 1", ended consulted later), the amendment (a text with a "not delivered" line, ended consulted
    /// later and heard once), both, or neither, said in words: neither is no failure (the registration ended before the
    /// texts were asked, or the texts' first raises were consulted with a delivery's calls all the same). Noted, not judged.
    /// </summary>
    private void NoteTheRace(IReadOnlyList<string> speech, RealApp.ColdRegistration registration, Heard heard, ColdExpectation title, ColdExpectation body, string label)
    {
        // A wall clock cut to whole milliseconds, as the log cuts its stamps, so that a line is placed against it as run.txt
        // shows both.
        static DateTimeOffset Cut(DateTimeOffset wall) => wall.AddTicks(-(wall.Ticks % TimeSpan.TicksPerMillisecond));

        var line = speech.FirstOrDefault(each => each.Contains($"speech: {U.Activities.GitSetup}: ", StringComparison.Ordinal));
        var lineAt = line is null ? null : ColdHearing.TimeOf(line);
        var read = line is null ? null : ColdHearing.ReadSpeechLine(line);
        var kind = line is null ? null : read?.Kind.ToString() ?? "a line in no form of the table";
        string Against(DateTimeOffset at, DateTimeOffset began, string verb)
        {
            var fromEnd = registration.EndedAt is { } ended
                ? string.Create(CultureInfo.InvariantCulture, $" and {ColdHearing.SignedMilliseconds((at - ended).TotalMilliseconds)} from its end ({(at < Cut(ended) ? $"{verb} while the registration ran" : $"{verb} after the registration had ended")})")
                : " (the registration had not ended)";
            return string.Create(CultureInfo.InvariantCulture, $"{ColdHearing.SignedMilliseconds((at - began).TotalMilliseconds)} from the registration's begin{fromEnd}");
        }

        string against;
        if (lineAt is not { } at || registration.BeganAt is not { } began)
        {
            against = "the app's log holds no speech line of it with a time, or the registration has no begin";
        }
        else
        {
            // A "not delivered" first line is stamped at its look, about one period after the partial consult it reports,
            // which wrote no line: the first raise is placed too, dated by the text's ending line (the proof round's N4). An
            // ending line without a delivery's calls may have been written at a look too (a delivery seen after a partial
            // consult, the bound, the cap: the stored raise's line, at the look's time with the raise's milliseconds), and the
            // date is then late by up to a period (the proof round's NF2).
            var late = ColdHearing.StartTexts(speech, U.Activities.GitSetup) is [var ending, ..] && !ColdHearing.HasDeliveryCalls(ending.Calls)
                ? " (late by up to a period: that line may have been written at a look)"
                : string.Empty;
            var firstRaise = read?.Kind == ColdSpeechLineKind.NotDelivered
                ? ColdHearing.FirstRaiseAt(speech, U.Activities.GitSetup) is { } raisedAt
                    ? string.Create(CultureInfo.InvariantCulture, $"; its stamp is the look's, about one period after the partial consult it reports, which wrote no line: that first raise, dated by the text's ending line (its stamp less its milliseconds after the wait began, the wait dated at the end of that raise), at about {raisedAt.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}{late}, {Against(raisedAt, began, "made")}")
                    : "; its stamp is the look's, about one period after the partial consult it reports, which wrote no line; the text's lines do not date that first raise"
                : string.Empty;
            against = string.Create(CultureInfo.InvariantCulture, $"{kind}, logged at {at.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, {Against(at, began, "logged")}{firstRaise} (the log cuts its stamps to whole milliseconds)");
        }

        Note($"{label}: the race: the app's first speech line of {U.Activities.GitSetup}: {against}");

        var texts = ColdHearing.StartTexts(speech, U.Activities.GitSetup);
        var firsts = ColdHearing.FirstLines(speech, U.Activities.GitSetup);
        var fix = 0;
        var amendment = 0;
        for (var index = 0; index < texts.Count; index++)
        {
            var endedLater = texts[index].Outcome == ColdHearing.Consulted && texts[index].Tries > 1;
            var expected = texts[index].Length == title.Words!.Length ? title : texts[index].Length == body.Words!.Length ? body : null;
            var heardOnce = expected is not null && ColdHearing.ChannelEvents(heard.Events, expected).Count == 1;
            fix += endedLater && firsts[index].Kind == ColdSpeechLineKind.KeptAtTry1 ? 1 : 0;
            amendment += endedLater && firsts[index].NotDelivered > 0 && heardOnce ? 1 : 0;
        }

        var atFirstRaise = texts.Count > 0 && texts.All(text => text.Outcome == ColdHearing.Consulted && text.Tries == 1);
        var neither = !atFirstRaise
            ? "not every start text ended consulted at its first raise, and none that ended later is counted: a text counts for the fix with its first line \"not consulted at try 1\", for the amendment with a \"not delivered\" line and heard once; the start texts' notes and problems above say what happened"
            : registration.EndedAt is { } end && lineAt is { } first && first >= Cut(end)
                ? "each start text ended consulted at its first raise: the registration ended before the texts were asked; no failure"
                : "each start text ended consulted at its first raise, although the registration had not ended by the app's first line of them; no failure";
        Note((fix, amendment) switch
        {
            (0, 0) => $"{label}: the race exercised neither the fix nor the amendment in this run: {neither}",
            (> 0, 0) => string.Create(CultureInfo.InvariantCulture, $"{label}: the race exercised the fix in this run: {fix} start text(s) whose first line is \"not consulted at try 1\", ended consulted at a later try"),
            (0, > 0) => string.Create(CultureInfo.InvariantCulture, $"{label}: the race exercised the amendment in this run: {amendment} start text(s) with a \"not delivered\" line, ended consulted at a later try and heard once"),
            _ => string.Create(CultureInfo.InvariantCulture, $"{label}: the race exercised both in this run: the fix, {fix} start text(s) whose first line is \"not consulted at try 1\", ended consulted at a later try; the amendment, {amendment} start text(s) with a \"not delivered\" line, ended consulted at a later try and heard once"),
        });
    }

    // ---- Cold_first_run_unconsulted's wait and end ----

    /// <summary>Whether the app's log holds a "dropped" line of <c>GitSetup</c> of <paramref name="bodyLength"/> characters, the body's (design 15.8.2's table).</summary>
    private static bool BodyDropped(RealApp app, int bodyLength) =>
        ColdHearing.SpeechLines(app.LogLines())
            .Select(ColdHearing.ReadSpeechLine)
            .Any(line => line is { Kind: ColdSpeechLineKind.Dropped } && line.Activity == U.Activities.GitSetup && line.Length == bodyLength);

    /// <summary>
    /// The time stamp of the app's first "dropped" line of <c>GitSetup</c> of <paramref name="bodyLength"/> characters, the
    /// body's (the wall clock of the app's machine, cut to whole milliseconds); null when there is none or the log cannot be
    /// read.
    /// </summary>
    private static DateTimeOffset? BodyDroppedAt(RealApp app, int bodyLength)
    {
        try
        {
            return ColdHearing.SpeechLines(app.LogLines())
                .Select(ColdHearing.ReadSpeechLine)
                .FirstOrDefault(line => line is { Kind: ColdSpeechLineKind.Dropped } && line.Activity == U.Activities.GitSetup && line.Length == bodyLength)?.At;
        }
        catch (IOException)
        {
            return null;
        }
    }

    /// <summary>
    /// <c>Cold_first_run_unconsulted</c>'s end, with no listener to stop (design 15.8.6): the app closed by its window
    /// (<see cref="CloseNoted"/>), the wall clock just before the close noted in the log's format, so that the speech window's
    /// answers are placed before the close or during the harness's own close; its speech lines copied into run.txt after its
    /// exit (<see cref="CopySpeechLines"/>), the speech window's "is destroyed" line among them; <c>GitSetup</c>'s lines counted
    /// (<see cref="LogCounts"/>) and the cost noted (<see cref="NoteTheCost"/>); then, on the whole copy, the backend's line
    /// required (the rule is not passed on a log with no speech line), <see cref="ColdHearing.UnconsultedStartProblems"/>, and
    /// the log rule (D475: no expected word); the verdict written to run.txt as PASS or FAIL, amended for an exit that is not
    /// 0 (<see cref="AmendForTheExit"/>); then asserted, then the exit code.
    /// </summary>
    private void EndUnconsulted(RealApp app, List<string> problems, ColdExpectation title, ColdExpectation body)
    {
        const string what = "the first-run screen's start texts with no client";
        var closeBegan = DateTimeOffset.Now;
        Note($"the close began at {closeBegan.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)}, on the wall clock the app's log's time stamps are on: FlaUI's Window.Close, which searches the window's children for its title bar through UI Automation");
        var code = CloseNoted(app);
        var lines = CopySpeechLines(app);
        if (lines is null)
        {
            Problem(problems, "the app's log could not be read after the close: the start texts cannot be read from it.");
        }
        else
        {
            var speech = ColdHearing.SpeechLines(lines);
            Note(LogCounts(speech, U.Activities.GitSetup));
            NoteTheCost(speech, title.Words!.Length);
            if (!speech.Any(line => line.Contains(ColdHearing.BackendLine, StringComparison.Ordinal)))
            {
                Problem(problems, $"the log rule: the app's speech lines hold no \"{ColdHearing.BackendLine}…\" line (design 15.1.8): no window's backend was logged, so the rules below could pass on a log that is not the speech's.");
            }

            ProblemsOf(problems, ColdHearing.UnconsultedStartProblems(speech, U.Activities.GitSetup, title.Words!.Length, body.Words!.Length, closeBegan));
            foreach (var line in ColdHearing.WordsInLog(lines, _expectedWords))
            {
                Problem(problems, $"the log rule (D475): a speech line of the app's log holds a word the fact expected to hear: {line}");
            }
        }

        List<string> failed = [string.Create(CultureInfo.InvariantCulture, $"LOG ({what}): FAILED, {problems.Count} problem(s), read from the app's log alone after its exit:"), .. problems.Select(problem => "  - " + problem)];
        var verdict = problems.Count == 0 ? string.Empty : string.Join('\n', failed);
        _verdictNoted = true;
        Note(verdict.Length == 0
            ? $"verdict: PASS ({what}): from the app's log alone, the title was not consulted at try 1 and dropped at the wait's limit after its tries, the body dropped with 0 tries, no raise of {U.Activities.GitSetup} consulted, none consulted in part (no \"not delivered\" line), no guard's or bound's Warning, no failure of the speech front, and the speech window answered no WM_GETOBJECT."
            : "verdict: FAIL\n" + verdict);
        AmendForTheExit(code, expectedExit: 0);
        Assert.True(verdict.Length == 0, verdict);
        Assert.True(code == 0, code is { } exit ? string.Create(CultureInfo.InvariantCulture, $"The app exited with code {exit}, not 0.") : "The app could not be closed; run.txt says why.");
    }

    /// <summary>
    /// run.txt's note of what the wait cost with no client (design 15.8.6, 15.8.4): the title's raises (its first and its
    /// tries, the last included, as its "dropped" line counts them), its time in front, and the wall clock from its "not
    /// consulted at try 1" line to its "dropped" line. Noted, not judged.
    /// </summary>
    private void NoteTheCost(IReadOnlyList<string> speech, int titleLength)
    {
        var read = speech.Select(ColdHearing.ReadSpeechLine).OfType<ColdSpeechLine>().Where(line => line.Activity == U.Activities.GitSetup && line.Length == titleLength).ToList();
        var kept = read.FirstOrDefault(line => line.Kind == ColdSpeechLineKind.KeptAtTry1);
        var dropped = read.FirstOrDefault(line => line.Kind == ColdSpeechLineKind.Dropped);
        if (kept is null || dropped is null)
        {
            Note($"the cost with no client: not read, the title's \"not consulted at try 1\" line {(kept is null ? "missing" : "found")} and its \"dropped\" line {(dropped is null ? "missing" : "found")}");
            return;
        }

        var wall = kept.At is { } from && dropped.At is { } to ? string.Create(CultureInfo.InvariantCulture, $"{(to - from).TotalMilliseconds:0} ms") : "not read (a line with no time)";
        Note(string.Create(CultureInfo.InvariantCulture, $"the cost with no client: the title raised {dropped.Tries} times (its first raise and its tries, the last included) in {dropped.Ms} ms in front; {wall} on the wall clock from its \"not consulted at try 1\" line to its \"dropped\" line"));
    }

    // ---- Cold_notice_status's steps ----

    /// <summary>
    /// Enter on Try again (<see cref="KeysOn"/>). The <paramref name="first"/> try: within <c>I.StatusShowsWithin</c> a focus event
    /// onto Try again, its help text the status, and after it one channel (N) <c>InstanceNotice</c>, <c>MostRecent</c>, the
    /// status, listened to <c>U.EventWait</c> past it. A second try: listened to for the whole of <c>I.StatusShowsWithin</c>, no
    /// (N) and no (L) of the status, a focus event onto Try again, which UI Automation's focus rests on after it. Returns whether
    /// the try ended as required.
    /// </summary>
    private bool NoticeTry(RealApp app, RealApp.ColdListener ears, List<string> problems, string label, bool first)
    {
        var before = problems.Count;
        var status = Said(I.StillNoAnswer, U.Activities.InstanceNotice, U.Processings.MostRecent);
        Func<IReadOnlyList<ColdEvent>, bool> done = _ => false;
        if (first)
        {
            done = events => events.Any(item => ColdHearing.IsFocusOnto(item, I.TryAgainId)) && ColdHearing.ChannelEvents(events, status).Count > 0;
        }

        var heard = Step(
            app,
            ears,
            problems,
            label,
            () => KeysOn(app, I.TryAgainId, VirtualKeyShort.RETURN),
            [first ? status : Nothing],
            [I.StillNoAnswer],
            I.StatusShowsWithin,
            done: done);
        var back = heard.Events.LastOrDefault(item => ColdHearing.IsFocusOnto(item, I.TryAgainId));
        if (back is null)
        {
            Problem(problems, $"{label}: no focus event onto {I.TryAgainId} within {Seconds(I.StatusShowsWithin)} s: the focus is not given back to Try again.");
        }
        else if (back.HelpText != I.StillNoAnswer)
        {
            Problem(problems, $"{label}: the focus event onto {I.TryAgainId} has the help text \"{back.HelpText}\", not the status \"{I.StillNoAnswer}\" (D463 (3)).");
        }

        if (first && back is not null)
        {
            FocusedBefore(problems, label, heard.Events, item => ReferenceEquals(item, back), I.TryAgainId, status);
        }

        foreach (var said in heard.Events.Where(item => item.FromApp && item.Kind == ColdEventKind.Notification && item.ActivityId == U.Activities.InstanceNotice && !first))
        {
            Problem(problems, $"{label}: a notification of {U.Activities.InstanceNotice} at a try whose status does not change: {ColdHearing.Brief(said)}.");
        }

        var focused = app.FocusedId();
        if (focused != I.TryAgainId)
        {
            Problem(problems, $"{label}: UI Automation's focused element is {focused ?? "nothing"} after it, not {I.TryAgainId}.");
        }

        return problems.Count == before;
    }

    // ---- Fallback_live_regions' steps ----

    /// <summary>Fallback_live_regions' steps, each in <see cref="ColdRoute.LiveRegions"/>, warm by design.</summary>
    private void FallbackSteps(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, string name, List<string> problems)
    {
        const ColdRoute route = ColdRoute.LiveRegions;

        // Warm by design: the status text read on purpose, its live setting Polite without the backend.
        var status = app.Find(U.OperationStatusId);
        Note($"{U.OperationStatusId} found in the window on purpose: {Describe(status)}");
        ReadLiveSetting(app, status, U.OperationStatusId, "Polite", problems);

        // The fetch: the start and the result by the status text's live region.
        var start = Live(U.FetchRunning, U.OperationStatusId);
        var result = Live(U.FetchedAll, U.OperationStatusId);
        var key = ears.Now;
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_F);
        var line = WaitForFetchEnd(app, AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title), 1, LoadTimeout, "the fetch");
        var endSeen = ears.Now;
        Note($"the fetch: its end in the log: {line}");
        var fetch = Listen(app, ears, key, AllHeard(route, start, result), U.EventWait, endSeen);
        NoteStep(problems, "the fetch", fetch, [start, result], [], route);
        Judge(problems, "the fetch, the start", fetch.Events, start, [], route);
        Judge(problems, "the fetch, the result", fetch.Events, result, [], route);
        Order(problems, "the fetch", fetch.Events, start, result, route);

        // The search: Ctrl+F, alpha, Enter (Alpha two), noted; the row's cursor then read on purpose.
        Step(app, ears, problems, "Ctrl+F", () =>
        {
            Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F);
            app.WaitFor(() => app.FocusedId() == U.SearchBoxId, $"UI Automation's focused element {U.SearchBoxId} after Ctrl+F", StepTimeout);
        }, [Nothing], rows, TimeSpan.Zero, route: route);
        var typedKey = ears.Now;
        TypeKeys(app, U.Alpha);
        NoteStep(problems, $"\"{U.Alpha}\" typed", Listen(app, ears, typedKey, _ => false, TimeSpan.Zero), [Nothing], rows, route);
        var enterKey = ears.Now;
        KeysOn(app, U.SearchBoxId, VirtualKeyShort.RETURN);
        AutomationElement? child = null;

        // Warm by design: the graph's first child read until it is the match's row.
        app.WaitFor(
            () => app.Find(U.GraphRowsId).FindFirstChild() is { } first && (child = first).Name == U.AlphaTwo.Name,
            $"{U.GraphRowsId}' first child to be \"{U.AlphaTwo.Subject}\" after Enter",
            SearchWait);
        NoteStep(problems, "Enter (noted, not judged: the row's cursor is read only after it)", Listen(app, ears, enterKey, _ => false, TimeSpan.Zero), [Nothing], rows, route);
        Note($"{U.GraphRowsId}' first child read on purpose: {Describe(child!)}");
        ReadLiveSetting(app, child!, $"{U.GraphRowsId}' first child", "Polite", problems);

        // F3: the row by its live region; no focus event onto the row (the one-channel rule's rule 3).
        Step(app, ears, problems, "F3", () => KeysOn(app, U.SearchBoxId, VirtualKeyShort.F3), [Live(U.AlphaOne.Name, U.SelectedRowId)], rows, U.EventWait, route: route);

        // Esc: the focus back in the graph, on the row; Down: the next row by its focus event alone.
        Step(app, ears, problems, "Esc", () => Keys(app, VirtualKeyShort.ESCAPE), [Row(U.AlphaOne.Name)], rows, U.EventWait, route: route);
        var down = Step(app, ears, problems, "Down", () => Keys(app, VirtualKeyShort.DOWN), [Row(ColdHearing.AddCoreWords)], rows, U.EventWait, route: route);
        foreach (var live in down.Events.Where(item => item.FromApp && item.Kind == ColdEventKind.LiveRegion))
        {
            Problem(problems, $"Down: a live region's event from the app, where a move with the focus in the graph is a focus change alone on every platform (design 15.0), although the cursor is warm and Polite: {ColdHearing.Brief(live)}.");
        }
    }

    // ---- The steps the facts share ----

    /// <summary>
    /// One step: <paramref name="send"/> (its key, and any wait that belongs to the key), then its events listened to until
    /// <paramref name="done"/> holds (by default: every expectation's channel heard; for none with words: never), at most
    /// <paramref name="limit"/> from the key (or from <paramref name="limitFrom"/>'s time), then <c>U.EventWait</c> past each
    /// notification expected, at least a quiet half second; noted; and judged one channel per expectation
    /// (<see cref="ColdHearing.OneChannelProblems"/>), each with <paramref name="otherWords"/> but the other expectations'
    /// words, and, with the backend, no notification of the app's but the expected ones (<see cref="OthersSaid"/>).
    /// </summary>
    private Heard Step(RealApp app, RealApp.ColdListener ears, List<string> problems, string label, Action send, IReadOnlyList<ColdExpectation> expected, IReadOnlyCollection<string> otherWords, TimeSpan limit, ColdRoute route = ColdRoute.Backend, Func<IReadOnlyList<ColdEvent>, bool>? done = null, Func<TimeSpan>? limitFrom = null)
    {
        var key = ears.Now;
        send();
        var withWords = expected.Where(item => item.Words is not null).ToArray();
        var heard = Listen(
            app,
            ears,
            key,
            done ?? (withWords.Length > 0 ? AllHeard(route, withWords) : _ => false),
            limit,
            limitFrom?.Invoke(),
            PastNotifications(withWords));
        NoteStep(problems, label, heard, expected, otherWords, route);
        foreach (var expectation in expected)
        {
            var others = otherWords.Where(words => !withWords.Any(item => !ReferenceEquals(item, expectation) && string.Equals(item.Words, words, StringComparison.Ordinal))).ToList();
            Judge(problems, label, heard.Events, expectation, others, route);
        }

        if (route == ColdRoute.Backend)
        {
            OthersSaid(problems, label, heard.Events, expected, otherWords);
        }

        return heard;
    }

    /// <summary>
    /// With the backend, once per step: no notification from the app with words none of the step's expectations' and none of
    /// <paramref name="otherWords"/> (<see cref="ColdHearing.UnexpectedNotificationProblems"/>; those words are the
    /// one-channel rule's), each problem written to run.txt.
    /// </summary>
    private void OthersSaid(List<string> problems, string label, IReadOnlyList<ColdEvent> events, IReadOnlyList<ColdExpectation> expected, IReadOnlyCollection<string> otherWords) =>
        ProblemsOf(problems, ColdHearing.UnexpectedNotificationProblems(label, events, [.. expected.Select(item => item.Words).OfType<string>()], otherWords));

    /// <summary>
    /// Looks at what the listener's reader has read every <see cref="DrainInterval"/> until <paramref name="done"/> holds for
    /// the step's events, or until <paramref name="limit"/> has passed since <paramref name="limitFrom"/> (the key's time when
    /// not given); then listens on until <paramref name="holdUntil"/>'s time, at least a quiet half second more. The step's
    /// events are the listener's from the end of the step before (<see cref="_ledger"/>) to now, read in order. Fails the
    /// method when the app exits while it waits.
    /// </summary>
    private Heard Listen(RealApp app, RealApp.ColdListener ears, TimeSpan key, Func<IReadOnlyList<ColdEvent>, bool> done, TimeSpan limit, TimeSpan? limitFrom = null, Func<IReadOnlyList<ColdEvent>, TimeSpan?>? holdUntil = null)
    {
        var from = limitFrom ?? key;
        TimeSpan? metAfter = null;
        IReadOnlyList<ColdEvent> events;
        while (true)
        {
            events = Pending(ears);
            if (done(events))
            {
                metAfter = ears.Now - key;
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

        var until = ears.Now + Quiet;
        if (holdUntil?.Invoke(events) is { } hold && hold > until)
        {
            until = hold;
        }

        while (ears.Now < until)
        {
            Thread.Sleep(DrainInterval);
        }

        // What came before the step's end and is not read yet is missing from the step; what was read after the step was
        // taken is the next step's.
        // The reader caught up to the end first, and the count after the taking kept only when larger, so that an event read
        // between the taking and the count is in one of the two (RealApp.ColdListener.CatchUpBefore).
        var end = ears.Now;
        var caughtUp = ears.CatchUpBefore(end);
        var taken = TakeHeard(ears);
        return new Heard(taken, key, metAfter, Math.Max(caughtUp, ears.UnreadBefore(end)));
    }

    /// <summary>The events the listener read after the last step's: <see cref="_ledger"/> onwards, without taking them.</summary>
    private IReadOnlyList<ColdEvent> Pending(RealApp.ColdListener ears)
    {
        var all = ears.Drain();
        return all.Count > _ledger ? [.. all.Skip(_ledger)] : [];
    }

    /// <summary>The events the listener read after the last step's, taken: the next step's begin after them.</summary>
    private IReadOnlyList<ColdEvent> TakeHeard(RealApp.ColdListener ears)
    {
        var all = ears.Drain();
        List<ColdEvent> taken = all.Count > _ledger ? [.. all.Skip(_ledger)] : [];
        _ledger = all.Count;
        return taken;
    }

    /// <summary>The listener's events from place <paramref name="start"/> to place <paramref name="end"/> (taken by steps), in order.</summary>
    private static List<ColdEvent> Slice(RealApp.ColdListener ears, int start, int end) => [.. ears.Drain().Take(end).Skip(start)];

    /// <summary>Whether every expectation's channel is among the events (<see cref="ColdHearing.ChannelEvents"/>).</summary>
    private static Func<IReadOnlyList<ColdEvent>, bool> AllHeard(ColdRoute route, params ColdExpectation[] expectations) =>
        events => expectations.All(expected => ColdHearing.ChannelEvents(events, expected, route).Count > 0);

    /// <summary>
    /// <c>U.EventWait</c> past the last notification of the expectations (none when no notification is expected or none came):
    /// a focus event of the app's within that time cuts it (the one-channel rule), so the step listens that long past it.
    /// </summary>
    private static Func<IReadOnlyList<ColdEvent>, TimeSpan?> PastNotifications(params ColdExpectation[] expectations) => events =>
    {
        TimeSpan? last = null;
        foreach (var expected in expectations.Where(item => item.Kind == ColdHeard.Notification && item.Words is not null))
        {
            foreach (var heard in ColdHearing.ChannelEvents(events, expected))
            {
                last = last is { } before && before >= heard.At ? before : heard.At;
            }
        }

        return last + U.EventWait;
    };

    /// <summary>The one-channel rule over a step's events, each problem written to run.txt; the expectation's words and activity kept for the log rule.</summary>
    private void Judge(List<string> problems, string label, IReadOnlyList<ColdEvent> events, ColdExpectation expected, IReadOnlyCollection<string> otherWords, ColdRoute route = ColdRoute.Backend)
    {
        Remember(expected);
        ProblemsOf(problems, ColdHearing.OneChannelProblems(label, events, expected, otherWords, route));
    }

    /// <summary>
    /// After a step whose expectation is an (F): UI Automation's focused element is <c>GraphSelectedRow</c>, of the (F)'s runtime
    /// id (design 15.4.4 fact 1). Returns the one (F), or null when the step had not exactly one (the rule has said why).
    /// </summary>
    private ColdEvent? FocusIsTheRow(RealApp app, List<string> problems, string label, Heard heard, ColdExpectation expected)
    {
        var channel = ColdHearing.ChannelEvents(heard.Events, expected);
        if (channel.Count != 1)
        {
            return null;
        }

        FocusIsOn(app, problems, label, channel[0]);
        return channel[0];
    }

    /// <summary>
    /// UI Automation's focused element, read cold, is <c>GraphSelectedRow</c> of <paramref name="focus"/>'s runtime id. A look
    /// whose read failed in UI Automation (<see cref="RealApp.NotReadable"/>) is taken as "not yet" and made again, at most
    /// for a second (D473's rule for a look); a look that read is judged at once, and the last look is judged.
    /// </summary>
    private void FocusIsOn(RealApp app, List<string> problems, string label, ColdEvent focus)
    {
        var (id, runtime) = app.FocusedIdAndRuntimeId();
        var looked = Stopwatch.StartNew();
        while ((id == RealApp.NotReadable || runtime == RealApp.NotReadable) && looked.Elapsed < TimeSpan.FromSeconds(1))
        {
            Thread.Sleep(DrainInterval);
            (id, runtime) = app.FocusedIdAndRuntimeId();
        }

        Note($"{label}: UI Automation's focused element {id ?? "none"} of runtime id {runtime ?? "none"}; the (F) \"{focus.Name}\" from runtime id {focus.RuntimeId}");
        if (id != U.SelectedRowId || runtime != focus.RuntimeId)
        {
            Problem(problems, $"{label}: UI Automation's focused element is {id ?? "nothing"} of runtime id {runtime ?? "none"}, not {U.SelectedRowId} of the focus event's runtime id {focus.RuntimeId}.");
        }
    }

    /// <summary>A problem for each focus event from the app onto <c>GraphRows</c>: while the graph has a row the focus rests on the row, never on the list (R1, D481).</summary>
    private void NoFocusOntoTheList(List<string> problems, string label, IEnumerable<ColdEvent> events)
    {
        foreach (var onto in events.Where(item => ColdHearing.IsFocusOnto(item, U.GraphRowsId)))
        {
            Problem(problems, $"{label}: a focus event onto {U.GraphRowsId} itself ({ColdHearing.Brief(onto)}): while the graph has a row the focus rests on the row's list item, and a screen reader on the list hears \"No item in view\".");
        }
    }

    /// <summary>
    /// A focus event that <paramref name="onto"/> takes came in the step, before the one (N) of <paramref name="said"/> (its
    /// time and the (N)'s noted): what Narrator speaks of the focus first, the text after it (design 15.3.3: a turn's text is
    /// said at Background, after the turn's focus moves). The order is the arrival order at this client, by the handlers'
    /// clock, which is the order a screen reader is told them in.
    /// </summary>
    private void FocusedBefore(List<string> problems, string label, IReadOnlyList<ColdEvent> events, Func<ColdEvent, bool> onto, string what, ColdExpectation said)
    {
        var focus = events.LastOrDefault(item => onto(item) && item.Kind == ColdEventKind.Focus);
        var notification = ColdHearing.ChannelEvents(events, said) is [var one] ? one : null;
        if (focus is null)
        {
            Problem(problems, $"{label}: no focus event onto {what} came in the step.");
            return;
        }

        if (notification is null)
        {
            return;
        }

        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: the focus event onto {what} came {(notification.At - focus.At).TotalMilliseconds:0} ms before the notification \"{notification.DisplayString}\""));
        if (focus.At > notification.At)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: the focus event onto {what} came {(focus.At - notification.At).TotalMilliseconds:0} ms after the notification \"{notification.DisplayString}\", not before it."));
        }
    }

    /// <summary>The one event of <paramref name="first"/>'s channel came before the one of <paramref name="second"/>'s (when each came once).</summary>
    private void Order(List<string> problems, string label, IReadOnlyList<ColdEvent> events, ColdExpectation first, ColdExpectation second, ColdRoute route = ColdRoute.Backend)
    {
        if (ColdHearing.ChannelEvents(events, first, route) is [var one] && ColdHearing.ChannelEvents(events, second, route) is [var two] && two.At < one.At)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: \"{second.Words}\" came {(one.At - two.At).TotalMilliseconds:0} ms before \"{first.Words}\", not after it."));
        }
    }

    /// <summary>A step that moves the row with the focus in the graph: one (F) with <paramref name="words"/>, selected unless the entry row.</summary>
    private static ColdExpectation Row(string words, bool selected = true) => new(words, ColdHeard.Focus, Selected: selected);

    /// <summary>A text that takes no focus, on Windows with the backend: one (N) with its activity and processing (design 15.1.4).</summary>
    private static ColdExpectation Said(string words, string activity, string processing) => new(words, ColdHeard.Notification, activity, processing);

    /// <summary>A text that takes no focus, without the backend: one (L) from <paramref name="sender"/>.</summary>
    private static ColdExpectation Live(string words, string sender) => new(words, ColdHeard.LiveRegion, SenderId: sender);

    /// <summary>Keeps an expectation's words and activity for the log rule and run.txt's log counts.</summary>
    private void Remember(ColdExpectation expected)
    {
        if (expected.Words is { } words)
        {
            _expectedWords.Add(words);
        }

        if (expected.ActivityId is { } activity && !_expectedActivities.Contains(activity))
        {
            _expectedActivities.Add(activity);
        }
    }

    /// <summary>Keeps words for the log rule.</summary>
    private void Remember(IEnumerable<string> words)
    {
        foreach (var each in words)
        {
            _expectedWords.Add(each);
        }
    }

    /// <summary>
    /// A control's read of an element found on purpose: its live setting read raw (<see cref="RealApp.LiveSettingOf"/>) and
    /// noted; a problem when it is not <paramref name="expected"/> (Off where the window announces, Polite without the backend).
    /// </summary>
    private void ReadLiveSetting(RealApp app, AutomationElement element, string what, string expected, List<string> problems)
    {
        var live = app.LiveSettingOf(element);
        Note($"{what}'s live setting, read raw on purpose: {live}");
        if (live != expected)
        {
            Problem(problems, $"{what}'s live setting reads {live}, not {expected}{(expected == "Off" ? ": with the app's backend an announced element's live region is Off, or a client that reached it hears it twice" : ": without the backend the app's live regions are Polite, as on macOS and Linux")}.");
        }
    }

    /// <summary>
    /// A control's read, made on purpose after a cold part: <c>GraphRows</c> found in the window (a search below the window)
    /// and its first child read (D455's read), which makes the row's node; both noted in run.txt. An element not found throws,
    /// which stops the control (<see cref="RunControl"/>).
    /// </summary>
    private AutomationElement WarmTheRow(RealApp app)
    {
        var graph = app.Find(U.GraphRowsId);
        var child = RealApp.ReadOr<AutomationElement?>(() => graph.FindFirstChild(), null)
            ?? throw new InvalidOperationException($"{U.GraphRowsId} gives no first child to read on purpose.");
        Note($"control: {U.GraphRowsId} found in the window and its first child read on purpose: {Describe(child)}");
        return child;
    }

    // ---- What a fact begins and ends with ----

    /// <summary>
    /// A fact's start: its method noted (the result notes its end when disposed), Windows 10 1709 or later required (fails, not
    /// skips: design 15.4.3), no warm UI Automation client running, Windows' high contrast off.
    /// </summary>
    private LaunchNotes Begin(string method)
    {
        var notes = NoteLaunch(method);
        try
        {
            if (!fixture.QueuedProblemsNoted)
            {
                fixture.QueuedProblemsNoted = true;
                var queued = RealApp.Problems.ToArray();
                Note(string.Create(CultureInfo.InvariantCulture, $"when the class began, {queued.Length} problem(s) of the classes that ran before it in this test process were queued (RealApp.Problems, never drained): the run's PROBLEM lines at its end hold them first{(queued.Length == 0 ? string.Empty : $"; the last of them: {queued[^1]}")}"));
            }

            var version = Environment.OSVersion.Version;
            var problem = ColdHearing.WindowsProblem(version);
            Note($"Windows {version}: {problem ?? "raises UI Automation's notifications (10.0.16299 or later)"}");
            if (problem is not null)
            {
                throw new XunitException($"The cold listener fails, not skips: {problem}");
            }

            AssertNoWarmClient("before the start");
            AssertDesktopReady();
            return notes;
        }
        catch (Exception ex)
        {
            NoteStopped(ex);
            notes.Dispose();
            throw;
        }
    }

    /// <summary>A fact that stopped before its verdict writes one: FAIL, where and why it stopped.</summary>
    private void NoteStopped(Exception exception)
    {
        if (_verdictNoted)
        {
            return;
        }

        _verdictNoted = true;
        Note($"verdict: FAIL: the fact stopped before its verdict could be made: {Brief(exception)}");
    }

    /// <summary>
    /// A fact's end: the log rule's checks (<see cref="LogRule"/>: the backend's line, each expected activity's lines counted,
    /// no expected word) added to the cold part's problems before the verdict; the verdict built
    /// (<see cref="ColdHearing.Verdict"/>) and written to run.txt as PASS or FAIL; the listener stopped; the app closed by its
    /// window (or by <paramref name="close"/>), after the verdict, so that a close that fails cannot lose it; then the app's
    /// speech lines copied into run.txt after its exit, the speech windows' "is destroyed" lines among them, and the log rule
    /// applied again to the whole copy (design 15.8.6): a word found there, a failure of the speech front not named before
    /// the verdict (<see cref="LogRuleAfterTheExit"/>), and a close that failed or an exit code other than
    /// <paramref name="expectedExit"/> (<see cref="AmendForTheExit"/>), write "verdict amended: FAIL" to run.txt before the
    /// asserts, so that run.txt never says PASS for a fact that fails; then the verdict asserted, then the log rule after the
    /// exit, then the exit code.
    /// </summary>
    private void EndFact(RealApp app, RealApp.ColdListener ears, string what, List<string> cold, List<string> control, ControlOutcome outcome, ColdVerdictKind kind = ColdVerdictKind.Cold, int expectedExit = 0, Func<int?>? close = null, ColdRoute route = ColdRoute.Backend)
    {
        AfterTheLastStep(ears, kind is not (ColdVerdictKind.WarmWithoutControl or ColdVerdictKind.ColdWithoutControl) && outcome.NotRun is null ? control : cold, route);
        LogRule(app, cold, route);
        var verdict = ColdHearing.Verdict(what, cold, control, outcome.Held, outcome.NotRun, kind);
        ears.Dispose();
        foreach (var failure in ears.RemovalFailures)
        {
            Note($"the listener's handler could not be removed: {failure}");
        }

        _verdictNoted = true;
        Note(verdict.Length == 0
            ? kind switch
            {
                ColdVerdictKind.WarmWithoutControl => $"verdict: PASS ({what}): every step was heard on exactly one channel, its steps warm by design; no control of its own: {outcome.Held}",
                ColdVerdictKind.ColdWithoutControl => $"verdict: PASS ({what}): every step was heard on exactly one channel, as a screen reader that never reads below what it is handed would hear it; no control of its own: {outcome.Held}",
                ColdVerdictKind.WarmStepsWithControl => $"verdict: PASS ({what}): every step was heard on exactly one channel, its steps not cold by design, and the control held: {outcome.Held}",
                _ => $"verdict: PASS ({what}): every step was heard on exactly one channel, as a screen reader that never reads below what it is handed would hear it, and the control held: {outcome.Held}",
            }
            : "verdict: FAIL\n" + verdict);
        var code = close is null ? CloseNoted(app) : close();
        var amended = LogRuleAfterTheExit(app);
        AmendForTheExit(code, expectedExit);
        Assert.True(verdict.Length == 0, verdict);
        Assert.True(amended.Count == 0, $"The log rule after the exit (D475; design 15.8.6): {string.Join(" | ", amended)}");
        Assert.True(code == expectedExit, code is { } exit ? string.Create(CultureInfo.InvariantCulture, $"The app exited with code {exit}, not {expectedExit}.") : "The app could not be closed; run.txt says why.");
    }

    /// <summary>
    /// After the close (design 15.8.6): the app's speech lines copied into run.txt, every one, under "the app's speech lines
    /// after its exit ({n}):", or, when the app has not exited, "the app has not exited; its speech lines as they are now:"
    /// (<see cref="CopySpeechLines"/>); then the log rule (D475) applied again to the whole copy: no expected word, and no
    /// failure of the speech front but those named before the verdict (<see cref="ColdHearing.FrontFailuresAfterTheVerdict"/>:
    /// the hook's removal and the leave of the raiser's FrontGained are written at the backend's Dispose, which the window's
    /// close makes; the proof round's M2). Each line found with an expected word, each such failure, or the log unread,
    /// writes "verdict amended: FAIL (the log rule after the exit): …" to run.txt, and is returned for the fact to assert.
    /// </summary>
    private List<string> LogRuleAfterTheExit(RealApp app)
    {
        var lines = CopySpeechLines(app);
        List<string> amended = lines is null
            ? ["the app's log could not be read after the close, so the rule could not be applied to the whole copy"]
            : [.. ColdHearing.WordsInLog(lines, _expectedWords), .. ColdHearing.FrontFailuresAfterTheVerdict(ColdHearing.SpeechLines(lines), _frontFailuresBeforeTheVerdict)];
        foreach (var line in amended)
        {
            Note($"verdict amended: FAIL (the log rule after the exit): {line}");
        }

        return amended;
    }

    /// <summary>
    /// After the verdict and the close: a close that failed, or an exit code other than <paramref name="expectedExit"/>, writes
    /// "verdict amended: FAIL (the exit): …" to run.txt before the fact asserts the code, so that run.txt never says PASS for a
    /// fact that fails on its exit.
    /// </summary>
    private void AmendForTheExit(int? code, int expectedExit)
    {
        if (code == expectedExit)
        {
            return;
        }

        Note(code is { } exit
            ? string.Create(CultureInfo.InvariantCulture, $"verdict amended: FAIL (the exit): the app exited with code {exit}, not {expectedExit}")
            : "verdict amended: FAIL (the exit): the app could not be closed (the close's note above says why)");
    }

    /// <summary>
    /// The app's speech lines copied into run.txt, every one, each indented: "the app's speech lines after its exit ({n}):"
    /// when the app has exited, else "the app has not exited; its speech lines as they are now:". Returns the log's lines, or
    /// null, noted with why, when the log cannot be read.
    /// </summary>
    private IReadOnlyList<string>? CopySpeechLines(RealApp app)
    {
        bool exited;
        try
        {
            exited = app.HasExited;
        }
        catch (Exception ex) when (RealApp.IsReadFailure(ex))
        {
            exited = false;
        }

        IReadOnlyList<string> lines;
        try
        {
            lines = app.LogLines();
        }
        catch (IOException ex)
        {
            Note($"the app's log could not be read {(exited ? "after its exit" : "as it is now")}: {ex.Message}");
            return null;
        }

        var speech = ColdHearing.SpeechLines(lines);
        Note(exited
            ? string.Create(CultureInfo.InvariantCulture, $"the app's speech lines after its exit ({speech.Count}):")
            : "the app has not exited; its speech lines as they are now:");
        foreach (var line in speech)
        {
            Note("  " + line);
        }

        return lines;
    }

    /// <summary>
    /// The events that came after the last step was taken, read before the listener stops (its catch-up, at most a second):
    /// noted, and judged, since nothing follows the last step: each focus event from the app onto <c>GraphSelectedRow</c>, each
    /// notification from the app, and with the backend each live region's event from the app
    /// (<see cref="ColdHearing.HeardAfterTheLastStep"/>), is a problem of the part that ran last (<paramref name="problems"/>);
    /// so is an event that came before and that the reader could not read by then, for the last step's events cannot be
    /// vouched for. Without the backend a late (L) is noted, not judged: other polite live regions of the app may speak there.
    /// </summary>
    private void AfterTheLastStep(RealApp.ColdListener ears, List<string> problems, ColdRoute route)
    {
        // As Listen: the reader caught up to the end first, and the count after the taking kept only when larger.
        var end = ears.Now;
        var caughtUp = ears.CatchUpBefore(end);
        var after = TakeHeard(ears);
        NoteEvents("after the last step, until the listener stops (times from the listener's start)", after, TimeSpan.Zero, []);
        var unread = Math.Max(caughtUp, ears.UnreadBefore(end));
        if (unread > 0)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"after the last step: {unread} event(s) had come that the listener's reader had not read within its catch-up (a second) when the fact ended (a sender that does not answer, or the reader's backlog; see the event lines' read-at times): the last step's events cannot be vouched for."));
        }

        var late = ColdHearing.HeardAfterTheLastStep(after, route);
        if (late.Count > 0)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"after the last step: {late.Count} event(s) from the app that a screen reader would hear came after every step had been listened to its end: {string.Join("; ", late.Select(ColdHearing.Brief))}."));
        }
    }

    /// <summary>
    /// The log rule (D475, D477; design 15.1.8, 15.4.3, 15.8.6), before the verdict, on the app's log as it is then: for each
    /// activity the fact expected a notification of, its lines counted (<see cref="LogCounts"/>: an (N) missing beside a
    /// "raised" line was raised and not delivered; one missing beside a "not raised" or "held" line met the foreground rule;
    /// one beside "kept at try 1" and "dropped" met no client); and a problem for each speech line that holds a word the fact
    /// expected. With the backend the speech lines must hold 15.1.8's line that the window's backend was made
    /// (<see cref="ColdHearing.BackendLine"/>), so that the rule is not passed on a log that holds no speech line. Each failure
    /// of the speech front (<see cref="ColdHearing.FrontFailureProblems"/>; D487) is a problem, and so is the bound's Warning
    /// (D488) in a fact that judged no start text (one that did names it among its start texts' problems). The lines
    /// themselves are copied into run.txt after the app's exit (<see cref="LogRuleAfterTheExit"/>), where the word rule is
    /// applied again to the whole copy, and so is the front's, for the failures logged since.
    /// </summary>
    private void LogRule(RealApp app, List<string> problems, ColdRoute route)
    {
        IReadOnlyList<string> lines;
        try
        {
            lines = app.LogLines();
        }
        catch (IOException ex)
        {
            Problem(problems, $"the log rule: the app's log could not be read: {ex.Message}");
            return;
        }

        var speech = ColdHearing.SpeechLines(lines);
        Note(string.Create(CultureInfo.InvariantCulture, $"the log rule, before the verdict: {speech.Count} speech line(s) in the app's log so far (every one copied below after the app's exit)"));
        if (route == ColdRoute.Backend && !speech.Any(line => line.Contains(ColdHearing.BackendLine, StringComparison.Ordinal)))
        {
            Problem(problems, $"the log rule: the app's speech lines hold no \"{ColdHearing.BackendLine}…\" line (design 15.1.8): no window's backend was logged, so the rule below could pass on a log that is not the speech's.");
        }

        // The speech front's failures (D487) and, where the fact judged no start text, the bound's Warning (D488): problems
        // wherever a fact reads its speech lines. Those named here are kept, so that the log rule after the exit names only
        // the ones logged since (the backend's Dispose at the window's close writes two of them).
        _frontFailuresBeforeTheVerdict = ColdHearing.FrontFailureProblems(speech);
        ProblemsOf(problems, _frontFailuresBeforeTheVerdict);
        if (!_startTextsJudged)
        {
            foreach (var bound in speech.Select(ColdHearing.ReadSpeechLine).OfType<ColdSpeechLine>().Where(line => line.Kind == ColdSpeechLineKind.Bound))
            {
                Problem(problems, string.Create(CultureInfo.InvariantCulture, $"the log rule: the bound's Warning, logged at {(bound.At is { } at ? at.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture) : "no time")}: the speech window was not contacted after {bound.Count} consulted raises, and a start text ends at its consulted raise from then on, heard or not (design 15.10.2)."));
            }
        }

        foreach (var activity in _expectedActivities)
        {
            Note(LogCounts(speech, activity));
        }

        foreach (var line in ColdHearing.WordsInLog(lines, _expectedWords))
        {
            Problem(problems, $"the log rule (D475): a speech line of the app's log holds a word the fact expected to hear: {line}");
        }
    }

    /// <summary>
    /// run.txt's count of <paramref name="activity"/>'s speech lines (design 15.8.6), each read by its fixed words
    /// (<see cref="ColdHearing.ReadSpeechLine"/>): raised, the lines that end an entry by a raise, one per text, split into
    /// consulted and not consulted; consulted after a wait; kept at try 1; not delivered (D488: a look after a partial consult
    /// that found no delivery, the text raised again); dropped; withdrawn; not raised (the window not in front); held for the
    /// front; and the activity's lines in no form of design 15.8.2's table (a refusal, a failure, a close during the raise, or
    /// a line the app writes otherwise than the table).
    /// </summary>
    private static string LogCounts(IReadOnlyList<string> speech, string activity)
    {
        var read = speech.Select(ColdHearing.ReadSpeechLine).OfType<ColdSpeechLine>().Where(line => line.Activity == activity).ToList();
        int Count(params ColdSpeechLineKind[] kinds) => read.Count(line => kinds.Contains(line.Kind));
        var consulted = Count(ColdSpeechLineKind.RaisedConsulted, ColdSpeechLineKind.RaisedConsultedAfterWait);
        var notConsulted = Count(ColdSpeechLineKind.RaisedNotConsulted);
        var others = speech.Count(line => line.Contains($"speech: {activity}: ", StringComparison.Ordinal) && ColdHearing.ReadSpeechLine(line) is null);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"the log on {activity}: {consulted + notConsulted} raised ({consulted} consulted, {notConsulted} not consulted), {Count(ColdSpeechLineKind.RaisedConsultedAfterWait)} consulted after a wait, {Count(ColdSpeechLineKind.KeptAtTry1)} kept at try 1, {Count(ColdSpeechLineKind.NotDelivered)} not delivered, {Count(ColdSpeechLineKind.Dropped)} dropped, {Count(ColdSpeechLineKind.Withdrawn)} withdrawn, {Count(ColdSpeechLineKind.NotRaised)} not raised (the window not in front), {Count(ColdSpeechLineKind.Held)} held for the front, {others} other line(s) of it");
    }

    /// <summary>
    /// A control (design 15.4.5), run unless <paramref name="notRun"/> gives a reason, or the app has exited, or its window is
    /// not in front (no key would reach it); an exception that stops it (<see cref="Stops"/>, the element not found among them)
    /// is a problem of the control, written to run.txt. Returns its held line and, when it was not run, why.
    /// </summary>
    private ControlOutcome RunControl(RealApp app, List<string> control, string? notRun, Func<string> run)
    {
        var reason = notRun
            ?? (app.HasExited ? "the app has exited" : null)
            ?? (app.ForegroundIsThis ? null : "the app's window is not the foreground window, so no key is sent");
        if (reason is not null)
        {
            Note($"control: not run: {reason}");
            return new ControlOutcome(string.Empty, reason);
        }

        try
        {
            return new ControlOutcome(run(), null);
        }
        catch (Exception ex) when (Stops(ex))
        {
            Note($"control stopped by {ex}");
            Problem(control, $"the control stopped before its end: {Brief(ex)}");
            return new ControlOutcome(string.Empty, null);
        }
    }

    /// <summary>
    /// Runs a part of a fact and returns whether it ran to its end. A part stopped by an exception a key or a wait gives
    /// (<see cref="Stops"/>) adds a problem saying where it stopped, written to run.txt with the whole exception, so that the
    /// fact goes on to its control and its verdict.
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

    /// <summary>Whether <paramref name="exception"/> is one a key, a wait or a read gives, which ends a part, not the fact: an assertion's or the class's own (<see cref="XunitException"/>), or a failed read through UI Automation (<see cref="RealApp.IsReadFailure"/>, a time-out, the app's exit and a refused key among them).</summary>
    private static bool Stops(Exception exception) => exception is XunitException || RealApp.IsReadFailure(exception);

    /// <summary>An exception in one line for a problem: its type and the first line of its message.</summary>
    private static string Brief(Exception exception) => $"{exception.GetType().Name}: {exception.Message.Split('\n')[0].TrimEnd('\r')}";

    /// <summary>Seconds in run.txt's words.</summary>
    private static string Seconds(TimeSpan time) => time.TotalSeconds.ToString("0.#", CultureInfo.InvariantCulture);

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

    // ---- run.txt ----

    /// <summary>
    /// run.txt's lines of one step: what it expected, every event it took in words (<see cref="ColdHearing.Describe"/>, the
    /// time after its key), each marked COUNTED when a screen reader speaks it with the step's words or its other words, the
    /// count of the counted ones by kind, and, as a problem, the events that came before the step's end and that the reader had
    /// not read within its catch-up when the step was taken (<see cref="RealApp.ColdListener.CatchUpBefore"/>): they may be
    /// missing from the step, which cannot be vouched for (they are judged in the next step, or after the last one).
    /// <paramref name="mark"/> names what the step's times are measured from: its key, or, for a step with no key, what
    /// stands for it (<c>Cold_first_run_registering</c>: the listener's start; the proof round's N4).
    /// </summary>
    private void NoteStep(List<string> problems, string label, Heard heard, IReadOnlyList<ColdExpectation> expected, IReadOnlyCollection<string> otherWords, ColdRoute route = ColdRoute.Backend, string mark = "the key")
    {
        var met = heard.MetAfter is { } after
            ? string.Create(CultureInfo.InvariantCulture, $"; the wait saw what it waited for {after.TotalMilliseconds:0} ms after {mark} (each event's own time is its +N ms)")
            : string.Empty;
        var words = new HashSet<string>(otherWords, StringComparer.Ordinal);
        foreach (var expectation in expected)
        {
            if (expectation.Words is { } each)
            {
                words.Add(each);
            }
        }

        var wanted = expected.Count == 0
            ? "what the rules of keys in one input below require"
            : string.Join("; ", expected.Select(expectation => expectation.Words is null
                ? route == ColdRoute.Backend
                    ? "no event a screen reader speaks with the step's words, no focus event onto the row, and no live region's event"
                    : "no event a screen reader speaks with the step's words, no focus event onto the row, and no notification"
                : $"exactly one {ColdHearing.ExpectedInWords(expectation, route)}"));
        Note(string.Create(CultureInfo.InvariantCulture, $"{label}: expected {wanted}; {heard.Events.Count} event(s){met}"));
        NoteEvents(label, heard.Events, heard.Key, words);
        if (heard.Unread > 0)
        {
            Problem(problems, string.Create(CultureInfo.InvariantCulture, $"{label}: {heard.Unread} event(s) had come before the step's end and were not read within the listener's catch-up (a second) when it was taken in: the listener's reader is held up (a sender that does not answer, or its backlog; see the event lines' read-at times), they may be missing from the step, and its events cannot be vouched for."));
        }
    }

    /// <summary>Events in run.txt's words, each marked COUNTED when a screen reader speaks it with one of <paramref name="words"/>, then the count by kind.</summary>
    private void NoteEvents(string label, IReadOnlyList<ColdEvent> events, TimeSpan mark, IReadOnlyCollection<string> words)
    {
        bool Counted(ColdEvent item) => ColdHearing.SpokenWords(item) is { } spoken && words.Contains(spoken);
        foreach (var item in events)
        {
            Note($"{label}:   {ColdHearing.Describe(item, mark, Counted(item))}");
        }

        var counted = events.Where(Counted).ToList();
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"{label}: counted {counted.Count}{(counted.Count == 0 ? string.Empty : $" ({string.Join(", ", counted.Select(item => ColdHearing.Letter(ColdHearing.Speaks(item))))})")}"));
    }

    /// <summary>
    /// For a listener registered before the start (<see cref="RealApp.ColdListener.BeforeLaunch"/>): run.txt says whether its
    /// registrations, focus system-wide and live regions and notifications on the desktop's subtree, heard any event of the
    /// app's process in <paramref name="events"/>. That a registration made before a process exists hears it is inferred, not
    /// read (design 15.4.12): when it heard nothing, a failure of the steps below may be the listener's, not the app's, and the
    /// note says so. Noted, not judged: the app need not raise any such event before the first key.
    /// </summary>
    private void NoteHeardFromTheStart(string when, IReadOnlyList<ColdEvent> events)
    {
        var heard = events.Count(item => item.FromApp && item.Kind is ColdEventKind.Focus or ColdEventKind.LiveRegion or ColdEventKind.Notification);
        Note(heard > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{when}: the listener registered before the start heard {heard} focus, live region's or notification event(s) of the app's process: it hears a process started after it")
            : $"{when}: the listener registered before the start heard no focus, live region's or notification event of the app's process (the window's own record-only events do not count: they were registered after the start). That such a registration hears a process started after it is inferred, not read: if the steps below miss events, suspect the registration made before the start before the app.");
    }

    /// <summary>The events from the listener's start, or the step before, to the first key, noted and taken, not judged.</summary>
    private void NoteBeforeTheFirstKey(RealApp.ColdListener ears)
    {
        var before = TakeHeard(ears);
        NoteEvents("from the listener's start to the first key", before, TimeSpan.Zero, []);
    }

    /// <summary>run.txt's lines of the listener's start: what it registered, the window's handle and the app's process.</summary>
    private void NoteListening(RealApp app, RealApp.ColdListener ears)
    {
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"listening as a screen reader that never reads below what it is handed: the window taken by its handle 0x{app.Handle.ToInt64():X} alone, the app's process {app.ProcessId}; registered {string.Join("; ", ears.Registered)}; dates in UTC (VISUALCOMMIT_TIME_ZONE=UTC, as every launch sets it)"));
    }

    /// <summary>
    /// Before the first key: the real pointer put on the title bar's middle, in one jump and with no click
    /// (<see cref="RealApp.SetPointerOnTitleBar"/>, SetCursorPos alone), so that it rests off the client area: no control under
    /// it is hovered, no tooltip opens, and no hit test at the pointer (a background client's) lands on the graph. Where it went
    /// is noted.
    /// </summary>
    private void PointerAside(RealApp app)
    {
        app.SetPointerOnTitleBar();
        var at = Mouse.Position;
        Note(string.Create(CultureInfo.InvariantCulture, $"the pointer put on the title bar's middle, at ({at.X}, {at.Y}) on the screen, with no click (SetCursorPos alone)"));
    }

    /// <summary>
    /// Before the first key: the window the foreground window (and, with <paramref name="ready"/>, what else it requires, read
    /// only while the window is in front, so that no other program is asked), by Win32 and UI Automation's focused element
    /// alone; when it is not, one real click on its title bar (<see cref="RealApp.ClickTitleBar"/>) and a wait of at most
    /// <c>I.ForegroundAgainWithin</c>, else the method fails with <see cref="NotForeground"/>. Returns whether the click was
    /// needed and the listener's time just before it (<see cref="TimeSpan.Zero"/> for a fact with no listener,
    /// <c>Cold_first_run_unconsulted</c>).
    /// </summary>
    private (bool Clicked, TimeSpan ClickAt) EnsureForeground(RealApp app, RealApp.ColdListener? ears, Func<bool, string?, bool>? ready = null, string what = "the app's window the foreground window")
    {
        var isReady = ready ?? ((inFront, _) => inFront);
        var foreground = app.ForegroundIsThis;
        var focused = foreground ? app.FocusedId() : null;
        if (isReady(foreground, focused))
        {
            Note($"before the first key: {what}, with no click; UI Automation's focused element {app.FocusedInWords()}");
            return (false, ears?.Now ?? TimeSpan.Zero);
        }

        Note($"before the first key: not {what} (the foreground window the app's: {foreground}; UI Automation's focused element {(foreground ? focused ?? "none, or one without an id" : "not read, the app's window not in front")}); one real click on its title bar");
        var clickAt = ears?.Now ?? TimeSpan.Zero;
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
            app.WaitFor(() => isReady(foreground = app.ForegroundIsThis, focused = foreground ? app.FocusedId() : null), what, I.ForegroundAgainWithin);
        }
        catch (TimeoutException)
        {
            Note(NotForeground);
            throw new XunitException(NotForeground);
        }

        Note($"before the first key: {what} after the click on its title bar; UI Automation's focused element {app.FocusedInWords()}");
        return (true, clickAt);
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
    /// noted in run.txt with the list looked for; a problem's text when one runs: it may read below the graph, and a screen
    /// reader would speak through the speakers and can take keys (design 15.4.3).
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
            : [$"{when}: {string.Join(", ", found)} running: a screen reader or an inspector on the desktop may read below the graph and warm the app's tree, and would speak through the speakers and can take keys. Close it and run again."];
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

    /// <summary>
    /// Text typed on the real keyboard as <see cref="TypeKeys"/> types it (FlaUI's <c>Keyboard.Type</c>, each letter's keys sent
    /// at once, with no pause), only while the window is the foreground window; returns the listener's time right after the
    /// last letter was sent, before the app is let idle, so that a step can tell what came before the last letter.
    /// </summary>
    private static TimeSpan TypeMarked(RealApp app, RealApp.ColdListener ears, string text)
    {
        Assert.True(app.ForegroundIsThis, $"The app's window is not the foreground window: typing \"{text}\" would reach another window.");
        Keyboard.Type(text);
        return ears.Now;
    }

    /// <summary>An element in words for run.txt, read in a control or a part warm by design: its id, control type, class and name, each <see cref="RealApp.NotReadable"/> where its read fails.</summary>
    private static string Describe(AutomationElement element) =>
        $"{RealApp.ReadOr(() => element.Properties.AutomationId.ValueOrDefault, RealApp.NotReadable) ?? "(no id)"} ({RealApp.ReadOr(() => element.Properties.ControlType.ValueOrDefault.ToString(), RealApp.NotReadable)}, class {RealApp.ReadOr(() => element.Properties.ClassName.ValueOrDefault, RealApp.NotReadable) ?? "none"}) \"{RealApp.ReadOr(() => element.Properties.Name.ValueOrDefault, RealApp.NotReadable)}\"";

    // ---- The rows' words ----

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

    // ---- Launches and run.txt, as the 8a pass's (Phase8aRealWindowPass.cs), which keeps them private ----

    /// <summary>Notes the method's start in run.txt and makes it the prefix of <see cref="Note"/>'s lines; the result notes its end when disposed.</summary>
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
    private RealApp Launch(string data, SessionState session, IReadOnlyDictionary<string, string?>? environment = null) =>
        Sized(RealApp.Launch(data, session, environment));

    /// <summary>
    /// Starts the real app as <see cref="Launch"/> does, for a listener registered before the start
    /// (<see cref="RealApp.LaunchHeard"/>: the listener knows the app's process from its first instant), sized 1100×700.
    /// </summary>
    private RealApp LaunchHeard(RealApp.ColdListener ears, string data, SessionState session, IReadOnlyDictionary<string, string?>? environment = null) =>
        Sized(RealApp.LaunchHeard(ears, data, session, environment));

    /// <summary>
    /// Starts the real app with a start of the lead's two kinds (<see cref="RealApp.FrontStart"/>; the ruling R1 of D487) and
    /// no listener, as <see cref="Launch(string, SessionState, IReadOnlyDictionary{string, string?}?)"/> does
    /// (<see cref="Started"/>: the start's steps noted, then checked), sized 1100×700.
    /// </summary>
    private RealApp Launch(string data, SessionState session, IReadOnlyDictionary<string, string?>? environment, RealApp.FrontStart start) =>
        Sized(Started(start, () => RealApp.Launch(data, session, environment, start)));

    /// <summary>
    /// Starts the real app with a start of the lead's two kinds for a listener registered before it, as
    /// <see cref="LaunchHeard(RealApp.ColdListener, string, SessionState, IReadOnlyDictionary{string, string?}?)"/> does
    /// (<see cref="Started"/>). A start in front is sized 1100×700; one kept behind is not (its window keeps the place the app
    /// gives it: <see cref="RealApp.SetClientSize"/>'s SetWindowPos carries no SWP_NOACTIVATE, which a window that must stay
    /// behind cannot have), and the display is noted once all the same.
    /// </summary>
    private RealApp LaunchHeard(RealApp.ColdListener ears, string data, SessionState session, IReadOnlyDictionary<string, string?>? environment, RealApp.FrontStart start)
    {
        var app = Started(start, () => RealApp.LaunchHeard(ears, data, session, environment, start));
        if (start.Kind == RealApp.StartKind.InFront)
        {
            return Sized(app);
        }

        if (!fixture.DisplayNoted)
        {
            Run.NoteDisplay(app);
            fixture.DisplayNoted = true;
        }

        Note("the window not sized: it keeps the place and the size the app gives it, so that no SetWindowPos without SWP_NOACTIVATE reaches a window that must stay behind");
        return app;
    }

    /// <summary>
    /// A launch with a start of the lead's two kinds (<paramref name="launch"/>): the start's steps noted in run.txt whether or
    /// not the launch returned (<see cref="NoteStart"/>); then, when the window FlaUI attached to is not the window the steps
    /// were made on, or the start in front's click was refused because another window lay over the title bar's middle, the
    /// app disposed and the fact failed with that said.
    /// </summary>
    private RealApp Started(RealApp.FrontStart start, Func<RealApp> launch)
    {
        RealApp app;
        try
        {
            app = launch();
        }
        finally
        {
            NoteStart(start);
        }

        string? stop = null;
        if (app.Handle != start.Window)
        {
            stop = string.Create(CultureInfo.InvariantCulture, $"The main window FlaUI attached to, 0x{app.Handle.ToInt64():X}, is not the window the start's steps were made on, 0x{start.Window.ToInt64():X}: the steps cannot be vouched for, so the fact stops before its first step.");
        }
        else if (start.Click?.Refused is { } refused)
        {
            stop = $"The start in front: the click on the app's window's title bar was refused, {refused}. The app's window is not in front, so the fact stops before its first step.";
        }

        if (stop is null)
        {
            return app;
        }

        Note(stop);
        app.Dispose();
        throw new XunitException(stop);
    }

    /// <summary>run.txt's lines of a start of the lead's two kinds: each step with its wall clock and its time from the window's first sight, then what the start came to.</summary>
    private void NoteStart(RealApp.FrontStart start)
    {
        var label = start.Kind == RealApp.StartKind.InFront ? "the start in front" : "the start kept behind";
        foreach (var line in start.Lines)
        {
            Note($"{label}: {line}");
        }

        Note($"{label}: {start.Summary}");
    }

    /// <summary>The window sized 1100×700 and the display noted once; disposes the app when that fails.</summary>
    private RealApp Sized(RealApp app)
    {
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

    /// <summary>The name the app gives a repository: its working tree's folder's.</summary>
    private static string NameOf(string path) => Path.GetFileName(path);

    /// <summary>The name the app gives a scenario's copy: its folder's.</summary>
    private static string NameOf(TempRepo repo) => NameOf(repo.Path);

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

    /// <summary>What <see cref="Listen"/> took in: the step's events, its key's time, how long after the key what it waited for was seen (null when not), and the events not read yet.</summary>
    private sealed record Heard(IReadOnlyList<ColdEvent> Events, TimeSpan Key, TimeSpan? MetAfter, int Unread);

    /// <summary>What a control held, for the verdict, and why it was not run, when it was not.</summary>
    private sealed record ControlOutcome(string Held, string? NotRun);

    /// <summary>
    /// The wall clock just before and just after <see cref="RealApp.ColdListener.Attach"/> in <c>Cold_first_run</c> (design
    /// 15.8.6): the clock of the app's log's time stamps, so that a raise logged inside it fell during the test's own
    /// registration.
    /// </summary>
    private sealed record AttachSpan(DateTimeOffset Began, DateTimeOffset Ended)
    {
        /// <summary>Whether <paramref name="logged"/>, a log line's time stamp (whole milliseconds, cut, not rounded), fell inside the span.</summary>
        public bool Holds(DateTimeOffset logged) => logged >= Began.AddTicks(-(Began.Ticks % TimeSpan.TicksPerMillisecond)) && logged <= Ended;
    }

    /// <summary>A walk as far as it went: whether its cold part reached its end, and where the control's events begin.</summary>
    private sealed class WalkState
    {
        public bool Done { get; set; }

        public int ControlFrom { get; set; }
    }

    /// <summary>run.txt's start and end of one method (<see cref="NoteLaunch"/>).</summary>
    private sealed class LaunchNotes(Phase8aColdListener listener) : IDisposable
    {
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            listener.Note(string.Create(CultureInfo.InvariantCulture, $"end {DateTimeOffset.Now:HH:mm:ss.fff}, after {_clock.Elapsed.TotalSeconds:0.0} s"));
        }
    }
}
