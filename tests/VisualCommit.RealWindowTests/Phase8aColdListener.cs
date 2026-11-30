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
// Run alone (Windows only; it takes the keyboard and starts the app three times, about 4 minutes on 750eb33's code):
//   bash scripts/heavy-run.sh --project tests/VisualCommit.RealWindowTests -c Release --filter-class "*Phase8aColdListener"
// one fact alone with --filter-method "*Phase8aColdListener.Cold_rows" (Cold_status_bar, Cold_row_elsewhere). Its run.txt
// lands in artifacts/visual/phase-8a-cold/real-window/run.txt, a folder of its own that only this class empties, so the
// 8a pass's real-window folder is left alone. No picture is taken.
//
// Outside the 8a pass's order: a class of its own, so Phase8aOrder and Phase8aOrderTests (which hold that the order names
// exactly Phase8aRealWindowPass's thirteen facts) and the thirteen launches are untouched. It runs in the whole
// real-window pass too.
//
// What stays cold. From the process's start to the end of each cold part the class makes no call that returns another
// element of the app's tree or reads the Selection pattern. What it calls, and why each is cold:
// - RealApp.Launch: Process.Start, FlaUI's Application.Attach (the process by its id) and GetMainWindow, which waits for
//   Process.MainWindowHandle and calls UIA3Automation.FromHandle (IUIAutomation::ElementFromHandle) on it; the window's
//   NativeWindowHandle read (its own property); SetWindowPos (Win32); WaitUntilIdle (FlaUI's Wait.UntilInputIsProcessed,
//   a pause, and Thread.Sleep). No search and no walk.
// - SetClientSize, NoteDisplay, HighContrastIsOn, ForegroundIsThis, ClickTitleBar: Win32 alone (ClickTitleBar a real click
//   on the title bar after WindowFromPoint).
// - Opened and the fetch's end: the app's log file (WaitForLogLine, LogLines).
// - Keys: SendInput by FlaUI's Keyboard (PressKeys, TypeText), each only while the window is the foreground window.
// - RealApp.ListenCold: GetRootElement and event registrations; the senders' own properties read outside the handlers.
// - FocusedId and FocusedInWords: GetFocusedElement and the focused element's own properties, as a screen reader reads them.
// Never called before a warm control: RealApp.Find, FindAll, ShownElements, ShownOne, NamesOnScreen, HasFocusOnScreen,
// WaitForButtonState, GraphRowsBounds, BannerBounds, GraphRowPoint, GraphRowsTop, StageFileRow, Texts, WaitForText,
// FindFirstChild, Parent, a TreeWalker, the Selection pattern, FromPoint. RealApp.Close (FlaUI's Window.Close, which looks
// for the title bar's close button) runs only at the end, after every part.
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using FlaUI.Core.AutomationElements;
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

/// <summary>One run of the cold listener, shared by its facts: one run.txt in a folder of its own (<see cref="Folder"/>).</summary>
public sealed class Phase8aColdRun : IDisposable
{
    /// <summary>The run's folder's phase part: <c>artifacts/visual/phase-8a-cold/real-window/</c>.</summary>
    public const string Folder = "8a-cold";

    public RealWindowRun Run { get; } = new(phase: Folder);

    /// <summary>Whether the display has been noted in run.txt yet (once, with the first launch).</summary>
    internal bool DisplayNoted { get; set; }

    public void Dispose() => Run.Dispose();
}

/// <summary>
/// The cold listener's three launches (the file's head says what each holds, how it is run and why each call is cold).
/// Each fact collects its problems and asserts them at its end, so that run.txt holds every step and the warm control
/// runs after a cold part that failed; the failure's message says what the cold part heard and what the control heard
/// (<see cref="ColdHearing.Verdict"/>).
/// </summary>
public sealed class Phase8aColdListener(Phase8aColdRun fixture) : IClassFixture<Phase8aColdRun>
{
    /// <summary>How long the app may take to open a scenario, or a fetch to end.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(60);

    /// <summary>How long a change that follows an input may take to show: the 8a pass's.</summary>
    private static readonly TimeSpan StepTimeout = TimeSpan.FromSeconds(30);

