// The cold listener's rules (Phase8aColdListener; the step before D474, 2026-11-29): what a screen reader that
// never reads below what UI Automation hands it is told by one event, which processes on the desktop would make
// such a listen warm, the walk of part U's Narrator steps 3 to 8 as display rows, the labels a commit's words are
// built from, the report's words of the two rows part U does not name, the switch that turns the listener on, and the
// words of run.txt and of the method's verdict. Pure: no window, no app, no UI Automation call; ColdListenerRuleTests
// holds every rule with made-up events.
using System.Globalization;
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

    /// <summary>The sender's name, read by the listener's reader as the event arrived (<see cref="ReadAt"/>).</summary>
    public string? Name { get; init; }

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

/// <summary>One move of part U's Narrator walk-through: its step (3 to 8), its key, and the display row it lands on; null when it moves nothing.</summary>
public sealed record ColdMove(int Step, string Key, int? Row);

/// <summary>
/// The cold listener's rules (docs/test-reports/phase-8a.md, "The Narrator walk-through by hand (part U)";
/// D:/Projects/Personal/phase8-work/gate/narrator/found-prove.md sections 0 to 2): what counts as heard, the words
/// compared, the warm clients that void a cold listen, the walk, the labels of a commit's words and the texts of
/// run.txt and of the verdict.
/// </summary>
public static class ColdHearing
{
    /// <summary>
    /// The variable that turns the cold listener's three facts on: <c>VISUALCOMMIT_COLD_LISTENER=1</c>, which only the lead
    /// sets. Without it they skip and do no work, so that a whole real-window pass (the gate's) neither fails in them by
    /// design nor empties the folder that holds a run.txt kept as proof.
    /// </summary>
    public const string ListenerVariable = "VISUALCOMMIT_COLD_LISTENER";

    /// <summary>Why the facts skip without <see cref="ListenerVariable"/>.</summary>
    public const string SkipReason = "VISUALCOMMIT_COLD_LISTENER=1 turns on the cold listener; only the lead sets it, with the owner told: it takes the keyboard and starts the app three times.";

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

    /// <summary>
    /// The processes whose running voids a cold listen: a UI Automation client on the desktop that may read below the
    /// graph, or test a point over it, which would make the row's node before the listener counts a single event
    /// (Narrator, Magnifier, Inspect, AccEvent, Accessibility Insights, NVDA, JAWS, Voice Access, FlaUInspect, Dragon,
    /// ZoomText, Windows Speech Recognition). Compared without case. A client not named here is not found: a cold pass
    /// counts only beside a cold failure of the base build in the same desktop session (Phase8aColdListener's head).
    /// </summary>
    public static IReadOnlyList<string> WarmClientNames { get; } =
        ["Narrator", "Magnify", "inspect", "accevent", "AccessibilityInsights", "nvda", "jfw", "VoiceAccess", "FlaUInspect", "natspeak", "ZoomText", "sapisvr"];

    /// <summary>Whether <see cref="ListenerVariable"/>'s value, <paramref name="value"/>, turns the listener on: exactly <c>1</c>.</summary>
    public static bool IsTurnedOn(string? value) => value == "1";

    /// <summary>The keys of the walk: what <see cref="Steps3To8"/> names and the method sends.</summary>
    public const string Down = "Down";

    public const string Up = "Up";

    public const string Home = "Home";

    public const string End = "End";

    public const string PageDown = "PageDown";

    public const string ShiftDown = "Shift+Down";

