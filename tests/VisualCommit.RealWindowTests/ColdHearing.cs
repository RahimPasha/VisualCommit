// The cold listener's rules (Phase8aColdListener; D474 (3), D477; docs/phase-8a-design.md 15.4.2, 15.4.3): what a screen
// reader that never reads below what UI Automation hands it is told by one event; which processes on the desktop would
// make such a listen warm; the one-channel rule a step meets on Windows with the app's backend (a row moved with the
// focus in the graph by one focus event onto the row's list item, a text that takes no focus by one notification from
// the app's speech window, no live region's event anywhere) and its mode without the backend (ColdRoute.LiveRegions,
// the fallback fact's); what is judged after a fact's last step; Windows' Open dialog's own events left out of Choose's
// step; the turns rule of the row's two cursors; keys pressed in one input; the log rule; the app's speech lines of D486
// read by their fixed words, the start texts they tell and what Cold_first_run and Cold_first_run_unconsulted hold of
// them (design 15.8.6), with D488's "not delivered" line and bound's Warning, each text's first line and its partial phase
// (design 15.10.6), and the speech front's five failure Warnings (D487); the Windows the notifications need; the class's order; the walk of part U's Narrator steps 3 to 8 as display rows; the labels a
// commit's words are built from; the report's words of the two rows part U does not name; and the words of run.txt and
// of a fact's verdict. Pure: no window, no app, no UI Automation call, no clock; ColdListenerRuleTests holds every rule
// with made-up events.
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
/// one-channel control that hears the element; <see cref="ColdWithSilentControl"/>, cold steps and a control that expects no
/// event (the notice's second try), which does not show that the listener hears the element; <see cref="ColdWithLateControl"/>,
/// cold steps and a one-channel control that ran after a client had reached the app (<c>Cold_first_run</c>: the control
/// reads the screen long after its start texts), so a held control does not say whose a failure at the start is (design
/// 15.8.6; D486); <see cref="WarmStepsWithControl"/>, steps not cold by design (the rows found through UI Automation) and a
/// one-channel control; <see cref="WarmWithoutControl"/>, warm by design with no control of its own (the fallback's), the
/// held line saying why; <see cref="ColdWithoutControl"/>, cold steps with no control of its own
/// (<c>Cold_first_run_behind</c>: the release at the click happens once per start, D487), the held line saying why.
/// </summary>
public enum ColdVerdictKind
{
    Cold,
    ColdWithSilentControl,
    ColdWithLateControl,
    WarmStepsWithControl,
    WarmWithoutControl,
    ColdWithoutControl,
}

/// <summary>One move of part U's Narrator walk-through: its step (3 to 8), its key, and the display row it lands on; null when it moves nothing.</summary>
public sealed record ColdMove(int Step, string Key, int? Row);

/// <summary>
/// One start text of an activity as the app's speech lines tell it (<see cref="ColdHearing.StartTexts"/>; design 15.8.6, D486):
/// its length; how it ended (<see cref="Outcome"/>: <c>consulted</c>, a raise of it consulted; <c>dropped</c>, at the wait's
/// limit; <c>withdrawn</c>, at the screen's hide; <c>not consulted</c>, raised once and not consulted, or kept at try 1 and
/// never ended in the lines; <c>not delivered</c>, its first line "not delivered at try 1" and never ended in the lines,
/// D488); the try at which it ended (its raises, the last included; 0 for one dropped or withdrawn while
/// it waited behind a kept text); for one consulted while a wait was under way, the milliseconds after the wait began; the
/// letters of its last raise known (the ending raise's, else its first raise's, <c>no call</c> for one with no call, empty
/// for one never raised, or for an ending line with tries whose "not consulted at try 1" line was not found); and whether
/// an "is asked for its provider" line followed its consulted raise within
/// <see cref="ColdHearing.AskedForWithin"/>. Its first raise was consulted when it ended <c>consulted</c> at try 1.
/// </summary>
public sealed record ColdStartText(int Length, string Outcome, int Tries, int? AfterWaitMs, string Calls, bool AskedForAfter)
{
    /// <summary>
    /// The time stamp of the line that ended the text (its consulted raise, its drop, its withdrawal, its one raise not
    /// consulted), or of its "not consulted at try 1" line when nothing ended it; null for a line with no time. Not one of
    /// design 15.8.6's six fields: <c>Cold_first_run</c> needs it to tell whether a consulted raise fell inside Attach's span.
    /// </summary>
    public DateTimeOffset? EndedAt { get; init; }
}

/// <summary>
/// The reads of the foreground during <c>Cold_first_run_unconsulted</c>'s wait for the body's "dropped" line (design 15.8.6;
/// <see cref="ColdHearing.FrontDuringTheWait"/>): how many, how many found another window in front and when the first of those
/// came, and what the last read found and when, each time after the app's window was in front. The fact reads the
/// foreground (Win32 alone) and hands each answer in; nothing here reads a window.
/// </summary>
public sealed class ColdFrontReads
{
    public int Reads { get; private set; }

    public int NotInFront { get; private set; }

    public TimeSpan? FirstNotInFrontAt { get; private set; }

    /// <summary>What the last read found: true when the app's window was the foreground window; null before any read.</summary>
    public bool? LastInFront { get; private set; }

    public TimeSpan? LastAt { get; private set; }

    /// <summary>One read: whether the app's window was the foreground window, at <paramref name="at"/> after it was in front.</summary>
    public void Add(bool inFront, TimeSpan at)
    {
        Reads++;
        if (!inFront)
        {
            NotInFront++;
            FirstNotInFrontAt ??= at;
        }

        LastInFront = inFront;
        LastAt = at;
    }
}

/// <summary>
/// One read of the foreground in a start of the lead's two kinds (<see cref="RealApp.FrontStart"/>; the ruling R1 of D487),
/// read by Win32 alone (GetForegroundWindow, its root by GetAncestor): when it was made in words, how long after the app's
/// main window was first seen, whether the foreground window's root was the app's main window, the foreground in words, and
/// the wall clock it was made at (null where it was not kept). <see cref="ColdHearing.BehindConditionProblems"/> judges a
/// start kept behind by them; nothing here reads a window.
/// </summary>
public sealed record ColdFrontRead(string When, double AfterFirstSeenMs, bool InFront, string Foreground, DateTimeOffset? At = null);

/// <summary>The app's speech lines that the cold listener reads by their fixed words (design 15.8.2's table, "The log"; <see cref="ColdHearing.ReadSpeechLine"/>).</summary>
public enum ColdSpeechLineKind
{
    /// <summary><c>speech: {activity}: raised, {length} characters, {processing}, hr=0x{hr:X8}, consulted ({calls}).</c></summary>
    RaisedConsulted,

    /// <summary><c>speech: {activity}: raised, {length} characters, {processing}, hr=0x{hr:X8}, consulted ({calls}) at try {n}, {ms} ms after the wait began.</c></summary>
    RaisedConsultedAfterWait,

    /// <summary><c>speech: {activity}: raised, {length} characters, {processing}, hr=0x{hr:X8}, not consulted ({calls}).</c></summary>
    RaisedNotConsulted,

    /// <summary><c>speech: {activity}: not consulted at try 1, {length} characters, {processing}, hr=0x{hr:X8} ({calls}); said again until a raise is consulted, for at most {limit} s in front.</c></summary>
    KeptAtTry1,

    /// <summary><c>speech: {activity}: dropped, {length} characters: no raise consulted in {ms} ms in front, {n} tries.</c></summary>
    Dropped,

    /// <summary><c>speech: {activity}: withdrawn, {length} characters, {n} tries.</c></summary>
    Withdrawn,

    /// <summary>The guard's Warning: <c>speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, {k} kept dropped.</c></summary>
    Guard,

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
    /// D488's look that found no delivery after a partial consult of a start text (design 15.10.3), Debug, stamped at the
    /// look, about one period after the raise it reports: <c>speech: {activity}: not delivered at try {n}, {length} characters, {processing}, hr=0x{hr:X8} ({calls}); said again.</c>
    /// </summary>
    NotDelivered,

