// The two kinds of start of the cold listener's first-run facts (the lead's ruling R1 of D487, the package "start"'s third
// part, "front"): "in front as soon as the window exists" (StartKind.InFront: Cold_first_run, Cold_first_run_registering)
// and "kept behind at the start" (StartKind.KeptBehind: Cold_first_run_behind). Since D492 the first-run screen's start
// focus waits for its window's front (docs/phase-8a-design.md 15.14.2's S2): a start kept behind waits for the app's wait's
// line ("Start focus front: the window is not in front; …") and looks on a second past it before the fact's click, so that
// the click finds the app waiting and a product that looks behind fails before the click (15.14.4). What they rest
// on, measured by the lead on 2026-12-01 (front-spike/run-2): a test process with no right to the foreground starts the app
// behind whatever is in front; a click on the title bar of a window that started behind makes it the foreground window, and
// the window gets WM_NCACTIVATE with a non-zero wParam then and nothing else (no WM_ACTIVATE, no Activated); SetWindowPos(HWND_TOPMOST,
// SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE) puts the app's window above another program's maximised window without
// changing the foreground, so that the click lands; after one real click of the test process the apps it starts come to
// the front by themselves, and LockSetForegroundWindow(LSFW_LOCK) then succeeds and keeps the app behind.
//
// Win32 alone, from Process.Start until the window is in the state the fact wants: the main window's handle polled
// (Process.Refresh and Process.MainWindowHandle, which enumerates the process's top-level windows), SetWindowPos,
// GetForegroundWindow, GetAncestor, GetClassName, GetWindowThreadProcessId, WindowFromPoint, LockSetForegroundWindow,
// SetCursorPos and SendInput (FlaUI's Mouse), and a read of the app's log file. No UI Automation call of the test's comes
// before (RealApp.Start makes its UIA3Automation, attaches FlaUI and asks for the main window after FrontStart.Run): such a
// call would touch the app before the moment under test. The listener registered before the start (ColdListener.BeforeLaunch)
// is the fact's own, as before. Cold_first_run_registering's listener is registered from the window's first sight, on a
// thread of its own (FrontStart.AtFirstSight, RealApp.ColdRegistration): its UI Automation calls run beside these steps,
// which stay Win32 alone on the test's thread, so that the start focus is given while a client registers (D490,
// docs/phase-8a-design.md 15.13.4).
//
// The topmost call (MakeTopmost: SetWindowPos on the app's window) is a call into the app's window: it is handled by the
// app's UI thread, and it waits for that thread (INFERRED from the run that met the race, where it returned 504 ms after the
// window's first sight, against 35 to 132 ms in the lead's other runs of 2026-12-01, try2/). It has no time-out of its own:
// the test's hang watchdog bounds it. So the start marks the call's begin and its return, with its duration, and reads the
// foreground once at the window's first sight, before it.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using FlaUI.Core.Input;
using VisualCommit.App.Services;
using VisualCommit.Core;
using VisualCommit.Core.Session;
using VisualCommit.Testing;

namespace VisualCommit.RealWindowTests;

public sealed partial class RealApp
{
    /// <summary>The two kinds of start of the lead's ruling R1 (D487), which a fact chooses (<see cref="FrontStart"/>).</summary>
    public enum StartKind
    {
        /// <summary>
        /// In front as soon as the window exists: at the main window's first sight the foreground read once, the window made
        /// topmost without activation (the call's begin and its return marked), the foreground read again, and when another
        /// window is in front one real click on the title bar, the foreground read once more right before the left button's
        /// down (the click given up when the window is in front by then), and 50 and 200 ms after the click's end.
        /// </summary>
        InFront,

        /// <summary>
        /// Kept behind at the start: LockSetForegroundWindow(LSFW_LOCK) before Process.Start; at the main window's first
        /// sight the foreground read, the window made topmost without activation (so that a later click lands), no click,
        /// the foreground read 100, 500, 1,000 and 3,000 ms after the first sight, and the app's log read at the last of them.
        /// Then the app's wait's line (D492, design 15.14.2's S2: the first-run screen's start focus waits for the window's
        /// front, and the look's read writes <c>Start focus front: the window is not in front; …</c> as the wait begins):
        /// while the log holds none, a look every <see cref="FrontStart.BehindLookEveryMs"/> ms until
        /// <see cref="FrontStart.BehindLineWithinMs"/> ms after the first sight; once it does, the looks go on until the later
        /// of +3,000 ms and the line's stamp plus <see cref="FrontStart.BehindPastTheWaitLineMs"/>, so that a second of the
        /// app's wait is seen before the click; each look one read of the foreground and one of the log. A look's line, an
        /// in-front or front line, a close's or a failed read's line seen meanwhile ends the waiting at once, noted.
        /// LockSetForegroundWindow(LSFW_UNLOCK) at the fact's end when the lock succeeded (<see cref="FrontStart.Release"/>).
        /// </summary>
        KeptBehind,
    }