    /// <summary>The names of <paramref name="processNames"/> that are warm clients (<see cref="WarmClientNames"/>), each once, without case, in the list's order.</summary>
    public static IReadOnlyList<string> WarmClientsAmong(IEnumerable<string> processNames)
    {
        ArgumentNullException.ThrowIfNull(processNames);
        var running = new HashSet<string>(processNames, StringComparer.OrdinalIgnoreCase);
        return [.. WarmClientNames.Where(running.Contains)];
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

    /// <summary>
    /// As <see cref="Counts"/>, for a move made while the keyboard focus is in the graph: an (F) counts only while UI
    /// Automation's focused element after the move, <paramref name="focusedIdAfter"/>, is the graph's (<c>GraphRows</c>) or
    /// its row's (<c>GraphSelectedRow</c>); (N) and (L) count wherever the focus is.
    /// </summary>
    public static bool CountsInGraph(ColdEvent heard, string words, string? focusedIdAfter) =>
        Counts(heard, words) && (Speaks(heard) != ColdHeard.Focus || focusedIdAfter is U.GraphRowsId or U.SelectedRowId);

    /// <summary>
    /// As <see cref="Counts"/>, but a focus event onto the row is never counted: for a move made while the keyboard
    /// focus is elsewhere (the search box, the status bar), where only (N) and (L) are heard.
    /// </summary>
    public static bool CountsAwayFromFocus(ColdEvent heard, string words) => Speaks(heard) is ColdHeard.Notification or ColdHeard.LiveRegion && WordsEqual(SpokenWords(heard), words);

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
    /// Whether a focus event onto <c>GraphRows</c> is the one step 2 expects, "Commit graph, list"
    /// (D:/Projects/Personal/phase8-work/gate/narrator/found-prove.md section 1: "a FocusChanged onto GraphRows (List,
    /// \"Commit graph\")"): its sender a <c>List</c> named exactly <c>U.GraphName</c>.
    /// </summary>
    public static bool IsStep2GraphFocus(ColdEvent heard)
    {
        ArgumentNullException.ThrowIfNull(heard);
        return IsFocusOnto(heard, U.GraphRowsId)
            && heard.ControlType == nameof(FlaUI.Core.Definitions.ControlType.List)
            && WordsEqual(heard.Name, U.GraphName);
    }

    /// <summary>The short letter of a counted kind, as run.txt and found-prove.md write it: F, N, L.</summary>
    public static string Letter(ColdHeard heard) => heard switch
    {
        ColdHeard.Focus => "F",
        ColdHeard.Notification => "N",
        ColdHeard.LiveRegion => "L",
        _ => "-",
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
    /// from a sender whose process could not be read, its kind, sender (id, control type, class, name, live setting as read
    /// raw and through FlaUI's typed property, runtime id), when it was read, a notification's kind, processing, display
    /// string and activity id, a change's detail, an (F)'s PositionInSet, SizeOfSet and IsSelected, and what it speaks by
    /// the rules (a sender whose process could not be read is never counted), with <c>COUNTED</c> when
    /// <paramref name="counted"/>.
    /// </summary>
    public static string Describe(ColdEvent heard, TimeSpan mark, bool counted)
    {
        ArgumentNullException.ThrowIfNull(heard);
        var at = string.Create(CultureInfo.InvariantCulture, $"+{(heard.At - mark).TotalMilliseconds:0} ms");
        var notification = heard.Kind == ColdEventKind.Notification
            ? $"; notification kind {heard.NotificationKind}, processing {heard.NotificationProcessing}, display string \"{heard.DisplayString}\", activity id \"{heard.ActivityId}\""
            : string.Empty;
        if (!heard.FromApp && heard.ProcessId is { } other)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{at} {heard.Kind} from another process ({other}), not the app's{notification}");
        }

        var typed = heard.LiveSettingTyped is { } flaUi ? $" (FlaUI's typed read {flaUi})" : string.Empty;
        var sender = string.Create(
            CultureInfo.InvariantCulture,
            $"{heard.AutomationId ?? "(no id)"} ({heard.ControlType}, class {heard.ClassName ?? "none"}) \"{heard.Name}\", live setting {heard.LiveSetting}{typed}, runtime id {heard.RuntimeId}, read at +{(heard.ReadAt - mark).TotalMilliseconds:0} ms");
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
    /// The method's verdict: empty when the cold part and the warm control both held; otherwise the cold part's problems
    /// and what the control showed, so that a failure says whether the listener heard when the app's element was warmed on
    /// purpose. A cold part that failed beside a control that heard is the silence the owner met, the app's; a control
    /// that heard nothing too says the listener itself may be deaf, and the cold result proves nothing. A control that
    /// could not be run (<paramref name="warmNotRun"/>, its reason) fails the verdict too, whatever the cold part did:
    /// without it the cold part's result cannot be weighed.
    /// </summary>
    public static string Verdict(string what, IReadOnlyList<string> cold, IReadOnlyList<string> warm, string warmHeard, string? warmNotRun = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(what);
        ArgumentNullException.ThrowIfNull(cold);
        ArgumentNullException.ThrowIfNull(warm);
        if (cold.Count == 0 && warm.Count == 0 && warmNotRun is null)
        {
            return string.Empty;
        }

        var lines = new List<string>();
        lines.Add(cold.Count == 0
            ? $"COLD PART ({what}): held, every step heard as a screen reader that never reads below what it is handed would hear it."
            : string.Create(CultureInfo.InvariantCulture, $"COLD PART ({what}): FAILED, {cold.Count} problem(s); a screen reader that never reads below what it is handed hears nothing there:"));
        lines.AddRange(cold.Select(problem => "  - " + problem));
        if (warmNotRun is not null)
        {
            lines.Add($"WARM CONTROL: NOT RUN: {warmNotRun}. Without it the cold part's result cannot be told from a deaf listener's.");
            lines.AddRange(warm.Select(problem => "  - " + problem));
        }
        else if (warm.Count == 0)
        {
            lines.Add($"WARM CONTROL: held: {warmHeard} The listener hears what a warm element raises, so the silence above is the app's, not the listener's.");
        }
        else
        {
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"WARM CONTROL: FAILED, {warm.Count} problem(s): the listener heard nothing either after the element was read on purpose, so it may be deaf itself and the cold part proves nothing:"));
            lines.AddRange(warm.Select(problem => "  - " + problem));
        }

        return string.Join('\n', lines);
    }
}