    /// <summary>D488's bound (design 15.10.3), a Warning once per backend: <c>speech: the speech window was not contacted after {k} consulted raises; a start text ends at its consulted raise from now on.</c></summary>
    Bound,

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
/// of the calls (<c>no call</c> for none), the tries (<c>at try {n}</c>, <c>{n} tries</c>; 1 for a raise with no try count),
/// the milliseconds (after the wait began, or in front), a count (<c>{k} kept dropped</c>, <c>{n} held raised</c>, the
/// answer's number, <c>{n} WM_GETOBJECT answered</c>, the bound's <c>{k} consulted raises</c>), and, for a failure of the
/// speech front, the Warning's message as the log holds it (<see cref="Detail"/>; an exception's type, no announced word).
/// </summary>
public sealed record ColdSpeechLine(ColdSpeechLineKind Kind, DateTimeOffset? At, string? Activity = null, int? Length = null,
    string? Processing = null, string? Calls = null, int? Tries = null, int? Ms = null, int? Count = null, string? Detail = null);

/// <summary>
/// A start text's first line and its partial phase as the app's speech lines tell them (<see cref="ColdHearing.FirstLines"/>;
/// D488, design 15.10.6), in the order of <see cref="ColdHearing.StartTexts"/>: the kind of the text's first line (a raise that
/// ended it at its first raise, <see cref="ColdSpeechLineKind.RaisedConsulted"/>, <see cref="ColdSpeechLineKind.RaisedConsultedAfterWait"/>
/// at try 1 or <see cref="ColdSpeechLineKind.RaisedNotConsulted"/>; <see cref="ColdSpeechLineKind.KeptAtTry1"/>;
/// <see cref="ColdSpeechLineKind.NotDelivered"/> at try 1; null when the lines hold no raise of the text before its end: never
/// raised, or its first line not among them), that line's letters (empty with none) and its stamp; and the text's "not
/// delivered" lines: how many (what D488's bound counts), and the stamps of the first and the last. Each "not delivered" line
/// is stamped at the look that found no delivery, about one period after the partial consult it reports. Not a property of
/// <see cref="ColdStartText"/> (design 15.10.6, F8).
/// </summary>
public sealed record ColdFirstLine(ColdSpeechLineKind? Kind, string Calls, DateTimeOffset? At, int NotDelivered, DateTimeOffset? FirstNotDeliveredAt, DateTimeOffset? LastNotDeliveredAt)
{
    /// <summary>The time from the text's first "not delivered" line to its last (the partial phase as its looks show it); null with none.</summary>
    public TimeSpan? PartialPhase => FirstNotDeliveredAt is { } first && LastNotDeliveredAt is { } last ? last - first : null;
}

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
/// last step, the Open dialog's own events in Choose, the turns rule, keys in one input, the log rule, the Windows needed, the facts' order, the walk, the labels of a commit's words and the texts of
/// run.txt and of the verdict.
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
    /// What a held control adds to a failed cold part in <see cref="ColdVerdictKind.ColdWithLateControl"/>'s verdict (design
    /// 15.8.6), in place of "so the failure above is the app's, not the listener's": <c>Cold_first_run</c>'s control reads
    /// the screen long after its start, when a client has reached the app, so it cannot tell a failure at the start apart.
    /// </summary>
    public const string LateControlHeld = "The control ran after a client had reached the app, so it does not say whose a failure at the start is.";

    /// <summary>
    /// How long after a consulted raise an "is asked for its provider" line of the speech window shows that a client reached
    /// the sender (design 15.8.2, the text under "The log"): a consulted start text with no such line within this time is
    /// C-1's pattern, limit 1 of 15.8.8.
    /// </summary>
    public static TimeSpan AskedForWithin { get; } = TimeSpan.FromMilliseconds(500);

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
    /// The listener's twelve facts in their order (design 15.4.4's table, and after its fact 7 the start with no client of
    /// design 15.8.6, <c>Cold_first_run_unconsulted</c>, the lead's ruling 10.4, then the start kept behind,
    /// <c>Cold_first_run_behind</c>, the lead's ruling R2 of D487, then the start met by a client still registering,
    /// <c>Cold_first_run_registering</c>, the lead's ruling 10.9 of ruling 125, D488; D477): what <c>Phase8aColdOrder</c> runs
    /// them by, so that two run.txt files compare line by line. ColdListenerRuleTests holds that it names exactly the
    /// <c>[Fact]</c>s of <see cref="Phase8aColdListener"/>, each once.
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
        "Cold_first_run_unconsulted",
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

    // ---- The app's speech lines of D486 (design 15.8.2's table, "The log"; 15.8.6) ----

    /// <summary><see cref="ColdStartText.Outcome"/> of a text a raise of which was consulted.</summary>
    public const string Consulted = "consulted";

    /// <summary><see cref="ColdStartText.Outcome"/> of a text dropped at the wait's limit.</summary>
    public const string Dropped = "dropped";

    /// <summary><see cref="ColdStartText.Outcome"/> of a text withdrawn at its screen's hide.</summary>
    public const string Withdrawn = "withdrawn";

    /// <summary><see cref="ColdStartText.Outcome"/> of a text raised once and not consulted, or kept at try 1 and never ended in the lines.</summary>
    public const string NotConsulted = "not consulted";

    /// <summary><see cref="ColdStartText.Outcome"/> of a text whose first line is "not delivered at try 1" and that never ended in the lines (D488).</summary>
    public const string NotDelivered = "not delivered";

    /// <summary>
    /// Each start text's first line and its "not delivered" lines (<see cref="ColdFirstLine"/>; D488, design 15.10.6), in the
    /// order of <see cref="StartTexts"/>, from the same walk of the lines: a paired text's first line is its "not consulted at
    /// try 1" or "not delivered at try 1" line, with the "not delivered" lines of later tries that came while it was the first
    /// text open; a text of its own has its one line as its first, or none when that line is a "dropped" or "withdrawn" one.
    /// </summary>
    public static IReadOnlyList<ColdFirstLine> FirstLines(IReadOnlyList<string> speechLines, string activity) =>
        WalkStartTexts(speechLines, activity).Firsts;

    /// <summary>
    /// When the first start text of <paramref name="activity"/> in <paramref name="speechLines"/> was first raised, as its
    /// lines date it (D488; the proof round's N4), or null: a text whose first line was written at its first raise (one
    /// ended at it, or "not consulted at try 1") at that line's stamp; one whose first line is "not delivered at try 1",
    /// which wrote no line at its first raise (a partial consult), by the line that ended it consulted after the wait: its
    /// stamp less its milliseconds after the wait began, the wait being dated at the end of that first raise when none was
    /// under way before it, as at a start's first text. An ending line written at a look (a delivery seen, the bound, the
    /// cap) is stamped after its raise, so the date it gives is later than the first raise by up to a period. Null for a
    /// text never raised, or one whose lines do not end it so.
    /// </summary>
    public static DateTimeOffset? FirstRaiseAt(IReadOnlyList<string> speechLines, string activity)
    {
        var (texts, firsts, _) = WalkStartTexts(speechLines, activity);
        if (texts.Count == 0)
        {
            return null;
        }

        return firsts[0].Kind switch
        {
            ColdSpeechLineKind.NotDelivered => texts[0] is { Outcome: Consulted, AfterWaitMs: { } ms, EndedAt: { } end } ? end.AddMilliseconds(-ms) : null,
            null => null,
            _ => firsts[0].At,
        };
    }

    /// <summary>
    /// The calls after the first <c>H</c> from which a consulted raise has a delivery's calls, a full consult: the app's
    /// <c>RuledSpeechBackend.DeliveryCalls</c>, three (design 15.10.2; D488). Written here, not read from the app: the listener
    /// tests the app's lines.
    /// </summary>
    public const int DeliveryCalls = 3;