    /// <summary>After a counted event, or after the wait for one ran out: a quiet half second, for a second event of the same move.</summary>
    private static readonly TimeSpan Quiet = TimeSpan.FromMilliseconds(500);

    /// <summary>How often a wait takes the events in, so that a live region's name is read soon after its event.</summary>
    private static readonly TimeSpan DrainInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>
    /// How long the search's Enter may take to select its match: Enter starts the search at once and selects the match
    /// once git has searched the rows before it (SearchViewModel.GoWhenKnown), so it waits for git, which the moves do
    /// not. A guess, three times <c>U.EventWait</c>.
    /// </summary>
    private static readonly TimeSpan SearchWait = TimeSpan.FromSeconds(15);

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
    /// hand (part U)"): one tab on a copy of "ops" with README.md changed and not staged; the listener registered before
    /// the first key; F6 until a focus event from the app names <c>GraphRows</c> (step 2: that event, and no counted event
    /// with a row's words); then steps 3 to 8, one key at a time (<see cref="ColdHearing.Steps3To8"/>), each waited for up to
    /// <c>U.EventWait</c> and a quiet half second: every move that lands on a new row heard with that row's words, by (F),
    /// (N) or (L), and PageDown on the last row heard with none. Then the warm control: <c>GraphRows</c> found in the
    /// window and its first child read on purpose, then Down: a counted event with the next row's words must come (on
    /// 750eb33's code a LiveRegionChanged from <c>GraphSelectedRow</c>, the spike's S2). The app closed by its window.
    /// </summary>
    [Fact]
    public async Task Cold_rows()
    {
        using var notes = NoteLaunch(nameof(Cold_rows));
        AssertNoWarmClient("before the start");
        AssertDesktopReady();
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        var rows = await OpsRowWordsAsync(repo);
        var walk = ColdHearing.Steps3To8(rows.Count - 1, U.MainWork.DisplayRow);
        Note($"the walk's rows, display row by display row: {string.Join(" | ", rows.Select((words, row) => string.Create(CultureInfo.InvariantCulture, $"{row} \"{words}\"")))}");
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
        using var ears = app.ListenCold();
        NoteListening(app, ears);
        EnsureForeground(app);

        // Step 2, then steps 3 to 8: the cold part.
        List<string> cold = [];
        FocusTheGraphByF6(app, ears, rows, cold);
        var at = WalkCold(app, ears, rows, walk, cold);
        cold.AddRange(WarmClientsNow("at the end of the cold part"));

        // The warm control: the row read on purpose, then one more Down.
        List<string> warm = [];
        var warmHeard = WarmRowControl(app, ears, rows, at, warm);

        ears.Dispose();
        var code = CloseNoted(app);
        var verdict = ColdHearing.Verdict("the graph's rows, steps 2 to 8", cold, warm, warmHeard);
        Note(verdict.Length == 0 ? "verdict: the cold part and the warm control both held" : "verdict:\n" + verdict);
        Assert.True(verdict.Length == 0, verdict);
        Assert.Equal(0, code);
    }

    /// <summary>
    /// Step 14's fetch, cold (the walk-through's "Ctrl+Shift+F: the start … and the result … are read"): one tab on a copy
    /// of "ops", whose origin is the bare <c>origin.git</c> beside it; the listener registered before the first key; a real
    /// Ctrl+Shift+F; the fetch's end waited for in the log, never through UI Automation: one counted (N) or (L) event with
    /// the start's spoken text (<c>OperationTexts.FetchAll.RunningText</c>) and one with the result's
    /// (<c>OperationTexts.FetchedAll</c>). Then the warm control: <c>OperationStatus</c> found in the window on purpose and a
    /// second fetch: the same two must come. The app closed by its window.
    /// </summary>
    [Fact]
    public async Task Cold_status_bar()
    {
        using var notes = NoteLaunch(nameof(Cold_status_bar));
        AssertNoWarmClient("before the start");
        AssertDesktopReady();
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        var name = NameOf(repo);
        Note($"the copy's remotes: {(await repo.GitAsync("remote", "-v")).StandardOutput.Replace('\n', ';').Replace("\r", string.Empty, StringComparison.Ordinal)}");
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), name);
        using var ears = app.ListenCold();
        NoteListening(app, ears);
        EnsureForeground(app);

        var start = OperationTexts.FetchAll.RunningText;
        var result = OperationTexts.FetchedAll;
        var ended = AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title);
        var succeeded = AppLogFile.OperationEnded(name, OperationTexts.FetchAll.Title, OperationOutcome.Succeeded, result);
        Note($"the texts listened for: the start \"{start}\", the result \"{result}\" (OperationTexts)");

        List<string> cold = [];
        FetchHeard(app, ears, ended, succeeded, 1, start, result, "the cold fetch", cold);
        cold.AddRange(WarmClientsNow("at the end of the cold part"));

        // The warm control: the status text found on purpose (its node made), then a second fetch.
        List<string> warm = [];
        var status = app.Find(StatusId);
        Note($"warm control: {StatusId} found in the window on purpose: {Describe(status)}, live setting {RealApp.ReadOr(() => status.Properties.LiveSetting.ValueOrDefault.ToString(), RealApp.NotReadable)}");
        var warmHeard = FetchHeard(app, ears, ended, succeeded, 2, start, result, "the warm control's fetch", warm);

        ears.Dispose();
        var code = CloseNoted(app);
        var verdict = ColdHearing.Verdict("the status bar's fetch, step 14", cold, warm, warmHeard);
        Note(verdict.Length == 0 ? "verdict: the cold part and the warm control both held" : "verdict:\n" + verdict);
        Assert.True(verdict.Length == 0, verdict);
        Assert.Equal(0, code);
    }

    /// <summary>
    /// Step 15's search, cold, in a process whose graph never had the focus: one tab on a copy of "ops" with README.md
    /// changed; the listener registered before the first key; a real Ctrl+F, waited for until UI Automation's focused
    /// element is <c>SearchBox</c>; the word <c>alpha</c> typed; a real Enter: from no selection the first match in row
    /// order, "Alpha two" (SearchViewModel.GoWhenKnown), must be heard with its words by (N) or (L) within the search's wait
    /// while the focus stays in <c>SearchBox</c>; a focus event onto <c>GraphSelectedRow</c> is a failure here, as it takes
    /// the focus from the box. Then a warm control, beyond step 15: <c>GraphRows</c> found and its first child read on
    /// purpose, a second Enter: the next match, "Alpha one", heard the same way. The app closed by its window.
    /// </summary>
    [Fact]
    public async Task Cold_row_elsewhere()
    {
        using var notes = NoteLaunch(nameof(Cold_row_elsewhere));
        AssertNoWarmClient("before the start");
        AssertDesktopReady();
        using var repo = await Scenarios.OperationsAsync();
        repo.WriteFile(U.Readme, U.ReadmeChanged);
        using var app = Opened(Launch(Run.NewDataDirectory(), OneTab(repo.Path)), NameOf(repo));
        using var ears = app.ListenCold();
        NoteListening(app, ears);
        EnsureForeground(app);
        List<string> cold = [];

        // Ctrl+F: the search bar with its box focused, waited for through UI Automation's focused element alone.
        var mark = ears.Now;
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F);
        app.WaitFor(() => app.FocusedId() == SearchBoxId, $"UI Automation's focused element {SearchBoxId} after Ctrl+F", StepTimeout);
        var opened = Listen(app, ears, mark, _ => false, TimeSpan.Zero);
        NoteEvents("Ctrl+F", null, opened, mark, _ => false);
        cold.AddRange(FocusOntoRow("Ctrl+F", opened));

        // The word, typed into the box: it marks the matches and selects none (SearchViewModel.Restart).
        mark = ears.Now;
        TypeKeys(app, U.Alpha);
        var typed = Listen(app, ears, mark, _ => false, TimeSpan.FromSeconds(1));
        NoteEvents($"\"{U.Alpha}\" typed", null, typed, mark, _ => false);
        cold.AddRange(FocusOntoRow($"\"{U.Alpha}\" typed", typed));

        // Enter: the first match, Alpha two, selected with the focus in the box.
        cold.AddRange(SearchEnter(app, ears, U.AlphaTwo.Name, "the cold Enter"));
        cold.AddRange(WarmClientsNow("at the end of the cold part"));

        // The warm control: the row read on purpose, then Enter again: the next match, Alpha one.
        List<string> warm = [];
        WarmTheRow(app);
        var warmProblems = SearchEnter(app, ears, U.AlphaOne.Name, "the warm control's Enter");
        warm.AddRange(warmProblems);
        var warmHeard = warmProblems.Count == 0 ? $"after {U.GraphRowsId}'s first child was read on purpose, Enter in {SearchBoxId} gave \"{U.AlphaOne.Name}\" with the focus kept in the box." : string.Empty;

        ears.Dispose();
        var code = CloseNoted(app);
        var verdict = ColdHearing.Verdict("a row moved with the focus in the search box, step 15", cold, warm, warmHeard);
        Note(verdict.Length == 0 ? "verdict: the cold part and the warm control both held" : "verdict:\n" + verdict);
        Assert.True(verdict.Length == 0, verdict);
        Assert.Equal(0, code);
    }

    // ---- Cold_rows' steps ----

    /// <summary>
    /// Step 2: real F6 presses, at most <see cref="MostF6"/>, each waited for until a focus event from the app came (at
    /// most <c>U.EventWait</c>) and a quiet half second, until one names <c>GraphRows</c>. Its events must speak no row's
    /// words (no row is selected at the start: the graph exposes none). None reaching <c>GraphRows</c> ends the method.
    /// </summary>
    private void FocusTheGraphByF6(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, List<string> problems)
    {
        for (var press = 1; press <= MostF6; press++)
        {
            var label = string.Create(CultureInfo.InvariantCulture, $"step 2, F6 {press}");
            var mark = ears.Now;
            Keys(app, VirtualKeyShort.F6);
            var heard = Listen(app, ears, mark, events => events.Any(item => item.Kind == ColdEventKind.Focus && item.FromApp), U.EventWait);
            NoteEvents(label, null, heard, mark, item => rows.Any(words => ColdHearing.Counts(item, words)));
            Note($"{label}: UI Automation's focused element after it: {app.FocusedInWords()}");
            if (!heard.Events.Any(item => ColdHearing.IsFocusOnto(item, U.GraphRowsId)))
            {
                continue;
            }

            Note($"{label}: a focus event from the app onto {U.GraphRowsId}: the graph has the focus");
            var spoken = heard.Events.Where(item => rows.Any(words => ColdHearing.Counts(item, words))).ToList();
            if (spoken.Count > 0)
            {
                problems.Add($"{label}: the focus came to {U.GraphRowsId} with no row selected, and {spoken.Count} counted event(s) spoke a row's words: {ColdHearing.Briefly(spoken)}.");
            }

            return;
        }

        var message = string.Create(CultureInfo.InvariantCulture, $"step 2: {MostF6} F6 presses gave no focus event from the app onto {U.GraphRowsId}; UI Automation's focused element is {app.FocusedInWords()}. The walk cannot go on.");
        Note(message);
        throw new XunitException(message);
    }

    /// <summary>
    /// Steps 3 to 8, one key at a time, each waited for until a counted event with the move's words came (at most
    /// <c>U.EventWait</c>) and a quiet half second; run.txt gets every move's key, words, events, counted events and
    /// focused element. A move that lands on a new row and is heard with nothing, and PageDown on the last row heard with
    /// a row's words, are problems. An (F) counts only while UI Automation's focus is in the graph after the move
    /// (<c>GraphRows</c> or <c>GraphSelectedRow</c>). Returns the display row the walk ends on.
    /// </summary>
    private int WalkCold(RealApp app, RealApp.ColdListener ears, IReadOnlyList<string> rows, IReadOnlyList<ColdMove> walk, List<string> problems)
    {
        string? lastFocusRuntime = null;
        var at = -1;
        for (var index = 0; index < walk.Count; index++)
        {
            var move = walk[index];
            var label = string.Create(CultureInfo.InvariantCulture, $"step {move.Step}, move {index + 1} of {walk.Count}, {move.Key}");
            var expected = move.Row is { } row ? rows[row] : null;
            var mark = ears.Now;
            Keys(app, KeysOf(move.Key));
            var heard = Listen(app, ears, mark, events => expected is not null && events.Any(item => ColdHearing.Counts(item, expected)), U.EventWait);
            var focusedId = app.FocusedId();
            bool CountsHere(ColdEvent item, string words) => ColdHearing.CountsInGraph(item, words, focusedId);
            NoteEvents(label, expected, heard, mark, item => expected is null ? rows.Any(words => CountsHere(item, words)) : CountsHere(item, expected));
            Note($"{label}: UI Automation's focused element after it: {app.FocusedInWords()}");
            at = move.Row ?? at;

            if (expected is null)
            {
                var spoken = heard.Events.Where(item => rows.Any(words => CountsHere(item, words))).ToList();
                if (spoken.Count > 0)
                {
                    problems.Add($"{label}: the key moves nothing, yet {spoken.Count} counted event(s) spoke a row's words: {ColdHearing.Briefly(spoken)}.");
                }

                continue;
            }

            var counted = heard.Events.Where(item => CountsHere(item, expected)).ToList();
            if (counted.Count == 0)
            {
                problems.Add(string.Create(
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

        return at;
    }

    /// <summary>
    /// Cold_rows' warm control: <c>GraphRows</c> found in the window and its first child read on purpose (<see cref="WarmTheRow"/>),
    /// then a real Down from the walk's last row <paramref name="at"/>: a counted event with the next row's words must come
    /// within <c>U.EventWait</c>. Returns what it heard, for the verdict; a problem when it heard nothing.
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
            problems.Add(string.Create(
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
    /// words of all but the last two; "Add core" (<c>main~1</c>) and "Initial commit" (<c>main~2</c>) are built by
    /// <c>GraphRowSpeech</c> from the copy's own commits and refs, read through git (<see cref="DerivedWordsAsync"/>), and
    /// the same derivation is first checked against part U's words for its five commits, so that no word is typed again.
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
        string[] rows = [U.WorkingRow.Name, U.Stash.Name, U.ConflictingChange.Name, U.FastForwardMe.Name, U.MainWork.Name, U.AlphaTwo.Name, U.AlphaOne.Name, addCore, initial];
        foreach (var row in new[] { U.WorkingRow, U.Stash, U.ConflictingChange, U.FastForwardMe, U.MainWork, U.AlphaTwo, U.AlphaOne })
        {
            Assert.Equal(row.Name, rows[row.DisplayRow]);
        }

        Note($"the rows' words: part U's for display rows 0 to 6, and from git for 7 and 8, the derivation checked against part U's for its five commits; HEAD on {head}");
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
    /// A real Ctrl+Shift+F, the fetch's <paramref name="occurrence"/>th end waited for in the log while the events are taken
    /// in (<see cref="WaitForLogLineListening"/>), then up to <c>U.EventWait</c> for a counted event with the result and a
    /// quiet half second: the start and the result each heard by (N) or (L) (<see cref="ColdHearing.CountsAwayFromFocus"/>),
    /// else a problem; a fetch that did not succeed with the result's text is a problem too. Returns what it heard.
    /// </summary>
    private string FetchHeard(RealApp app, RealApp.ColdListener ears, Regex ended, Regex succeeded, int occurrence, string start, string result, string what, List<string> problems)
    {
        var mark = ears.Now;
        Keys(app, VirtualKeyShort.CONTROL, VirtualKeyShort.SHIFT, VirtualKeyShort.KEY_F);
        var line = WaitForLogLineListening(app, ears, ended, occurrence, LoadTimeout, what);
        Note($"{what}: the fetch's end in the log: {line}");
        if (!succeeded.IsMatch(line))
        {
            problems.Add($"{what}: the fetch did not end with \"{result}\": {line}");
        }

        var heard = Listen(app, ears, mark, events => events.Any(item => ColdHearing.CountsAwayFromFocus(item, result)), U.EventWait);
        NoteEvents(what, $"{start}\" and \"{result}", heard, mark, item => ColdHearing.CountsAwayFromFocus(item, start) || ColdHearing.CountsAwayFromFocus(item, result));
        Note($"{what}: UI Automation's focused element after it: {app.FocusedInWords()}");
        var startHeard = heard.Events.Where(item => ColdHearing.CountsAwayFromFocus(item, start)).ToList();
        var resultHeard = heard.Events.Where(item => ColdHearing.CountsAwayFromFocus(item, result)).ToList();
        var fromApp = heard.Events.Where(item => item.FromApp).ToList();
        if (startHeard.Count == 0)
        {
            problems.Add($"{what}: no (N) or (L) event carried the start, \"{start}\"; the events seen: {ColdHearing.Briefly(fromApp)}.");
        }

        if (resultHeard.Count == 0)
        {
            problems.Add($"{what}: no (N) or (L) event carried the result, \"{result}\"; the events seen: {ColdHearing.Briefly(fromApp)}.");
        }

        return startHeard.Count == 0 || resultHeard.Count == 0
            ? string.Empty
            : $"after {StatusId} was found on purpose, a second fetch gave the start as {ColdHearing.Briefly(startHeard)} and the result as {ColdHearing.Briefly(resultHeard)}.";
    }

    /// <summary>
    /// Waits until the app's log holds <paramref name="occurrence"/> lines like <paramref name="pattern"/> and returns the
    /// last, as <see cref="RealApp.WaitForLogLine"/> does, but takes the listener's events in every
    /// <see cref="DrainInterval"/> meanwhile, so that each live region's name is read soon after its event and not once the
    /// fetch has ended. Fails the method when the line does not come within <paramref name="timeout"/> or the app exits.
    /// </summary>
    private string WaitForLogLineListening(RealApp app, RealApp.ColdListener ears, Regex pattern, int occurrence, TimeSpan timeout, string what)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            _ = ears.Drain();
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
    /// to <see cref="SearchWait"/> until an (N) or (L) with <paramref name="expected"/> came, and a quiet half second.
    /// Problems: none such came; a focus event onto <c>GraphSelectedRow</c> came (it takes the focus from the box); the
    /// focus is not in <c>SearchBox</c> after it.
    /// </summary>
    private List<string> SearchEnter(RealApp app, RealApp.ColdListener ears, string expected, string what)
    {
        var mark = ears.Now;
        KeysOn(app, SearchBoxId, VirtualKeyShort.RETURN);
        var heard = Listen(app, ears, mark, events => events.Any(item => ColdHearing.CountsAwayFromFocus(item, expected)), SearchWait);
        var focusedId = app.FocusedId();
        NoteEvents(what, expected, heard, mark, item => ColdHearing.CountsAwayFromFocus(item, expected));
        Note($"{what}: UI Automation's focused element after it: {app.FocusedInWords()}");
        List<string> problems = [];
        if (!heard.Events.Any(item => ColdHearing.CountsAwayFromFocus(item, expected)))
        {
            problems.Add(string.Create(
                CultureInfo.InvariantCulture,
                $"{what}: no (N) or (L) event carried \"{expected}\" within {SearchWait.TotalSeconds:0} s of the key while the focus was in {SearchBoxId}; the events seen: {ColdHearing.Briefly(heard.Events)}."));
        }

        problems.AddRange(FocusOntoRow(what, heard));
        if (focusedId != SearchBoxId)
        {
            problems.Add($"{what}: UI Automation's focused element is {focusedId ?? "nothing"} after the Enter, not {SearchBoxId}: the focus left the box.");
        }

        return problems;
    }

    /// <summary>A problem for each focus event onto <c>GraphSelectedRow</c> among <paramref name="heard"/>'s: a move made with the focus elsewhere must not take it.</summary>
    private static IEnumerable<string> FocusOntoRow(string what, Listened heard)
    {
        var onto = heard.Events.Where(item => ColdHearing.IsFocusOnto(item, U.SelectedRowId)).ToList();
        return onto.Count == 0 ? [] : [$"{what}: {onto.Count} focus event(s) onto {U.SelectedRowId} ({ColdHearing.Briefly(onto)}): an (F) onto the row takes the focus from where it was."];
    }

    // ---- What the facts share ----

    /// <summary>
    /// A warm control's read, made on purpose after a cold part: <c>GraphRows</c> found in the window (a search below the
    /// window) and its first child read (D455's read), which makes the row's node; both noted in run.txt.
    /// </summary>
    private void WarmTheRow(RealApp app)
    {
        var graph = app.Find(U.GraphRowsId);
        var child = RealApp.ReadOr<AutomationElement?>(() => graph.FindFirstChild(), null);
        Note($"warm control: {U.GraphRowsId} found in the window and its first child read on purpose: {(child is null ? "none" : Describe(child))}");
    }

    /// <summary>
    /// Takes the listener's events in every <see cref="DrainInterval"/> until <paramref name="done"/> holds for those since
    /// <paramref name="mark"/> or <paramref name="limit"/> has passed since the call, then for a quiet half second more;
    /// returns the events since <paramref name="mark"/> and when <paramref name="done"/> held. Fails the method when the app
    /// exits.
    /// </summary>
    private Listened Listen(RealApp app, RealApp.ColdListener ears, TimeSpan mark, Func<IReadOnlyList<ColdEvent>, bool> done, TimeSpan limit)
    {
        var clock = Stopwatch.StartNew();
        TimeSpan? metAfter = null;
        while (true)
        {
            if (done(ears.Since(mark)))
            {
                metAfter = clock.Elapsed;
                break;
            }

            if (app.HasExited)
            {
                const string exited = "The app exited while the listener waited.";
                Note(exited);
                throw new XunitException(exited);
            }

            if (clock.Elapsed >= limit)
            {
                break;
            }

            Thread.Sleep(DrainInterval);
        }

        var quietEnd = clock.Elapsed + Quiet;
        while (clock.Elapsed < quietEnd)
        {
            Thread.Sleep(DrainInterval);
            _ = ears.Drain();
        }

        return new Listened(ears.Since(mark), metAfter);
    }

    /// <summary>
    /// run.txt's lines of one step: its expected words, every event since <paramref name="mark"/> in words
    /// (<see cref="ColdHearing.Describe"/>), each marked when <paramref name="counts"/> takes it, and the count of the counted
    /// ones by kind.
    /// </summary>
    private void NoteEvents(string label, string? expected, Listened heard, TimeSpan mark, Func<ColdEvent, bool> counts)
    {
        var met = heard.MetAfter is { } after
            ? string.Create(CultureInfo.InvariantCulture, $"; the wait after the key's press met a counted event after {after.TotalMilliseconds:0} ms")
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
    }

    /// <summary>run.txt's lines of the listener's start: what it registered, the window's handle and the app's process.</summary>
    private void NoteListening(RealApp app, RealApp.ColdListener ears)
    {
        Note(string.Create(
            CultureInfo.InvariantCulture,
            $"listening as a screen reader that never reads below what it is handed: the window taken by its handle 0x{app.Handle.ToInt64():X} alone, the app's process {app.ProcessId}; registered {string.Join("; ", ears.Registered)}; dates in UTC (VISUALCOMMIT_TIME_ZONE=UTC, as every launch sets it)"));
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
    /// noted in run.txt with the list looked for; a problem when one runs, since it voids a cold listen.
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

    /// <summary>Notes the method's start in run.txt and makes it the prefix of <see cref="Note"/>'s lines; the result notes its end when disposed. Declare it first.</summary>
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

    /// <summary>Closes the app by its window and notes the exit code and after how long; returns the code.</summary>
    private int CloseNoted(RealApp app)
    {
        var clock = Stopwatch.StartNew();
        int code;
        try
        {
            code = app.Close();
        }
        catch (TimeoutException ex)
        {
            Note(string.Create(CultureInfo.InvariantCulture, $"{ex.Message} ({clock.Elapsed.TotalSeconds:0.0} s after the close)"));
            throw;
        }

        Note(string.Create(CultureInfo.InvariantCulture, $"the app exited with code {code} after {clock.Elapsed.TotalSeconds:0.0} s"));
        return code;
    }

    /// <summary>What <see cref="Listen"/> took in: the events since its mark, and after how long its condition held (null when it did not).</summary>
    private sealed record Listened(IReadOnlyList<ColdEvent> Events, TimeSpan? MetAfter);

    /// <summary>run.txt's start and end of one method (<see cref="NoteLaunch"/>).</summary>
    private sealed class LaunchNotes(Phase8aColdListener listener) : IDisposable
    {
        private readonly Stopwatch _clock = Stopwatch.StartNew();

        public void Dispose() =>
            listener.Note(string.Create(CultureInfo.InvariantCulture, $"end {DateTimeOffset.Now:HH:mm:ss.fff}, after {_clock.Elapsed.TotalSeconds:0.0} s"));
    }
}
