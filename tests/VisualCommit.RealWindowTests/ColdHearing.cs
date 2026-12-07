// The cold listener's rules (Phase8aColdListener; D474 (3), D477; docs/phase-8a-design.md 15.4.2, 15.4.3): what a screen
// reader that never reads below what UI Automation hands it is told by one event; which processes on the desktop would
// make such a listen warm; the one-channel rule a step meets on Windows with the app's backend (a row moved with the
// focus in the graph by one focus event onto the row's list item, a text that takes no focus by one notification from
// the app's speech window, no live region's event anywhere) and its mode without the backend (ColdRoute.LiveRegions,
// the fallback fact's); what is judged after a fact's last step; Windows' Open dialog's own events left out of Choose's
// step; the turns rule of the row's two cursors; keys pressed in one input; the log rule; the app's speech lines read by
// their fixed words, and the speech front's five failure Warnings (D487); the start focus of the first-run screen that
// the first-run facts judge (D490, docs/phase-8a-design.md 15.13.4: StartFocusProblems, its log lines and the screen's
// message), the app's front lines, which say whether the window was in front at the look and how long it waited for its
// front (D492, docs/phase-8a-design.md 15.14.4: StartFrontProblems, at a start in front and at the start kept behind),
// and before the click of a start kept behind BeforeTheClickProblems (D492: no focus event, no look and one wait's line
// while behind); the Windows the notifications need; the
// class's order; the walk of part U's Narrator steps 3 to 8 as display rows; the labels a commit's words are built from;
// the report's words of the two rows part U does not name; and the words of run.txt and of a fact's verdict. Pure: no
// window, no app, no UI Automation call, no clock; ColdListenerRuleTests holds every rule with made-up events.
using System.Globalization;
using System.Text.RegularExpressions;
using VisualCommit.App.ViewModels.Graph;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.RealWindowTests;

/// <summary>The kinds of event the cold listener records (<see cref="RealApp.ColdListener"/>).</summary>
public enum ColdEventKind
{
    /// <summary>UI Automation's focus-changed event (20005), registered system-wide.</summary>
    Focus,

    /// <summary>A LiveRegionChanged event (20024), on the desktop's subtree.</summary>
    LiveRegion,

    /// <summary>A Notification event (20035, Windows 10 1709 and later), on the desktop's subtree.</summary>
    Notification,

    /// <summary>A StructureChanged event on the window's subtree: recorded, never counted.</summary>
    Structure,

    /// <summary>A property change (Name, HelpText, ItemStatus, the Selection pattern's Selection) on the window's subtree: recorded, never counted.</summary>
    Property,
}

/// <summary>
/// What a screen reader that reads only what UI Automation hands it would speak for one event, by the cold listener's
/// rules: (F) a focus change onto the graph's row, (N) a notification, (L) a polite or assertive live region; or nothing.
/// The classification is route-agnostic (design 15.4.1): a run on the old code reads by the same rules as one on the fix.
/// </summary>
public enum ColdHeard
{
    None,

    /// <summary>(F): a focus event from the app whose sender is a ListItem <c>GraphSelectedRow</c>; it speaks the sender's name.</summary>
    Focus,

    /// <summary>(N): a Notification from the app; it speaks the display string.</summary>
    Notification,

    /// <summary>(L): a LiveRegionChanged from the app whose sender's LiveSetting is Polite or Assertive; it speaks the sender's name, read after the event.</summary>
    LiveRegion,
}

/// <summary>
/// The route a launch has (design 15.4.2): <see cref="Backend"/>, the app's backend, which raises notifications on Windows
/// 10 1709 and later and keeps every announced element's live setting Off (every fact but the fallback's);
/// <see cref="LiveRegions"/>, no backend (<c>VISUALCOMMIT_SPEECH=off</c>), as on macOS and Linux, where the polite live
/// regions speak (<c>Fallback_live_regions</c>).
/// </summary>
public enum ColdRoute
{
    Backend,
    LiveRegions,
}

/// <summary>
/// One event as the cold listener recorded it: its kind, when it came (from the listener's start), and what was read of
/// its sender outside the handler, from the sender's own properties only. A sender of another process gets its process
/// id read alone. <see cref="RealApp.NotReadable"/> stands for a read that failed.
/// </summary>
public sealed record ColdEvent
{
    public required ColdEventKind Kind { get; init; }

    /// <summary>When the event came, from the listener's start.</summary>
    public required TimeSpan At { get; init; }

    /// <summary>When its sender's properties were read, from the listener's start: by the listener's reader, as the event arrived.</summary>
    public TimeSpan ReadAt { get; init; }

    /// <summary>The sender's process id; null when it could not be read (the sender's own properties are then read as an app's are, and the event is never counted).</summary>
    public int? ProcessId { get; init; }

    /// <summary>Whether the sender is the app's (its process id the app's process's).</summary>
    public bool FromApp { get; init; }

    public string? AutomationId { get; init; }

    /// <summary>FlaUI's name of the control type: <c>ListItem</c>, <c>List</c>, <c>Text</c>.</summary>
    public string? ControlType { get; init; }

    public string? ClassName { get; init; }

    /// <summary>The sender's name, read by the listener's reader as the event arrived, the first of its reads (<see cref="NameReadAt"/>).</summary>
    public string? Name { get; init; }

    /// <summary>
    /// When the reader had read the sender's name, from the listener's start: the first of its reads of an app's sender;
    /// null where it was not recorded (a sender of another program). A row's cursor answers its name from the graph's state
    /// at the read, so keys in one input judge an earlier (F)'s words only where its name was read before the next (F) came
    /// (<see cref="ColdHearing.NameReadBeforeTheNext"/>).
    /// </summary>
    public TimeSpan? NameReadAt { get; init; }

    /// <summary>
    /// The sender's own help text, read by the listener's reader as it reads the name, for a focus event from the app
    /// (design 15.4.2: D463 (3)'s outcomes on a button, the row's hint on <c>GraphSelectedRow</c>); null when it was not
    /// read, <see cref="RealApp.NotReadable"/> when the read failed.
    /// </summary>
    public string? HelpText { get; init; }

    /// <summary>
    /// The live setting as UI Automation reported it, read raw (<c>GetCurrentPropertyValueEx</c>) and put into words by
    /// <see cref="ColdHearing.LiveSettingName"/>: <c>Off</c>, <c>Polite</c>, <c>Assertive</c>, a number that names none of
    /// them, <c>not supported</c>, or <see cref="RealApp.NotReadable"/>. What (L) is judged by.
    /// </summary>
    public string? LiveSetting { get; init; }

    /// <summary>The live setting through FlaUI's typed property, for run.txt beside <see cref="LiveSetting"/> alone; never judged (it reads <c>Off</c> for a property not supported).</summary>
    public string? LiveSettingTyped { get; init; }

    /// <summary>The runtime id, its parts joined by dots.</summary>
    public string? RuntimeId { get; init; }

    // A notification's own arguments, as the event handed them.
    public string? NotificationKind { get; init; }

    public string? NotificationProcessing { get; init; }

    public string? DisplayString { get; init; }

    public string? ActivityId { get; init; }

    /// <summary>A property change's property and new value (<c>Name = "…"</c>), or a structure change's type (<c>ChildrenInvalidated</c>).</summary>
    public string? Detail { get; init; }

    // What Narrator's ListItem template would add to a focus event onto the row, read of the sender alone.
    public string? PositionInSet { get; init; }

    public string? SizeOfSet { get; init; }

    public string? IsSelected { get; init; }
}

/// <summary>
/// How a fact's verdict words its parts (<see cref="ColdHearing.Verdict"/>): <see cref="Cold"/>, cold steps and a
/// one-channel control that hears the element (the notice's second try among them since D489); <see cref="ColdWithLateControl"/>,
/// cold steps and a one-channel control that ran after a client had reached the app (<c>Cold_first_run</c>: the control
/// reads the screen long after its start), so a held control does not say whose a failure at the start is;
/// <see cref="WarmStepsWithControl"/>, steps not cold by design (the rows found through UI Automation) and a one-channel
/// control; <see cref="WarmWithoutControl"/>, warm by design with no control of its own (the fallback's), the held line
/// saying why; <see cref="ColdWithoutControl"/>, cold steps with no control of its own (<c>Cold_first_run_behind</c> and
/// <c>Cold_first_run_registering</c>: what they hear of a start happens once per start), the held line saying why.
/// </summary>
public enum ColdVerdictKind
{
    Cold,
    ColdWithLateControl,
    WarmStepsWithControl,
    WarmWithoutControl,
    ColdWithoutControl,
}

/// <summary>One move of part U's Narrator walk-through: its step (3 to 8), its key, and the display row it lands on; null when it moves nothing.</summary>
public sealed record ColdMove(int Step, string Key, int? Row);

/// <summary>
/// One element as UI Automation reported it to the first-run facts (D490, docs/phase-8a-design.md 15.13.4): UI Automation's
/// focused element, or one of its ancestors in the control view, read by its own properties as a screen reader reads the
/// focus and its context. Whether it is the app's (its process id the app's process's) and that process id (null when it
/// could not be read); for an element of another program nothing more is read (its id, type, name and help text null);
/// otherwise its automation id, FlaUI's name of its control type (<c>Button</c>, <c>Group</c>, <c>Pane</c>), its localized
/// control type as UI Automation gives it (<c>button</c>, <c>group</c>), its name and its help text (empty for none).
/// <see cref="RealApp.NotReadable"/> stands for a read that failed.
/// </summary>
public sealed record ColdElement(bool FromApp, int? ProcessId, string? AutomationId, string? ControlType, string? LocalizedControlType, string? Name, string? HelpText);

/// <summary>
/// What a first-run fact saw of a start up to its first key, or of a start kept behind from its click on, for
/// <see cref="ColdHearing.StartFocusProblems"/> (D490, docs/phase-8a-design.md 15.13.4): the listener's events in their
/// order; UI Automation's focused element (null when none was read); its ancestors in the control view, nearest first, as
/// far as the first that <see cref="ColdHearing.IsPassedOver"/> does not pass over; the app's log lines as they were read
/// before the first key; when a click on the title bar had to bring a window that had left the front back, the
/// listener's time just before that click (null when no such click was made); and whether exactly one focus event of the
/// app's onto the first button is required among the events (<see cref="FocusEventRequired"/>: a start kept behind from
/// its click on, where the look at the front gives the focus; D492, docs/phase-8a-design.md 15.14.4).
/// </summary>
public sealed record ColdStartSeen(IReadOnlyList<ColdEvent> Events, ColdElement? Focused, IReadOnlyList<ColdElement> Ancestors, IReadOnlyList<string> LogLines, TimeSpan? ReactivatedAt = null, bool FocusEventRequired = false);

/// <summary>What a judged rule found: its problems, each a sentence that fails the fact, and its notes, which run.txt keeps and nothing judges.</summary>
public sealed record ColdJudgement(IReadOnlyList<string> Problems, IReadOnlyList<string> Notes);

/// <summary>
/// One of the app's start focus lines (D490, docs/phase-8a-design.md 15.13.2 S1; <see cref="ColdHearing.ReadStartFocusLine"/>):
/// its entry's time stamp (null for a line with none), its level as the log writes it (<c>INF</c>, <c>DBG</c>; null for a
/// line with none), its message (the line after its time and level), and the automation id of the button that took the
/// focus (<c>Start focus: {AutomationId}.</c>) or the reason none took it (<c>Start focus: none ({reason}).</c>); both null
/// for a line in neither form. Neither form holds a word of the screen.
/// </summary>
public sealed record ColdStartFocusLine(DateTimeOffset? At, string? Level, string Message, string? Given, string? NoneReason);

/// <summary>
/// The kinds of the app's front lines (D492, docs/phase-8a-design.md 15.14.2's log; <see cref="ColdHearing.ReadStartFrontLine"/>):
/// <see cref="InFront"/> the look's read found the window in front (Debug); <see cref="NotInFront"/> it did not, and the start
/// focus waits for the front (Info, the wait's line); <see cref="InFrontAfter"/> a read ended the wait, its milliseconds the
/// wait's age (Info, the front line); <see cref="Closed"/> the window closed while it waited (Debug); <see cref="ReadFailed"/>
/// a read of the foreground threw (Warning); <see cref="Other"/> a line of the prefix in none of those forms.
/// </summary>
public enum ColdStartFrontKind
{
    InFront,
    NotInFront,
    InFrontAfter,
    Closed,
    ReadFailed,
    Other,
}

/// <summary>
/// One of the app's front lines (D492, docs/phase-8a-design.md 15.14.2's log; <see cref="ColdHearing.ReadStartFrontLine"/>): its
/// entry's time stamp (null for a line with none), its level as the log writes it (<c>DBG</c>, <c>INF</c>, <c>WRN</c>; null for
/// a line with none), its message (the line after its time and level), its kind, and for <see cref="ColdStartFrontKind.InFrontAfter"/>
/// the wait's age in whole milliseconds (null for every other kind). No form holds a word of the screen.
/// </summary>
public sealed record ColdStartFrontLine(DateTimeOffset? At, string? Level, string Message, ColdStartFrontKind Kind, long? AfterMs);

/// <summary>
/// The rule <see cref="ColdHearing.StartFrontProblems"/> judges a start's front lines by (D492, docs/phase-8a-design.md
/// 15.14.4): <see cref="InFront"/> for a start in front (<c>Cold_first_run</c>, <c>Cold_first_run_registering</c>);
/// <see cref="KeptBehind"/> for the start kept behind (<c>Cold_first_run_behind</c>).
/// </summary>
public enum ColdFrontRule
{
    InFront,
    KeptBehind,
}

/// <summary>
/// One read of the foreground in a start of the lead's two kinds (<see cref="RealApp.FrontStart"/>; the ruling R1 of D487),
/// read by Win32 alone (GetForegroundWindow, its root by GetAncestor): when it was made in words, how long after the app's
/// main window was first seen, whether the foreground window's root was the app's main window, the foreground in words, and
/// the wall clock it was made at (null where it was not kept). <see cref="ColdHearing.BehindConditionProblems"/> judges a
/// start kept behind by them; nothing here reads a window.
/// </summary>
public sealed record ColdFrontRead(string When, double AfterFirstSeenMs, bool InFront, string Foreground, DateTimeOffset? At = null);

/// <summary>
/// The app's speech lines that the cold listener reads by their fixed words (design 15.8.2's table, "The log", as D490 left
/// it, docs/phase-8a-design.md 15.13.2's "What stays"; <see cref="ColdHearing.ReadSpeechLine"/>). The lines of the start
/// texts' tries, their drop, their delivery and their guard and bound, which the app does not write since D490, read as none.
/// </summary>
public enum ColdSpeechLineKind
{
    /// <summary><c>speech: {activity}: raised, {length} characters, {processing}, hr=0x{hr:X8}, consulted ({calls}).</c></summary>
    RaisedConsulted,

    /// <summary><c>speech: {activity}: raised, {length} characters, {processing}, hr=0x{hr:X8}, not consulted ({calls}).</c></summary>
    RaisedNotConsulted,

    /// <summary>
    /// <c>speech: {activity}: withdrawn, {length} characters.</c>, read also with the tries the line counted before D490
    /// (<c>, {n} tries</c> before its full stop): D490 keeps the line (design 15.13.2, "What stays") and names no form of it.
    /// </summary>
    Withdrawn,

    /// <summary><c>speech: {activity}: held until the window is in front, {length} characters.</c></summary>
    Held,

    /// <summary><c>speech: {activity}: not raised, the window is not in front.</c></summary>
    NotRaised,

    /// <summary><c>speech: the window is in front; {n} held raised.</c></summary>
    FrontRaised,

    /// <summary>The speech window's first eight answers: <c>speech: the speech window 0x{hwnd:X} is asked for its provider ({n}).</c></summary>
    AskedFor,

    /// <summary>The speech window's end (<c>SpeechWindow</c>, unchanged): <c>speech: the speech window 0x{hwnd:X} is destroyed; {n} WM_GETOBJECT answered; disconnect hr=0x{hr:X8}.</c></summary>
    Destroyed,

    /// <summary>
    /// One of the speech front's five failure Warnings (D487, design 15.9; "speech: " since D488): the window hook not
    /// added (with an exception's type, or "(not a Win32 window)" with none), not removed, or failed; the front's handler
    /// failed; the raiser's FrontGained not left. Its words are kept in <see cref="ColdSpeechLine.Detail"/>.
    /// </summary>
    FrontFailure,
}

/// <summary>
/// One of the app's speech lines read by its fixed words (<see cref="ColdHearing.ReadSpeechLine"/>): its kind, its entry's time
/// stamp (null for a line with none), and what its placeholders held: the activity, the length, the processing, the letters
/// of the calls (<c>no call</c> for none), a count (<c>{n} held raised</c>, the answer's number, <c>{n} WM_GETOBJECT
/// answered</c>), and, for a failure of the speech front, the Warning's message as the log holds it (<see cref="Detail"/>;
/// an exception's type, no announced word).
/// </summary>
public sealed record ColdSpeechLine(ColdSpeechLineKind Kind, DateTimeOffset? At, string? Activity = null, int? Length = null,
    string? Processing = null, string? Calls = null, int? Count = null, string? Detail = null);

/// <summary>
/// A step's events split by <see cref="ColdHearing.SplitTheDialog"/>: those kept and judged, in their order; those left out
/// as Windows' Open dialog's, told by a runtime id that was read and is neither the app's window's nor below it; and those
/// left out whose runtime id could not be read, which run.txt counts apart.
/// </summary>
public sealed record DialogSplit(IReadOnlyList<ColdEvent> Kept, IReadOnlyList<ColdEvent> ByRuntimeId, IReadOnlyList<ColdEvent> RuntimeIdNotRead);