    /// <summary>
    /// Whether a raise's letters (<paramref name="calls"/>, as the app's speech lines write them) hold a delivery's calls
    /// (design 15.10.2; D488): <see cref="DeliveryCalls"/> calls or more after the first <c>H</c>, the letters and "+{more}"
    /// counted as that many, as the app counts them; fewer, or no <c>H</c> (<c>no call</c> among them), is a partial consult's
    /// or none. A text's consulted line without them, when a look ended the text (a delivery seen after a partial consult, the
    /// bound, the cap), is its stored partial raise's, written at that look with the raise's milliseconds, so that
    /// <see cref="FirstRaiseAt"/> dates the first raise late by up to a period (the proof round's NF2).
    /// </summary>
    public static bool HasDeliveryCalls(string calls)
    {
        ArgumentNullException.ThrowIfNull(calls);
        var first = calls.IndexOf('H', StringComparison.Ordinal);
        if (first < 0)
        {
            return false;
        }

        var after = calls.AsSpan(first + 1);
        var plus = after.IndexOf('+');
        var count = plus < 0
            ? after.Length
            : int.TryParse(after[(plus + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out var more) ? (long)plus + more : after.Length;
        return count >= DeliveryCalls;
    }

    /// <summary>
    /// A start text's first line and its partial phase in run.txt's words (<see cref="FirstLines"/>): the first line's kind
    /// (ended it at its first raise; "not consulted at try 1"; "not delivered at try 1"; none) with its letters and its
    /// stamp, then its "not delivered" lines: how many, the first's and the last's stamps and the milliseconds between them,
    /// each stamped at its look. Lengths and letters only: no announced word.
    /// </summary>
    public static string FirstLineInWords(ColdFirstLine first)
    {
        ArgumentNullException.ThrowIfNull(first);
        var at = first.At is { } stamp ? stamp.ToString(LogTimeFormat, CultureInfo.InvariantCulture) : "no time";
        var line = first.Kind switch
        {
            ColdSpeechLineKind.NotDelivered => $"its first line \"not delivered at try 1\" ({first.Calls}), logged at {at}",
            ColdSpeechLineKind.KeptAtTry1 => $"its first line \"not consulted at try 1\" ({first.Calls}), logged at {at}",
            ColdSpeechLineKind.RaisedConsulted or ColdSpeechLineKind.RaisedConsultedAfterWait or ColdSpeechLineKind.RaisedNotConsulted => $"its first line ended it at its first raise ({first.Calls}), logged at {at}",
            _ => "no first line in these lines (never raised, or its first raise's line not among them)",
        };
        var phase = first is { NotDelivered: > 0, FirstNotDeliveredAt: { } from, LastNotDeliveredAt: { } to }
            ? string.Create(CultureInfo.InvariantCulture, $"{first.NotDelivered} \"not delivered\" line(s), the first logged at {from.ToString(LogTimeFormat, CultureInfo.InvariantCulture)}, the last at {to.ToString(LogTimeFormat, CultureInfo.InvariantCulture)}, {(to - from).TotalMilliseconds:0} ms from the first to the last (each stamped at its look, about one period after the partial consult it reports)")
            : "no \"not delivered\" line";
        return $"{line}; {phase}";
    }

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

    /// <summary>The bound's Warning as a problem of a fact with a client (design 15.10.2), worded as the guard's.</summary>
    private static string BoundInWords(ColdSpeechLine line) =>
        string.Create(CultureInfo.InvariantCulture, $"the bound's Warning: the speech window was not contacted after {line.Count} consulted raises, and a start text ends at its consulted raise from then on, heard or not (design 15.10.2).");

    /// <summary>
    /// The least time in front a start text with no client waits before it is dropped: the app's
    /// <c>RuledSpeechBackend.ClientWaitLimit</c>, 10 s (design 15.8.4), as <c>Cold_first_run_unconsulted</c> requires of the
    /// title's "dropped" line (design 15.8.6). Written here, not read from the app: the listener tests the app's lines.
    /// </summary>
    public const int ClientWaitLimitMs = 10_000;

    /// <summary>The least tries of the title's "dropped" line at a start with no client (design 15.8.6): its first raise and its last try.</summary>
    public const int LeastTriesWithNoClient = 2;

    /// <summary>
    /// How many of its answers a speech window writes an "is asked for its provider" line for: its first eight (design
    /// 15.8.2's table, "The log"; the lead's ruling 10.12 (c)). Written here, not read from the app.
    /// </summary>
    public const int AskedForLinesLogged = 8;

    /// <summary>
    /// Since when the app's window may have been in front, in run.txt's words, given the start's reads of the foreground
    /// (<paramref name="reads"/>, in their order) and the first of them that found it in front (<paramref name="firstInFront"/>;
    /// the front's review, F1, and the proof round's M3): every read before that one found it not in front, so it may have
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
    /// Why <c>Cold_first_run_unconsulted</c>'s wait for the body's "dropped" line may have run out without it (design 15.8.6):
    /// null when the line came (<paramref name="dropSeen"/>) or every read of the foreground during the wait found the app's
    /// window in front; else a problem that says, with the last read of the foreground, that the app's window was not the
    /// foreground window at the wait's end, or that it left the front during the wait and was in front again at its end. The
    /// app's wait for a client counts time in front only (design 15.8.2's budget), so a desktop that keeps the window out of
    /// the front stops it, and the missing drops then say nothing of the rule.
    /// </summary>
    /// <param name="reads">The reads of the foreground during the wait, each at its time after the window was in front.</param>
    /// <param name="dropSeen">Whether the wait saw the body's "dropped" line.</param>
    /// <param name="waited">When the wait ran out, measured from the window in front (in <c>Cold_first_run_unconsulted</c>, from the start's first read that found it so, made before the launch's end and so before the wait began, 2.2 s before it in try3's unconsulted-01: not the wait's own length).</param>
    public static string? FrontDuringTheWait(ColdFrontReads reads, bool dropSeen, TimeSpan waited)
    {
        ArgumentNullException.ThrowIfNull(reads);
        if (dropSeen || reads.NotInFront == 0 || reads.LastAt is not { } lastAt || reads.FirstNotInFrontAt is not { } firstAt)
        {
            return null;
        }

        var head = string.Create(CultureInfo.InvariantCulture, $"the wait for the body's \"dropped\" line ran out {waited.TotalSeconds:0.0} s after the app's window was in front, without it");
        var seen = string.Create(CultureInfo.InvariantCulture, $"{reads.NotInFront} of {reads.Reads} reads of the foreground during the wait found another window in front, the first {firstAt.TotalSeconds:0.0} s after the app's window was in front");
        var why = string.Create(CultureInfo.InvariantCulture, $"the app's wait for a client counts time in front only (design 15.8.2's budget), so its {ClientWaitLimitMs / 1000} s in front may not have run out, and the missing drops say nothing of the rule; run the fact again on a desktop that leaves the app's window in front");
        return reads.LastInFront == false
            ? string.Create(CultureInfo.InvariantCulture, $"{head}, and the app's window was not the foreground window at the last read of the foreground, {lastAt.TotalSeconds:0.0} s after it was in front ({seen}): {why}.")
            : string.Create(CultureInfo.InvariantCulture, $"{head}, and the app's window left the front during the wait ({seen}); the last read of the foreground, {lastAt.TotalSeconds:0.0} s after it was in front, found it in front again: {why}.");
    }

    /// <summary>
    /// One of the app's speech lines read by its fixed words (design 15.8.2's table, "The log", D488's two lines of design
    /// 15.10.3 and the speech front's five failure Warnings, as <see cref="ColdSpeechLineKind"/> lists them): a log entry's line
    /// (its time stamp read), or a line that starts with <see cref="SpeechLinePrefix"/>; null for any other line, an
    /// exception's lines and a speech line in no form of the table among them. Each form is matched whole, character for
    /// character, tolerant only where the table has a placeholder.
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
            return Raise(ColdSpeechLineKind.RaisedConsulted, consulted, at, tries: 1);
        }

        if (RaisedConsultedAfterWaitLine().Match(message) is { Success: true } afterWait)
        {
            return Number(afterWait, "tries") is { } tries && Number(afterWait, "ms") is { } ms
                && Raise(ColdSpeechLineKind.RaisedConsultedAfterWait, afterWait, at, tries) is { } raise
                ? raise with { Ms = ms }
                : null;
        }

        if (RaisedNotConsultedLine().Match(message) is { Success: true } notConsulted)
        {
            return Raise(ColdSpeechLineKind.RaisedNotConsulted, notConsulted, at, tries: 1);
        }

        if (KeptAtTry1Line().Match(message) is { Success: true } kept)
        {
            return Raise(ColdSpeechLineKind.KeptAtTry1, kept, at, tries: 1);
        }

        if (NotDeliveredLine().Match(message) is { Success: true } notDelivered)
        {
            return Number(notDelivered, "tries") is { } tries ? Raise(ColdSpeechLineKind.NotDelivered, notDelivered, at, tries) : null;
        }

        if (FrontHookNotAddedLine().IsMatch(message) || FrontHookNotAddedNotWin32Line().IsMatch(message) || FrontHookNotRemovedLine().IsMatch(message)
            || FrontHookFailedLine().IsMatch(message) || FrontHandlerFailedLine().IsMatch(message) || FrontNotLeftLine().IsMatch(message))
        {
            return new ColdSpeechLine(ColdSpeechLineKind.FrontFailure, at, Detail: message);
        }

        if (DroppedLine().Match(message) is { Success: true } dropped)
        {
            return Number(dropped, "length") is { } length && Number(dropped, "tries") is { } tries && Number(dropped, "ms") is { } ms
                ? new ColdSpeechLine(ColdSpeechLineKind.Dropped, at, dropped.Groups["activity"].Value, length, Tries: tries, Ms: ms)
                : null;
        }

        if (WithdrawnLine().Match(message) is { Success: true } withdrawn)
        {
            return Number(withdrawn, "length") is { } length && Number(withdrawn, "tries") is { } tries
                ? new ColdSpeechLine(ColdSpeechLineKind.Withdrawn, at, withdrawn.Groups["activity"].Value, length, Tries: tries)
                : null;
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
            (GuardLine(), ColdSpeechLineKind.Guard),
            (BoundLine(), ColdSpeechLineKind.Bound),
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

    /// <summary>
    /// The start texts of <paramref name="activity"/> in <paramref name="speechLines"/> (<see cref="SpeechLines"/>' lines, or
    /// any log lines; design 15.8.6, D486), in the order of each text's first line. The lines are paired in order (R14): each
    /// ending line of the activity (a consulted raise at try 2 or later, a "dropped" or a "withdrawn" line with 1 try or more)
    /// takes the next unpaired opening line, "not consulted at try 1" or, since D488, "not delivered at try 1" (design
    /// 15.10.6); a "not delivered" line at a later try is a note of the first text open, no pair (<see cref="FirstLines"/>); a
    /// consulted raise at try 1, a raise not consulted, and a "dropped" or "withdrawn" line with 0 tries are a text of their
    /// own; an opening line left unpaired is a text <see cref="NotConsulted"/>, or <see cref="NotDelivered"/>, at try 1. The
    /// pairing goes by order alone, never by length: a length that differs within a pair, and a line left unpaired, are
    /// problems (<see cref="StartTextProblems"/>).
    /// </summary>
    public static IReadOnlyList<ColdStartText> StartTexts(IReadOnlyList<string> speechLines, string activity) =>
        WalkStartTexts(speechLines, activity).Texts;

    /// <summary>
    /// What <c>Cold_first_run</c> holds of <paramref name="activity"/>'s start texts in the app's speech lines (design 15.8.6):
    /// a problem when not exactly <paramref name="expected"/> texts ended by a consulted raise (<see cref="StartTexts"/>), then,
    /// in the lines' order, one for each "dropped" and each "withdrawn" line of the activity, each raise of it not consulted,
    /// each guard's Warning and each bound's Warning (of any activity: both are the window's backend's; design 15.10.2), each
    /// "not delivered" line at a later try with no text open, and each pair whose lengths differ or ending line with no
    /// opening line before it; last, one for each opening line ("not consulted at try 1", "not delivered at try 1") left
    /// unpaired. Lengths only: no announced word.
    /// </summary>
    public static IReadOnlyList<string> StartTextProblems(IReadOnlyList<string> speechLines, string activity, int expected)
    {
        var (texts, _, problems) = WalkStartTexts(speechLines, activity);
        var consulted = texts.Count(text => text.Outcome == Consulted);
        if (consulted == expected)
        {
            return problems;
        }

        return
        [
            string.Create(CultureInfo.InvariantCulture, $"{activity}: {consulted} text(s) ended by a consulted raise, not {expected} (design 15.8.6): {(texts.Count == 0 ? "no start text in the app's speech lines" : string.Join("; ", texts.Select(StartTextInWords)))}."),
            .. problems,
        ];
    }

    /// <summary>
    /// A start text in run.txt's words: its length, how it ended and at which try (or after how many tries), the
    /// milliseconds after the wait began where it has them, the letters, and for one consulted whether an "is asked for its
    /// provider" line followed within <see cref="AskedForWithin"/>. A text with no letters was never raised when its tries
    /// are 0; with tries, it is a "dropped" or "withdrawn" line that found no "not consulted at try 1" or "not delivered at
    /// try 1" line to pair with.
    /// </summary>
    public static string StartTextInWords(ColdStartText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var ended = text.Outcome is Consulted or NotConsulted or NotDelivered
            ? string.Create(CultureInfo.InvariantCulture, $"{text.Outcome} at try {text.Tries}")
            : string.Create(CultureInfo.InvariantCulture, $"{text.Outcome} after {text.Tries} tries");
        var wait = text.AfterWaitMs is { } ms ? string.Create(CultureInfo.InvariantCulture, $", {ms} ms after the wait began") : string.Empty;
        var calls = text.Calls.Length > 0
            ? $" ({text.Calls})"
            : text.Tries == 0 ? " (never raised)" : " (no \"not consulted at try 1\" or \"not delivered at try 1\" line found)";
        var asked = text.Outcome != Consulted
            ? string.Empty
            : text.AskedForAfter
                ? string.Create(CultureInfo.InvariantCulture, $", an \"asked for\" line within {AskedForWithin.TotalMilliseconds:0} ms after it")
                : string.Create(CultureInfo.InvariantCulture, $", no \"asked for\" line within {AskedForWithin.TotalMilliseconds:0} ms after it");
        return string.Create(CultureInfo.InvariantCulture, $"{text.Length} characters, {ended}{wait}{calls}{asked}");
    }

    /// <summary>
    /// What <c>Cold_first_run_unconsulted</c> holds of the app's speech lines after its exit, from the log alone, at a start
    /// with no client (design 15.8.6, ruling 10.4): <paramref name="activity"/>'s title (<paramref name="titleLength"/>
    /// characters) "not consulted at try 1", then its "dropped" line with at least <see cref="ClientWaitLimitMs"/> ms in front
    /// and <see cref="LeastTriesWithNoClient"/> tries; the body (<paramref name="bodyLength"/> characters) "dropped" with 0
    /// tries; no raise of the activity consulted, none consulted in part (a "not delivered" line, D488); no guard's Warning, no
    /// bound's Warning, no failure of the speech front (<see cref="FrontFailureProblems"/>); and at least one "is destroyed"
    /// line of a speech window, each with 0 WM_GETOBJECT answered. Each broken rule is one problem, in the lines' order where
    /// a line breaks it. Lengths only: no announced word. <paramref name="closeBegan"/>, the wall clock just before the fact
    /// began to close the app (the clock of the log's time stamps), splits what a speech window answered: the "is asked for
    /// its provider" lines before it (the start and the wait, with no listener) and those at or after it (the harness's own
    /// close, FlaUI's Window.Close, which searches the window's children for its title bar through UI Automation); and a
    /// title still kept with "held" lines after its first raise and before it is named as a window that left the front during
    /// the wait.
    /// </summary>
    public static IReadOnlyList<string> UnconsultedStartProblems(IReadOnlyList<string> speechLines, string activity, int titleLength, int bodyLength, DateTimeOffset closeBegan)
    {
        ArgumentNullException.ThrowIfNull(speechLines);
        ArgumentException.ThrowIfNullOrEmpty(activity);
        var read = speechLines.Select(ReadSpeechLine).ToList();
        List<string> problems = [];
        var kept = read.FindIndex(line => line is { Kind: ColdSpeechLineKind.KeptAtTry1 } && line.Activity == activity && line.Length == titleLength);
        if (kept < 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: no \"not consulted at try 1\" line of the title ({titleLength} characters): with no client its first raise in front is not consulted (design 15.8.6)."));
        }

        // The close's instant as the log's time stamps write it (whole milliseconds, cut), so that a line is placed before or
        // after it as run.txt shows both.
        var closeMark = closeBegan.AddTicks(-(closeBegan.Ticks % TimeSpan.TicksPerMillisecond));
        var titleDropped = read.FindIndex(Math.Max(kept, 0), line => line is { Kind: ColdSpeechLineKind.Dropped } && line.Activity == activity && line.Length == titleLength);
        if (titleDropped < 0)
        {
            var noDrop = string.Create(CultureInfo.InvariantCulture, $"{activity}: no \"dropped\" line of the title ({titleLength} characters){(kept < 0 ? string.Empty : " after its \"not consulted at try 1\" line")}");
            var held = kept < 0 ? [] : HeldAfter(read, kept, activity, titleLength, closeMark);
            problems.Add(held.Count == 0
                ? $"{noDrop}: with no client the wait's limit drops it (design 15.8.2's cap)."
                : string.Create(CultureInfo.InvariantCulture, $"{noDrop}: it was still kept when the wait ended, and {held.Count} \"held until the window is in front\" line(s) of its length after its first raise, the first logged at {When(held[0])}, before the close began, say that the window left the front during the wait: the wait's budget counts time in front only, so the limit that drops it with no client may not have been reached (design 15.8.2, \"The front lost\")."));
        }
        else
        {
            var dropped = read[titleDropped]!;
            if (dropped.Ms < ClientWaitLimitMs)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: the title ({titleLength} characters) was dropped after {dropped.Ms} ms in front, less than the limit's {ClientWaitLimitMs} ms (design 15.8.4)."));
            }

            if (dropped.Tries < LeastTriesWithNoClient)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: the title ({titleLength} characters) was dropped after {dropped.Tries} tries, fewer than {LeastTriesWithNoClient}: no try was made after its first raise (design 15.8.2's period and last try)."));
            }
        }