    /// <summary>
    /// <see cref="StartKind"/>'s start of <paramref name="session"/>, as <see cref="Launch(string, SessionState, IReadOnlyDictionary{string, string?}?)"/>
    /// starts it, with <paramref name="start"/>'s steps made between <c>Process.Start</c> and the first UI Automation call
    /// (<see cref="FrontStart.Run"/>). For a fact with no listener at the start (<c>Cold_first_run_registering</c>, whose
    /// listener registers from the window's first sight).
    /// </summary>
    public static RealApp Launch(string dataDirectory, SessionState session, IReadOnlyDictionary<string, string?>? environment, FrontStart start)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(start);
        JsonSessionStore.Write(new AppPaths(dataDirectory).SessionFile, session);
        return Start(dataDirectory, environment, started: null, start);
    }

    /// <summary>
    /// <see cref="StartKind"/>'s start for a listener registered before it, as
    /// <see cref="LaunchHeard(ColdListener, string, SessionState?, IReadOnlyDictionary{string, string?}?)"/> starts it (the
    /// listener told the app's process right after <c>Process.Start</c>), with <paramref name="start"/>'s steps made between
    /// that and the first UI Automation call (<see cref="FrontStart.Run"/>); the click's time is read on the listener's clock
    /// too. The caller then calls <see cref="ColdListener.Attach"/>.
    /// </summary>
    public static RealApp LaunchHeard(ColdListener ears, string dataDirectory, SessionState? session, IReadOnlyDictionary<string, string?>? environment, FrontStart start)
    {
        ArgumentNullException.ThrowIfNull(ears);
        ArgumentNullException.ThrowIfNull(start);
        ArgumentException.ThrowIfNullOrEmpty(dataDirectory);
        if (session is not null)
        {
            JsonSessionStore.Write(new AppPaths(dataDirectory).SessionFile, session);
        }

        start.Listener = ears;
        return Start(dataDirectory, environment, process => ears.Expect(process.Id), start);
    }

    /// <summary>
    /// One real left click on the title bar's middle, the point <see cref="ClickTitleBar"/> clicks, after the same check
    /// (<c>WindowFromPoint</c>'s root is this window, else nothing is clicked and <see cref="TitleBarClick.Refused"/> says
    /// why), with no wait after it: the pointer put there (SetCursorPos), then the left button's down and its up (one
    /// SendInput each), the wall clock and, with <paramref name="ears"/>, the listener's clock read just before the down,
    /// the wall clock again just after the up. For <c>Cold_first_run_behind</c>'s click (D487), which is timed against the
    /// listener's events.
    /// </summary>
    public TitleBarClick ClickTitleBarTimed(ColdListener? ears = null) => ClickTitleBarOf(Handle, ears, inFrontJustBefore: null);

    /// <summary>The screen point in the middle of <paramref name="window"/>'s title bar: half its width across, half its title bar's height down (Win32 alone).</summary>
    private static System.Drawing.Point TitleBarMiddleOf(IntPtr window)
    {
        NativeMethods.GetWindowRect(window, out var bounds);
        var origin = default(NativeMethods.Point);
        NativeMethods.ClientToScreen(window, ref origin);
        return new System.Drawing.Point(bounds.Left + (bounds.Width / 2), (bounds.Top + origin.Y) / 2);
    }

    /// <summary>
    /// <see cref="ClickTitleBarTimed"/>'s click on <paramref name="window"/>, made as the lead's spike made it on this desktop
    /// (FlaUI's Mouse.Position, Mouse.Down, Mouse.Up, without Mouse.Click's wait against a double click, which only sleeps):
    /// once the down is sent, the up is always sent too; an up that fails is sent once more before the failure leaves, so
    /// that the button is never left down. With <paramref name="inFrontJustBefore"/> (the start in front's click), it is
    /// called once the pointer is on the point, right before the down: when it answers true (the window is in front by
    /// then) no button is sent and <see cref="TitleBarClick.InFrontJustBefore"/> says so.
    /// </summary>
    private static TitleBarClick ClickTitleBarOf(IntPtr window, ColdListener? ears, Func<bool>? inFrontJustBefore)
    {
        var point = TitleBarMiddleOf(window);
        var under = Win32.GetAncestor(Win32.WindowFromPoint(new NativeMethods.Point { X = point.X, Y = point.Y }), Win32.GaRoot);
        if (under != window)
        {
            var now = DateTimeOffset.Now;
            var ticks = Stopwatch.GetTimestamp();
            return new TitleBarClick(
                point.X,
                point.Y,
                string.Create(CultureInfo.InvariantCulture, $"the title bar's middle at ({point.X}, {point.Y}) lies under another window ({WindowWords(under)}), not this one: nothing was clicked"),
                now,
                now,
                ticks,
                ticks,
                ears?.Now);
        }

        Mouse.Position = point;
        if (inFrontJustBefore?.Invoke() == true)
        {
            var now = DateTimeOffset.Now;
            var ticks = Stopwatch.GetTimestamp();
            return new TitleBarClick(point.X, point.Y, null, now, now, ticks, ticks, ears?.Now, InFrontJustBefore: true);
        }

        var heard = ears?.Now;
        var beganTicks = Stopwatch.GetTimestamp();
        var began = DateTimeOffset.Now;
        Mouse.Down(MouseButton.Left);
        try
        {
            Mouse.Up(MouseButton.Left);
        }
        catch
        {
            Mouse.Up(MouseButton.Left);
            throw;
        }

        var endedTicks = Stopwatch.GetTimestamp();
        var ended = DateTimeOffset.Now;
        return new TitleBarClick(point.X, point.Y, null, began, ended, beganTicks, endedTicks, heard);
    }

    /// <summary>
    /// One real click on a title bar (<see cref="ClickTitleBarTimed"/>), or why none was made: its screen point; the refusal
    /// when another window lay over it (null when clicked); the wall clock just before the left button's down
    /// (<see cref="Began"/>) and just after its up (<see cref="Ended"/>; both the moment it was given up, for a refusal or a
    /// window in front just before the down), the same moments as Stopwatch ticks, the listener's clock just before the down
    /// (null with no listener), and whether the click was given up because the read of the foreground right before the down
    /// found the window in front (<see cref="InFrontJustBefore"/>: no button sent).
    /// </summary>
    public sealed record TitleBarClick(int X, int Y, string? Refused, DateTimeOffset Began, DateTimeOffset Ended, long BeganTicks, long EndedTicks, TimeSpan? HeardAt, bool InFrontJustBefore = false);

    /// <summary>
    /// A start of the lead's two kinds (<see cref="StartKind"/>; the ruling R1 of D487) and its record: each step with the
    /// wall clock to the millisecond (the clock of the app's log's time stamps) and the milliseconds since the main window
    /// was first seen (<see cref="Lines"/>), the reads of the foreground (<see cref="Reads"/>), whether and how the window
    /// came in front (<see cref="InFrontAt"/>, <see cref="FirstInFront"/>, <see cref="InFrontByTheClick"/>), the click
    /// (<see cref="Click"/>) and, kept behind, the app's log as the start last read it (<see cref="LogAtLastRead"/>) and
    /// LockSetForegroundWindow's results. The fact makes it, hands it to <c>Launch</c> or <c>LaunchHeard</c>, notes its lines
    /// after the launch and, kept behind, calls <see cref="Release"/> in a finally at its end; disposing it releases the lock
    /// too (once). One start per object. A start kept behind waits for the app's wait's line and a second past it (D492,
    /// design 15.14.4; the lead's ruling on F4).
    /// </summary>
    public sealed class FrontStart(StartKind kind) : IDisposable
    {
        /// <summary>Kept behind: the reads of the foreground after the window's first sight, in milliseconds (R1).</summary>
        public static IReadOnlyList<int> BehindReadsMs { get; } = [100, 500, 1_000, 3_000];

        /// <summary>
        /// Kept behind: how long after the window's first sight the start waits for the app's wait's line (D492, design
        /// 15.14.2's log: <c>Start focus front: the window is not in front; the start focus waits for its front.</c>) when the
        /// log read at the last of <see cref="BehindReadsMs"/> does not hold one (the lead's ruling on F4): a correct app may
        /// show its first-run screen later than that. With no wait's line by then, the start ends its waiting, noted, and the
        /// fact clicks all the same.
        /// </summary>
        public const int BehindLineWithinMs = 15_000;

        /// <summary>
        /// Kept behind: once the app's log holds its wait's line, the looks go on until the later of +3,000 ms and the line's
        /// stamp plus this many milliseconds (the stamp taken against <see cref="FirstSeenAt"/>, both wall clocks), and never
        /// past <see cref="BehindLineWithinMs"/> plus this after the first sight: so that at least a second of the app's wait,
        /// about thirty of its reads, is seen before the click (D492, design 15.14.4).
        /// </summary>
        public const int BehindPastTheWaitLineMs = 1_000;

        /// <summary>Kept behind: during the wait for the app's wait's line and past it a look this often, in milliseconds, each one read of the foreground and one of the app's log.</summary>
        public const int BehindLookEveryMs = 100;

        /// <summary>In front: the reads of the foreground after the click's end, in milliseconds (R1).</summary>
        public static IReadOnlyList<int> FrontReadsAfterClickMs { get; } = [50, 200];

        /// <summary>LockSetForegroundWindow's codes.</summary>
        private const uint LsfwLock = 1;

        private const uint LsfwUnlock = 2;

        /// <summary>How long the main window may take to be seen: FlaUI's GetMainWindow's wait in <c>Start</c>.</summary>
        private static readonly TimeSpan WindowWithin = TimeSpan.FromSeconds(30);

        /// <summary>The main window's handle polled this often (R1; Thread.Sleep's own granularity makes it about 15 ms on Windows).</summary>
        private static readonly TimeSpan PollEvery = TimeSpan.FromMilliseconds(10);

        private readonly List<(long Ticks, DateTimeOffset Wall, string Text)> _marks = [];
        private readonly List<ColdFrontRead> _reads = [];

        private long? _firstSeenTicks;
        private int _processId;
        private bool _begun;

        /// <summary>Whether LSFW_LOCK succeeded and LSFW_UNLOCK was not called yet: <see cref="Release"/> calls it then.</summary>
        private bool _lockHeld;

        /// <summary>LSFW_LOCK's last error when it failed; 0 otherwise.</summary>
        private int _lockError;

        /// <summary>In front: the first read after the click's end that found the window in front; null when none did.</summary>
        private ColdFrontRead? _inFrontAfterTheClick;

        /// <summary><see cref="Release"/>'s line, once it was called.</summary>
        private string? _released;

        public StartKind Kind { get; } = kind;

        /// <summary>The listener whose clock the click's time is read on too (<c>LaunchHeard</c> sets it); null without one.</summary>
        internal ColdListener? Listener { get; set; }

        /// <summary>
        /// What is begun at the main window's first sight, before any other step of the start: called with the app's process
        /// id, it must return at once, with its words, which <see cref="Lines"/> marks at the moment it was called. For
        /// <c>Cold_first_run_registering</c>: the listener's registration on a thread of its own
        /// (<see cref="ColdRegistration.Begin"/>), its UI Automation calls beside the start's steps, which stay Win32 alone.
        /// Null: nothing is begun.
        /// </summary>
        internal Func<int, string>? AtFirstSight { get; set; }

        /// <summary>The main window's handle as first seen (Process.MainWindowHandle); zero until then.</summary>
        public IntPtr Window { get; private set; }

        /// <summary>The wall clock at the main window's first sight; null until then.</summary>
        public DateTimeOffset? FirstSeenAt { get; private set; }

        /// <summary>The wall clock of the first read of the foreground that found the app's window in front; null when none did.</summary>
        public DateTimeOffset? InFrontAt { get; private set; }

        /// <summary>The first read of the foreground that found the app's window in front (its words, and how long after the window's first sight it was made); null when none did.</summary>
        public ColdFrontRead? FirstInFront { get; private set; }

        /// <summary>In front: whether the window came in front by the click (true) or by itself (false); null when no read found it in front.</summary>
        public bool? InFrontByTheClick { get; private set; }

        /// <summary>In front: the click on the title bar, made or refused; null when none was needed, when it was given up (the window in front just before its down), or the steps stopped before it.</summary>
        public TitleBarClick? Click { get; private set; }

        /// <summary>Kept behind: LSFW_LOCK's result; null before it was called, and for a start in front.</summary>
        public bool? Locked { get; private set; }

        /// <summary>Every read of the foreground made after the window's first sight, in order (<see cref="ReadForeground"/>).</summary>
        public IReadOnlyList<ColdFrontRead> Reads => _reads;

        /// <summary>
        /// Kept behind: the app's log as the start last read it with success: at the read +3,000 ms after the window's first
        /// sight, or at the last of the looks after it, of the wait for the app's wait's line and past it, the look that ended
        /// the waiting at once among them (D492; <see cref="LogReadAfterFirstSeenMs"/> says when); null when no read of it
        /// succeeded (<see cref="LogReadFailure"/> says why).
        /// </summary>
        public IReadOnlyList<string>? LogAtLastRead { get; private set; }

        /// <summary>Kept behind: how long after the window's first sight <see cref="LogAtLastRead"/> was read, in milliseconds; null when it was not.</summary>
        public double? LogReadAfterFirstSeenMs { get; private set; }

        /// <summary>Kept behind: why the start's last read of the app's log failed; null when it succeeded, or before.</summary>
        public string? LogReadFailure { get; private set; }

        /// <summary>The steps in run.txt's words: the wall clock in the log's format, the milliseconds since the window was first seen, what was done or read.</summary>
        public IReadOnlyList<string> Lines =>
            [.. _marks.Select(mark => string.Create(CultureInfo.InvariantCulture, $"{mark.Wall.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture)} ({Since(mark.Ticks)}): {mark.Text}"))];

        /// <summary>What the start came to, in words, for run.txt: how the window came in front, or that it was kept behind.</summary>
        public string Summary => Kind switch
        {
            StartKind.InFront when InFrontByTheClick == false => string.Create(CultureInfo.InvariantCulture, $"the window came in front by itself: the first read that found it in front was the read {FirstInFront?.When}, at {Wall(InFrontAt)}, {FirstInFront?.AfterFirstSeenMs:0.0} ms after the window was first seen (it may have been in front before that read), with no click"),
            StartKind.InFront when InFrontByTheClick == true => string.Create(CultureInfo.InvariantCulture, $"the window came in front by the click on its title bar: the first read after the click that found it in front was the read {_inFrontAfterTheClick?.When}, at {Wall(_inFrontAfterTheClick?.At)}, {_inFrontAfterTheClick?.AfterFirstSeenMs:0.0} ms after the window was first seen"),
            StartKind.InFront when Click?.Refused is { } refused => $"the window is not in front: the click on its title bar was refused, {refused}",
            StartKind.InFront when Click is not null => "the window is not in front: no read after the click on its title bar found it in front",
            StartKind.InFront => "the window is not in front: the start's steps stopped before their end",
            _ => string.Create(CultureInfo.InvariantCulture, $"kept behind: {_reads.Count(read => read.InFront)} of {_reads.Count} read(s) of the foreground after the window was first seen found the app's window in front; LSFW_LOCK {(Locked is { } locked ? locked ? "succeeded" : "failed" : "was not called")}; {(LogReadAfterFirstSeenMs is { } logMs ? string.Create(CultureInfo.InvariantCulture, $"the app's log last read {logMs:0.0} ms after the window was first seen, holding {ColdHearing.StartFocusLines(LogAtLastRead ?? []).Count} start focus line(s) and {WaitLinesIn(LogAtLastRead ?? [])} wait's line(s)") : "the app's log not read")}"),
        };

        /// <summary>The app's wait's lines among <paramref name="lines"/> (D492: <see cref="ColdStartFrontKind.NotInFront"/>).</summary>
        private static int WaitLinesIn(IReadOnlyList<string> lines) =>
            ColdHearing.StartFrontLines(lines).Count(line => line.Kind == ColdStartFrontKind.NotInFront);

        /// <summary>
        /// Kept behind, at the fact's end, in a finally: LockSetForegroundWindow(LSFW_UNLOCK) when LSFW_LOCK succeeded, its
        /// result, with the last error when it is false (it fails when the lock is gone already: a click on a background
        /// window takes it away); when LSFW_LOCK failed, no call, and the line says that no lock was held. Returns the line for
        /// run.txt; a second call returns the first's line and calls nothing.
        /// </summary>
        public string Release()
        {
            if (_released is not null)
            {
                return _released;
            }

            if (!_lockHeld)
            {
                _released = Kind != StartKind.KeptBehind
                    ? "at the fact's end: no lock to release (a start in front calls no LockSetForegroundWindow)"
                    : Locked is null
                        ? "at the fact's end: LockSetForegroundWindow(LSFW_UNLOCK) not called: LSFW_LOCK was never called (the launch did not get to Process.Start)"
                        : string.Create(CultureInfo.InvariantCulture, $"at the fact's end: LSFW_UNLOCK not called: LSFW_LOCK failed (error {_lockError}), no lock was held");
                return _released;
            }

            _lockHeld = false;
            var unlocked = FrontNative.LockSetForegroundWindow(LsfwUnlock);
            var error = unlocked ? 0 : Marshal.GetLastPInvokeError();
            _released = string.Create(CultureInfo.InvariantCulture, $"at the fact's end: LockSetForegroundWindow(LSFW_UNLOCK): {unlocked}{(unlocked ? string.Empty : $" (error {error}; it fails when the lock is gone already, as a click on a background window takes it away)")}");
            return _released;
        }

        public void Dispose() => Release();

        /// <summary>
        /// One read of the foreground, Win32 alone (GetForegroundWindow, its root by GetAncestor, the root's class and
        /// process; no message is sent to any window), kept in <see cref="Reads"/> with its wall clock and noted; returns
        /// whether the root is the app's main window. Made by the start's steps, and by a fact after them
        /// (<c>Cold_first_run_behind</c>'s read just before its click). <paramref name="origin"/>, Stopwatch ticks, makes the
        /// line say how long after it the read was made.
        /// </summary>
        public bool ReadForeground(string when, long? origin = null)
        {
            var ticks = Stopwatch.GetTimestamp();
            var wall = DateTimeOffset.Now;
            var foreground = Win32.GetForegroundWindow();
            var root = foreground == IntPtr.Zero ? IntPtr.Zero : Win32.GetAncestor(foreground, Win32.GaRoot);
            var front = Window != IntPtr.Zero && root == Window;
            var words = ForegroundWords(foreground, root);
            var after = origin is { } from ? string.Create(CultureInfo.InvariantCulture, $" ({Milliseconds(ticks - from):0.0} ms after it)") : string.Empty;
            Mark(ticks, wall, $"the foreground read {when}{after}: {words}, front={front}");
            if (_firstSeenTicks is { } seen)
            {
                var read = new ColdFrontRead(when, Milliseconds(ticks - seen), front, words, wall);
                _reads.Add(read);
                if (front && InFrontAt is null)
                {
                    InFrontAt = wall;
                    FirstInFront = read;
                }
            }

            return front;
        }

        /// <summary>
        /// Right before <c>Process.Start</c>: kept behind, LockSetForegroundWindow(LSFW_LOCK), its result noted with the last
        /// error when it is false (from then on <see cref="Release"/> calls LSFW_UNLOCK when it succeeded, and says that no
        /// lock was held when it failed); then the foreground read (noted, not kept: the window does not exist yet) and the
        /// start's begin noted. Once per object.
        /// </summary>
        internal void BeforeTheStart()
        {
            if (_begun)
            {
                throw new InvalidOperationException("A FrontStart makes one start: make a new one for each launch.");
            }

            _begun = true;
            if (Kind == StartKind.KeptBehind)
            {
                var locked = FrontNative.LockSetForegroundWindow(LsfwLock);
                var error = locked ? 0 : Marshal.GetLastPInvokeError();
                Locked = locked;
                _lockHeld = locked;
                _lockError = error;
                Mark(string.Create(CultureInfo.InvariantCulture, $"LockSetForegroundWindow(LSFW_LOCK) before Process.Start: {locked}{(locked ? string.Empty : $" (error {error}: the test process has no right to the foreground; the app starts behind whatever is in front all the same)")}"));
            }

            ReadForeground("just before Process.Start");
            Mark("Process.Start begin");
        }

        /// <summary>Right after <c>Process.Start</c> returned: its end and the app's process noted.</summary>
        internal void Started(int processId)
        {
            _processId = processId;
            Mark(string.Create(CultureInfo.InvariantCulture, $"Process.Start end, the app's process {processId}"));
        }

        /// <summary>
        /// The start's steps after <c>Process.Start</c>, Win32 alone, before any UI Automation call: the main window's handle
        /// polled every <see cref="PollEvery"/> (Process.Refresh, Process.MainWindowHandle) until it is not zero, then
        /// <see cref="AtFirstSight"/> when given, then <see cref="StartKind"/>'s steps. Throws <see cref="TimeoutException"/>
        /// when no main window is seen within <see cref="WindowWithin"/>, and <see cref="InvalidOperationException"/> when the
        /// app exits first; the steps after the first sight stop, noted, when the app exits during a wait. A click that
        /// another window refuses stops nothing here: <see cref="Click"/> says so and the fact fails on it.
        /// </summary>
        internal void Run(Process process, string dataDirectory)
        {
            ArgumentNullException.ThrowIfNull(process);
            SeeTheWindow(process);
            if (AtFirstSight is { } atFirstSight)
            {
                var ticks = Stopwatch.GetTimestamp();
                var wall = DateTimeOffset.Now;
                Mark(ticks, wall, atFirstSight(process.Id));
            }

            if (Kind == StartKind.InFront)
            {
                BringInFront(process);
            }
            else
            {
                KeepBehind(process, dataDirectory);
            }
        }

        /// <summary>The main window's first sight: Process.MainWindowHandle polled, as the lead's spike polled it (Refresh each time).</summary>
        private void SeeTheWindow(Process process)
        {
            var started = Stopwatch.GetTimestamp();
            var polls = 0;
            while (true)
            {
                process.Refresh();
                if (process.HasExited)
                {
                    var exited = string.Create(CultureInfo.InvariantCulture, $"The app exited with code {process.ExitCode} before its main window was seen ({polls} polls).");
                    Mark(exited);
                    throw new InvalidOperationException(exited);
                }

                var handle = process.MainWindowHandle;
                var ticks = Stopwatch.GetTimestamp();
                var wall = DateTimeOffset.Now;
                polls++;
                if (handle != IntPtr.Zero)
                {
                    Window = handle;
                    FirstSeenAt = wall;
                    _firstSeenTicks = ticks;
                    Mark(ticks, wall, string.Create(CultureInfo.InvariantCulture, $"the main window first seen: hwnd=0x{handle.ToInt64():X} class \"{ClassOf(handle)}\" visible={Win32.IsWindowVisible(handle)} after {polls} polls, {Milliseconds(ticks - started):0.0} ms after Process.Start"));
                    return;
                }

                if (Milliseconds(ticks - started) >= WindowWithin.TotalMilliseconds)
                {
                    var missing = string.Create(CultureInfo.InvariantCulture, $"The app's main window did not appear within {WindowWithin.TotalSeconds:0} seconds ({polls} polls of Process.MainWindowHandle).");
                    Mark(missing);
                    throw new TimeoutException(missing);
                }

                Thread.Sleep(PollEvery);
            }
        }

        /// <summary>
        /// In front (R1): the foreground read at the first sight, topmost without activation, one read; when not in front, one
        /// real click on the title bar, the foreground read once more right before its down (the click given up when the window
        /// is in front by then), and two reads after its end.
        /// </summary>
        private void BringInFront(Process process)
        {
            ReadForeground("at the window first seen");
            MakeTopmost();
            if (ReadForeground("after the window was made topmost"))
            {
                InFrontByTheClick = false;
                Mark("in front by itself: no click");
                return;
            }

            var click = ClickTitleBarOf(Window, Listener, () => ReadForeground("just before the click's down"));
            if (click.InFrontJustBefore)
            {
                InFrontByTheClick = false;
                Mark(click.BeganTicks, click.Began, "in front by itself, just before the click: the click given up, no button sent");
                return;
            }

            Click = click;
            if (click.Refused is { } refused)
            {
                Mark(click.BeganTicks, click.Began, $"no click: {refused}");
                return;
            }

            Mark(click.BeganTicks, click.Began, string.Create(CultureInfo.InvariantCulture, $"one real click on the title bar's middle at ({click.X}, {click.Y}): the left button's down about to be sent{(click.HeardAt is { } heard ? string.Create(CultureInfo.InvariantCulture, $", the listener's clock {heard.TotalMilliseconds:0} ms") : string.Empty)}"));
            Mark(click.EndedTicks, click.Ended, "the left button's up sent: the click's end");
            foreach (var offset in FrontReadsAfterClickMs)
            {
                if (!SleepUntil(process, click.EndedTicks + Ticks(offset), string.Create(CultureInfo.InvariantCulture, $"the wait for the read +{offset} ms after the click's end")))
                {
                    return;
                }

                if (ReadForeground(string.Create(CultureInfo.InvariantCulture, $"+{offset} ms after the click's end"), click.EndedTicks) && InFrontByTheClick is null)
                {
                    InFrontByTheClick = true;
                    _inFrontAfterTheClick = _reads[^1];
                }
            }
        }

        /// <summary>
        /// Kept behind (R1, the lead's ruling on F4, and D492's wait, design 15.14.4): the read at the first sight, topmost
        /// without activation, no click, the reads at +100 to +3,000 ms, the app's log at the last. Then the app's wait's line:
        /// while the log holds none, a look every <see cref="BehindLookEveryMs"/> ms until <see cref="BehindLineWithinMs"/> ms
        /// after the first sight; once it holds one, the looks go on until the later of +3,000 ms and the line's stamp plus
        /// <see cref="BehindPastTheWaitLineMs"/> (<see cref="PastTheWaitLine"/>), so that the click comes a second into the
        /// app's wait at least. Each look one read of the foreground (kept with the others: the fact's condition reads every
        /// one) and one of the log. A look's line in either form, an in-front or front line, a close's or a failed read's line
        /// seen meanwhile ends the waiting at once, noted (<see cref="EndsTheWaiting"/>), so that a product that looks behind
        /// fails fast, judged before the click. With no wait's line by <see cref="BehindLineWithinMs"/>, the waiting ends,
        /// noted, and the fact clicks all the same.
        /// </summary>
        private void KeepBehind(Process process, string dataDirectory)
        {
            var seen = _firstSeenTicks!.Value;
            ReadForeground("at the window first seen");
            MakeTopmost();
            foreach (var offset in BehindReadsMs)
            {
                var when = string.Create(CultureInfo.InvariantCulture, $"+{offset:#,0} ms after the window first seen");
                if (!SleepUntil(process, seen + Ticks(offset), $"the wait for the read {when}"))
                {
                    return;
                }

                ReadForeground(when, seen);
            }

            var last = BehindReadsMs[^1];
            var lastRead = string.Create(CultureInfo.InvariantCulture, $"at the read +{last:#,0} ms after the window first seen");
            var read = ReadTheLog(dataDirectory, seen, lastRead, noteSuccess: true);
            if (EndsTheWaiting(read, lastRead))
            {
                return;
            }

            double? until = null;
            if (read is { Waits: > 0 })
            {
                until = PastTheWaitLine(read, last, lastRead);
                if (until <= last)
                {
                    Mark(string.Create(CultureInfo.InvariantCulture, $"the looks past the wait's line end at the read +{last:#,0} ms after the window first seen: the click may come"));
                    return;
                }
            }
            else
            {
                Mark(string.Create(CultureInfo.InvariantCulture, $"the app's log {(read is null ? "could not be read, so it holds no known" : "holds no")} wait's line (\"{ColdHearing.StartFrontNotInFront}\", D492): the start waits for one, a look every {BehindLookEveryMs} ms until {BehindLineWithinMs:#,0} ms after the window first seen, each look one read of the foreground (Win32 alone) and one of the app's log file"));
            }

            for (var at = last + BehindLookEveryMs; ; at += BehindLookEveryMs)
            {
                if (until is null && at > BehindLineWithinMs)
                {
                    Mark(string.Create(CultureInfo.InvariantCulture, $"the wait for the app's wait's line ran out at {BehindLineWithinMs:#,0} ms after the window first seen: the app's log as last read{(LogReadAfterFirstSeenMs is { } logMs ? string.Create(CultureInfo.InvariantCulture, $", {logMs:0.0} ms after the window first seen,") : string.Empty)} holds none; the fact clicks all the same"));
                    return;
                }

                var look = until is null ? "a look of the wait for the app's wait's line" : "a look past the wait's line";
                var when = string.Create(CultureInfo.InvariantCulture, $"+{at:#,0} ms after the window first seen ({look})");
                if (!SleepUntil(process, seen + Ticks(at), $"the wait for the look {when}"))
                {
                    return;
                }

                ReadForeground(when, seen);
                read = ReadTheLog(dataDirectory, seen, $"at the look {when}", noteSuccess: false);
                if (EndsTheWaiting(read, $"at the look {when}"))
                {
                    return;
                }

                if (until is null && read is { Waits: > 0 })
                {
                    until = PastTheWaitLine(read, at, $"at the look {when}");
                }

                if (until is { } end && at >= end)
                {
                    Mark(string.Create(CultureInfo.InvariantCulture, $"the looks past the wait's line end at the look +{at:#,0} ms after the window first seen: the click may come"));
                    return;
                }
            }
        }

        /// <summary>
        /// Kept behind: once the app's log holds its wait's line, until when the looks go on, in milliseconds after the
        /// window's first sight: the later of +3,000 ms (the last of <see cref="BehindReadsMs"/>) and the line's stamp plus
        /// <see cref="BehindPastTheWaitLineMs"/>, the stamp taken against <see cref="FirstSeenAt"/> (both wall clocks; the
        /// look's own time, <paramref name="foundAtMs"/>, for a line with no stamp), and never past
        /// <see cref="BehindLineWithinMs"/> plus <see cref="BehindPastTheWaitLineMs"/>; marked with the line's stamp.
        /// </summary>
        private double PastTheWaitLine(BehindLogRead read, double foundAtMs, string when)
        {
            var stampMs = read.FirstWaitAt is { } stamp && FirstSeenAt is { } sight ? (stamp - sight).TotalMilliseconds : (double?)null;
            var until = Math.Min(Math.Max(BehindReadsMs[^1], (stampMs ?? foundAtMs) + BehindPastTheWaitLineMs), BehindLineWithinMs + BehindPastTheWaitLineMs);
            var stamped = stampMs is { } ms
                ? string.Create(CultureInfo.InvariantCulture, $"stamped {Wall(read.FirstWaitAt)}, {ms:+0;-0;0} ms from the window's first sight (the log cuts its stamps to whole milliseconds)")
                : "with no stamp, so the look's own time stands for it";
            Mark(string.Create(CultureInfo.InvariantCulture, $"the app's log read {when} holds {read.Waits} wait's line(s), the first {stamped}: the looks go on until +{until:#,0} ms after the window first seen (the later of +{BehindReadsMs[^1]:#,0} ms and {BehindPastTheWaitLineMs:#,0} ms past that line, at most +{BehindLineWithinMs + BehindPastTheWaitLineMs:#,0} ms), so that a second of the app's wait is seen before the click"));
            return until;
        }

        /// <summary>
        /// Kept behind: whether one read of the app's log (<paramref name="read"/>, null when it failed) ends the waiting at
        /// once, marked with what it holds: a look's line in either form (the look ran behind), an in-front or front line (the
        /// app read itself in front behind another window), a close's line or a failed read's line (D492, design 15.14.4), so
        /// that a product that looks behind is judged before the click with no wait of seconds.
        /// </summary>
        private bool EndsTheWaiting(BehindLogRead? read, string when)
        {
            if (read is null || (read.Looks == 0 && read.Ending.Count == 0))
            {
                return false;
            }

            var held = read.Ending.Select(line => $"the front line {ColdHearing.StartFrontLineInWords(line)}").ToList();
            if (read.Looks > 0)
            {
                held.Insert(0, string.Create(CultureInfo.InvariantCulture, $"{read.Looks} start focus line(s), the first {read.FirstLook}"));
            }

            Mark($"the app's log read {when} holds {string.Join("; ", held)}: the waiting ends at once, so that a start that looked behind is judged before the click (D492, design 15.14.4)");
            return true;
        }

        /// <summary>
        /// Kept behind: what one read of the app's log found (<see cref="ReadTheLog"/>; D492, design 15.14.4): its look's lines
        /// in either form (<see cref="ColdHearing.StartFocusLines"/>) and the first in words, its wait's lines and the first's
        /// stamp, and its front lines that end the waiting at once (in front at the look, in front after the wait, the
        /// window's close, a failed read), in their order.
        /// </summary>
        private sealed record BehindLogRead(int Looks, string? FirstLook, int Waits, DateTimeOffset? FirstWaitAt, IReadOnlyList<ColdStartFrontLine> Ending);

        /// <summary>
        /// Kept behind: one read of the app's log file (no window is asked), kept as <see cref="LogAtLastRead"/> with its time
        /// from the first sight; returns what it holds (<see cref="BehindLogRead"/>: the counts of look's lines and of wait's
        /// lines, the first wait's line's stamp, and the lines that end the waiting), or null when the read failed (noted, with
        /// why, in <see cref="LogReadFailure"/>). A read that succeeded is noted when <paramref name="noteSuccess"/>.
        /// </summary>
        private BehindLogRead? ReadTheLog(string dataDirectory, long seen, string when, bool noteSuccess)
        {
            var ticks = Stopwatch.GetTimestamp();
            var wall = DateTimeOffset.Now;
            try
            {
                var lines = AppLogFile.ReadLines(dataDirectory);
                LogAtLastRead = lines;
                LogReadAfterFirstSeenMs = Milliseconds(ticks - seen);
                LogReadFailure = null;
                var looks = ColdHearing.StartFocusLines(lines);
                var front = ColdHearing.StartFrontLines(lines);
                var waits = front.Where(line => line.Kind == ColdStartFrontKind.NotInFront).ToList();
                var ending = front.Where(line => line.Kind is ColdStartFrontKind.InFront or ColdStartFrontKind.InFrontAfter or ColdStartFrontKind.Closed or ColdStartFrontKind.ReadFailed).ToList();
                if (noteSuccess)
                {
                    Mark(ticks, wall, string.Create(CultureInfo.InvariantCulture, $"the app's log read {when}: {lines.Count} line(s), {ColdHearing.SpeechLines(lines).Count} of them speech lines, {looks.Count} start focus line(s), {waits.Count} wait's line(s) and {front.Count - waits.Count} other front line(s)"));
                }

                return new BehindLogRead(looks.Count, looks.Count > 0 ? ColdHearing.StartFocusLineInWords(looks[0]) : null, waits.Count, waits.Count > 0 ? waits[0].At : null, ending);
            }
            catch (IOException ex)
            {
                LogReadFailure = $"{ex.GetType().Name}: {ex.Message}";
                Mark(ticks, wall, $"the app's log could not be read {when}: {LogReadFailure}");
                return null;
            }
        }

        /// <summary>
        /// SetWindowPos(HWND_TOPMOST, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE): the z-order alone, so that a click on the title
        /// bar lands above another program's window. The call is handled by the app's UI thread and waits for it, with no
        /// time-out of its own (the file's head): its begin is marked before it, its return with its result and its duration
        /// after it.
        /// </summary>
        private void MakeTopmost()
        {
            var began = Stopwatch.GetTimestamp();
            Mark(began, DateTimeOffset.Now, "the topmost call begins: SetWindowPos(HWND_TOPMOST, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE) on the app's window, which waits for the app's UI thread");
            var topmost = NativeMethods.SetWindowPos(Window, NativeMethods.HwndTopMost, 0, 0, 0, 0, NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate);
            var error = topmost ? 0 : Marshal.GetLastPInvokeError();
            var ended = Stopwatch.GetTimestamp();
            Mark(ended, DateTimeOffset.Now, string.Create(CultureInfo.InvariantCulture, $"the topmost call returned after {Milliseconds(ended - began):0.0} ms: the window made topmost without activation: {topmost}{(topmost ? string.Empty : $" (error {error})")}"));
        }

        /// <summary>Waits until <paramref name="target"/> (Stopwatch ticks); false, noted, when the app exited first.</summary>
        private bool SleepUntil(Process process, long target, string what)
        {
            while (true)
            {
                if (process.HasExited)
                {
                    Mark(string.Create(CultureInfo.InvariantCulture, $"the app exited during {what}, code {process.ExitCode}: the start's steps stop here"));
                    return false;
                }

                var left = target - Stopwatch.GetTimestamp();
                if (left <= 0)
                {
                    return true;
                }

                Thread.Sleep((int)Math.Clamp(Milliseconds(left), 1, 50));
            }
        }

        /// <summary>
        /// The foreground in words, read without a message: its handle, its root, the root's class, its process's name and
        /// id, and whose it is (the app's main window, another window of the app's process, a window of the test's process,
        /// or another program's). No window's title: run.txt names no other program's text.
        /// </summary>
        private string ForegroundWords(IntPtr foreground, IntPtr root)
        {
            if (foreground == IntPtr.Zero)
            {
                return "none (GetForegroundWindow gave 0)";
            }

            _ = FrontNative.GetWindowThreadProcessId(root, out var process);
            var whose = root == Window && Window != IntPtr.Zero ? "the app's main window"
                : _processId != 0 && process == (uint)_processId ? "another window of the app's process"
                : process == (uint)Environment.ProcessId ? "a window of the test's process"
                : "another program's window";
            return string.Create(CultureInfo.InvariantCulture, $"hwnd=0x{foreground.ToInt64():X} root=0x{root.ToInt64():X} class \"{ClassOf(root)}\" of {ProcessName(process)} ({process}), {whose}");
        }

        /// <summary>The wall clock and the time since the first sight of each step, kept for <see cref="Lines"/>.</summary>
        private void Mark(string text) => Mark(Stopwatch.GetTimestamp(), DateTimeOffset.Now, text);

        private void Mark(long ticks, DateTimeOffset wall, string text) => _marks.Add((ticks, wall, text));

        /// <summary>A step's time from the window's first sight, in words.</summary>
        private string Since(long ticks) => _firstSeenTicks is { } seen
            ? string.Create(CultureInfo.InvariantCulture, $"{Milliseconds(ticks - seen):+0.0;-0.0;0.0} ms from the window first seen")
            : "the window never seen";

        private static string Wall(DateTimeOffset? at) => at is { } wall ? wall.ToString(ColdHearing.LogTimeFormat, CultureInfo.InvariantCulture) : "no time";

        private static double Milliseconds(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

        private static long Ticks(double milliseconds) => (long)(milliseconds * Stopwatch.Frequency / 1000.0);

        /// <summary>A window's class name (GetClassName, no message); empty when it cannot be read.</summary>
        private static string ClassOf(IntPtr window)
        {
            var name = new System.Text.StringBuilder(256);
            return Win32.GetClassNameW(window, name, name.Capacity) > 0 ? name.ToString() : string.Empty;
        }

        /// <summary>A process's name by its id, for run.txt; "(not read)" when it cannot be read (ended, or none).</summary>
        private static string ProcessName(uint processId)
        {
            try
            {
                using var process = Process.GetProcessById((int)processId);
                return process.ProcessName;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                return "(not read)";
            }
        }
    }

    /// <summary>The Win32 calls of the two kinds of start beside <see cref="Win32"/>'s and <see cref="NativeMethods"/>' own: the foreground's lock, and a window's process.</summary>
    private static class FrontNative
    {
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool LockSetForegroundWindow(uint lockCode);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    }
}