/// <summary>
/// What one step must give (design 15.4.2), for <see cref="ColdHearing.OneChannelProblems"/>: the words, the one kind that
/// carries them, for (N) its activity and processing (design 15.1.4), for (F) whether the row is selected (false for the
/// graph's entry row, D481), and for (L), in <see cref="ColdRoute.LiveRegions"/> alone, its sender's automation id.
/// <see cref="Words"/> null: the step must give no counted event with any of the step's other words, whatever the kind.
/// </summary>
public sealed record ColdExpectation(string? Words, ColdHeard Kind, string? ActivityId = null,
    string? Processing = null, bool Selected = true, string? SenderId = null);

/// <summary>
/// The cold listener's rules (docs/test-reports/phase-8a.md, "The real window (part U)" and "The Narrator walk-through by
/// hand (part U)"; docs/phase-8a-design.md 15.4.2 to 15.4.4; D477): what counts as heard, the words compared, the warm
/// clients that void a cold listen, the one-channel rule and its mode without the backend, what is judged after a fact's
/// last step, the Open dialog's own events in Choose, the turns rule, keys in one input, the log rule, the first-run
/// screen's start focus (D490, docs/phase-8a-design.md 15.13.4), the Windows needed, the facts' order, the walk, the labels
/// of a commit's words and the texts of run.txt and of the verdict.
/// </summary>
public static partial class ColdHearing
{
    /// <summary>
    /// "Add core"'s words, display row 7 of "ops" with a working change, as docs/test-reports/phase-8a.md writes them: the
    /// Narrator walk-through's step 7 ("Add core, Test Author, {date}, tag v1.0") with the date of its "Scenarios and
    /// sessions" ("Add core" <c>v1.0</c>, 12:01 on 2026-01-01), in UTC.
    /// </summary>
    public const string AddCoreWords = "Add core, Test Author, 2026-01-01 12:01, tag v1.0";

    /// <summary>
    /// "Initial commit"'s words, display row 8, End's row: the walk-through's step 5 ("Initial commit, Test Author,
    /// {date}") with the date of its "Scenarios and sessions" (12:00 on 2026-01-01), in UTC.
    /// </summary>
    public const string InitialCommitWords = "Initial commit, Test Author, 2026-01-01 12:00";

    /// <summary>The start of every line the app's speech writes to its log (design 15.1.8).</summary>
    public const string SpeechLinePrefix = "speech: ";

    /// <summary>
    /// The start of 15.1.8's Info line that a window's backend was made (<c>WindowsSpeech.TryMake</c>: "speech: notifications
    /// for the window 0x… (…)."): a fact with the backend requires it among the speech lines, so that its log rule is not
    /// passed on a log that holds no speech line at all.
    /// </summary>
    public const string BackendLine = "speech: notifications for the window 0x";

    /// <summary>
    /// What a held control adds to a failed cold part in <see cref="ColdVerdictKind.ColdWithLateControl"/>'s verdict, in place
    /// of "so the failure above is the app's, not the listener's": <c>Cold_first_run</c>'s control reads the screen long after
    /// its start, when a client has reached the app, so it cannot tell a failure at the start apart.
    /// </summary>
    public const string LateControlHeld = "The control ran after a client had reached the app, so it does not say whose a failure at the start is.";

    /// <summary>
    /// Why the class cannot run before Windows 10 1709 (design 15.4.3): it fails, not skips, with these words and the
    /// version found (<see cref="WindowsProblem"/>).
    /// </summary>
    public const string WindowsTooOld = "the notifications of D474 (2) need Windows 10 1709 or later";

    /// <summary>The first Windows that raises UI Automation's notifications: 10.0.16299, Windows 10 1709 (design 15.4.3).</summary>
    public static Version NotificationsSince { get; } = new(10, 0, 16299);

    /// <summary>
    /// The processes whose running voids a cold listen: a UI Automation client on the desktop that may read below the
    /// graph, or test a point over it, which would make the row's node before the listener counts a single event
    /// (Narrator, Magnifier, Inspect, AccEvent, Accessibility Insights, NVDA, JAWS, Voice Access, FlaUInspect, Dragon,
    /// ZoomText and its older <c>zt</c>, Windows Speech Recognition). Compared without case; the names of
    /// <see cref="WarmClientPrefixes"/> also as the start of a process's name (NVDA's installed copy runs as
    /// <c>nvda_uiAccess</c> or <c>nvda_noUIAccess</c>, inferred). The list cannot be complete: a client it does not name is
    /// not refused, and the run's notes name what was looked for. A screen reader beside the pass would also speak through
    /// the speakers and can take keys (design 15.4.3), so the class refuses to run beside one.
    /// </summary>
    public static IReadOnlyList<string> WarmClientNames { get; } =
        ["Narrator", "Magnify", "inspect", "accevent", "AccessibilityInsights", "nvda", "jfw", "VoiceAccess", "FlaUInspect", "natspeak", "ZoomText", "zt", "sapisvr"];

    /// <summary>The names of <see cref="WarmClientNames"/> that a process's name may also start with: NVDA's.</summary>
    public static IReadOnlyList<string> WarmClientPrefixes { get; } = ["nvda"];

    /// <summary>
    /// The listener's eleven facts in their order (design 15.4.4's table, and after its fact 7 the start kept behind,
    /// <c>Cold_first_run_behind</c>, the lead's ruling R2 of D487, then the start met by a client still registering,
    /// <c>Cold_first_run_registering</c>, the lead's ruling 10.9 of ruling 125; D477 as D490 amends it, docs/phase-8a-design.md
    /// 15.13.8): what <c>Phase8aColdOrder</c> runs them by, so that two run.txt files compare line by line.
    /// ColdListenerRuleTests holds that it names exactly the <c>[Fact]</c>s of <see cref="Phase8aColdListener"/>, each once.
    /// </summary>
    public static IReadOnlyList<string> FactOrder { get; } =
    [
        "Cold_rows",
        "Cold_tab_switch",
        "Cold_row_elsewhere",
        "Cold_ref_click",
        "Cold_status_bar",
        "Cold_palette",
        "Cold_first_run",
        "Cold_first_run_behind",
        "Cold_first_run_registering",
        "Cold_notice_status",
        "Fallback_live_regions",
    ];

    /// <summary>The keys of the walk: what <see cref="Steps3To8"/> names and the method sends.</summary>
    public const string Down = "Down";

    public const string Up = "Up";

    public const string Home = "Home";

    public const string End = "End";

    public const string PageDown = "PageDown";

    public const string ShiftDown = "Shift+Down";

    /// <summary>The live setting a focus event onto the row must read on <paramref name="route"/>: Off with the backend, Polite without it.</summary>
    public static string RowLiveSetting(ColdRoute route) => route == ColdRoute.Backend ? "Off" : "Polite";

    /// <summary>
    /// The warm clients (<see cref="WarmClientNames"/>) among <paramref name="processNames"/>, each once, without case, in the
    /// list's order: a process named so, or, for <see cref="WarmClientPrefixes"/>, one whose name starts so.
    /// </summary>
    public static IReadOnlyList<string> WarmClientsAmong(IEnumerable<string> processNames)
    {
        ArgumentNullException.ThrowIfNull(processNames);
        var running = new HashSet<string>(processNames, StringComparer.OrdinalIgnoreCase);
        return [.. WarmClientNames.Where(client => running.Contains(client)
            || (WarmClientPrefixes.Contains(client, StringComparer.OrdinalIgnoreCase) && running.Any(name => name.StartsWith(client, StringComparison.OrdinalIgnoreCase))))];
    }

    /// <summary>
    /// Null when <paramref name="version"/> raises UI Automation's notifications (<see cref="NotificationsSince"/> or later);
    /// otherwise the class's failure, <see cref="WindowsTooOld"/> with the version found (design 15.4.3).
    /// </summary>
    public static string? WindowsProblem(Version version)
    {
        ArgumentNullException.ThrowIfNull(version);
        return version >= NotificationsSince ? null : $"{WindowsTooOld}; this is Windows {version}.";
    }

    /// <summary>
    /// What a screen reader that never reads below what it is handed speaks of <paramref name="heard"/> (the cold
    /// listener's (F), (N) and (L)); <see cref="ColdHeard.None"/> for everything else: a sender of another process or of a
    /// process that could not be read, a focus event onto anything but the row (the graph itself among them), a live
    /// region whose setting is Off, not supported or could not be read, a Name, HelpText, ItemStatus or Selection change,
    /// a StructureChanged.
    /// </summary>
    public static ColdHeard Speaks(ColdEvent heard)
    {
        ArgumentNullException.ThrowIfNull(heard);
        if (!heard.FromApp)
        {
            return ColdHeard.None;
        }

        return heard.Kind switch
        {
            ColdEventKind.Focus when heard.AutomationId == U.SelectedRowId && heard.ControlType == nameof(FlaUI.Core.Definitions.ControlType.ListItem) => ColdHeard.Focus,
            ColdEventKind.Notification when !string.IsNullOrEmpty(heard.DisplayString) => ColdHeard.Notification,
            ColdEventKind.LiveRegion when heard.LiveSetting is "Polite" or "Assertive" => ColdHeard.LiveRegion,
            _ => ColdHeard.None,
        };
    }

    /// <summary>The words <see cref="Speaks"/> says the event speaks: the sender's name for (F) and (L), the display string for (N); null for none.</summary>
    public static string? SpokenWords(ColdEvent heard) => Speaks(heard) switch
    {
        ColdHeard.Focus or ColdHeard.LiveRegion => heard.Name,
        ColdHeard.Notification => heard.DisplayString,
        _ => null,
    };

    /// <summary>Whether <paramref name="heard"/> speaks <paramref name="words"/>: (F), (N) or (L) with those words exactly.</summary>
    public static bool Counts(ColdEvent heard, string words) => Speaks(heard) != ColdHeard.None && WordsEqual(SpokenWords(heard), words);

    /// <summary>The words compared: exactly, ordinal, case and spaces included, as a screen reader would speak them.</summary>
    public static bool WordsEqual(string? heard, string expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        return string.Equals(heard, expected, StringComparison.Ordinal);
    }

    /// <summary>Whether <paramref name="heard"/> is a focus event from the app onto the element <paramref name="automationId"/>.</summary>
    public static bool IsFocusOnto(ColdEvent heard, string automationId)
    {
        ArgumentNullException.ThrowIfNull(heard);
        return heard.Kind == ColdEventKind.Focus && heard.FromApp && heard.AutomationId == automationId;
    }

    /// <summary>
    /// The one-channel rule (D477; design 15.4.2, 15.4.3): the problems of one step, each a sentence that starts with
    /// <paramref name="label"/> and says what was expected and what was heard; none when the step held. The events are the
    /// step's, from its key until the listen ended, in the order the listener read them; for an (N) the listen must have
    /// lasted <c>U.EventWait</c> past it, or a focus event that cuts it is not among them. No event is named by two
    /// problems: the expected channel's events are judged first, then a second channel's, then the focus events that cut an
    /// (N), then what the route forbids, each rule among the events no rule before it named.
    /// <list type="number">
    /// <item>The expected channel, when <see cref="ColdExpectation.Words"/> is given: exactly one event of the expected kind
    /// with the words (none is "an event missing", two or more "an event too many"). On <see cref="ColdRoute.Backend"/>:
    /// an (F) from the app, a ListItem <c>GraphSelectedRow</c> of class <c>CommitGraphRow</c> named with the words, IsSelected <c>true</c> (<c>false</c>
    /// where <see cref="ColdExpectation.Selected"/> is false, the entry row), its raw live setting <c>Off</c>; an (N) from
    /// the app with the words as its display string, sent by <c>VisualCommitSpeech</c> (Text, class
    /// <c>VisualCommitSpeech</c>), with the activity and the processing given, and no focus event from the app within
    /// <c>U.EventWait</c> after it, since a focus change after a notification is what a screen reader lets cut it. On
    /// <see cref="ColdRoute.LiveRegions"/>: an (L), a LiveRegionChanged from the app whose sender is named with the words,
    /// sent by <see cref="ColdExpectation.SenderId"/>, its raw live setting <c>Polite</c>; an (F) as above, its raw live
    /// setting <c>Polite</c>.</item>
    /// <item>No other event a screen reader speaks (<see cref="Speaks"/>) with the words or any of
    /// <paramref name="otherWords"/>, of any kind: a second channel.</item>
    /// <item>No focus event from the app onto <c>GraphSelectedRow</c> (by its id, whatever its words or its control type as
    /// read) but the channel's: in an (F) step none other, an event too many; in an (N) or (L) step none at all, since a
    /// text that takes no focus leaves the focus where it was; in a step that must give nothing, none at all.</item>
    /// <item>On <see cref="ColdRoute.Backend"/>: no LiveRegionChanged from the app at all, whatever its live setting; on
    /// <see cref="ColdRoute.LiveRegions"/>: no notification from the app at all.</item>
    /// <item>No focus event, notification or live region's event whose sender's process could not be read and that carries
    /// <c>GraphSelectedRow</c>'s or the speech window's id, or the step's words (<see cref="Unattributable"/>): a screen
    /// reader would hear it, and the listener cannot tell whose it is.</item>
    /// </list>
    /// A notification from the app with words none of the step's is <see cref="UnexpectedNotificationProblems"/>'s, called
    /// once per step.
    /// An expectation the route cannot have throws (an (L) with the backend, an (N) without it, an (N) without its activity
    /// or processing, an (L) without its sender, a field of another kind given).
    /// </summary>
    public static IReadOnlyList<string> OneChannelProblems(string label,
        IReadOnlyList<ColdEvent> events, ColdExpectation expected,
        IReadOnlyCollection<string> otherWords, ColdRoute route = ColdRoute.Backend)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(otherWords);
        ThrowUnlessPossible(expected, route);

        List<string> problems = [];
        var named = new bool[events.Count];
        var stepWords = new HashSet<string>(otherWords.Where(words => !string.IsNullOrEmpty(words)), StringComparer.Ordinal);