        var bodies = read.Where(line => line is { Kind: ColdSpeechLineKind.Dropped } && line.Activity == activity && line.Length == bodyLength).ToList();
        if (!bodies.Any(line => line!.Tries == 0))
        {
            var titleNeither = titleDropped < 0 && bodies.Count == 0 ? ", and the title has no \"dropped\" line either (above)" : string.Empty;
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: no \"dropped\" line of the body ({bodyLength} characters) with 0 tries{(bodies.Count == 0 ? string.Empty : $"; its \"dropped\" lines have {string.Join(" and ", bodies.Select(line => line!.Tries))} tries")}: the body waits behind the kept title, unraised, and is dropped with it (design 15.8.2){titleNeither}."));
        }

        var askedFor = read.OfType<ColdSpeechLine>().Where(line => line.Kind == ColdSpeechLineKind.AskedFor).ToList();
        var askedBefore = askedFor.Count(line => line.At is { } at && at < closeMark);
        foreach (var line in read)
        {
            switch (line)
            {
                case ColdSpeechLine { Kind: ColdSpeechLineKind.RaisedConsulted or ColdSpeechLineKind.RaisedConsultedAfterWait } raise when raise.Activity == activity:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a raise of {raise.Length} characters was consulted ({raise.Calls}) with no listener of the fact's own: a client reached the speech window, the harness's own UI Automation reads (a client that only reads makes raises consulted, which reopens limit 3), a listener's handler still registered in the test process, or another program registered for notifications (design 15.8.6, 15.8.8)."));
                    break;
                case ColdSpeechLine { Kind: ColdSpeechLineKind.Guard } guard:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"the guard's Warning with no client ({guard.Count} kept dropped): the speech window was contacted after a raise that was not consulted (design 15.8.2)."));
                    break;
                case ColdSpeechLine { Kind: ColdSpeechLineKind.NotDelivered } partialConsult when partialConsult.Activity == activity:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a \"not delivered at try {partialConsult.Tries}\" line of {partialConsult.Length} characters ({partialConsult.Calls}) with no listener of the fact's own: a raise of it was consulted in part, so a client was registering for the app's events or had reached its speech window (design 15.10.2, 15.8.6)."));
                    break;
                case ColdSpeechLine { Kind: ColdSpeechLineKind.Bound } bound:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"the bound's Warning with no client ({bound.Count} consulted raises): raises of start texts were consulted with no listener of the fact's own, and none was seen delivered (design 15.10.2)."));
                    break;
                case ColdSpeechLine { Kind: ColdSpeechLineKind.FrontFailure } failure:
                    problems.Add(FrontFailureInWords(failure));
                    break;
                case ColdSpeechLine { Kind: ColdSpeechLineKind.Destroyed } destroyed when destroyed.Count != 0:
                    var unlogged = destroyed.Count > AskedForLinesLogged
                        ? string.Create(CultureInfo.InvariantCulture, $"; a speech window writes a line for its first {AskedForLinesLogged} answers only")
                        : string.Empty;
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"a speech window answered {destroyed.Count} WM_GETOBJECT, not 0 (design 15.8.6): {askedBefore} \"is asked for its provider\" line(s) logged before the close began at {closeMark.ToString(LogTimeFormat, CultureInfo.InvariantCulture)} (the start and the wait, with no listener), and {askedFor.Count - askedBefore} at or after it, during the harness's own close (FlaUI's Window.Close searches the window's children for its title bar through UI Automation: an answer there shows that such a search reaches the hidden speech window, which limit 5 of design 15.8.8 leaves unmeasured){unlogged}."));
                    break;
            }
        }

        if (!read.Any(line => line is { Kind: ColdSpeechLineKind.Destroyed }))
        {
            problems.Add("no speech window's \"is destroyed\" line: the app had not exited when its lines were read, or its speech window was never made.");
        }

        return problems;
    }

    /// <summary>The words every problem of a start kept behind whose start was not as the fact needs it begins with (D487), so that it is never taken for a failure of the release.</summary>
    public const string BehindConditionNotMet = "the start's condition was not met: ";

    /// <summary>
    /// How many "held until the window is in front" lines of <paramref name="activity"/> <paramref name="logLines"/> hold,
    /// each read by its fixed words (<see cref="ReadSpeechLine"/>; any log lines): D475's hold of a text asked while the
    /// window is not in front. A start kept behind waits for two, the title's and the body's (<see cref="RealApp.FrontStart"/>).
    /// </summary>
    public static int HeldLinesOf(IEnumerable<string> logLines, string activity)
    {
        ArgumentNullException.ThrowIfNull(logLines);
        return logLines.Select(ReadSpeechLine).Count(line => line is { Kind: ColdSpeechLineKind.Held } && line.Activity == activity);
    }

    /// <summary>
    /// <c>Cold_first_run_behind</c>'s condition before its click (the lead's ruling R2 of D487, and its ruling on F4), from
    /// what was read before it: each read of the foreground after the app's window was first seen (<paramref name="reads"/>:
    /// at its first sight, +100, +500, +1,000 and +3,000 ms, each look of the start's wait for the held lines when it waited,
    /// and just before the click) that found the app's window in front; in the app's log as the start last read it
    /// (<paramref name="logAtTheStart"/>, <paramref name="logReadAfterFirstSeenMs"/> after the window was first seen: at
    /// +3,000 ms, or at the look of its wait that found the held lines, or at the wait's last look, 15,000 ms after the first
    /// sight) not exactly two "held until the window is in front" lines of <paramref name="activity"/>, the title's and the
    /// body's (D475's hold); and a line of the activity that says a start text was raised (a raise consulted or not, a "not
    /// consulted at try 1", a "not delivered"), or the window's "in front; {n} held raised." line, in that log or, when none
    /// was there, in the log read just before the click (<paramref name="logBeforeTheClick"/>). Each is one problem that begins
    /// with <see cref="BehindConditionNotMet"/> and says what was read; none when the start was kept behind with its two texts
    /// held. Lengths only: no announced word.
    /// </summary>
    public static IReadOnlyList<string> BehindConditionProblems(IReadOnlyList<ColdFrontRead> reads, IReadOnlyList<string> logAtTheStart, double logReadAfterFirstSeenMs, IReadOnlyList<string> logBeforeTheClick, string activity)
    {
        ArgumentNullException.ThrowIfNull(reads);
        ArgumentNullException.ThrowIfNull(logAtTheStart);
        ArgumentNullException.ThrowIfNull(logBeforeTheClick);
        ArgumentException.ThrowIfNullOrEmpty(activity);
        List<string> problems = [];
        if (reads.Count == 0)
        {
            problems.Add(BehindConditionNotMet + "no read of the foreground was made after the app's window was first seen.");
        }

        foreach (var read in reads.Where(read => read.InFront))
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}the app's window was the foreground window at the read {read.When} ({read.AfterFirstSeenMs:0.0} ms after it was first seen): {read.Foreground}."));
        }

        var atTheStart = logAtTheStart.Select(ReadSpeechLine).OfType<ColdSpeechLine>().ToList();
        var lastRead = string.Create(CultureInfo.InvariantCulture, $"the app's log as the start last read it, {logReadAfterFirstSeenMs:0.0} ms after the window was first seen,");
        var held = atTheStart.Count(line => line.Kind == ColdSpeechLineKind.Held && line.Activity == activity);
        if (held != 2)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}{lastRead} holds {held} \"held until the window is in front\" line(s) of {activity}, not 2 (D475's hold of the title and the body)."));
        }

        var early = atTheStart.Where(line => SaysRaisedOrInFront(line, activity)).ToList();
        if (early.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}{lastRead} holds {early.Count} line(s) that say a start text of {activity} was raised or the window in front: {string.Join("; ", early.Select(LineInWords))}."));
        }
        else
        {
            var late = logBeforeTheClick.Select(ReadSpeechLine).OfType<ColdSpeechLine>().Where(line => SaysRaisedOrInFront(line, activity)).ToList();
            if (late.Count > 0)
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}just before the click the app's log holds {late.Count} line(s) that say a start text of {activity} was raised or the window in front: {string.Join("; ", late.Select(LineInWords))}."));
            }
        }

        return problems;
    }

    /// <summary>
    /// What <c>Cold_first_run_behind</c> holds of the app's speech lines after its listen (the lead's ruling R2 of D487;
    /// D475's release at the front, never proven before): the lines are split at the click's begin
    /// (<paramref name="clickBegan"/>, the wall clock just before the left button's down, cut to whole milliseconds as the log
    /// cuts its stamps; the first line stamped at or after it and every line after that are the click's). Before the click:
    /// exactly two "held until the window is in front" lines of <paramref name="activity"/>, and no line that says a start
    /// text was raised or the window in front; each broken, one problem that begins with <see cref="BehindConditionNotMet"/>,
    /// and then the release is not judged, since it cannot be told apart from a release before the click. Else the release:
    /// a "the window is in front; {n} held raised." line at or after the click (none: a problem that names D475's release);
    /// the first such line's n is 2, the title and the body, or 1 when the activity's first raise line after the click is a
    /// "not consulted at try 1" line, since a kept text stops the walk and the body waits behind it (design 15.8.2), or a "not
    /// delivered at try 1" line, since a partial consult awaits its look and stops the walk too, its line written at the try
    /// after (D488, design 15.10.6, F9); and that line is the only one after the click unless a text was kept at try 1 or not
    /// delivered at try 1, when a later activation walks the list again (allowed). Last, <see cref="StartTextProblems"/>' with
    /// two texts expected: each ended by a consulted raise, no "dropped", no "withdrawn", no raise not consulted, no guard's or
    /// bound's Warning, the pairs whole. A text "not consulted at try 1" or "not delivered at try 1" and consulted at a later
    /// try is no problem (the fact notes it). Lengths only: no announced word.
    /// </summary>
    public static IReadOnlyList<string> BehindStartProblems(IReadOnlyList<string> speechLines, string activity, DateTimeOffset clickBegan)
    {
        ArgumentNullException.ThrowIfNull(speechLines);
        ArgumentException.ThrowIfNullOrEmpty(activity);
        var clickMark = clickBegan.AddTicks(-(clickBegan.Ticks % TimeSpan.TicksPerMillisecond));
        var clickWords = clickMark.ToString(LogTimeFormat, CultureInfo.InvariantCulture);
        var read = speechLines.Select(ReadSpeechLine).ToList();
        var split = read.FindIndex(line => line?.At is { } at && at >= clickMark);
        if (split < 0)
        {
            split = read.Count;
        }

        var before = read.Take(split).OfType<ColdSpeechLine>().ToList();
        var after = read.Skip(split).OfType<ColdSpeechLine>().ToList();
        List<string> problems = [];
        var held = before.Count(line => line.Kind == ColdSpeechLineKind.Held && line.Activity == activity);
        if (held != 2)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}before the click at {clickWords} the app's log holds {held} \"held until the window is in front\" line(s) of {activity}, not 2 (D475's hold of the title and the body)."));
        }

        var early = before.Where(line => SaysRaisedOrInFront(line, activity)).ToList();
        if (early.Count > 0)
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"{BehindConditionNotMet}before the click at {clickWords} the app's log holds {early.Count} line(s) that say a start text of {activity} was raised or the window in front: {string.Join("; ", early.Select(LineInWords))}; the release at the click cannot be told apart from it, so it is not judged."));
        }

        if (problems.Count == 0)
        {
            problems.AddRange(ReleaseProblems(after, activity, clickWords));
        }

        problems.AddRange(StartTextProblems(speechLines, activity, expected: 2));
        return problems;
    }

    /// <summary><see cref="BehindStartProblems"/>' release, over the lines at or after the click.</summary>
    private static List<string> ReleaseProblems(List<ColdSpeechLine> after, string activity, string clickWords)
    {
        var fronts = after.Where(line => line.Kind == ColdSpeechLineKind.FrontRaised).ToList();
        if (fronts.Count == 0)
        {
            return [$"D475's release at the front: no \"the window is in front; {{n}} held raised.\" line at or after the click at {clickWords}: the start texts held for the front were not released at the click on the title bar (D487)."];
        }

        List<string> problems = [];
        var firstRaise = after.FirstOrDefault(line => IsRaiseOf(line, activity));
        var expected = firstRaise is { Kind: ColdSpeechLineKind.KeptAtTry1 } or { Kind: ColdSpeechLineKind.NotDelivered, Tries: 1 } ? 1 : 2;
        var first = fronts[0];
        if (first.Count != expected)
        {
            var why = expected == 2
                ? "the title and the body, both held for the front"
                : firstRaise!.Kind == ColdSpeechLineKind.KeptAtTry1
                    ? "the title not consulted at try 1 stops the walk, and the body waits behind it (design 15.8.2)"
                    : "the title's raise at the release a partial consult, which awaits its look and stops the walk, the body waiting behind it; its \"not delivered at try 1\" line follows, design 15.10.2";
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"D475's release at the front: the first \"the window is in front\" line after the click, logged at {When(first)}, says {first.Count} held raised, not {expected} ({why})."));
        }

        if (fronts.Count > 1 && !after.Any(line => line.Activity == activity && line is { Kind: ColdSpeechLineKind.KeptAtTry1 } or { Kind: ColdSpeechLineKind.NotDelivered, Tries: 1 }))
        {
            problems.Add(string.Create(CultureInfo.InvariantCulture, $"D475's release at the front: {fronts.Count} \"the window is in front\" lines after the click ({string.Join("; ", fronts.Select(LineInWords))}), not one: with no text kept at try 1 and none not delivered at try 1 the release raises both held texts once, and a later activation finds nothing held."));
        }

        return problems;
    }

    /// <summary>Whether <paramref name="line"/> is a raise of <paramref name="activity"/>: consulted, consulted after a wait, not consulted, "not consulted at try 1", or "not delivered" (D488: the look after a partial consult, which raises the text again).</summary>
    private static bool IsRaiseOf(ColdSpeechLine line, string activity) =>
        line.Activity == activity && line.Kind is ColdSpeechLineKind.RaisedConsulted or ColdSpeechLineKind.RaisedConsultedAfterWait or ColdSpeechLineKind.RaisedNotConsulted or ColdSpeechLineKind.KeptAtTry1 or ColdSpeechLineKind.NotDelivered;

    /// <summary>Whether <paramref name="line"/> says a start text of <paramref name="activity"/> was raised (<see cref="IsRaiseOf"/>) or the window in front ("the window is in front; {n} held raised.").</summary>
    private static bool SaysRaisedOrInFront(ColdSpeechLine line, string activity) =>
        IsRaiseOf(line, activity) || line.Kind == ColdSpeechLineKind.FrontRaised;

    /// <summary>A raise's line or the window's "in front" line in a problem's words: what it says, and when it was logged. Lengths only.</summary>
    private static string LineInWords(ColdSpeechLine line) => line.Kind switch
    {
        ColdSpeechLineKind.RaisedConsulted => string.Create(CultureInfo.InvariantCulture, $"a raise of {line.Length} characters consulted, logged at {When(line)}"),
        ColdSpeechLineKind.RaisedConsultedAfterWait => string.Create(CultureInfo.InvariantCulture, $"a raise of {line.Length} characters consulted at try {line.Tries}, logged at {When(line)}"),
        ColdSpeechLineKind.RaisedNotConsulted => string.Create(CultureInfo.InvariantCulture, $"a raise of {line.Length} characters not consulted, logged at {When(line)}"),
        ColdSpeechLineKind.KeptAtTry1 => string.Create(CultureInfo.InvariantCulture, $"a raise of {line.Length} characters not consulted at try 1, logged at {When(line)}"),
        ColdSpeechLineKind.NotDelivered => string.Create(CultureInfo.InvariantCulture, $"a \"not delivered at try {line.Tries}\" line of {line.Length} characters, logged at {When(line)}"),
        ColdSpeechLineKind.FrontRaised => string.Create(CultureInfo.InvariantCulture, $"\"the window is in front; {line.Count} held raised.\", logged at {When(line)}"),
        _ => string.Create(CultureInfo.InvariantCulture, $"a {line.Kind} line, logged at {When(line)}"),
    };

    /// <summary>
    /// The walk of <see cref="StartTexts"/>, <see cref="FirstLines"/> and <see cref="StartTextProblems"/>: the texts in the order
    /// of their first lines with each one's first line and "not delivered" lines, and the problems of the lines in their
    /// order, the unpaired lines' last. A "not consulted at try 1" line or a "not delivered at try 1" line opens a text's pair
    /// (D488: a partial consult not delivered at its first raise); a "not delivered" line at a later try is a note of the first
    /// text open, no pair, and a problem when none is open; the guard's and the bound's Warnings, of any activity, are each a
    /// problem.
    /// </summary>
    private static (IReadOnlyList<ColdStartText> Texts, IReadOnlyList<ColdFirstLine> Firsts, List<string> Problems) WalkStartTexts(IReadOnlyList<string> speechLines, string activity)
    {
        ArgumentNullException.ThrowIfNull(speechLines);
        ArgumentException.ThrowIfNullOrEmpty(activity);
        var read = speechLines.Select(ReadSpeechLine).ToList();
        List<(int First, ColdStartText Text, ColdFirstLine FirstLine)> texts = [];
        List<string> problems = [];
        var open = new Queue<int>();

        // The "not delivered" lines of each open text, by its first line's place: its own when it opened the pair, then the
        // later tries' that came while it was the first text open.
        var notDelivered = new Dictionary<int, List<ColdSpeechLine>>();
        for (var index = 0; index < read.Count; index++)
        {
            var line = read[index];
            if (line is { Kind: ColdSpeechLineKind.Guard })
            {
                problems.Add(string.Create(CultureInfo.InvariantCulture, $"the guard's Warning: the speech window was contacted after a raise that was not consulted, {line.Count} kept text(s) dropped, and each text is raised once from then on (design 15.8.2)."));
                continue;
            }

            if (line is { Kind: ColdSpeechLineKind.Bound })
            {
                problems.Add(BoundInWords(line));
                continue;
            }

            if (line is null || line.Activity != activity || line.Length is not { } length)
            {
                continue;
            }

            var tries = line.Tries ?? 1;
            switch (line.Kind)
            {
                case ColdSpeechLineKind.KeptAtTry1:
                    open.Enqueue(index);
                    notDelivered[index] = [];
                    continue;
                case ColdSpeechLineKind.NotDelivered when tries == 1:
                    open.Enqueue(index);
                    notDelivered[index] = [line];
                    continue;
                case ColdSpeechLineKind.NotDelivered:
                    if (open.TryPeek(out var head))
                    {
                        notDelivered[head].Add(line);
                    }
                    else
                    {
                        problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a \"not delivered at try {tries}\" line of {length} characters ({line.Calls}) has no first line before it (a \"not consulted at try 1\" or a \"not delivered at try 1\" line) to belong to (design 15.10.3)."));
                    }

                    continue;
                case ColdSpeechLineKind.RaisedNotConsulted:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a text of {length} characters was raised once and not consulted ({line.Calls}): a start text is said again until a raise of it is consulted, unless the guard has turned the tries off (design 15.8.2)."));
                    break;
                case ColdSpeechLineKind.Dropped:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a text of {length} characters was dropped after {tries} tries, no raise of it consulted in {line.Ms} ms in front: no client was reached within the wait's limit (design 15.8.2's cap)."));
                    break;
                case ColdSpeechLineKind.Withdrawn:
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a text of {length} characters was withdrawn after {tries} tries: the screen hid before a raise of it was consulted with a delivery's calls or seen delivered (design 15.8.2, 15.10.2)."));
                    break;
                case ColdSpeechLineKind.RaisedConsulted or ColdSpeechLineKind.RaisedConsultedAfterWait:
                    break;
                default:
                    // Held, not raised: no text's end.
                    continue;
            }

            var outcome = line.Kind switch
            {
                ColdSpeechLineKind.Dropped => Dropped,
                ColdSpeechLineKind.Withdrawn => Withdrawn,
                ColdSpeechLineKind.RaisedNotConsulted => NotConsulted,
                _ => Consulted,
            };
            var paired = line.Kind is ColdSpeechLineKind.Dropped or ColdSpeechLineKind.Withdrawn ? tries >= 1 : tries > 1;
            var first = index;
            var calls = line.Calls;
            var firstLine = line.Kind is ColdSpeechLineKind.Dropped or ColdSpeechLineKind.Withdrawn
                ? new ColdFirstLine(null, string.Empty, null, 0, null, null)
                : new ColdFirstLine(line.Kind, line.Calls ?? string.Empty, line.At, 0, null, null);
            if (paired)
            {
                var ending = outcome == Consulted
                    ? string.Create(CultureInfo.InvariantCulture, $"a \"{outcome}\" line of {length} characters at try {tries}")
                    : string.Create(CultureInfo.InvariantCulture, $"a \"{outcome}\" line of {length} characters after {tries} tries");
                if (open.TryDequeue(out var start))
                {
                    first = start;
                    var kept = read[start]!;
                    calls ??= kept.Calls;
                    firstLine = FirstLineOf(kept, notDelivered[start]);
                    if (kept.Length != length)
                    {
                        problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: a \"{OpeningWords(kept)}\" line of {kept.Length} characters is paired, in order, with {ending}: the lengths differ, so the texts' lines are not in the order asked (design 15.8.6)."));
                    }
                }
                else
                {
                    firstLine = new ColdFirstLine(null, string.Empty, null, 0, null, null);
                    problems.Add(string.Create(CultureInfo.InvariantCulture, $"{activity}: {ending} has no first line before it (a \"not consulted at try 1\" or a \"not delivered at try 1\" line) to pair with (design 15.8.6, 15.10.6)."));
                }
            }

            var asked = outcome == Consulted && line.At is { } raisedAt && read.Skip(index + 1).Any(later =>
                later is { Kind: ColdSpeechLineKind.AskedFor, At: { } askedAt } && askedAt >= raisedAt && askedAt - raisedAt <= AskedForWithin);
            texts.Add((first, new ColdStartText(length, outcome, tries, line.Kind == ColdSpeechLineKind.RaisedConsultedAfterWait ? line.Ms : null, calls ?? string.Empty, asked) { EndedAt = line.At }, firstLine));
        }

        foreach (var start in open)
        {
            var kept = read[start]!;
            var opensPartial = kept.Kind == ColdSpeechLineKind.NotDelivered;
            texts.Add((start, new ColdStartText(kept.Length ?? 0, opensPartial ? NotDelivered : NotConsulted, 1, null, kept.Calls ?? string.Empty, AskedForAfter: false) { EndedAt = kept.At }, FirstLineOf(kept, notDelivered[start])));
            var unpaired = string.Create(CultureInfo.InvariantCulture, $"{activity}: a \"{OpeningWords(kept)}\" line of {kept.Length} characters ({kept.Calls}) is left unpaired");
            var held = HeldAfter(read, start, activity, kept.Length, before: null);
            problems.Add(held.Count > 0
                ? string.Create(CultureInfo.InvariantCulture, $"{unpaired}: the text was still {(opensPartial ? "waiting" : "kept")} when the lines were read, and {held.Count} \"held until the window is in front\" line(s) of its length after it, the first logged at {When(held[0])}, say that the window left the front after its first raise, which stops the wait's budget and its tries until the window is in front again (design 15.8.2, \"The front lost\").")
                : opensPartial
                    ? $"{unpaired}: the text was raised again and never ended by a consulted raise, a drop or a withdrawal in these lines (a later request of the activity not of processing All, which takes its place with no line, design 15.8.2's rule 4; the app's end while it waited; or the lines read while it still waited)."
                    : $"{unpaired}: the text was kept and never ended by a consulted raise, a drop or a withdrawal in these lines (the guard's drop, which its Warning names; a later request of the activity not of processing All, which takes its place with no line, design 15.8.2's rule 4; the app's end while it waited; or the lines read while it still waited).");
        }

        var ordered = texts.OrderBy(text => text.First).ToList();
        return ([.. ordered.Select(text => text.Text)], [.. ordered.Select(text => text.FirstLine)], problems);
    }

    /// <summary>The words of a line that opens a text's pair: <c>not consulted at try 1</c> or <c>not delivered at try 1</c>.</summary>
    private static string OpeningWords(ColdSpeechLine opening) =>
        opening.Kind == ColdSpeechLineKind.NotDelivered ? "not delivered at try 1" : "not consulted at try 1";

    /// <summary>A paired or unpaired text's first line (<see cref="ColdFirstLine"/>): its opening line, and its "not delivered" lines.</summary>
    private static ColdFirstLine FirstLineOf(ColdSpeechLine opening, List<ColdSpeechLine> notDelivered) =>
        new(opening.Kind, opening.Calls ?? string.Empty, opening.At, notDelivered.Count, notDelivered.FirstOrDefault()?.At, notDelivered.LastOrDefault()?.At);

    /// <summary>
    /// The "held until the window is in front" lines of <paramref name="activity"/> and <paramref name="length"/> after the
    /// line at <paramref name="start"/>, and before <paramref name="before"/> when it is given (a line with no time counts): a
    /// read that found the window not in front after a kept text's first raise writes one for it (design 15.8.2, "The front
    /// lost"; the hold of a request that comes while the window is not in front writes one too, after the same read).
    /// </summary>
    private static List<ColdSpeechLine> HeldAfter(List<ColdSpeechLine?> read, int start, string activity, int? length, DateTimeOffset? before) =>
        [.. read.Skip(start + 1).OfType<ColdSpeechLine>().Where(line =>
            line.Kind == ColdSpeechLineKind.Held && line.Activity == activity && line.Length == length
            && (before is not { } end || line.At is not { } at || at < end))];

    /// <summary>A line's time stamp in the log's format, or <c>no time</c>.</summary>
    private static string When(ColdSpeechLine line) =>
        line.At is { } at ? at.ToString(LogTimeFormat, CultureInfo.InvariantCulture) : "no time";

    /// <summary>A raise's line (<see cref="ColdSpeechLineKind.RaisedConsulted"/> and the three like it) from its match; null when a number does not read.</summary>
    private static ColdSpeechLine? Raise(ColdSpeechLineKind kind, Match match, DateTimeOffset? at, int tries) =>
        Number(match, "length") is { } length
            ? new ColdSpeechLine(kind, at, match.Groups["activity"].Value, length, match.Groups["processing"].Value, match.Groups["calls"].Value, tries)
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
    /// cold by design, or whose control expects no event, or whose control ran after a client had reached the app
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

        var coldSteps = kind is ColdVerdictKind.Cold or ColdVerdictKind.ColdWithSilentControl or ColdVerdictKind.ColdWithLateControl or ColdVerdictKind.ColdWithoutControl;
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
                + (cold.Count == 0 || kind == ColdVerdictKind.ColdWithSilentControl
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

    /// <summary>The start of a log entry's line (<c>FileAppLog</c>): <c>yyyy-MM-dd HH:mm:ss.fff zzz [LVL] </c>, its time stamp the group <c>time</c>.</summary>
    [GeneratedRegex(@"^(?<time>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3} [+-]\d{2}:\d{2}) \[[A-Z]{3}\] ", RegexOptions.CultureInvariant)]
    private static partial Regex EntryStart();

    // The speech lines of design 15.8.2's table, each matched whole against a line's message (the line after its time
    // stamp and level). The fixed words are the table's, character for character; each placeholder is a group or a class:
    // {activity} a run of characters with no white space and no colon (SpeechActivities' ids, "VisualCommit.GitSetup");
    // {length}, {n}, {ms}, {k} ASCII digits; {processing} letters (SpeechProcessing's names); {hr:X8} eight upper-case hex
    // digits; {hwnd:X} upper-case hex digits; {limit} digits with an optional fraction; {calls} "no call", or the letters
    // O, P, V and H (at most 16 are written) with "+{more}" after them (design 15.8.3's RaiseResult).

    /// <summary>{activity}'s part of a line, after <c>speech: </c>.</summary>
    private const string ActivityOf = @"^speech: (?<activity>[^\s:]+): ";

    /// <summary>A raise's length, processing and HRESULT: <c>{length} characters, {processing}, hr=0x{hr:X8}</c>.</summary>
    private const string RaiseOf = @"(?<length>[0-9]+) characters, (?<processing>[A-Za-z]+), hr=0x[0-9A-F]{8}";

    /// <summary>{calls}: <c>no call</c>, or the letters with <c>+{more}</c> after the sixteenth.</summary>
    private const string CallsOf = @"(?<calls>no call|[OPVH]+(?:\+[0-9]+)?)";

    /// <summary><see cref="ColdSpeechLineKind.RaisedConsulted"/>.</summary>
    [GeneratedRegex(ActivityOf + "raised, " + RaiseOf + @", consulted \(" + CallsOf + @"\)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex RaisedConsultedLine();

    /// <summary><see cref="ColdSpeechLineKind.RaisedConsultedAfterWait"/>.</summary>
    [GeneratedRegex(ActivityOf + "raised, " + RaiseOf + @", consulted \(" + CallsOf + @"\) at try (?<tries>[0-9]+), (?<ms>[0-9]+) ms after the wait began\.$", RegexOptions.CultureInvariant)]
    private static partial Regex RaisedConsultedAfterWaitLine();

    /// <summary><see cref="ColdSpeechLineKind.RaisedNotConsulted"/>.</summary>
    [GeneratedRegex(ActivityOf + "raised, " + RaiseOf + @", not consulted \(" + CallsOf + @"\)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex RaisedNotConsultedLine();

    /// <summary><see cref="ColdSpeechLineKind.KeptAtTry1"/>.</summary>
    [GeneratedRegex(ActivityOf + "not consulted at try 1, " + RaiseOf + @" \(" + CallsOf + @"\); said again until a raise is consulted, for at most [0-9]+(?:\.[0-9]+)? s in front\.$", RegexOptions.CultureInvariant)]
    private static partial Regex KeptAtTry1Line();

    /// <summary><see cref="ColdSpeechLineKind.Dropped"/>.</summary>
    [GeneratedRegex(ActivityOf + @"dropped, (?<length>[0-9]+) characters: no raise consulted in (?<ms>[0-9]+) ms in front, (?<tries>[0-9]+) tries\.$", RegexOptions.CultureInvariant)]
    private static partial Regex DroppedLine();

    /// <summary><see cref="ColdSpeechLineKind.Withdrawn"/>.</summary>
    [GeneratedRegex(ActivityOf + @"withdrawn, (?<length>[0-9]+) characters, (?<tries>[0-9]+) tries\.$", RegexOptions.CultureInvariant)]
    private static partial Regex WithdrawnLine();

    /// <summary><see cref="ColdSpeechLineKind.Guard"/>.</summary>
    [GeneratedRegex(@"^speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, (?<count>[0-9]+) kept dropped\.$", RegexOptions.CultureInvariant)]
    private static partial Regex GuardLine();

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

    // D488's two lines (design 15.10.3), and the speech front's five failure Warnings (D487, design 15.9; their prefix
    // "speech: " since D488), each matched whole as the table's are; the first in its two forms, with an exception's type
    // or with "(not a Win32 window)". {type} is an exception's type's name (exception.GetType().Name): letters, digits, '_'
    // and a generic type's '`'.

    /// <summary><see cref="ColdSpeechLineKind.NotDelivered"/>.</summary>
    [GeneratedRegex(ActivityOf + "not delivered at try (?<tries>[0-9]+), " + RaiseOf + @" \(" + CallsOf + @"\); said again\.$", RegexOptions.CultureInvariant)]
    private static partial Regex NotDeliveredLine();

    /// <summary><see cref="ColdSpeechLineKind.Bound"/>.</summary>
    [GeneratedRegex(@"^speech: the speech window was not contacted after (?<count>[0-9]+) consulted raises; a start text ends at its consulted raise from now on\.$", RegexOptions.CultureInvariant)]
    private static partial Regex BoundLine();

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
}