        // 1. The expected channel: exactly one, then its own properties.
        var channel = -1;
        if (expected.Words is { } words)
        {
            stepWords.Add(words);
            var candidates = IndicesOf(events, (heard, _) => IsChannel(heard, expected, route));
            Name(named, candidates);
            if (candidates.Count == 0)
            {
                problems.Add($"{label}: one channel: an event missing: expected exactly one {ExpectedInWords(expected, route)}; none came. The app's focus events, notifications and live region's events: {BriefAll(events.Where(heard => heard.FromApp && heard.Kind is ColdEventKind.Focus or ColdEventKind.Notification or ColdEventKind.LiveRegion))}.");
            }
            else if (candidates.Count > 1)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: an event too many: expected exactly one {ExpectedInWords(expected, route)}; {candidates.Count} came: {BriefAll(candidates.Select(index => events[index]))}."));
            }
            else
            {
                channel = candidates[0];
            }
        }

        // 2. A second channel: anything else a screen reader speaks with the step's words.
        var others = IndicesOf(events, (heard, index) => !named[index] && SpokenWords(heard) is { } spoken && stepWords.Contains(spoken));
        Name(named, others);
        if (others.Count > 0)
        {
            problems.Add(expected.Words is null
                ? string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: expected no event a screen reader speaks with the step's words; {others.Count} came: {BriefAll(others.Select(index => events[index]))}.")
                : string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: a second channel: besides the {LetterOf(expected.Kind)} with \"{expected.Words}\", {others.Count} event(s) a screen reader speaks carried the step's words or another row's: {BriefAll(others.Select(index => events[index]))}."));
        }

        if (channel >= 0)
        {
            problems.AddRange(ChannelProblems(label, events, channel, expected, route, named));
        }

        // 3. The row's focus where the step does not give it, whatever its words or its control type as read: in an (F)
        // step none but the channel's; in a step whose text takes no focus, or that must give nothing, none at all.
        var ontoRow = IndicesOf(events, (heard, index) => !named[index] && IsFocusOnto(heard, U.SelectedRowId));
        Name(named, ontoRow);
        if (ontoRow.Count > 0)
        {
            var onto = BriefAll(ontoRow.Select(index => events[index]));
            problems.Add(expected.Words is null
                ? string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: {ontoRow.Count} focus event(s) onto {U.SelectedRowId} in a step that must give none: a screen reader speaks each: {onto}.")
                : expected.Kind == ColdHeard.Focus
                    ? string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: an event too many: {ontoRow.Count} focus event(s) onto {U.SelectedRowId} other than the expected (F) with \"{expected.Words}\", each of which a screen reader speaks: {onto}.")
                    : string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: {ontoRow.Count} focus event(s) onto {U.SelectedRowId} in a step whose text takes no focus: the focus must stay where it was, and the text is announced instead: {onto}."));
        }

        // 4. What the route forbids.
        if (route == ColdRoute.Backend)
        {
            var live = IndicesOf(events, (heard, index) => !named[index] && heard.Kind == ColdEventKind.LiveRegion && heard.FromApp);
            Name(named, live);
            if (live.Count > 0)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: {live.Count} live region's event(s) from the app; with the app's backend every announced element's live setting is Off and no live region's event may come: {BriefAll(live.Select(index => events[index]))}."));
            }
        }
        else
        {
            var notified = IndicesOf(events, (heard, index) => !named[index] && heard.Kind == ColdEventKind.Notification && heard.FromApp);
            Name(named, notified);
            if (notified.Count > 0)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: one channel without the backend: {notified.Count} notification(s) from the app; with {U.SpeechVariable}={U.SpeechOff} the app has no backend and raises none: {BriefAll(notified.Select(index => events[index]))}."));
            }
        }

        // 5. A counted kind whose sender's process could not be read, carrying the app's ids or the step's words: a screen
        // reader would hear it, and the listener cannot tell whose it is.
        var unknown = IndicesOf(events, (heard, index) => !named[index] && Unattributable(heard, stepWords));
        Name(named, unknown);
        if (unknown.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: {unknown.Count} event(s) whose sender's process could not be read carry the app's ids or the step's words: a screen reader would hear them, and the listener cannot tell whose they are: {BriefAll(unknown.Select(index => events[index]))}."));
        }

        return problems;
    }

    /// <summary>
    /// The rest of the one-channel rule with the backend (D477: what takes no focus by (N) alone, the (N)s a step expects and
    /// no other; the report's U4: "nothing else of the status bar"): the notifications from the app among a step's
    /// <paramref name="events"/> whose display string is none of <paramref name="expectedWords"/> (the step's (N)s, each
    /// judged by <see cref="OneChannelProblems"/>) and none of <paramref name="otherWords"/> (the words that rule already
    /// names as a second channel), in one problem: another activity's text, a stage of an operation, an entry of the palette
    /// the step does not highlight. Called once per step beside <see cref="OneChannelProblems"/>; without the backend that
    /// rule's mode names every notification already. None when there is no such notification.
    /// </summary>
    public static IReadOnlyList<string> UnexpectedNotificationProblems(string label, IReadOnlyList<ColdEvent> events,
        IReadOnlyCollection<string> expectedWords, IReadOnlyCollection<string> otherWords)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(expectedWords);
        ArgumentNullException.ThrowIfNull(otherWords);
        var known = new HashSet<string>(expectedWords.Concat(otherWords), StringComparer.Ordinal);
        var others = events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.Notification
            && !string.IsNullOrEmpty(heard.DisplayString) && !known.Contains(heard.DisplayString)).ToList();
        return others.Count == 0
            ? []
            : [string.Create(CultureInfo.InvariantCulture, $"{label}: one channel: {others.Count} notification(s) from the app that the step does not expect, with none of its words: {BriefAll(others)}.")];
    }

    /// <summary>
    /// What a fact judges among the events that came after its last step (<c>Phase8aColdListener</c>'s end; nothing follows
    /// that step, so nothing else judges them), in their order: each focus event from the app onto <c>GraphSelectedRow</c>
    /// (<see cref="IsFocusOnto"/>: by its id, whatever its words or its control type as read), each notification from the
    /// app with a display string, and on <see cref="ColdRoute.Backend"/> each live region's event from the app. Nothing else:
    /// another program's events and those whose process could not be read, the app's focus events onto other elements, the
    /// record-only events, and without the backend a live region's event, which other polite live regions of the app may
    /// raise there (run.txt notes it, not judged).
    /// </summary>
    public static IReadOnlyList<ColdEvent> HeardAfterTheLastStep(IReadOnlyList<ColdEvent> events, ColdRoute route)
    {
        ArgumentNullException.ThrowIfNull(events);
        return [.. events.Where(heard => heard.FromApp
            && ((heard.Kind == ColdEventKind.LiveRegion && route == ColdRoute.Backend)
                || (heard.Kind == ColdEventKind.Notification && !string.IsNullOrEmpty(heard.DisplayString))
                || IsFocusOnto(heard, U.SelectedRowId)))];
    }

    /// <summary>
    /// The start of the runtime ids of the app's main window and of every element below it: UI Automation's 42, then the
    /// window's handle in decimal (as run.txt of 2026-11-29 read: <c>GraphSelectedRow</c> 42.4329208.… under the handle
    /// 0x420EF8). What <see cref="SplitTheDialog"/> tells the app's window by.
    /// </summary>
    public static string WindowRuntimeId(long handle) => string.Create(CultureInfo.InvariantCulture, $"42.{handle}");

    /// <summary>
    /// Cold_first_run's Choose (design 15.4.4 fact 7): Windows' Open dialog runs in the app's process, so its own live
    /// regions' events and notifications come from the app's process too. Of <paramref name="events"/>, a live region's event
    /// or a notification from the app that came from <paramref name="from"/> (the Enter) to <paramref name="to"/> (the dialog
    /// call's return), both included, whose sender is not the speech window (<c>VisualCommitSpeech</c>, by its automation id)
    /// and whose runtime id is neither <paramref name="windowRuntimeId"/> (<see cref="WindowRuntimeId"/>) nor starts with it
    /// and a dot, is left out as the dialog's: in <see cref="DialogSplit.ByRuntimeId"/> when its runtime id was read, in
    /// <see cref="DialogSplit.RuntimeIdNotRead"/> when it could not be (null, empty, <see cref="RealApp.NotReadable"/>, or
    /// <c>null</c>, no value). The lead's ruling keeps the second left out: Avalonia's own nodes answer their runtime id from
    /// any thread, so an unreadable one in that span is far more likely an element of the dialog that has gone. Every other
    /// event is kept: a focus event, anything outside the span, anything of another process or of one that could not be read.
    /// </summary>
    public static DialogSplit SplitTheDialog(IReadOnlyList<ColdEvent> events, TimeSpan from, TimeSpan to, string windowRuntimeId)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentException.ThrowIfNullOrEmpty(windowRuntimeId);
        List<ColdEvent> kept = [];
        List<ColdEvent> byRuntimeId = [];
        List<ColdEvent> notRead = [];
        foreach (var heard in events)
        {
            var maybeTheDialogs = heard.FromApp && heard.At >= from && heard.At <= to
                && heard.Kind is ColdEventKind.LiveRegion or ColdEventKind.Notification
                && heard.AutomationId != U.SpeechSenderId;
            if (!maybeTheDialogs)
            {
                kept.Add(heard);
            }
            else if (heard.RuntimeId is not { Length: > 0 } runtime || runtime is RealApp.NotReadable or "null")
            {
                notRead.Add(heard);
            }
            else if (runtime == windowRuntimeId || runtime.StartsWith(windowRuntimeId + ".", StringComparison.Ordinal))
            {
                kept.Add(heard);
            }
            else
            {
                byRuntimeId.Add(heard);
            }
        }

        return new DialogSplit(kept, byRuntimeId, notRead);
    }

    /// <summary>
    /// The events of <paramref name="events"/> that carry <paramref name="expected"/>'s channel with its words (rule 1 of
    /// <see cref="OneChannelProblems"/>, before its properties are judged): for a fact that reads the one (F)'s runtime id or
    /// help text, or the one (N)'s time. Empty when the expectation has no words.
    /// </summary>
    public static IReadOnlyList<ColdEvent> ChannelEvents(IReadOnlyList<ColdEvent> events, ColdExpectation expected, ColdRoute route = ColdRoute.Backend)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(expected);
        ThrowUnlessPossible(expected, route);
        return expected.Words is null ? [] : [.. events.Where(heard => IsChannel(heard, expected, route))];
    }

    /// <summary>
    /// The turns rule (D474 (1), D477): an (F) that follows another (F) with no other focus event between them comes from
    /// the other runtime id, the other of the row's two cursors. Any focus event that is not an (F) starts the turns again,
    /// whoever sent it (D477: "when no other focus event came between"). An (F) whose runtime id could not be read is a
    /// problem of its own, since its turn cannot be told. A focus event from the app onto <c>GraphSelectedRow</c> whose
    /// control type did not read ListItem is a problem of its own too (whether a screen reader hears it as the row cannot be
    /// told), and it takes its turn as an (F), not starting the turns again. The events are judged in the order given. Each
    /// (F) that breaks the rule is one problem.
    /// </summary>
    public static IReadOnlyList<string> TurnsProblems(string label, IReadOnlyList<ColdEvent> events)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(events);
        List<string> problems = [];
        ColdEvent? before = null;
        foreach (var heard in events.Where(item => item.Kind == ColdEventKind.Focus))
        {
            if (Speaks(heard) != ColdHeard.Focus)
            {
                if (!IsFocusOnto(heard, U.SelectedRowId))
                {
                    before = null;
                    continue;
                }

                problems.Add($"{label}: turns: a focus event onto {U.SelectedRowId} \"{heard.Name}\" whose control type reads {heard.ControlType ?? "null"}, not ListItem: whether a screen reader hears it as the row cannot be told.");
            }

            if (string.IsNullOrEmpty(heard.RuntimeId) || heard.RuntimeId == RealApp.NotReadable)
            {
                problems.Add($"{label}: turns: the focus event onto {U.SelectedRowId} \"{heard.Name}\" has no runtime id that could be read ({heard.RuntimeId ?? "null"}), so whether it came from the other cursor cannot be told.");
                before = null;
                continue;
            }

            if (before is not null && before.RuntimeId == heard.RuntimeId)
            {
                problems.Add(string.Create(
                    CultureInfo.InvariantCulture,
                    $"{label}: turns: the focus event onto {U.SelectedRowId} \"{heard.Name}\" came from the same runtime id {heard.RuntimeId} as the focus event onto it before, \"{before.Name}\" ({(heard.At - before.At).TotalMilliseconds:0} ms earlier), with no other focus event between: the focus did not move to the other cursor, and a screen reader may not speak a focus change onto the element it is on."));
            }

            before = heard;
        }

        return problems;
    }

    /// <summary>
    /// Keys pressed in one input (D478, R3; design 15.4.4 fact 1, "two Downs in one input" and "five"): the (F)s of
    /// <paramref name="events"/>, in their order, each carry the words of one of <paramref name="rowsInOrder"/> (the rows
    /// the keys pass, in row order); those whose words can be told (<see cref="NameReadBeforeTheNext"/>: the last, and an
    /// earlier one whose name the listener read before the next (F) came) come in that order and none twice; when
    /// <paramref name="everyRow"/>, exactly one (F) for each of the rows (two keys: exactly two); the last (F) carries the
    /// last row's words, the row the selection rests on, and with five keys that is all their count is judged by; the last
    /// (F) is selected; every (F) has its raw live setting Off; and no notification and no live region's event comes from
    /// the app. Each broken rule is one problem.
    /// </summary>
    /// <remarks>
    /// The listener reads a sender's properties on its own thread after the event came, and the row's two cursors answer
    /// from the graph's state at the read (<c>GraphRowCursor</c>'s peer: the active cursor the exposed row's words and its
    /// selection; the other its keyed words, not selected). With keys in one input the app handles the next key while the
    /// earlier (F)'s reads are under way, so an earlier (F) can read not selected, or a later row's words, though a screen
    /// reader told of it then would hear it selected with its own row's words. So the earlier (F)s' IsSelected is not judged
    /// (the last one's cursor stays active, so its reads are final), and an earlier (F)'s words only where its name was read
    /// before the next (F) came; an earlier (F) whose name was read later is judged by its count, its turn and its live
    /// setting alone, and run.txt says so (<c>Phase8aColdListener</c>). The last (F)'s words and IsSelected are read after
    /// the burst from the cursor that stays active, which answers the row the selection rests on whenever it is read: so a
    /// five-key burst whose last key raised no focus event of its own (the last (F) an earlier key's) is not told apart by
    /// them, and its count is not judged. Only values taken at the raise (a cache request, the lead's decision after the
    /// first run) would tell it. With two keys the exact count of two does.
    /// </remarks>
    public static IReadOnlyList<string> KeysInOneInputProblems(string label, IReadOnlyList<ColdEvent> events, IReadOnlyList<string> rowsInOrder, bool everyRow)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(rowsInOrder);
        ArgumentOutOfRangeException.ThrowIfLessThan(rowsInOrder.Count, 1);
        List<string> problems = [];
        var focuses = events.Where(heard => Speaks(heard) == ColdHeard.Focus).ToList();
        var told = NameReadBeforeTheNext(focuses);
        var heardWords = string.Join(" | ", focuses.Select(heard => $"\"{heard.Name}\""));
        var toldWords = string.Join(" | ", focuses.Where((_, index) => told[index]).Select(heard => $"\"{heard.Name}\""));
        var rows = string.Join(" | ", rowsInOrder.Select(row => $"\"{row}\""));
        var places = focuses.Select(heard => rowsInOrder.ToList().FindIndex(row => WordsEqual(heard.Name, row))).ToList();

        // A name read late is still a row the keys pass (the active cursor's exposed row, or a cursor's keyed words).
        var strangers = focuses.Where((_, index) => places[index] < 0).ToList();
        if (strangers.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: keys in one input: {strangers.Count} focus event(s) onto {U.SelectedRowId} carried no row the keys pass ({rows}): {BriefAll(strangers)}."));
        }

        var known = places.Where((place, index) => told[index] && place >= 0).ToList();
        if (known.Zip(known.Skip(1)).Any(pair => pair.Second <= pair.First))
        {
            var late = told.Count(item => !item);
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: keys in one input: the focus events whose names were read before the next one came carried {toldWords}, not in the rows' order with none twice ({rows}){(late == 0 ? string.Empty : $"; {late} more, whose names were read after the next focus event came, are not judged by their words")}."));
        }

        if (everyRow && focuses.Count != rowsInOrder.Count)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: keys in one input: expected exactly {rowsInOrder.Count} focus events onto {U.SelectedRowId}, one for each row a key landed on ({rows}), each before the next key is handled; {focuses.Count} came: {(focuses.Count == 0 ? "none" : heardWords)}."));
        }

        if (focuses.Count == 0)
        {
            if (!everyRow)
            {
                problems.Add($"{label}: keys in one input: no focus event onto {U.SelectedRowId} came; the last must carry \"{rowsInOrder[^1]}\", the row the selection rests on.");
            }
        }
        else
        {
            if (!WordsEqual(focuses[^1].Name, rowsInOrder[^1]))
            {
                problems.Add($"{label}: keys in one input: the last focus event onto {U.SelectedRowId} carried \"{focuses[^1].Name}\", not \"{rowsInOrder[^1]}\", the row the selection rests on.");
            }

            if (focuses[^1].IsSelected != "true")
            {
                problems.Add($"{label}: keys in one input: the last focus event onto {U.SelectedRowId} \"{focuses[^1].Name}\" reads IsSelected {focuses[^1].IsSelected ?? "null"}, not true: the row the selection rests on must be heard as selected.");
            }
        }

        var unlike = focuses.Where(heard => heard.LiveSetting != RowLiveSetting(ColdRoute.Backend)).ToList();
        if (unlike.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: keys in one input: {unlike.Count} focus event(s) onto a row the keys selected had a live setting other than Off: {BriefAll(unlike)}."));
        }

        var otherChannels = events.Where(heard => heard.FromApp && heard.Kind is ColdEventKind.Notification or ColdEventKind.LiveRegion).ToList();
        if (otherChannels.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: keys in one input: {otherChannels.Count} notification(s) or live region's event(s) from the app where each row is heard by its focus event alone: {BriefAll(otherChannels)}."));
        }

        return problems;
    }

    /// <summary>
    /// For each of <paramref name="focuses"/> (the (F)s of keys in one input, in their order), whether its words can be told
    /// (<see cref="KeysInOneInputProblems"/>): true for the last, whose cursor stays the active one; for an earlier one, true
    /// when the listener had read its name (<see cref="ColdEvent.NameReadAt"/>, or <see cref="ColdEvent.ReadAt"/> where that
    /// was not recorded) before the next (F) came. Such a name is mostly its own row's: the cursor was still the active one
    /// and the selection had not moved on, or it had given the focus to the other cursor and answers the words it was keyed
    /// with, its own. Not always, and the window is not an instant: the bridge runs each read the listener makes as a post to
    /// the UI thread at Default (<c>InvokeSync</c>'s <c>InvokeAsync</c>, Avalonia 12.1.6's <c>AutomationNode</c>, read), and
    /// the row's update that raises the next (F) is a Default post too (<c>CommitGraphControl.ScheduleRowUpdate</c>, read).
    /// So a name read posted at any moment while the UI thread handles the next key's input, up to that key's selection
    /// change (<c>OnKeyDown</c>'s <c>SelectDisplayRow</c>), runs after the selection has changed and before the update: the
    /// still-active cursor answers the next row's words (<c>GraphRowCursor</c>'s peer), the name was still read before the
    /// next (F) came, and its words are judged, wrongly, as out of the rows' order. Inferred rare: the reader is usually still
    /// reading the structure events raised before that focus event (focus-run.txt shows 1 to 3 per move). Only values taken
    /// at the raise (a cache request, the lead's decision) would close it. A name read after the next (F) came may be a later
    /// row's: the cursor is the active one again after a third key (inferred from <c>GraphRowCursor</c>'s peer).
    /// </summary>
    public static IReadOnlyList<bool> NameReadBeforeTheNext(IReadOnlyList<ColdEvent> focuses)
    {
        ArgumentNullException.ThrowIfNull(focuses);
        return [.. focuses.Select((heard, index) => index == focuses.Count - 1 || (heard.NameReadAt ?? heard.ReadAt) < focuses[index + 1].At)];
    }

    /// <summary>
    /// The app's log lines that its speech wrote (design 15.1.8), for run.txt: each entry whose message starts with
    /// <see cref="SpeechLinePrefix"/> (an entry is <c>yyyy-MM-dd HH:mm:ss.fff zzz [LVL] message</c>; a line that is no entry
    /// but starts with the prefix counts as one), with the lines of an exception that follow it, in their order.
    /// </summary>
    public static IReadOnlyList<string> SpeechLines(IEnumerable<string> logLines)
    {
        ArgumentNullException.ThrowIfNull(logLines);
        List<string> lines = [];
        var inSpeech = false;
        foreach (var line in logLines)
        {
            var entry = EntryStart().Match(line);
            if (entry.Success)
            {
                inSpeech = line[entry.Length..].StartsWith(SpeechLinePrefix, StringComparison.Ordinal);
            }
            else if (line.StartsWith(SpeechLinePrefix, StringComparison.Ordinal))
            {
                inSpeech = true;
            }

            if (inSpeech)
            {
                lines.Add(line);
            }
        }

        return lines;
    }

    /// <summary>
    /// The log rule (D475, D477; design 15.1.8, 15.4.3): the speech's lines (<see cref="SpeechLines"/>) whose message, the
    /// line after its time and level, holds any of <paramref name="words"/>, compared exactly; empty words are left out. A
    /// fact asserts none: no announced word is written to the log.
    /// </summary>
    public static IReadOnlyList<string> WordsInLog(IEnumerable<string> logLines,
        IEnumerable<string> words)
    {
        ArgumentNullException.ThrowIfNull(logLines);
        ArgumentNullException.ThrowIfNull(words);
        var wanted = words.Where(word => !string.IsNullOrEmpty(word)).Distinct(StringComparer.Ordinal).ToList();
        return [.. SpeechLines(logLines).Where(line => wanted.Any(word => MessageOf(line).Contains(word, StringComparison.Ordinal)))];
    }

    // ---- The app's speech lines (design 15.8.2's table, "The log", as D490 left it, docs/phase-8a-design.md 15.13.2) ----

    /// <summary>
    /// A problem for each of the speech front's failure Warnings (<see cref="ColdSpeechLineKind.FrontFailure"/>; D487, design
    /// 15.9) in <paramref name="speechLines"/>, in their order, named with its words and its time: wherever a fact reads its
    /// speech lines, since what tells the app's speech that its window came to the front cannot be vouched for after one.
    /// </summary>
    public static IReadOnlyList<string> FrontFailureProblems(IReadOnlyList<string> speechLines)
    {
        ArgumentNullException.ThrowIfNull(speechLines);
        return [.. speechLines.Select(ReadSpeechLine).OfType<ColdSpeechLine>().Where(line => line.Kind == ColdSpeechLineKind.FrontFailure).Select(FrontFailureInWords)];
    }

    /// <summary>
    /// The failures of the speech front in <paramref name="speechLines"/>, the whole copy of the app's speech lines after its
    /// exit (<see cref="FrontFailureProblems"/>), less those <paramref name="namedBefore"/> holds, the problems named on the
    /// log as it was before the verdict, each taken away once: so that a Warning logged after the verdict is a problem of the
    /// fact, the leave of the raiser's FrontGained and the hook's removal among them (written in that order at the backend's
    /// <c>Dispose</c>, which the window's close makes: it leaves the raiser's event, then disposes the raiser, whose
    /// <c>Dispose</c> removes the hook; the proof round's M2), and one named before the verdict is not named twice. In the
    /// copy's order.
    /// </summary>
    public static IReadOnlyList<string> FrontFailuresAfterTheVerdict(IReadOnlyList<string> speechLines, IReadOnlyList<string> namedBefore)
    {
        ArgumentNullException.ThrowIfNull(namedBefore);
        var named = namedBefore.ToList();
        return [.. FrontFailureProblems(speechLines).Where(problem => !named.Remove(problem))];
    }

    /// <summary>A failure of the speech front as a problem's words: its Warning's words, its time, and what it leaves unvouched for.</summary>
    private static string FrontFailureInWords(ColdSpeechLine line) =>
        $"a failure of the speech front (D487, design 15.9), logged at {When(line)}: \"{line.Detail}\": what tells the app's speech that its window came to the front cannot be vouched for in this run.";

    /// <summary>
    /// Since when the app's window may have been in front, in run.txt's words (the first-run facts' note of the front against
    /// the app's start focus line), given the start's reads of the foreground (<paramref name="reads"/>, in their order) and the
    /// first of them that found it in front (<paramref name="firstInFront"/>; the front's review, F1, and the proof round's M3): every read before that one found it not in front, so it may have
    /// been in front since the last of them, the read named with how long after the window's first sight it was made; when
    /// no read came before it (the read at the first sight found it in front), since its first sight. Brackets included.
    /// </summary>
    public static string InFrontSince(IReadOnlyList<ColdFrontRead> reads, ColdFrontRead firstInFront)
    {
        ArgumentNullException.ThrowIfNull(reads);
        ArgumentNullException.ThrowIfNull(firstInFront);
        var index = -1;
        for (var each = 0; each < reads.Count; each++)
        {
            if (reads[each].Equals(firstInFront))
            {
                index = each;
                break;
            }
        }

        if (index <= 0)
        {
            return "(it may have been in front since its first sight)";
        }

        var last = reads[index - 1];
        return string.Create(CultureInfo.InvariantCulture, $"(it may have been in front since the read {last.When}, made {last.AfterFirstSeenMs:0.0} ms after the window was first seen, the last that found it not in front)");
    }

    /// <summary>
    /// One of the app's speech lines read by its fixed words (<see cref="ColdSpeechLineKind"/>'s forms: design 15.8.2's table,
    /// "The log", as D490 left it, and the speech front's five failure Warnings): a log entry's line (its time stamp read), or
    /// a line that starts with <see cref="SpeechLinePrefix"/>; null for any other line, an exception's lines, a line of the
    /// start texts' tries, drop, delivery, guard or bound (which the app does not write since D490) and a speech line in no form of the table
    /// among them. Each form is matched whole, character for character, tolerant only where the table has a placeholder.
    /// </summary>
    public static ColdSpeechLine? ReadSpeechLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var message = MessageOf(line);
        if (!message.StartsWith(SpeechLinePrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var at = TimeOf(line);
        if (RaisedConsultedLine().Match(message) is { Success: true } consulted)
        {
            return Raise(ColdSpeechLineKind.RaisedConsulted, consulted, at);
        }

        if (RaisedNotConsultedLine().Match(message) is { Success: true } notConsulted)
        {
            return Raise(ColdSpeechLineKind.RaisedNotConsulted, notConsulted, at);
        }

        if (FrontHookNotAddedLine().IsMatch(message) || FrontHookNotAddedNotWin32Line().IsMatch(message) || FrontHookNotRemovedLine().IsMatch(message)
            || FrontHookFailedLine().IsMatch(message) || FrontHandlerFailedLine().IsMatch(message) || FrontNotLeftLine().IsMatch(message))
        {
            return new ColdSpeechLine(ColdSpeechLineKind.FrontFailure, at, Detail: message);
        }

        if (WithdrawnLine().Match(message) is { Success: true } withdrawn)
        {
            return Number(withdrawn, "length") is { } length ? new ColdSpeechLine(ColdSpeechLineKind.Withdrawn, at, withdrawn.Groups["activity"].Value, length) : null;
        }

        if (HeldLine().Match(message) is { Success: true } held)
        {
            return Number(held, "length") is { } length ? new ColdSpeechLine(ColdSpeechLineKind.Held, at, held.Groups["activity"].Value, length) : null;
        }

        if (NotRaisedLine().Match(message) is { Success: true } notRaised)
        {
            return new ColdSpeechLine(ColdSpeechLineKind.NotRaised, at, notRaised.Groups["activity"].Value);
        }

        (Regex Pattern, ColdSpeechLineKind Kind)[] counted =
        [
            (FrontRaisedLine(), ColdSpeechLineKind.FrontRaised),
            (AskedForLine(), ColdSpeechLineKind.AskedFor),
            (DestroyedLine(), ColdSpeechLineKind.Destroyed),
        ];
        foreach (var (pattern, kind) in counted)
        {
            if (pattern.Match(message) is { Success: true } match)
            {
                return Number(match, "count") is { } count ? new ColdSpeechLine(kind, at, Count: count) : null;
            }
        }

        return null;
    }

    // ---- The first-run screen's start focus (D490; docs/phase-8a-design.md 15.13.2 S1 to S4 and G1 as amended, 15.13.4) ----

    /// <summary>The start of the app's start focus lines (D490, design 15.13.2 S1): <c>Start focus: {AutomationId}.</c> at Info, <c>Start focus: none ({reason}).</c> at Debug.</summary>
    public const string StartFocusPrefix = "Start focus: ";

    /// <summary>The four reasons the app's Debug line gives when no button takes the focus at a start (D490, design 15.13.2 S1), in the design's order.</summary>
    public static IReadOnlyList<string> StartFocusNoneReasons { get; } = ["an element has had the focus", "the focus is on an element", "a dialog is open", "no button to take it"];

    /// <summary>FlaUI's name of the first-run screen's control type since D490 (design 15.13.2 S4): a Group, UI Automation's 50026.</summary>
    public const string GroupType = "Group";

    /// <summary>The first-run screen's localized control type since D490 (design 15.13.2 S4), which a reader says with the context: <c>group</c>.</summary>
    public const string GroupWord = "group";

    /// <summary>FlaUI's name of the control type of an ancestor a reader passes over as layout (<see cref="IsPassedOver"/>).</summary>
    public const string LayoutPaneType = "Pane";

    /// <summary>
    /// The first-run screen's message as its automation name holds it since D490 (design 15.13.2 S4, <c>ScreenName</c>): the
    /// title; then a full stop, a space and the body, when the state has a body; then a space and the path, when the screen
    /// shows one.
    /// </summary>
    public static string ScreenName(string title, string? body, string? path)
    {
        ArgumentException.ThrowIfNullOrEmpty(title);
        var name = string.IsNullOrEmpty(body) ? title : $"{title}. {body}";
        return string.IsNullOrEmpty(path) ? name : $"{name} {path}";
    }

    /// <summary>
    /// One of the app's start focus lines read by its words (<see cref="ColdStartFocusLine"/>; D490, design 15.13.2 S1): a log
    /// entry's line, or a line that starts with <see cref="StartFocusPrefix"/>, whose message starts so; null for any other
    /// line. A line that starts so in neither form keeps its message, with no button and no reason.
    /// </summary>
    public static ColdStartFocusLine? ReadStartFocusLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var message = MessageOf(line);
        if (!message.StartsWith(StartFocusPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var entry = EntryStart().Match(line);
        var level = entry.Success ? entry.Groups["level"].Value : null;
        var given = StartFocusGivenLine().Match(message);
        var none = StartFocusNoneLine().Match(message);
        return new ColdStartFocusLine(TimeOf(line), level, message, given.Success ? given.Groups["id"].Value : null, none.Success ? none.Groups["reason"].Value : null);
    }

    /// <summary>The app's start focus lines among <paramref name="logLines"/>, in their order (<see cref="ReadStartFocusLine"/>).</summary>
    public static IReadOnlyList<ColdStartFocusLine> StartFocusLines(IEnumerable<string> logLines)
    {
        ArgumentNullException.ThrowIfNull(logLines);
        return [.. logLines.Select(ReadStartFocusLine).OfType<ColdStartFocusLine>()];
    }

    /// <summary>A start focus line in run.txt's words: its message, its level and its time.</summary>
    public static string StartFocusLineInWords(ColdStartFocusLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return $"\"{line.Message}\" at {line.Level ?? "no level"}, logged at {Stamp(line.At)}";
    }

    /// <summary>
    /// Whether a reader passes <paramref name="element"/> over as layout when it says the focus's context: an unnamed
    /// <see cref="LayoutPaneType"/> of the app's with no automation id. The first-run screen's own ScrollViewer is one: Avalonia
    /// 12.1.3's <c>ScrollViewerAutomationPeer</c> makes a ScrollViewer that is no template's part a control element (its
    /// <c>IsControlElementCore</c>, read from its IL), so it lies in the control view between the screen's buttons and the
    /// screen; and with it there, in the third listen, Narrator said the screen's name and type with the focus
    /// ("VisualCommit needs Git custom, Install with winget…, button,"; docs/phase-8a-design.md 15.13.1).
    /// </summary>
    public static bool IsPassedOver(ColdElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return element.FromApp && element.ControlType == LayoutPaneType && string.IsNullOrEmpty(element.Name) && string.IsNullOrEmpty(element.AutomationId);
    }

    /// <summary>An element UI Automation reported, in run.txt's words: <c>none</c>; another program's by its process alone; else its id, control type, localized control type, name and help text.</summary>
    public static string ElementInWords(ColdElement? element)
    {
        if (element is null)
        {
            return "none";
        }

        if (!element.FromApp && element.ProcessId is { } other)
        {
            return string.Create(CultureInfo.InvariantCulture, $"an element of another program (process {other}), not the app's");
        }

        var whose = element.ProcessId is null ? ", its process not read" : string.Empty;
        return $"{(string.IsNullOrEmpty(element.AutomationId) ? "(no id)" : element.AutomationId)} ({element.ControlType ?? "no control type"}, \"{element.LocalizedControlType}\") \"{element.Name}\", help text \"{element.HelpText}\"{whose}";
    }

    /// <summary>
    /// The first-run screen's start focus (D490; docs/phase-8a-design.md 15.13.2 S1, S4 and G1 as amended, 15.13.4), judged on
    /// what a fact saw (<paramref name="seen"/>) against the screen's first button (<paramref name="firstButton"/>, read from UI
    /// Automation in the screen's order; null when none was shown) and the screen's message (<paramref name="screenName"/>,
    /// <see cref="ScreenName"/>). Each problem starts with <paramref name="label"/>; the notes say what was allowed and seen.
    /// <list type="number">
    /// <item>No notification and no live region's event of the app's: a start whose focus is given announces nothing.</item>
    /// <item>No focus event, notification or live region's event whose sender's process could not be read and that carries
    /// the first button's, the screen's or the speech window's id, or <c>VisualCommit.GitSetup</c>'s activity.</item>
    /// <item>No focus event of the app's onto another element than the first button; at most one onto it, none allowed and
    /// noted (the focus came before a client asked for the window's root); with a click on the title bar that had to bring
    /// the window back (<see cref="ColdStartSeen.ReactivatedAt"/>), at most one before the click and one more at or after it
    /// (the activation gives the remembered focus back). With <see cref="ColdStartSeen.FocusEventRequired"/> (the start kept
    /// behind from its click on), exactly one onto it: none is a problem, since the look at the front gives the focus there
    /// and Avalonia raises its focus event then, and two are an event too many (D492, design 15.14.2's S2, 15.14.4). A focus
    /// event onto the app's own window is one onto another element, at or after such a click too: the design allows none
    /// (15.13.4), and at the activations the listener has heard, the start in front and the main window's reactivation as
    /// Windows' Open dialog closes (the run of 2026-12-06 at 05:14), none came, the reactivation giving the remembered
    /// button's event alone.</item>
    /// <item>UI Automation's focused element the app's first button; then its context in the control view, the first of its
    /// ancestors that <see cref="IsPassedOver"/> does not pass over (those passed over noted): the element <c>GitSetup</c>, a
    /// Group (<see cref="GroupType"/>, <see cref="GroupWord"/>), named <paramref name="screenName"/>, its help text empty. The
    /// context is judged only when the focused element is that button: otherwise its ancestors are another element's.</item>
    /// <item>The app's log: exactly one start focus line, <c>Start focus: {firstButton}.</c>; none, a line with no button
    /// (<c>Start focus: none ({reason}).</c>, its reason one of <see cref="StartFocusNoneReasons"/> or not), one in neither form,
    /// a second one and one naming another button each a problem; and no speech line of <c>VisualCommit.GitSetup</c>, since G1
    /// asks nothing when the focus is inside the screen.</item>
    /// </list>
    /// </summary>
    public static ColdJudgement StartFocusProblems(string label, ColdStartSeen seen, string? firstButton, string screenName)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(seen);
        ArgumentException.ThrowIfNullOrEmpty(screenName);
        List<string> problems = [];
        List<string> notes = [];
        var head = $"{label}: the start focus";
        var button = string.IsNullOrEmpty(firstButton) ? null : firstButton;
        var buttonWords = button ?? "the screen's first button";
        if (button is null)
        {
            problems.Add($"{head}: the screen shows none of its main buttons ({string.Join(", ", F.ButtonOrder)}) below {F.ScreenId}, so the button that takes the focus at a start cannot be told (D490, design 15.13.2 S1).");
        }

        // 1. No channel but the focus.
        var notified = seen.Events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.Notification).ToList();
        if (notified.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {notified.Count} notification(s) from the app, where a start whose focus is given announces nothing and the focus's context says the screen's message (D490, design 15.13.2 G1 as amended): {BriefAll(notified)}."));
        }

        var live = seen.Events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.LiveRegion).ToList();
        if (live.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {live.Count} live region's event(s) from the app; with the app's backend every announced element's live setting is Off and no live region's event may come (D474 (2)): {BriefAll(live)}."));
        }

        // 2. What a reader would hear and the listener cannot tell whose it is.
        var unknown = seen.Events.Where(heard => !heard.FromApp && heard.ProcessId is null
            && heard.Kind is ColdEventKind.Focus or ColdEventKind.Notification or ColdEventKind.LiveRegion
            && ((heard.AutomationId is { Length: > 0 } id && (id == button || id == F.ScreenId || id == U.SpeechSenderId)) || heard.ActivityId == U.Activities.GitSetup)).ToList();
        if (unknown.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {unknown.Count} event(s) whose sender's process could not be read carry the first button's, the screen's or the speech window's id, or {U.Activities.GitSetup}'s activity: a screen reader would hear them, and the listener cannot tell whose they are: {BriefAll(unknown)}."));
        }

        // 3. The focus events of the app's.
        var focuses = seen.Events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.Focus).ToList();
        var onto = focuses.Where(heard => button is not null && heard.AutomationId == button).ToList();
        var elsewhere = focuses.Where(heard => button is null || heard.AutomationId != button).ToList();
        if (elsewhere.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {elsewhere.Count} focus event(s) of the app's onto another element than {buttonWords}, each of which a screen reader speaks: {BriefAll(elsewhere)}."));
        }

        if (button is not null)
        {
            if (seen.FocusEventRequired)
            {
                // The start kept behind from its click on (D492): the look at the front gives the focus, once.
                if (onto.Count == 0)
                {
                    problems.Add($"{head}: no focus event of the app's onto {button} at or after the click, where the look at the front gives it the focus (D492, design 15.14.2's S2).");
                }
                else if (onto.Count > 1)
                {
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: an event too many: {onto.Count} focus events onto {button}, where the look at the front gives it the focus once (D492, design 15.14.2's S2): {BriefAll(onto)}."));
                }
            }
            else if (seen.ReactivatedAt is { } click)
            {
                var before = onto.Count(heard => heard.At < click);
                var after = onto.Count - before;
                if (before > 1 || after > 1)
                {
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: an event too many: {onto.Count} focus events onto {button}, {before} before the click on the title bar that brought the window back ({click.TotalMilliseconds:0} ms on the listener's clock) and {after} at or after it, where at most one may come before it and one after it, as the activation gives the remembered focus back: {BriefAll(onto)}."));
                }
            }
            else if (onto.Count > 1)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: an event too many: {onto.Count} focus events onto {button}, where at most one may come (one more only after a click on the title bar that had to bring the window back, and none was made): {BriefAll(onto)}."));
            }

            if (onto.Count > 0)
            {
                notes.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {onto.Count} focus event(s) of the app's onto {button}, at {string.Join(", ", onto.Select(heard => string.Create(CultureInfo.InvariantCulture, $"{heard.At.TotalMilliseconds:0} ms")))} on the listener's clock{(seen.ReactivatedAt is { } at ? string.Create(CultureInfo.InvariantCulture, $" (the click that brought the window back at {at.TotalMilliseconds:0} ms)") : string.Empty)}"));
            }
            else if (!seen.FocusEventRequired)
            {
                // Since D492 a window behind another gets no focus until it is in front: S1's reason alone.
                notes.Add($"{head}: no focus event of the app's onto {button} among these events: allowed (the focus was given before a client asked for the window's root; D490, design 15.13.2 S1)");
            }
        }

        // 4. UI Automation's focused element, and its context in the control view.
        var focusedIsTheButton = false;
        if (seen.Focused is not { } focused)
        {
            problems.Add($"{head}: UI Automation's focused element was not read (none, a read that failed, or the app's window not in front at the read), where it must be {buttonWords} (D490, design 15.13.2 S1).");
        }
        else if (!focused.FromApp)
        {
            problems.Add($"{head}: UI Automation's focused element is {ElementInWords(focused)}, where it must be the app's {buttonWords} (D490, design 15.13.2 S1).");
        }
        else if (button is not null && focused.AutomationId != button)
        {
            problems.Add($"{head}: UI Automation's focused element is {ElementInWords(focused)}, not {button}, the screen's first button (D490, design 15.13.2 S1).");
        }
        else if (button is not null)
        {
            focusedIsTheButton = true;
            notes.Add($"{head}: UI Automation's focused element {ElementInWords(focused)}");
        }

        if (focusedIsTheButton)
        {
            var passedOver = seen.Ancestors.TakeWhile(IsPassedOver).ToList();
            var context = seen.Ancestors.Skip(passedOver.Count).FirstOrDefault();
            if (passedOver.Count > 0)
            {
                notes.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {passedOver.Count} ancestor(s) of {button} in UI Automation's control view passed over as layout, as a reader passes them over when it says the focus's context: {string.Join("; ", passedOver.Select(ElementInWords))}"));
            }

            if (context is null)
            {
                problems.Add($"{head}: no ancestor of {button} in UI Automation's control view{(passedOver.Count > 0 ? " past the unnamed pane(s) noted" : string.Empty)} could be read, where its context must be {F.ScreenId}, a Group named with the screen's message (D490, design 15.13.2 S4).");
            }
            else if (context.AutomationId != F.ScreenId)
            {
                problems.Add($"{head}: the context of {button} in UI Automation's control view is {ElementInWords(context)}, not {F.ScreenId}: a reader says the screen's message with the focus only when the screen is the focus's container (D490, design 15.13.2 S4).");
            }
            else
            {
                notes.Add($"{head}: its context in UI Automation's control view {ElementInWords(context)}");
                if (context.ControlType != GroupType || context.LocalizedControlType != GroupWord)
                {
                    problems.Add($"{head}: {F.ScreenId} is a {context.ControlType ?? "control of no type"} (\"{context.LocalizedControlType}\"), not a {GroupType} (\"{GroupWord}\"): a reader names the container's type with its name, and NVDA speaks a named Group as the context, never a Custom or a Pane (D490, design 15.13.2 S4).");
                }

                if (!WordsEqual(context.Name, screenName))
                {
                    problems.Add($"{head}: {F.ScreenId} is named \"{context.Name}\", not the screen's message \"{screenName}\" (the title, then \". \" and the body, then \" \" and the path when one shows; D490, design 15.13.2 S4).");
                }

                if (!string.IsNullOrEmpty(context.HelpText))
                {
                    problems.Add($"{head}: {F.ScreenId} has the help text \"{context.HelpText}\", where it has none since D490: a reader that speaks a container's help text would say the body twice (design 15.13.2 S4).");
                }
            }
        }
        else if (seen.Focused is not null)
        {
            notes.Add($"{head}: the focus's context in UI Automation's control view not judged: the focused element is not {buttonWords}");
        }

        // 5. The app's log up to the first key.
        problems.AddRange(StartFocusLogProblems(head, seen.LogLines, button, notes));
        var told = seen.LogLines.Select(MessageOf).Where(message => message.StartsWith($"{SpeechLinePrefix}{U.Activities.GitSetup}: ", StringComparison.Ordinal)).ToList();
        if (told.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: the app's log holds {told.Count} speech line(s) of {U.Activities.GitSetup}, where a start whose focus is inside the screen asks nothing of it (D490, design 15.13.2 G1 as amended): {string.Join("; ", told.Select(message => $"\"{message}\""))}."));
        }

        return new ColdJudgement(problems, notes);
    }

    /// <summary>
    /// A start kept behind, before its click on the title bar (D492; docs/phase-8a-design.md 15.14.2's S2, 15.14.4): the start
    /// focus waits for the window's front, and nothing of the screen goes out while the window is behind. Of the listener's
    /// events from the start to the click, each notification, live region's event and focus event of the app's a problem
    /// (the focus events counted in one, onto the button or onto any other element, the app's window among them; none is
    /// noted); and, as <see cref="StartFocusProblems"/>' rule 2 has it after the click, the focus events, notifications and
    /// live region's events whose sender's process could not be read and that carry one of the screen's main buttons' ids
    /// (<c>F.ButtonOrder</c>: the first button is not read while the window is behind), the screen's or the speech window's
    /// id, or <c>VisualCommit.GitSetup</c>'s activity, counted in one problem (the review of D492's proof). Of the app's log
    /// as read just before the click: a look's line in either form a problem (the look ran behind); of the front lines,
    /// exactly one wait's line (<see cref="ColdStartFrontKind.NotInFront"/>), noted, none or two a problem, and each
    /// in-front line at the look or front line a problem (the app read itself in front while every read of the start found
    /// another window there). The rest of the front lines, and the look's line's words, are judged with the start after the
    /// click (<see cref="StartFrontProblems"/> and <see cref="StartFocusProblems"/> over the whole log). Each problem starts
    /// with <paramref name="label"/>.
    /// </summary>
    public static ColdJudgement BeforeTheClickProblems(string label, IReadOnlyList<ColdEvent> events, IReadOnlyList<string> logBeforeTheClick)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(logBeforeTheClick);
        List<string> problems = [];
        List<string> notes = [];
        var notified = events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.Notification).ToList();
        if (notified.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {notified.Count} notification(s) from the app while the window was behind, where nothing of the screen goes out while the window is behind (D492, design 15.14.2's S2): {BriefAll(notified)}."));
        }

        var live = events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.LiveRegion).ToList();
        if (live.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {live.Count} live region's event(s) from the app; with the app's backend no live region's event may come (D474 (2)): {BriefAll(live)}."));
        }

        var focuses = events.Where(heard => heard.FromApp && heard.Kind == ColdEventKind.Focus).ToList();
        if (focuses.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {focuses.Count} focus event(s) of the app's while the window was behind, where the start focus waits for the window's front and raises nothing behind (D492, design 15.14.2's S2): {BriefAll(focuses)}."));
        }
        else
        {
            notes.Add($"{label}: no focus event of the app's while the window was behind");
        }

        // What a reader would hear behind and the listener cannot tell whose it is: StartFocusProblems' rule 2 before the
        // click, with the screen's main buttons for its first button, which is not read while the window is behind.
        var unknown = events.Where(heard => !heard.FromApp && heard.ProcessId is null
            && heard.Kind is ColdEventKind.Focus or ColdEventKind.Notification or ColdEventKind.LiveRegion
            && ((heard.AutomationId is { Length: > 0 } id && (F.ButtonOrder.Contains(id) || id == F.ScreenId || id == U.SpeechSenderId)) || heard.ActivityId == U.Activities.GitSetup)).ToList();
        if (unknown.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: {unknown.Count} event(s) whose sender's process could not be read carry one of the screen's main buttons' ids, the screen's or the speech window's id, or {U.Activities.GitSetup}'s activity, while the window was behind: a screen reader would hear them, and the listener cannot tell whose they are (D492, design 15.14.2's S2): {BriefAll(unknown)}."));
        }

        var looks = StartFocusLines(logBeforeTheClick);
        if (looks.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: the app's log just before the click holds {looks.Count} start focus line(s), where the look runs only once the window is in front and the window was behind at every read of the start (D492, design 15.14.2's S2): {string.Join("; ", looks.Select(StartFocusLineInWords))}."));
        }

        var front = StartFrontLines(logBeforeTheClick);
        var waits = front.Where(line => line.Kind == ColdStartFrontKind.NotInFront).ToList();
        if (waits.Count == 1)
        {
            notes.Add($"{label}: the app's wait for its window's front, in the log just before the click: {StartFrontLineInWords(waits[0])}");
        }
        else if (waits.Count == 0)
        {
            problems.Add($"{label}: the app's log just before the click holds no wait's line, \"{StartFrontNotInFront}\", where a start behind writes it at INF as its wait for the front begins (D492, design 15.14.2's log).");
        }
        else
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{label}: the app's log just before the click holds {waits.Count} wait's lines, where a start kept behind waits once (D492, design 15.14.2's log): {string.Join("; ", waits.Select(StartFrontLineInWords))}."));
        }

        foreach (var line in front.Where(line => line.Kind is ColdStartFrontKind.InFront or ColdStartFrontKind.InFrontAfter))
        {
            problems.Add($"{label}: the app's log just before the click holds {StartFrontLineInWords(line)}, where the window was behind at every read of the start: the app read itself in front before the click (D492, design 15.14.2's S2).");
        }

        return new ColdJudgement(problems, notes);
    }

    /// <summary>
    /// A start kept behind's events split at its click on the title bar (D490; docs/phase-8a-design.md 15.13.4): those that
    /// came before <paramref name="clickAt"/>, the listener's clock just before the left button's down, and those that came
    /// at or after it, each in its order. An event goes by its own time (<see cref="ColdEvent.At"/>), not by when the
    /// listener's reader read it or a step took it, so that an event of the start while behind that was read after the click
    /// is judged with the start while behind (<see cref="BeforeTheClickProblems"/>), not as the click's
    /// (<see cref="StartFocusProblems"/>, which splits at a click that brought the window back by the same time).
    /// </summary>
    public static (IReadOnlyList<ColdEvent> Before, IReadOnlyList<ColdEvent> AtOrAfter) SplitAtTheClick(IReadOnlyList<ColdEvent> events, TimeSpan clickAt)
    {
        ArgumentNullException.ThrowIfNull(events);
        return (events.Where(heard => heard.At < clickAt).ToList(), events.Where(heard => heard.At >= clickAt).ToList());
    }

    /// <summary>
    /// <see cref="StartFocusProblems"/>' rule on the app's start focus lines: exactly one, <c>Start focus: {button}.</c> (with
    /// no button known, any one with a button); none, a line with no button, a line in neither form, a second line with a
    /// button and a line naming another button each a problem. The lines with a button are noted.
    /// </summary>
    private static List<string> StartFocusLogProblems(string head, IReadOnlyList<string> logLines, string? button, List<string> notes)
    {
        List<string> problems = [];
        var lines = StartFocusLines(logLines);
        var given = lines.Where(line => line.Given is not null).ToList();
        if (lines.Count == 0)
        {
            problems.Add($"{head}: the app's log holds no \"{StartFocusPrefix}…\" line, where the screen's first button takes the focus at a start and the app writes \"{StartFocusPrefix}{button ?? "{AutomationId}"}.\" at Info, or at Debug why none took it (D490, design 15.13.2 S1).");
        }

        foreach (var line in lines.Where(line => line.Given is null))
        {
            problems.Add(line.NoneReason is { } reason
                ? $"{head}: the app's log says that no button took the focus at the start: {StartFocusLineInWords(line)}{(StartFocusNoneReasons.Contains(reason, StringComparer.Ordinal) ? string.Empty : $", a reason that is none of design 15.13.2 S1's four ({string.Join("; ", StartFocusNoneReasons)})")} (D490, design 15.13.2 S1)."
                : $"{head}: a line of the app's log starts \"{StartFocusPrefix}\" in neither of design 15.13.2 S1's forms: {StartFocusLineInWords(line)}.");
        }

        if (given.Count > 1)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {given.Count} start focus lines with a button in the app's log, where the start focus is given once in a window's life (D490, design 15.13.2 S1): {string.Join("; ", given.Select(StartFocusLineInWords))}."));
        }

        foreach (var line in given.Where(line => button is not null && line.Given != button))
        {
            problems.Add($"{head}: the app's log says {StartFocusLineInWords(line)}, not \"{StartFocusPrefix}{button}.\": the focus was given to another button than the screen's first (D490, design 15.13.2 S1).");
        }

        foreach (var line in given)
        {
            notes.Add($"{head}: the app's start focus line {StartFocusLineInWords(line)}");
        }

        return problems;
    }

    // ---- The start focus's front (D492; docs/phase-8a-design.md 15.14.2's S2 and log, 15.14.4) ----

    /// <summary>The start of the app's front lines (D492, design 15.14.2's log), which does not begin with <see cref="StartFocusPrefix"/>.</summary>
    public const string StartFrontPrefix = "Start focus front: ";

    /// <summary>The harness's copy of the app's <c>StartFrontWait.InFrontLine</c>: Debug, at the look's read that finds the window in front.</summary>
    public const string StartFrontInFront = "Start focus front: the window is in front.";

    /// <summary>The harness's copy of the app's <c>StartFrontWait.NotInFrontLine</c>, the wait's line: Info, at the look's read that finds the window not in front, as the wait begins.</summary>
    public const string StartFrontNotInFront = "Start focus front: the window is not in front; the start focus waits for its front.";

    /// <summary>The harness's copy of the app's <c>StartFrontWait.ClosedLine</c>: Debug, at the window's close while the wait is on.</summary>
    public const string StartFrontClosed = "Start focus front: the window closed before it came to the front.";

    /// <summary>
    /// One of the app's front lines read by its words (<see cref="ColdStartFrontLine"/>; D492, design 15.14.2's log): a log
    /// entry's line, or a line that starts with <see cref="StartFrontPrefix"/>, whose message starts so; null for any other
    /// line, S1's lines among them. Its kind by its words, each fixed line whole and the front line and the failed read's by
    /// their patterns; a line of the prefix in none of the forms, or whose milliseconds do not read as a whole number, is
    /// <see cref="ColdStartFrontKind.Other"/>.
    /// </summary>
    public static ColdStartFrontLine? ReadStartFrontLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var message = MessageOf(line);
        if (!message.StartsWith(StartFrontPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        var entry = EntryStart().Match(line);
        var level = entry.Success ? entry.Groups["level"].Value : null;
        var at = TimeOf(line);
        ColdStartFrontLine Of(ColdStartFrontKind kind, long? afterMs = null) => new(at, level, message, kind, afterMs);
        return message switch
        {
            StartFrontInFront => Of(ColdStartFrontKind.InFront),
            StartFrontNotInFront => Of(ColdStartFrontKind.NotInFront),
            StartFrontClosed => Of(ColdStartFrontKind.Closed),
            _ when StartFrontInFrontAfterLine().Match(message) is { Success: true } after =>
                long.TryParse(after.Groups["ms"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var waited)
                    ? Of(ColdStartFrontKind.InFrontAfter, waited)
                    : Of(ColdStartFrontKind.Other),
            _ when StartFrontReadFailedLine().IsMatch(message) => Of(ColdStartFrontKind.ReadFailed),
            _ => Of(ColdStartFrontKind.Other),
        };
    }

    /// <summary>The app's front lines among <paramref name="logLines"/>, in their order (<see cref="ReadStartFrontLine"/>).</summary>
    public static IReadOnlyList<ColdStartFrontLine> StartFrontLines(IEnumerable<string> logLines)
    {
        ArgumentNullException.ThrowIfNull(logLines);
        return [.. logLines.Select(ReadStartFrontLine).OfType<ColdStartFrontLine>()];
    }

    /// <summary>A front line in run.txt's words: its message, its level and its time, as <see cref="StartFocusLineInWords"/> words a start focus line.</summary>
    public static string StartFrontLineInWords(ColdStartFrontLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return $"\"{line.Message}\" at {line.Level ?? "no level"}, logged at {Stamp(line.At)}";
    }

    /// <summary>
    /// The app's front lines at a start (D492; docs/phase-8a-design.md 15.14.2's log and orders, 15.14.4), judged over the
    /// whole log (<paramref name="logLines"/>) against its first look's line (S1's, either form; <see cref="StartFocusLines"/>)
    /// by <paramref name="rule"/>. <paramref name="clicksAt"/> are the moments of the start's own clicks on the title bar,
    /// in order, each made right after a read of the foreground that found the window behind: each the wall clock just
    /// before the left button's down. <paramref name="checkClickAt"/> is the check's click before the first key
    /// (<c>EnsureForeground</c>), the wall clock just before the call that sends it, null with none: at a start in front its
    /// order against the wait's line and the front line is noted, never judged, since the check clicks only when it finds
    /// the window behind just before the first key, which can be after the window came in front, its wait ended and it left
    /// the front again (the review of D492's proof); the start kept behind takes none. A line's stamp and a click's moment
    /// are compared cut to the millisecond, as the log cuts its stamps: a line stamped in the click's millisecond is at or
    /// after it. Each problem starts with <paramref name="label"/>.
    /// <list type="bullet">
    /// <item>For both rules: each <see cref="ColdStartFrontKind.Closed"/>, <see cref="ColdStartFrontKind.ReadFailed"/> and
    /// <see cref="ColdStartFrontKind.Other"/> line one problem by its kind, its level not judged; a front line after the first
    /// look's line a problem (the window reads its front before its look); the in-front line at DBG, the wait's line and the
    /// front line at INF, a line of those three kinds at another level a problem; each front line's waited milliseconds
    /// noted. A log with no look's line (a window closed after a read found it in front and before its activation) has its
    /// front lines judged by their forms alone, and the want of a look's line noted: it is <see cref="StartFocusProblems"/>'
    /// problem, which requires exactly one start focus line.</item>
    /// <item><see cref="ColdFrontRule.InFront"/> (<c>Cold_first_run</c>, <c>Cold_first_run_registering</c>): the lines of the
    /// three kinds in exactly one of two forms, else one problem that names them: one in-front line (the window in front at
    /// the look); or one wait's line and after it one front line (the look came before the window was in front: before the
    /// start's own click, whose topmost call waits on the app's UI thread, or before a window that came in front by itself).
    /// When a click of the start's came after the wait's line, the front line is stamped at or after the first such click's
    /// moment, else a problem. Noted: which form, and for the second whether a click of the start's came after the wait's
    /// line and, when the check clicked, the check's click against the two lines. A log with neither form is
    /// a problem: on Windows the app reads its front before the look. The second form may repeat (the wait again at an
    /// activation that came with the window behind, design 15.14.2's orders, the product's correct behaviour): two or more
    /// pairs of a wait's line and a front line, in order, hold too, their count noted and the clicks' order not judged (the
    /// lead's ruling 135).</item>
    /// <item><see cref="ColdFrontRule.KeptBehind"/> (<c>Cold_first_run_behind</c>, <paramref name="clicksAt"/> its one click's
    /// down): exactly one wait's line, stamped before the click's down; exactly one front line, stamped at or after it, and
    /// after the wait's line; no in-front line (the app read itself in front at the look while every read of the start found
    /// another window in front); each other count or order a problem. Noted: the front line's milliseconds (above) and the
    /// milliseconds from the click's down to the front line.</item>
    /// </list>
    /// </summary>
    public static ColdJudgement StartFrontProblems(string label, IReadOnlyList<string> logLines, ColdFrontRule rule, IReadOnlyList<DateTimeOffset> clicksAt, DateTimeOffset? checkClickAt = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(label);
        ArgumentNullException.ThrowIfNull(logLines);
        ArgumentNullException.ThrowIfNull(clicksAt);
        if (rule == ColdFrontRule.KeptBehind && clicksAt.Count != 1)
        {
            throw new ArgumentException(string.Create(CultureInfo.InvariantCulture, $"The start kept behind is judged against its one click's down, not {clicksAt.Count} clicks."), nameof(clicksAt));
        }

        if (rule == ColdFrontRule.KeptBehind && checkClickAt is not null)
        {
            throw new ArgumentException("The start kept behind makes no check's click before its first key.", nameof(checkClickAt));
        }

        List<string> problems = [];
        List<string> notes = [];
        var head = $"{label}: the front lines";

        // The front lines in the log's order, each with its place, and the first look's line with its place.
        List<(int Place, ColdStartFrontLine Line)> front = [];
        (int Place, ColdStartFocusLine Line)? look = null;
        for (var place = 0; place < logLines.Count; place++)
        {
            if (look is null && ReadStartFocusLine(logLines[place]) is { } focusLine)
            {
                look = (place, focusLine);
            }

            if (ReadStartFrontLine(logLines[place]) is { } frontLine)
            {
                front.Add((place, frontLine));
            }
        }

        // For both rules, line by line.
        foreach (var (place, line) in front)
        {
            var words = StartFrontLineInWords(line);
            switch (line.Kind)
            {
                case ColdStartFrontKind.Closed:
                    problems.Add($"{head}: the app's log says that the window closed while the start focus waited for its front: {words} (D492, design 15.14.2's log).");
                    break;
                case ColdStartFrontKind.ReadFailed:
                    problems.Add($"{head}: the app's log says that a read of the foreground failed and the start focus looked as if the window were in front: {words}; the start's front cannot be vouched for (D492, design 15.14.2's log).");
                    break;
                case ColdStartFrontKind.Other:
                    problems.Add($"{head}: a line of the app's log starts \"{StartFrontPrefix}\" in none of design 15.14.2's forms: {words}.");
                    break;
            }

            if (look is { } first && place > first.Place)
            {
                problems.Add($"{head}: {words} comes after the app's first start focus line, {StartFocusLineInWords(first.Line)}, where the window reads its front before its look (D492, design 15.14.2's log).");
            }

            var level = line.Kind switch
            {
                ColdStartFrontKind.InFront => "DBG",
                ColdStartFrontKind.NotInFront or ColdStartFrontKind.InFrontAfter => "INF",
                _ => null,
            };
            if (level is not null && line.Level != level)
            {
                problems.Add($"{head}: {words}, where the app writes that line at {level} (D492, design 15.14.2's log).");
            }

            if (line.Kind == ColdStartFrontKind.InFrontAfter)
            {
                notes.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: the window waited {line.AfterMs} ms for its front, by the app's own count: {words}"));
            }
        }

        if (look is null)
        {
            notes.Add($"{head}: the app's log holds no start focus line, so its front lines are judged by their forms alone (the want of that line is the start focus's problem: StartFocusProblems requires exactly one)");
        }

        // The forms: the lines of the three kinds the start's reads write, in their order.
        var forms = front.Where(entry => entry.Line.Kind is ColdStartFrontKind.InFront or ColdStartFrontKind.NotInFront or ColdStartFrontKind.InFrontAfter).ToList();
        if (rule == ColdFrontRule.InFront)
        {
            InFrontForms(head, forms, clicksAt, checkClickAt, problems, notes);
        }
        else
        {
            KeptBehindForm(head, forms, clicksAt[0], problems, notes);
        }

        return new ColdJudgement(problems, notes);
    }

    /// <summary>
    /// <see cref="StartFrontProblems"/>' rule <see cref="ColdFrontRule.InFront"/> on the lines of the three kinds
    /// (<paramref name="forms"/>): one in-front line, or one or more pairs of a wait's line and a front line, the order of the
    /// start's own click (<paramref name="clicksAt"/>) judged for one pair alone (the lead's ruling 135), and there the check's
    /// click (<paramref name="checkClickAt"/>) noted against the lines, never judged; the problems and notes added to
    /// <paramref name="problems"/> and <paramref name="notes"/>.
    /// </summary>
    private static void InFrontForms(string head, List<(int Place, ColdStartFrontLine Line)> forms, IReadOnlyList<DateTimeOffset> clicksAt, DateTimeOffset? checkClickAt, List<string> problems, List<string> notes)
    {
        var lines = forms.Select(entry => entry.Line).ToList();
        if (lines is [{ Kind: ColdStartFrontKind.InFront } inFront])
        {
            notes.Add($"{head}: the first form of a start in front, the window in front at the look: {StartFrontLineInWords(inFront)}");
            return;
        }

        var pairs = lines.Count / 2;
        var inPairs = lines.Count > 0 && lines.Count % 2 == 0
            && lines.Select((line, index) => line.Kind == (index % 2 == 0 ? ColdStartFrontKind.NotInFront : ColdStartFrontKind.InFrontAfter)).All(holds => holds);
        if (!inPairs)
        {
            problems.Add(lines.Count == 0
                ? $"{head}: the app's log holds no front line, where on Windows the app reads its window's front before the look and writes \"{StartFrontInFront}\" at DBG, or \"{StartFrontNotInFront}\" and then \"Start focus front: the window is in front after {{n}} ms.\" at INF (D492, design 15.14.2's log)."
                : $"{head}: the app's front lines are in neither form of a start in front, the window in front at the look (\"{StartFrontInFront}\") or the wait's line and after it the front line, a pair that may repeat (D492, design 15.14.4; the lead's ruling 135): {string.Join("; ", lines.Select(StartFrontLineInWords))}.");
            return;
        }

        if (pairs > 1)
        {
            notes.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: the second form of a start in front, {pairs} times: the window was behind again at an activation after its front, and waited again (design 15.14.2's orders; the lead's ruling 135): {string.Join("; ", lines.Select(StartFrontLineInWords))}; the clicks' order not judged"));
            return;
        }

        var (wait, front) = (lines[0], lines[1]);
        var form = $"{head}: the second form of a start in front, the look before the window was in front: {StartFrontLineInWords(wait)}, then {StartFrontLineInWords(front)}; ";
        if (wait.At is not { } waitAt || front.At is not { } frontAt)
        {
            notes.Add(form + "the clicks not judged against the lines: a line has no time");
            return;
        }

        if (clicksAt.Select(ToTheMillisecond).Where(click => click >= waitAt).Select(click => (DateTimeOffset?)click).FirstOrDefault() is { } clicked)
        {
            if (frontAt < clicked)
            {
                problems.Add($"{head}: the front line {StartFrontLineInWords(front)} is stamped before the click on the title bar at {Stamp(clicked)}, which came after the wait's line {StartFrontLineInWords(wait)}: after such a click the window comes in front by it (D492, design 15.14.4).");
            }

            notes.Add(form + $"a click on the title bar came after the wait's line, at {Stamp(clicked)}, and the front line {SignedMilliseconds((frontAt - clicked).TotalMilliseconds)} from it (to the millisecond, as the log cuts its stamps)");
        }
        else
        {
            notes.Add(form + (checkClickAt is null
                ? "no click on the title bar came after the wait's line (the window came in front by itself, or by a click before that line)"
                : "no click of the start's on the title bar came after the wait's line (the window came in front by itself, by a click before that line or by the check's click, noted apart)"));
        }

        // The check's click, noted and never judged (the review of D492's proof): it is made only when the check finds the
        // window behind just before the first key, which can be after the window came in front, its wait ended and it left
        // the front again, so the front line may lie before it in a correct log.
        if (checkClickAt is { } check)
        {
            var checkedAt = ToTheMillisecond(check);
            notes.Add($"{head}: the check's click on the title bar before the first key, its call begun at {Stamp(checkedAt)}, came {(checkedAt >= waitAt ? "after" : "before")} the wait's line, and the front line {SignedMilliseconds((frontAt - checkedAt).TotalMilliseconds)} from it (to the millisecond, as the log cuts its stamps); not judged: the check clicks only when it finds the window behind just before the first key, which can be after the window came in front, its wait ended and it left the front again (D492, design 15.14.4)");
        }
    }

    /// <summary>
    /// <see cref="StartFrontProblems"/>' rule <see cref="ColdFrontRule.KeptBehind"/> on the lines of the three kinds
    /// (<paramref name="forms"/>) against the click's down (<paramref name="click"/>): no in-front line, one wait's line before
    /// the down, one front line at or after it and after the wait's line; the problems and notes added to
    /// <paramref name="problems"/> and <paramref name="notes"/>.
    /// </summary>
    private static void KeptBehindForm(string head, List<(int Place, ColdStartFrontLine Line)> forms, DateTimeOffset click, List<string> problems, List<string> notes)
    {
        var down = ToTheMillisecond(click);
        foreach (var (_, line) in forms.Where(entry => entry.Line.Kind == ColdStartFrontKind.InFront))
        {
            problems.Add($"{head}: {StartFrontLineInWords(line)}: the app read its window in front at the look, where every read of the start found another window in front (D492, design 15.14.4).");
        }

        var waits = forms.Where(entry => entry.Line.Kind == ColdStartFrontKind.NotInFront).ToList();
        if (waits.Count == 0)
        {
            problems.Add($"{head}: the app's log holds no wait's line, \"{StartFrontNotInFront}\", where a start kept behind writes it at INF as its wait for the front begins (D492, design 15.14.2's log).");
        }
        else if (waits.Count > 1)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {waits.Count} wait's lines in the app's log, where a start kept behind waits once, behind until its click (D492, design 15.14.4): {string.Join("; ", waits.Select(entry => StartFrontLineInWords(entry.Line)))}."));
        }
        else if (waits[0].Line.At is not { } waitAt || waitAt >= down)
        {
            problems.Add($"{head}: the wait's line {StartFrontLineInWords(waits[0].Line)} is not stamped before the click's down at {Stamp(click)}, where the window waits behind from its look until that click (D492, design 15.14.4).");
        }

        var fronts = forms.Where(entry => entry.Line.Kind == ColdStartFrontKind.InFrontAfter).ToList();
        if (fronts.Count == 0)
        {
            problems.Add($"{head}: the app's log holds no front line, \"Start focus front: the window is in front after {{n}} ms.\", where the wait ends at the window's front, which the click on its title bar gives (D492, design 15.14.2's log).");
        }
        else if (fronts.Count > 1)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{head}: {fronts.Count} front lines in the app's log, where the one wait ends once (D492, design 15.14.4): {string.Join("; ", fronts.Select(entry => StartFrontLineInWords(entry.Line)))}."));
        }
        else if (fronts[0].Line.At is not { } frontAt || frontAt < down)
        {
            problems.Add($"{head}: the front line {StartFrontLineInWords(fronts[0].Line)} is stamped before the click's down at {Stamp(click)}, where the window comes in front only by that click (D492, design 15.14.4).");
        }

        if (waits is [var wait] && fronts is [var front])
        {
            if (front.Place < wait.Place)
            {
                problems.Add($"{head}: the front line {StartFrontLineInWords(front.Line)} comes before the wait's line {StartFrontLineInWords(wait.Line)} in the app's log (D492, design 15.14.2's log).");
            }

            if (front.Line.At is { } stamped)
            {
                notes.Add($"{head}: the start kept behind: the wait's line {StartFrontLineInWords(wait.Line)}; the click's down at {Stamp(click)}; the front line {SignedMilliseconds((stamped - click).TotalMilliseconds)} from that down on the wall clock (the log cuts its stamps to whole milliseconds)");
            }
        }
    }

    /// <summary>A wall clock cut to whole milliseconds, as the log cuts its stamps, so that a click is placed against a line as run.txt shows both.</summary>
    private static DateTimeOffset ToTheMillisecond(DateTimeOffset wall) => wall.AddTicks(-(wall.Ticks % TimeSpan.TicksPerMillisecond));

    // ---- The start kept behind (Cold_first_run_behind; the lead's ruling R2 of D487, as D490 and D492 amend it) ----

    /// <summary>The words every problem of a start kept behind whose start was not as the fact needs it begins with (D487), so that it is never taken for a failure of the app.</summary>
    public const string BehindConditionNotMet = "the start's condition was not met: ";

    /// <summary>
    /// <c>Cold_first_run_behind</c>'s condition before its click (the lead's ruling R2 of D487): each read of the foreground
    /// after the app's window was first seen (<paramref name="reads"/>: at its first sight, +100, +500, +1,000 and +3,000 ms,
    /// each look of the start's wait for the app's wait's line and past it when it looked (D492, design 15.14.4), and just
    /// before the click) found another window in front. Each read that found the app's window in front is one problem that begins with
    /// <see cref="BehindConditionNotMet"/> and says what was read, and so is the want of any read; none when the start was
    /// kept behind. What the app did meanwhile is the app's, judged apart (<see cref="BeforeTheClickProblems"/>).
    /// </summary>
    public static IReadOnlyList<string> BehindConditionProblems(IReadOnlyList<ColdFrontRead> reads)
    {
        ArgumentNullException.ThrowIfNull(reads);
        List<string> problems = [];
        if (reads.Count == 0)
        {
            problems.Add(BehindConditionNotMet + "no read of the foreground was made after the app's window was first seen.");
        }

        foreach (var read in reads.Where(read => read.InFront))
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}the app's window was the foreground window at the read {read.When} ({read.AfterFirstSeenMs:0.0} ms after it was first seen): {read.Foreground}."));
        }

        return problems;
    }

    /// <summary>A line's time stamp in the log's format, or <c>no time</c>.</summary>
    private static string When(ColdSpeechLine line) => Stamp(line.At);

    /// <summary>A time stamp in the log's format, or <c>no time</c>.</summary>
    private static string Stamp(DateTimeOffset? at) =>
        at is { } stamp ? stamp.ToString(LogTimeFormat, CultureInfo.InvariantCulture) : "no time";

    /// <summary>A raise's line (<see cref="ColdSpeechLineKind.RaisedConsulted"/> or <see cref="ColdSpeechLineKind.RaisedNotConsulted"/>) from its match; null when a number does not read.</summary>
    private static ColdSpeechLine? Raise(ColdSpeechLineKind kind, Match match, DateTimeOffset? at) =>
        Number(match, "length") is { } length
            ? new ColdSpeechLine(kind, at, match.Groups["activity"].Value, length, match.Groups["processing"].Value, match.Groups["calls"].Value)
            : null;

    /// <summary>A whole number a match's group holds, null when it does not read as an <see cref="int"/>.</summary>
    private static int? Number(Match match, string group) =>
        int.TryParse(match.Groups[group].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>A log entry's time stamp (<c>yyyy-MM-dd HH:mm:ss.fff zzz</c>, the wall clock of the app's machine, as <c>FileAppLog</c> writes it), or null when the line is no entry's first line.</summary>
    public static DateTimeOffset? TimeOf(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var entry = EntryStart().Match(line);
        return entry.Success && DateTimeOffset.TryParseExact(entry.Groups["time"].Value, LogTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time
            : null;
    }

    /// <summary>The format of a log entry's time stamp (<c>FileAppLog</c>), which run.txt also writes Attach's span in.</summary>
    public const string LogTimeFormat = "yyyy-MM-dd HH:mm:ss.fff zzz";

    /// <summary>The short letter of a counted kind, as run.txt and found-prove.md write it: F, N, L.</summary>
    public static string Letter(ColdHeard heard) => heard switch
    {
        ColdHeard.Focus => "F",
        ColdHeard.Notification => "N",
        ColdHeard.LiveRegion => "L",
        _ => "-",
    };

    /// <summary>A counted kind in words for a verdict: <c>focus event onto the row (F)</c>, <c>notification (N)</c>, <c>live region's event (L)</c>.</summary>
    public static string KindInWords(ColdHeard heard) => heard switch
    {
        ColdHeard.Focus => "focus event onto the row (F)",
        ColdHeard.Notification => "notification (N)",
        ColdHeard.LiveRegion => "live region's event (L)",
        _ => "event",
    };

    /// <summary>UI Automation's LiveSetting in words: 0 <c>Off</c>, 1 <c>Polite</c>, 2 <c>Assertive</c>; any other value as it came.</summary>
    public static string LiveSettingName(object? value) => value switch
    {
        0 => "Off",
        1 => "Polite",
        2 => "Assertive",
        null => "null",
        _ => Words(value),
    };

    /// <summary>A value UI Automation gave, in words for run.txt, with no call into UI Automation: a string as it is, numbers in the invariant culture, an array's items joined by dots.</summary>
    public static string Words(object? value) => value switch
    {
        null => "null",
        string text => text,
        bool flag => flag ? "true" : "false",
        int[] parts => string.Join('.', parts.Select(part => part.ToString(CultureInfo.InvariantCulture))),
        Array array => string.Create(CultureInfo.InvariantCulture, $"an array of {array.Length}"),
        IConvertible convertible => convertible.ToString(CultureInfo.InvariantCulture),
        _ => value.GetType().Name,
    };

    /// <summary>
    /// Part U's Narrator walk-through, steps 3 to 8 (docs/test-reports/phase-8a.md, "The Narrator walk-through by hand
    /// (part U)"), from no selection, as the display rows each key lands on: Down four times (step 3), Down to HEAD's row
    /// (step 4), Home, End and PageDown on the last row, which moves nothing (step 5), Up until HEAD's row, then
    /// Shift+Down twice (step 6), Down (step 7), Up to the working-changes row (step 8).
    /// </summary>
    /// <param name="lastRow">The last display row (End's). PageDown is pressed on it alone, so it lands there.</param>
    /// <param name="headRow">HEAD's display row ("Main work"): 4, the fifth Down's, as steps 3 and 4 have it.</param>
    public static IReadOnlyList<ColdMove> Steps3To8(int lastRow, int headRow)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(headRow, 4);
        ArgumentOutOfRangeException.ThrowIfLessThan(lastRow, headRow + 3);
        List<ColdMove> moves = [];
        var at = -1;
        void Move(int step, string key)
        {
            var to = key switch
            {
                Down or ShiftDown => Math.Min(at + 1, lastRow),
                Up => Math.Max(at - 1, 0),
                Home => 0,
                End or PageDown => lastRow,
                _ => throw new ArgumentOutOfRangeException(nameof(key), key, "The walk moves by Down, Up, Home, End, PageDown and Shift+Down alone."),
            };
            moves.Add(new ColdMove(step, key, to == at ? null : to));
            at = to;
        }

        for (var down = 0; down < 4; down++)
        {
            Move(3, Down);
        }

        Move(4, Down);
        Move(5, Home);
        Move(5, End);
        Move(5, PageDown);
        while (at > headRow)
        {
            Move(6, Up);
        }

        Move(6, ShiftDown);
        Move(6, ShiftDown);
        Move(7, Down);
        while (at > 0)
        {
            Move(8, Up);
        }

        return moves;
    }

    /// <summary>
    /// A commit's labels as the graph draws them, from the full names of the refs that point at it (<c>git for-each-ref
    /// --points-at</c>): <c>refs/heads/&lt;b&gt;</c> a local branch, the current one when it is <paramref name="headBranch"/>;
    /// <c>refs/remotes/&lt;r&gt;/&lt;b&gt;</c> a remote branch, its <c>HEAD</c> left out; <c>refs/tags/&lt;t&gt;</c> a tag; any other
    /// ref (the stash) left out. In drawing order: by <see cref="RefLabelKind"/>, whose order is the drawing order, then by
    /// name.
    /// </summary>
    public static IReadOnlyList<RefLabel> LabelsOf(IEnumerable<string> refNames, string? headBranch)
    {
        ArgumentNullException.ThrowIfNull(refNames);
        List<RefLabel> labels = [];
        foreach (var refName in refNames.Select(name => name.Trim()).Where(name => name.Length > 0))
        {
            if (refName.StartsWith("refs/heads/", StringComparison.Ordinal))
            {
                var branch = refName["refs/heads/".Length..];
                labels.Add(new RefLabel(branch, branch == headBranch ? RefLabelKind.CurrentBranch : RefLabelKind.LocalBranch, refName));
            }
            else if (refName.StartsWith("refs/remotes/", StringComparison.Ordinal) && !refName.EndsWith("/HEAD", StringComparison.Ordinal))
            {
                labels.Add(new RefLabel(refName["refs/remotes/".Length..], RefLabelKind.RemoteBranch, refName));
            }
            else if (refName.StartsWith("refs/tags/", StringComparison.Ordinal))
            {
                labels.Add(new RefLabel(refName["refs/tags/".Length..], RefLabelKind.Tag, refName));
            }
        }

        return [.. labels.OrderBy(label => label.Kind).ThenBy(label => label.Text, StringComparer.Ordinal)];
    }

    /// <summary>
    /// One event in words for run.txt, its time after <paramref name="mark"/>: from another process, its kind, process and,
    /// for a notification, the arguments the event itself handed over (nothing of that program is read); from the app, or
    /// from a sender whose process could not be read, its kind, sender (id, control type, class, name, its help text where
    /// it was read, live setting as read raw and through FlaUI's typed property, runtime id), when it was read, a
    /// notification's kind, processing, display string and activity id, a change's detail, an (F)'s PositionInSet,
    /// SizeOfSet and IsSelected, and what it speaks by the rules (a sender whose process could not be read is never
    /// counted), with <c>COUNTED</c> when <paramref name="counted"/>.
    /// </summary>
    public static string Describe(ColdEvent heard, TimeSpan mark, bool counted)
    {
        ArgumentNullException.ThrowIfNull(heard);
        var at = SignedMilliseconds((heard.At - mark).TotalMilliseconds);
        var notification = heard.Kind == ColdEventKind.Notification
            ? $"; notification kind {heard.NotificationKind}, processing {heard.NotificationProcessing}, display string \"{heard.DisplayString}\", activity id \"{heard.ActivityId}\""
            : string.Empty;
        if (!heard.FromApp && heard.ProcessId is { } other)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{at} {heard.Kind} from another process ({other}), not the app's{notification}");
        }

        var help = heard.HelpText is { } helpText ? $", help text \"{helpText}\"" : string.Empty;
        var typed = heard.LiveSettingTyped is { } flaUi ? $" (FlaUI's typed read {flaUi})" : string.Empty;
        var nameRead = heard.NameReadAt is { } nameAt ? $" (its name at {SignedMilliseconds((nameAt - mark).TotalMilliseconds)})" : string.Empty;
        var sender = string.Create(
            CultureInfo.InvariantCulture,
            $"{heard.AutomationId ?? "(no id)"} ({heard.ControlType}, class {heard.ClassName ?? "none"}) \"{heard.Name}\"{help}, live setting {heard.LiveSetting}{typed}, runtime id {heard.RuntimeId}, read at {SignedMilliseconds((heard.ReadAt - mark).TotalMilliseconds)}{nameRead}");
        var text = heard.FromApp
            ? $"{at} {heard.Kind} from {sender}"
            : $"{at} {heard.Kind} from a sender whose process could not be read (process unreadable): {sender}";
        text += notification;
        if (heard.Detail is { } detail)
        {
            text += $"; {detail}";
        }

        if (heard.PositionInSet is not null || heard.SizeOfSet is not null || heard.IsSelected is not null)
        {
            text += $"; PositionInSet {heard.PositionInSet}, SizeOfSet {heard.SizeOfSet}, SelectionItem.IsSelected {heard.IsSelected}";
        }

        var speaks = Speaks(heard);
        text += !heard.FromApp
            ? "; never counted: its process is not known to be the app's"
            : speaks == ColdHeard.None ? "; speaks nothing by the rules" : $"; ({Letter(speaks)}) speaks \"{SpokenWords(heard)}\"";
        return counted ? text + " [COUNTED]" : text;
    }

    /// <summary>
    /// A signed number of milliseconds in run.txt's words, rounded to whole ones, its sign always written once:
    /// <c>+147 ms</c>, <c>-147 ms</c>, <c>+0 ms</c>; never <c>+-147 ms</c>. The notes' one formatter for a time measured from
    /// a mark that may come after it (<see cref="Describe"/>'s events before their step's key, a log line before the moment it
    /// is measured from).
    /// </summary>
    public static string SignedMilliseconds(double milliseconds) =>
        milliseconds.ToString("+0;-0;+0", CultureInfo.InvariantCulture) + " ms";

    /// <summary>
    /// The events in one line for a failure's message: kind and sender's id each, the app's and those whose process could
    /// not be read (marked so), the other processes' counted together; <c>none</c> when empty.
    /// </summary>
    public static string Briefly(IReadOnlyCollection<ColdEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        var named = events.Where(heard => heard.FromApp || heard.ProcessId is null).ToList();
        var others = events.Count - named.Count;
        var parts = named.Select(heard => (heard.Kind switch
        {
            ColdEventKind.Structure or ColdEventKind.Property => $"{heard.Kind} {heard.Detail} from {heard.AutomationId ?? "(no id)"}",
            ColdEventKind.Notification => $"Notification \"{heard.DisplayString}\" from {heard.AutomationId ?? "(no id)"}",
            _ => $"{heard.Kind} from {heard.AutomationId ?? "(no id)"} \"{heard.Name}\" (live setting {heard.LiveSetting})",
        }) + (heard.FromApp ? string.Empty : " (process unreadable)")).ToList();
        if (others > 0)
        {
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"{others} from other processes"));
        }

        return parts.Count == 0 ? "none" : string.Join("; ", parts);
    }

    /// <summary>
    /// One event in the words of a one-channel problem: what the rules judge of it. A notification with its sender, its
    /// activity and its processing; a focus event with its sender, name, IsSelected where it was read, live setting and
    /// runtime id; a live region's event with its sender, name and live setting; anything else by its kind and detail.
    /// </summary>
    public static string Brief(ColdEvent heard)
    {
        ArgumentNullException.ThrowIfNull(heard);
        var whose = heard.FromApp ? string.Empty : heard.ProcessId is { } other ? string.Create(CultureInfo.InvariantCulture, $" (another process, {other})") : " (process unreadable)";
        return heard.Kind switch
        {
            ColdEventKind.Notification => $"(N) \"{heard.DisplayString}\" from {Sender(heard)}, activity {heard.ActivityId ?? "none"}, processing {heard.NotificationProcessing ?? "none"}{whose}",
            ColdEventKind.Focus => $"focus event onto {Sender(heard)} \"{heard.Name}\"{(heard.IsSelected is { } selected ? $", IsSelected {selected}" : string.Empty)}, live setting {heard.LiveSetting}, runtime id {heard.RuntimeId}{whose}",
            ColdEventKind.LiveRegion => $"live region's event from {Sender(heard)} \"{heard.Name}\", live setting {heard.LiveSetting}{whose}",
            _ => $"{heard.Kind} {heard.Detail} from {Sender(heard)}{whose}",
        };
    }

    /// <summary>
    /// The held line of a fact's control (design 15.4.2, 15.4.5), for <see cref="Verdict"/>'s <c>warmHeard</c>: after
    /// <paramref name="element"/> was read on purpose, <paramref name="what"/> gave exactly one event of
    /// <paramref name="kind"/> and no live region, and its live setting read Off.
    /// </summary>
    public static string ControlHeld(string element, string what, ColdHeard kind)
    {
        ArgumentException.ThrowIfNullOrEmpty(element);
        ArgumentException.ThrowIfNullOrEmpty(what);
        return $"after {element} was read on purpose, {what} gave exactly one {KindInWords(kind)} and no live region, and its live setting read Off.";
    }

    /// <summary>
    /// A fact's verdict: empty when its cold part and its control both held; otherwise the cold part's problems and what
    /// the control showed. The control is a one-channel control (design 15.4.5): the element read on purpose, its live
    /// setting Off, the same move once more, exactly one event of the expected kind and no live region. A cold part that
    /// failed beside a control that held is the app's failure, which the verdict says where the control is one that hears
    /// the element (<paramref name="kind"/>); a control that failed says that a client that has read the element hears it
    /// twice, or not at all. A control that could not be run (<paramref name="warmNotRun"/>, its reason), or that gave no
    /// held line and no problem (an empty <paramref name="warmHeard"/>), fails the verdict too, whatever the cold part did:
    /// without it the cold part's result cannot be weighed. <paramref name="kind"/> words the parts for a fact that is not
    /// cold by design, or whose control ran after a client had reached the app
    /// (<see cref="ColdVerdictKind.ColdWithLateControl"/>: its held control adds <see cref="LateControlHeld"/> where the cold
    /// part failed, in place of the sentence that makes the failure the app's), or that has no control of its own (then
    /// <paramref name="warmHeard"/> says why: <see cref="ColdVerdictKind.WarmWithoutControl"/>, its steps not called cold, and
    /// <see cref="ColdVerdictKind.ColdWithoutControl"/>, its steps called cold).
    /// </summary>
    public static string Verdict(string what, IReadOnlyList<string> cold, IReadOnlyList<string> warm, string warmHeard, string? warmNotRun = null, ColdVerdictKind kind = ColdVerdictKind.Cold)
    {
        ArgumentException.ThrowIfNullOrEmpty(what);
        ArgumentNullException.ThrowIfNull(cold);
        ArgumentNullException.ThrowIfNull(warm);
        var noControl = kind is ColdVerdictKind.WarmWithoutControl or ColdVerdictKind.ColdWithoutControl;
        if (!noControl && warmNotRun is null && warm.Count == 0 && string.IsNullOrWhiteSpace(warmHeard))
        {
            warmNotRun = "the control gave no held line and no problem";
        }

        if (cold.Count == 0 && warm.Count == 0 && warmNotRun is null)
        {
            return string.Empty;
        }

        var coldSteps = kind is ColdVerdictKind.Cold or ColdVerdictKind.ColdWithLateControl or ColdVerdictKind.ColdWithoutControl;
        var lines = new List<string>
        {
            (coldSteps, cold.Count == 0) switch
            {
                (true, true) => $"COLD PART ({what}): held, every step heard on exactly one channel, as a screen reader that never reads below what it is handed would hear it.",
                (true, false) => string.Create(CultureInfo.InvariantCulture, $"COLD PART ({what}): FAILED, {cold.Count} problem(s); a screen reader that never reads below what it is handed does not hear it there on exactly one channel:"),
                (false, true) => $"STEPS ({what}, not cold by design): held, every step heard on exactly one channel.",
                (false, false) => string.Create(CultureInfo.InvariantCulture, $"STEPS ({what}, not cold by design): FAILED, {cold.Count} problem(s); not heard there on exactly one channel:"),
            },
        };
        lines.AddRange(cold.Select(problem => "  - " + problem));
        if (noControl)
        {
            lines.Add($"CONTROL: none: {warmHeard}");
            lines.AddRange(warm.Select(problem => "  - " + problem));
        }
        else if (warmNotRun is not null)
        {
            lines.Add($"CONTROL (one channel): NOT RUN: {warmNotRun}. Without it the cold part's result cannot be told from a deaf listener's.");
            lines.AddRange(warm.Select(problem => "  - " + problem));
        }
        else if (warm.Count == 0)
        {
            lines.Add($"CONTROL (one channel): held: {warmHeard}"
                + (cold.Count == 0
                    ? string.Empty
                    : kind == ColdVerdictKind.ColdWithLateControl
                        ? " " + LateControlHeld
                        : " The listener hears the element on one channel once it has been read, so the failure above is the app's, not the listener's."));
        }
        else
        {
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"CONTROL (one channel): FAILED, {warm.Count} problem(s): a client that has read the element hears it twice, or not at all:"));
            lines.AddRange(warm.Select(problem => "  - " + problem));
        }

        return string.Join('\n', lines);
    }

    /// <summary>The expected channel in words for a problem: the kind, its sender, its words and what is judged of it.</summary>
    public static string ExpectedInWords(ColdExpectation expected, ColdRoute route = ColdRoute.Backend)
    {
        ArgumentNullException.ThrowIfNull(expected);
        return expected.Kind switch
        {
            ColdHeard.Focus => $"focus event onto {U.SelectedRowId} (ListItem) named \"{expected.Words}\", {(expected.Selected ? "selected" : "not selected (the graph's entry row)")}, its live setting {RowLiveSetting(route)}",
            ColdHeard.Notification => $"notification \"{expected.Words}\" from {U.SpeechSenderId} ({U.SpeechSenderControlType}, class {U.SpeechSenderClass}), activity {expected.ActivityId}, processing {expected.Processing}",
            ColdHeard.LiveRegion => $"live region's event from {expected.SenderId} named \"{expected.Words}\", its live setting Polite",
            _ => "nothing",
        };
    }

    /// <summary>The expected channel's own properties (rule 1 of <see cref="OneChannelProblems"/>), the one event found at <paramref name="index"/>; the focus events that cut an (N) are named.</summary>
    private static List<string> ChannelProblems(string label, IReadOnlyList<ColdEvent> events, int index, ColdExpectation expected, ColdRoute route, bool[] named)
    {
        List<string> problems = [];
        var heard = events[index];
        switch (expected.Kind)
        {
            case ColdHeard.Focus:
                if (heard.ClassName != U.SelectedRowClass)
                {
                    problems.Add($"{label}: one channel: the focus event onto {U.SelectedRowId} \"{heard.Name}\" comes from class {heard.ClassName ?? "none"}, not {U.SelectedRowClass}, the row's cursor's.");
                }

                var selected = expected.Selected ? "true" : "false";
                if (heard.IsSelected != selected)
                {
                    problems.Add($"{label}: one channel: the focus event onto {U.SelectedRowId} \"{heard.Name}\" reads IsSelected {heard.IsSelected ?? "null"}, not {selected}: "
                        + (expected.Selected ? "the row the key selected must be heard as selected." : "the graph's entry row is not selected and must not be heard as selected (D481)."));
                }

                var live = RowLiveSetting(route);
                if (heard.LiveSetting != live)
                {
                    problems.Add($"{label}: one channel: the focus event onto {U.SelectedRowId} \"{heard.Name}\" has its live setting {heard.LiveSetting ?? "null"}, not {live}: "
                        + (route == ColdRoute.Backend
                            ? "with the app's backend the row's live region must be Off, or a client that reached it hears the row twice."
                            : $"without the backend ({U.SpeechVariable}={U.SpeechOff}) the row's live region speaks, Polite, as on macOS and Linux."));
                }

                break;

            case ColdHeard.Notification:
                if (heard.AutomationId != U.SpeechSenderId || heard.ClassName != U.SpeechSenderClass || heard.ControlType != U.SpeechSenderControlType)
                {
                    problems.Add($"{label}: one channel: the notification \"{heard.DisplayString}\" came from {Sender(heard)}, not from {U.SpeechSenderId} ({U.SpeechSenderControlType}, class {U.SpeechSenderClass}), the app's speech window.");
                }

                if (heard.ActivityId != expected.ActivityId)
                {
                    problems.Add($"{label}: one channel: the notification \"{heard.DisplayString}\" has the activity {heard.ActivityId ?? "none"}, not {expected.ActivityId}.");
                }

                if (heard.NotificationProcessing != expected.Processing)
                {
                    problems.Add($"{label}: one channel: the notification \"{heard.DisplayString}\" has the processing {heard.NotificationProcessing ?? "none"}, not {expected.Processing}.");
                }

                var cutting = IndicesOf(events, (item, at) => !named[at] && item.Kind == ColdEventKind.Focus && item.FromApp && IsAfter(item, at, heard, index) && item.At - heard.At <= U.EventWait);
                Name(named, cutting);
                if (cutting.Count > 0)
                {
                    problems.Add(string.Create(
                        CultureInfo.InvariantCulture,
                        $"{label}: one channel: {cutting.Count} focus event(s) from the app came within {U.EventWait.TotalSeconds:0} s after the notification \"{heard.DisplayString}\", and a focus change lets a screen reader cut what it says: {string.Join("; ", cutting.Select(at => AfterIt(events[at], heard)))}."));
                }

                break;

            case ColdHeard.LiveRegion:
                if (heard.AutomationId != expected.SenderId)
                {
                    problems.Add($"{label}: one channel without the backend: the live region's event \"{heard.Name}\" came from {Sender(heard)}, not from {expected.SenderId}.");
                }

                if (heard.LiveSetting != "Polite")
                {
                    problems.Add($"{label}: one channel without the backend: the live region's event \"{heard.Name}\" from {heard.AutomationId ?? "(no id)"} has its live setting {heard.LiveSetting ?? "null"}, not Polite: a screen reader speaks no live region whose setting is not Polite or Assertive, and the app's are Polite.");
                }

                break;
        }

        return problems;
    }

    /// <summary>
    /// Whether <paramref name="heard"/> is a focus event, a notification or a live region's event whose sender's process could
    /// not be read (<see cref="ColdEvent.ProcessId"/> null; its own properties were read as an app's are) and that carries
    /// <c>GraphSelectedRow</c>'s or the speech window's id, or one of <paramref name="stepWords"/> as its name or display
    /// string: never counted by <see cref="Speaks"/>, yet what a screen reader would hear of the app.
    /// </summary>
    public static bool Unattributable(ColdEvent heard, IReadOnlySet<string> stepWords)
    {
        ArgumentNullException.ThrowIfNull(heard);
        ArgumentNullException.ThrowIfNull(stepWords);
        return !heard.FromApp && heard.ProcessId is null
            && heard.Kind is ColdEventKind.Focus or ColdEventKind.Notification or ColdEventKind.LiveRegion
            && (heard.AutomationId is U.SelectedRowId or U.SpeechSenderId
                || (heard.Name is { Length: > 0 } name && stepWords.Contains(name))
                || (heard.DisplayString is { Length: > 0 } display && stepWords.Contains(display)));
    }

    /// <summary>Whether <paramref name="heard"/> carries <paramref name="expected"/>'s channel with its words, before its properties are judged.</summary>
    private static bool IsChannel(ColdEvent heard, ColdExpectation expected, ColdRoute route) => expected.Words is { } words && expected.Kind switch
    {
        ColdHeard.Focus => Speaks(heard) == ColdHeard.Focus && WordsEqual(heard.Name, words),
        ColdHeard.Notification => route == ColdRoute.Backend && heard.Kind == ColdEventKind.Notification && heard.FromApp && WordsEqual(heard.DisplayString, words),
        ColdHeard.LiveRegion => route == ColdRoute.LiveRegions && heard.Kind == ColdEventKind.LiveRegion && heard.FromApp && WordsEqual(heard.Name, words),
        _ => false,
    };

    /// <summary>Throws for an expectation the route cannot have, or with a field of another kind given (<see cref="OneChannelProblems"/>).</summary>
    private static void ThrowUnlessPossible(ColdExpectation expected, ColdRoute route)
    {
        if (expected.Words is null)
        {
            return;
        }

        string? wrong = (expected.Kind, route) switch
        {
            _ when expected.Words.Length == 0 => "the words of a step that must give one channel are not empty",
            (ColdHeard.None, _) => "a step with words names the kind that carries them",
            (ColdHeard.LiveRegion, ColdRoute.Backend) => "with the app's backend no step may give a live region's event; ColdRoute.LiveRegions is the mode without the backend",
            (ColdHeard.Notification, ColdRoute.LiveRegions) => "without the backend the app raises no notification; a live region's event (L) stands where it would",
            (ColdHeard.Notification, _) when expected.ActivityId is null || expected.Processing is null => "a notification's step names its activity and its processing (design 15.1.4)",
            (not ColdHeard.Notification, _) when expected.ActivityId is not null || expected.Processing is not null => "only a notification has an activity and a processing",
            (ColdHeard.LiveRegion, _) when string.IsNullOrEmpty(expected.SenderId) => "a live region's step names its sender's automation id",
            (not ColdHeard.LiveRegion, _) when expected.SenderId is not null => "only a live region's step names its sender; a notification's is the app's speech window",
            (not ColdHeard.Focus, _) when !expected.Selected => "only a focus event onto the row is selected or not",
            _ => null,
        };
        if (wrong is not null)
        {
            throw new ArgumentException($"{wrong}: {expected} on {route}.", nameof(expected));
        }
    }

    /// <summary>Whether <paramref name="heard"/>, at <paramref name="at"/> in the list, came after <paramref name="other"/>, at <paramref name="otherAt"/>: later, or at the same time and read after it.</summary>
    private static bool IsAfter(ColdEvent heard, int at, ColdEvent other, int otherAt) => heard.At > other.At || (heard.At == other.At && at > otherAt);

    /// <summary>An event that came after <paramref name="before"/>, in words: how long after it, then <see cref="Brief"/>'s.</summary>
    private static string AfterIt(ColdEvent heard, ColdEvent before) =>
        string.Create(CultureInfo.InvariantCulture, $"{(heard.At - before.At).TotalMilliseconds:0} ms after it, {Brief(heard)}");

    /// <summary>The places in <paramref name="events"/> of the events that <paramref name="take"/> takes, in order.</summary>
    private static List<int> IndicesOf(IReadOnlyList<ColdEvent> events, Func<ColdEvent, int, bool> take)
    {
        List<int> found = [];
        for (var index = 0; index < events.Count; index++)
        {
            if (take(events[index], index))
            {
                found.Add(index);
            }
        }

        return found;
    }

    /// <summary>Marks the events at <paramref name="places"/> as named by a problem, so that no later rule names them again.</summary>
    private static void Name(bool[] named, List<int> places)
    {
        foreach (var place in places)
        {
            named[place] = true;
        }
    }

    /// <summary>Events in <see cref="Brief"/>'s words, joined.</summary>
    private static string BriefAll(IEnumerable<ColdEvent> events)
    {
        var parts = events.Select(Brief).ToList();
        return parts.Count == 0 ? "none" : string.Join("; ", parts);
    }

    /// <summary>The kind's letter in brackets: <c>(F)</c>, <c>(N)</c>, <c>(L)</c>.</summary>
    private static string LetterOf(ColdHeard heard) => $"({Letter(heard)})";

    /// <summary>A sender in words: its id, control type and class.</summary>
    private static string Sender(ColdEvent heard) =>
        $"{(string.IsNullOrEmpty(heard.AutomationId) ? "(no id)" : heard.AutomationId)} ({heard.ControlType ?? "no control type"}, class {heard.ClassName ?? "none"})";

    /// <summary>A log line's message: the line after its time and level, or the line itself when it is no entry's first line.</summary>
    private static string MessageOf(string line)
    {
        var entry = EntryStart().Match(line);
        return entry.Success ? line[entry.Length..] : line;
    }

    /// <summary>The start of a log entry's line (<c>FileAppLog</c>): <c>yyyy-MM-dd HH:mm:ss.fff zzz [LVL] </c>, its time stamp the group <c>time</c>, its level the group <c>level</c>.</summary>
    [GeneratedRegex(@"^(?<time>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3} [+-]\d{2}:\d{2}) \[(?<level>[A-Z]{3})\] ", RegexOptions.CultureInvariant)]
    private static partial Regex EntryStart();

    // The speech lines of design 15.8.2's table as D490 left it, each matched whole against a line's message (the line after
    // its time stamp and level). The fixed words are the table's, character for character; each placeholder is a group or a
    // class: {activity} a run of characters with no white space and no colon (SpeechActivities' ids,
    // "VisualCommit.GitSetup"); {length}, {n} ASCII digits; {processing} letters (SpeechProcessing's names); {hr:X8} eight
    // upper-case hex digits; {hwnd:X} upper-case hex digits; {calls} "no call", or the letters O, P, V and H (at most 16 are
    // written) with "+{more}" after them (design 15.8.3's RaiseResult).

    /// <summary>{activity}'s part of a line, after <c>speech: </c>.</summary>
    private const string ActivityOf = @"^speech: (?<activity>[^\s:]+): ";

    /// <summary>A raise's length, processing and HRESULT: <c>{length} characters, {processing}, hr=0x{hr:X8}</c>.</summary>
    private const string RaiseOf = @"(?<length>[0-9]+) characters, (?<processing>[A-Za-z]+), hr=0x[0-9A-F]{8}";

    /// <summary>{calls}: <c>no call</c>, or the letters with <c>+{more}</c> after the sixteenth.</summary>
    private const string CallsOf = @"(?<calls>no call|[OPVH]+(?:\+[0-9]+)?)";

    /// <summary><see cref="ColdSpeechLineKind.RaisedConsulted"/>.</summary>
    [GeneratedRegex(ActivityOf + "raised, " + RaiseOf + @", consulted \(" + CallsOf + @"\)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex RaisedConsultedLine();

    /// <summary><see cref="ColdSpeechLineKind.RaisedNotConsulted"/>.</summary>
    [GeneratedRegex(ActivityOf + "raised, " + RaiseOf + @", not consulted \(" + CallsOf + @"\)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex RaisedNotConsultedLine();

    /// <summary><see cref="ColdSpeechLineKind.Withdrawn"/>, with or without the tries the line counted before D490.</summary>
    [GeneratedRegex(ActivityOf + @"withdrawn, (?<length>[0-9]+) characters(?:, [0-9]+ tries)?\.$", RegexOptions.CultureInvariant)]
    private static partial Regex WithdrawnLine();

    /// <summary><see cref="ColdSpeechLineKind.Held"/>.</summary>
    [GeneratedRegex(ActivityOf + @"held until the window is in front, (?<length>[0-9]+) characters\.$", RegexOptions.CultureInvariant)]
    private static partial Regex HeldLine();

    /// <summary><see cref="ColdSpeechLineKind.NotRaised"/>.</summary>
    [GeneratedRegex(ActivityOf + @"not raised, the window is not in front\.$", RegexOptions.CultureInvariant)]
    private static partial Regex NotRaisedLine();

    /// <summary><see cref="ColdSpeechLineKind.FrontRaised"/>.</summary>
    [GeneratedRegex(@"^speech: the window is in front; (?<count>[0-9]+) held raised\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontRaisedLine();

    /// <summary><see cref="ColdSpeechLineKind.AskedFor"/>.</summary>
    [GeneratedRegex(@"^speech: the speech window 0x[0-9A-F]+ is asked for its provider \((?<count>[0-9]+)\)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex AskedForLine();

    /// <summary><see cref="ColdSpeechLineKind.Destroyed"/>: <c>SpeechWindow</c>'s line at <c>WM_DESTROY</c>, as it stands.</summary>
    [GeneratedRegex(@"^speech: the speech window 0x[0-9A-F]+ is destroyed; (?<count>[0-9]+) WM_GETOBJECT answered; disconnect hr=0x[0-9A-F]{8}\.$", RegexOptions.CultureInvariant)]
    private static partial Regex DestroyedLine();

    // The speech front's five failure Warnings (D487, design 15.9; their prefix "speech: " since D488), each matched whole as
    // the table's are; the first in its two forms, with an exception's type or with "(not a Win32 window)". {type} is an
    // exception's type's name (exception.GetType().Name): letters, digits, '_' and a generic type's '`'.

    /// <summary>An exception's type's name in brackets: <c>({type})</c>.</summary>
    private const string TypeOf = @"\((?<type>[A-Za-z_][A-Za-z0-9_`]*)\)";

    /// <summary><see cref="ColdSpeechLineKind.FrontFailure"/>: the window hook not added.</summary>
    [GeneratedRegex(@"^speech: the speech front's window hook could not be added " + TypeOf + @"; the window's Activated alone tells the front\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontHookNotAddedLine();

    /// <summary>
    /// <see cref="ColdSpeechLineKind.FrontFailure"/>: the window hook not added, the same Warning's other form, written with no
    /// exception when the top level is not Avalonia's Win32 one (<c>UiaSpeechRaiser.AddFrontHook</c>, its words literal).
    /// </summary>
    [GeneratedRegex(@"^speech: the speech front's window hook could not be added \(not a Win32 window\); the window's Activated alone tells the front\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontHookNotAddedNotWin32Line();

    /// <summary><see cref="ColdSpeechLineKind.FrontFailure"/>: the window hook not removed.</summary>
    [GeneratedRegex(@"^speech: the speech front's window hook could not be removed " + TypeOf + @"\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontHookNotRemovedLine();

    /// <summary><see cref="ColdSpeechLineKind.FrontFailure"/>: the window hook failed.</summary>
    [GeneratedRegex(@"^speech: the speech front's window hook failed " + TypeOf + @"; logged once\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontHookFailedLine();

    /// <summary><see cref="ColdSpeechLineKind.FrontFailure"/>: the front's handler failed.</summary>
    [GeneratedRegex(@"^speech: the speech front's handler failed " + TypeOf + @"; it is not called again\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontHandlerFailedLine();

    /// <summary><see cref="ColdSpeechLineKind.FrontFailure"/>: the raiser's FrontGained not left.</summary>
    [GeneratedRegex(@"^speech: the raiser's FrontGained could not be left " + TypeOf + @"\.$", RegexOptions.CultureInvariant)]
    private static partial Regex FrontNotLeftLine();

    // The start focus lines of design 15.13.2 S1 (D490), each matched whole against a line's message: an automation id is
    // letters, digits and '_'; a reason holds no bracket.

    /// <summary>The start focus given: <c>Start focus: {AutomationId}.</c></summary>
    [GeneratedRegex(@"^Start focus: (?<id>[A-Za-z0-9_]+)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex StartFocusGivenLine();

    /// <summary>No start focus given: <c>Start focus: none ({reason}).</c></summary>
    [GeneratedRegex(@"^Start focus: none \((?<reason>[^()]+)\)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex StartFocusNoneLine();

    // The two front lines of design 15.14.2's log (D492) that hold a value, each matched whole against a line's message: the
    // wait's age in whole milliseconds (invariant digits, no separator), and an exception's type's name, which holds no
    // bracket. The three fixed lines are compared whole (StartFrontInFront, StartFrontNotInFront, StartFrontClosed).

    /// <summary>The front line, the wait's end: <c>Start focus front: the window is in front after {n} ms.</c></summary>
    [GeneratedRegex(@"^Start focus front: the window is in front after (?<ms>\d+) ms\.$", RegexOptions.CultureInvariant)]
    private static partial Regex StartFrontInFrontAfterLine();

    /// <summary>A read of the foreground that threw: <c>Start focus front: the foreground could not be read ({type}); the start focus looks as if the window were in front.</c></summary>
    [GeneratedRegex(@"^Start focus front: the foreground could not be read \((?<type>[^()]+)\); the start focus looks as if the window were in front\.$", RegexOptions.CultureInvariant)]
    private static partial Regex StartFrontReadFailedLine();
}
