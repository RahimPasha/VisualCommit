using VisualCommit.App.ViewModels.Graph;
using VisualCommit.App.Views;
using Xunit;
using Xunit.v3;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;
using PartK = VisualCommit.VisualTests.Phase6.Phase6Expectations.PartK;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// The cold listener's rules (<see cref="ColdHearing"/>; Phase8aColdListener; D477; docs/phase-8a-design.md 15.4.2, 15.4.9),
/// with made-up events and no app and no window: what counts as heard ((F), (N), (L)) and what never does, the words
/// compared, the warm clients that void a cold listen, the one-channel rule on each kind with what it accepts and each
/// thing it rejects, its mode without the backend (<see cref="ColdRoute.LiveRegions"/>), what is judged after a fact's last
/// step, Windows' Open dialog's own events left out of Choose's step, the turns rule, keys pressed in one input, the log
/// rule, the app's speech lines read by their fixed words and the speech front's failures, the first-run screen's start
/// focus that the first-run facts judge and a start kept behind before its click (D490, docs/phase-8a-design.md 15.13.4),
/// the app's front lines read by their words and judged at a start in front and at the start kept behind, the focus event
/// the start kept behind needs after its click and what it may not do before it (D492, docs/phase-8a-design.md 15.14.4),
/// the Windows the notifications need, the palette's words as phase 6's K10 lists its entries,
/// the walk of part U's steps 3 to 8, the report's words of the two rows part U does not name, the labels a commit's words
/// are built from, the property ids read raw, an event in run.txt's words (a sender of another process, or of a process
/// that could not be read, and a focus sender's help text among them), the verdict's words and the facts' order. As
/// <see cref="WaitForRuleTests"/>, the class constructs no fixture of a pass, makes no UI Automation call and touches
/// nothing of the desktop; it runs in the whole pass and alone with <c>--filter-class "*ColdListenerRuleTests"</c>.
/// </summary>
public class ColdListenerRuleTests
{
    private const string Words = "Working changes";

    /// <summary>Two runtime ids of the row's two cursors, as the focus prototype's run had them.</summary>
    private const string CursorA = "42.4329208.4.58703449";

    private const string CursorB = "42.4329208.4.58218604";

    /// <summary>The words of the nine display rows of "ops" with README.md changed, by display row.</summary>
    private static readonly string[] RowsWords =
        [U.WorkingRow.Name, U.Stash.Name, U.ConflictingChange.Name, U.FastForwardMe.Name, U.MainWork.Name, U.AlphaTwo.Name, U.AlphaOne.Name, ColdHearing.AddCoreWords, ColdHearing.InitialCommitWords];

    /// <summary>A focus event from the app onto the row, a ListItem <c>GraphSelectedRow</c> named <see cref="Words"/>: (F).</summary>
    private static readonly ColdEvent FocusOntoRow = new()
    {
        Kind = ColdEventKind.Focus,
        At = TimeSpan.FromMilliseconds(1040),
        ReadAt = TimeSpan.FromMilliseconds(1050),
        ProcessId = 4242,
        FromApp = true,
        AutomationId = U.SelectedRowId,
        ControlType = "ListItem",
        ClassName = U.SelectedRowClass,
        Name = Words,
        LiveSetting = "Off",
        RuntimeId = "3.1234",
        PositionInSet = "not supported",
        SizeOfSet = "not supported",
        IsSelected = "true",
    };

    /// <summary>A LiveRegionChanged from the app's polite row named <see cref="Words"/>: (L).</summary>
    private static readonly ColdEvent PoliteRow = FocusOntoRow with
    {
        Kind = ColdEventKind.LiveRegion,
        LiveSetting = "Polite",
        PositionInSet = null,
        SizeOfSet = null,
        IsSelected = null,
    };

    /// <summary>A notification from the app whose display string is <see cref="Words"/>: (N).</summary>
    private static readonly ColdEvent Notification = new()
    {
        Kind = ColdEventKind.Notification,
        At = TimeSpan.FromMilliseconds(1040),
        ProcessId = 4242,
        FromApp = true,
        AutomationId = string.Empty,
        ControlType = "Pane",
        Name = string.Empty,
        LiveSetting = "Off",
        NotificationKind = "ActionCompleted",
        NotificationProcessing = "MostRecent",
        DisplayString = Words,
        ActivityId = "VisualCommit.GraphRow",
    };

    /// <summary>A notification as the fix sends it (announce-child-run.txt): from <c>VisualCommitSpeech</c>, Text, of the kind Other.</summary>
    private static readonly ColdEvent Spoken = Notification with
    {
        AutomationId = U.SpeechSenderId,
        ControlType = U.SpeechSenderControlType,
        ClassName = U.SpeechSenderClass,
        LiveSetting = "not supported",
        RuntimeId = "42.9307794",
        NotificationKind = "Other",
        DisplayString = U.AlphaTwo.Name,
    };

    /// <summary>A row moved elsewhere, announced: "Alpha two" on the search's Enter (15.4.4 fact 3).</summary>
    private static readonly ColdExpectation AlphaTwoSaid = new(U.AlphaTwo.Name, ColdHeard.Notification, U.Activities.GraphRow, U.Processings.MostRecent);

    /// <summary>A row moved with the focus in the graph: "Main work", selected.</summary>
    private static readonly ColdExpectation MainWorkFocused = new(U.MainWork.Name, ColdHeard.Focus);

    /// <summary>Step 2: the graph's entry row, the working-changes row, not selected (D481).</summary>
    private static readonly ColdExpectation EntryRow = new(U.WorkingRow.Name, ColdHeard.Focus, Selected: false);

    /// <summary>The fallback's fetch start, by the status text's live region (15.4.4 fact 9).</summary>
    private static readonly ColdExpectation FetchStartLive = new(U.FetchRunning, ColdHeard.LiveRegion, SenderId: U.OperationStatusId);

    [Fact]
    public void A_focus_event_onto_the_row_with_its_words_is_heard_as_F()
    {
        Assert.Equal(ColdHeard.Focus, ColdHearing.Speaks(FocusOntoRow));
        Assert.Equal(Words, ColdHearing.SpokenWords(FocusOntoRow));
        Assert.True(ColdHearing.Counts(FocusOntoRow, Words));
        Assert.False(ColdHearing.Counts(FocusOntoRow, U.Stash.Name));

        // Not the row's id, not a ListItem, not the app's process: no (F).
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(FocusOntoRow with { AutomationId = U.GraphRowsId, ControlType = "List", Name = U.GraphName }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(FocusOntoRow with { ControlType = "Button" }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(FocusOntoRow with { FromApp = false, ProcessId = 804 }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(FocusOntoRow with { AutomationId = RealApp.NotReadable }));
    }

    [Fact]
    public void A_notification_from_the_app_whose_display_string_is_the_words_is_heard_as_N()
    {
        Assert.Equal(ColdHeard.Notification, ColdHearing.Speaks(Notification));
        Assert.True(ColdHearing.Counts(Notification, Words));
        Assert.False(ColdHearing.Counts(Notification with { DisplayString = U.Stash.Name }, Words));
        Assert.False(ColdHearing.Counts(Notification with { FromApp = false, ProcessId = 7 }, Words));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(Notification with { DisplayString = string.Empty }));
    }

    [Fact]
    public void A_live_region_from_a_polite_or_assertive_sender_named_with_the_words_is_heard_as_L()
    {
        Assert.Equal(ColdHeard.LiveRegion, ColdHearing.Speaks(PoliteRow));
        Assert.True(ColdHearing.Counts(PoliteRow, Words));
        Assert.True(ColdHearing.Counts(PoliteRow with { LiveSetting = "Assertive" }, Words));

        // Off, or a live setting that could not be read, speaks nothing; nor does another name or another process.
        Assert.False(ColdHearing.Counts(PoliteRow with { LiveSetting = "Off" }, Words));
        Assert.False(ColdHearing.Counts(PoliteRow with { LiveSetting = RealApp.NotReadable }, Words));
        Assert.False(ColdHearing.Counts(PoliteRow with { Name = U.Stash.Name }, Words));
        Assert.False(ColdHearing.Counts(PoliteRow with { FromApp = false }, Words));
    }

    [Fact]
    public void A_Name_change_alone_a_StructureChanged_and_a_Selection_or_HelpText_change_are_never_heard()
    {
        ColdEvent[] never =
        [
            PoliteRow with { Kind = ColdEventKind.Property, Detail = $"Name = \"{Words}\"" },
            PoliteRow with { Kind = ColdEventKind.Property, Detail = "HelpText = \"Commit 0e95aca\"" },
            PoliteRow with { Kind = ColdEventKind.Property, AutomationId = U.GraphRowsId, Name = U.GraphName, Detail = "Selection = \"null\"" },
            PoliteRow with { Kind = ColdEventKind.Structure, AutomationId = U.GraphRowsId, Name = U.GraphName, Detail = "ChildrenInvalidated" },
            FocusOntoRow with { AutomationId = U.GraphRowsId, ControlType = "List", Name = Words },
        ];

        Assert.All(never, heard => Assert.Equal(ColdHeard.None, ColdHearing.Speaks(heard)));
        Assert.All(never, heard => Assert.False(ColdHearing.Counts(heard, Words)));
    }

    [Fact]
    public void A_focus_event_onto_an_element_is_told_by_its_id_from_the_app()
    {
        Assert.True(ColdHearing.Counts(FocusOntoRow, Words));
        Assert.True(ColdHearing.IsFocusOnto(FocusOntoRow, U.SelectedRowId));
        Assert.True(ColdHearing.IsFocusOnto(FocusOntoRow with { ControlType = RealApp.NotReadable }, U.SelectedRowId));
        Assert.False(ColdHearing.IsFocusOnto(PoliteRow, U.SelectedRowId));
        Assert.False(ColdHearing.IsFocusOnto(FocusOntoRow with { FromApp = false }, U.SelectedRowId));
    }

    [Fact]
    public void The_words_are_compared_exactly()
    {
        Assert.True(ColdHearing.WordsEqual(U.MainWork.Name, U.MainWork.Name));
        Assert.False(ColdHearing.WordsEqual(U.MainWork.Name.ToUpperInvariant(), U.MainWork.Name));
        Assert.False(ColdHearing.WordsEqual(U.MainWork.Name + " ", U.MainWork.Name));
        Assert.False(ColdHearing.WordsEqual("Main work", U.MainWork.Name));
        Assert.False(ColdHearing.WordsEqual(null, U.MainWork.Name));
    }

    [Fact]
    public void The_warm_clients_are_found_by_their_process_names_without_case()
    {
        Assert.Empty(ColdHearing.WarmClientsAmong(["explorer", "dotnet", "VisualCommit", "NarratorHelper", "Inspector", "FlaUInspector", "sapi", "Code", "WindowsTerminal", "bash", "mintty", "testhost", "zts", "xnvda"]));
        Assert.Equal(["Narrator", "inspect"], ColdHearing.WarmClientsAmong(["explorer", "narrator", "INSPECT", "Narrator"]));
        Assert.Equal(["FlaUInspect", "natspeak", "ZoomText", "sapisvr"], ColdHearing.WarmClientsAmong(["SAPISVR", "zoomtext", "Natspeak", "flauinspect"]));
        Assert.Equal(
            ColdHearing.WarmClientNames,
            ColdHearing.WarmClientsAmong(["Narrator", "Magnify", "inspect", "AccEvent", "AccessibilityInsights", "nvda", "jfw", "VoiceAccess", "FlaUInspect", "natspeak", "ZoomText", "zt", "sapisvr"]));
        Assert.Equal(13, ColdHearing.WarmClientNames.Count);

        // NVDA's installed copy by the start of its name; ZoomText's older process by its own.
        Assert.Equal(["nvda"], ColdHearing.WarmClientsAmong(["explorer", "nvda_uiAccess"]));
        Assert.Equal(["nvda"], ColdHearing.WarmClientsAmong(["NVDA_noUIAccess", "nvda_slave"]));
        Assert.Equal(["zt"], ColdHearing.WarmClientsAmong(["ZT"]));
        Assert.Equal(["nvda"], ColdHearing.WarmClientPrefixes);
    }

    [Fact]
    public void The_notifications_need_Windows_10_1709_or_later_and_an_older_Windows_fails_naming_its_version()
    {
        Assert.Equal(new Version(10, 0, 16299), ColdHearing.NotificationsSince);
        Assert.Null(ColdHearing.WindowsProblem(new Version(10, 0, 26300, 0)));
        Assert.Null(ColdHearing.WindowsProblem(new Version(10, 0, 16299)));
        Assert.Null(ColdHearing.WindowsProblem(new Version(10, 0, 16299, 0)));
        Assert.Equal(
            "the notifications of D474 (2) need Windows 10 1709 or later; this is Windows 10.0.15063.",
            ColdHearing.WindowsProblem(new Version(10, 0, 15063)));
        Assert.StartsWith(ColdHearing.WindowsTooOld, ColdHearing.WindowsProblem(new Version(6, 3, 9600)), StringComparison.Ordinal);
    }

    // ---- The one-channel rule on Windows with the app's backend (D477; design 15.4.2) ----

    [Fact]
    public void One_channel_holds_one_F_onto_the_row_with_its_words_selected_and_Off()
    {
        ColdEvent[] events =
        [
            FocusOn("Section", "Button", "Button", U.LocalBranches, 900),
            Onto(U.MainWork.Name, 1040),
            Structure(1045),
        ];

        Assert.Empty(ColdHearing.OneChannelProblems("step 4, Down", events, MainWorkFocused, RowsWords));
        Assert.Same(events[1], Assert.Single(ColdHearing.ChannelEvents(events, MainWorkFocused)));
    }

    [Fact]
    public void One_channel_fails_an_F_beside_a_live_regions_event_of_its_words()
    {
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040), Live(U.MainWork.Name, 1042)], MainWorkFocused, RowsWords));

        Assert.StartsWith($"step 4, Down: one channel: a second channel: besides the (F) with \"{U.MainWork.Name}\", 1 event(s) a screen reader speaks", problem, StringComparison.Ordinal);
        Assert.Contains($"live region's event from GraphSelectedRow (ListItem, class CommitGraphRow) \"{U.MainWork.Name}\", live setting Polite", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_fails_an_F_whose_live_setting_is_Polite()
    {
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040, live: "Polite")], MainWorkFocused, RowsWords));

        Assert.Equal(
            $"step 4, Down: one channel: the focus event onto GraphSelectedRow \"{U.MainWork.Name}\" has its live setting Polite, not Off: with the app's backend the row's live region must be Off, or a client that reached it hears the row twice.",
            problem);
    }

    [Fact]
    public void One_channel_fails_an_F_not_selected_where_a_selected_row_is_expected()
    {
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040, selected: false)], MainWorkFocused, RowsWords));

        Assert.Equal(
            $"step 4, Down: one channel: the focus event onto GraphSelectedRow \"{U.MainWork.Name}\" reads IsSelected false, not true: the row the key selected must be heard as selected.",
            problem);
    }

    [Fact]
    public void One_channel_takes_the_entry_row_not_selected_and_fails_it_heard_as_selected()
    {
        // Step 2 (D481): the graph with rows and none selected gives the focus to its entry row, not selected.
        Assert.Empty(ColdHearing.OneChannelProblems("step 2, F6 2", [Onto(U.WorkingRow.Name, 1040, selected: false)], EntryRow, RowsWords));

        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 2, F6 2", [Onto(U.WorkingRow.Name, 1040)], EntryRow, RowsWords));
        Assert.Equal(
            "step 2, F6 2: one channel: the focus event onto GraphSelectedRow \"Working changes\" reads IsSelected true, not false: the graph's entry row is not selected and must not be heard as selected (D481).",
            problem);

        // An IsSelected that could not be read is neither.
        Assert.Contains("reads IsSelected (not readable), not false", Assert.Single(ColdHearing.OneChannelProblems("step 2, F6 2", [Onto(U.WorkingRow.Name, 1040) with { IsSelected = RealApp.NotReadable }], EntryRow, RowsWords)), StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_fails_two_Fs_with_the_words_an_event_too_many()
    {
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040, CursorA), Onto(U.MainWork.Name, 1090, CursorB)], MainWorkFocused, RowsWords));

        Assert.StartsWith(
            $"step 4, Down: one channel: an event too many: expected exactly one focus event onto GraphSelectedRow (ListItem) named \"{U.MainWork.Name}\", selected, its live setting Off; 2 came: focus event onto GraphSelectedRow (ListItem, class CommitGraphRow)",
            problem,
            StringComparison.Ordinal);
        Assert.Contains($"runtime id {CursorA}; focus event onto", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_fails_an_event_missing_and_names_the_apps_focus_events_notifications_and_live_regions()
    {
        // On the old code step 2's focus went to the graph itself (base-run.txt): no (F), so the entry row is missing.
        ColdEvent[] events = [FocusOn(U.GraphRowsId, "List", "CommitGraphControl", U.GraphName, 1040), Structure(1046)];
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 2, F6 2", events, EntryRow, RowsWords));

        Assert.Equal(
            "step 2, F6 2: one channel: an event missing: expected exactly one focus event onto GraphSelectedRow (ListItem) named \"Working changes\", not selected (the graph's entry row), its live setting Off; none came. The app's focus events, notifications and live region's events: focus event onto GraphRows (List, class CommitGraphControl) \"Commit graph\", live setting Off, runtime id 42.4329208.4.21147935.",
            problem);
        Assert.Empty(ColdHearing.ChannelEvents(events, EntryRow));
    }

    [Fact]
    public void One_channel_fails_an_F_of_another_rows_words_beside_the_expected_one()
    {
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040, CursorA), Onto(U.AlphaTwo.Name, 1060, CursorB)], MainWorkFocused, RowsWords));

        Assert.StartsWith($"step 4, Down: one channel: a second channel: besides the (F) with \"{U.MainWork.Name}\", 1 event(s)", problem, StringComparison.Ordinal);
        Assert.Contains($"\"{U.AlphaTwo.Name}\", IsSelected true", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_holds_one_N_from_the_speech_window_with_its_activity_and_processing_after_the_focus()
    {
        // A focus event before the (N) is allowed (the search box's at Ctrl+F; a branch row's before a click's (N)); a Name
        // change of the row is never counted.
        ColdEvent[] events =
        [
            FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 900),
            PoliteRow with { Kind = ColdEventKind.Property, Name = U.AlphaTwo.Name, LiveSetting = "Off", Detail = $"Name = \"{U.AlphaTwo.Name}\"", At = TimeSpan.FromMilliseconds(1041) },
            Said(U.AlphaTwo.Name, 1040),
        ];

        Assert.Empty(ColdHearing.OneChannelProblems("the search's Enter", events, AlphaTwoSaid, RowsWords));
        Assert.Same(events[2], Assert.Single(ColdHearing.ChannelEvents(events, AlphaTwoSaid)));
    }

    [Fact]
    public void One_channel_fails_an_N_of_another_activity_or_processing()
    {
        Assert.Equal(
            $"the search's Enter: one channel: the notification \"{U.AlphaTwo.Name}\" has the activity VisualCommit.Palette, not VisualCommit.GraphRow.",
            Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040, activity: U.Activities.Palette)], AlphaTwoSaid, RowsWords)));
        Assert.Equal(
            $"the search's Enter: one channel: the notification \"{U.AlphaTwo.Name}\" has the processing All, not MostRecent.",
            Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040, processing: U.Processings.All)], AlphaTwoSaid, RowsWords)));
        Assert.Contains(
            "has the processing ImportantMostRecent, not MostRecent.",
            Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040, processing: U.Processings.ImportantMostRecent)], AlphaTwoSaid, RowsWords)),
            StringComparison.Ordinal);

        // Both wrong: one problem each.
        var both = ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040, U.Activities.OperationStatus, U.Processings.All)], AlphaTwoSaid, RowsWords);
        Assert.Equal(2, both.Count);
        Assert.EndsWith("has the activity VisualCommit.OperationStatus, not VisualCommit.GraphRow.", both[0], StringComparison.Ordinal);
        Assert.EndsWith("has the processing All, not MostRecent.", both[1], StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_fails_an_N_from_another_sender_than_VisualCommitSpeech()
    {
        // The main window itself, a sender the prototype also measured (announce-main-run.txt), is not the speech window.
        var main = Said(U.AlphaTwo.Name, 1040) with { AutomationId = string.Empty, ControlType = "Window", ClassName = "MainWindow" };
        Assert.Equal(
            $"the search's Enter: one channel: the notification \"{U.AlphaTwo.Name}\" came from (no id) (Window, class MainWindow), not from VisualCommitSpeech (Text, class VisualCommitSpeech), the app's speech window.",
            Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [main], AlphaTwoSaid, RowsWords)));

        // Each of the three must be the speech window's.
        var sender = $"the search's Enter: one channel: the notification \"{U.AlphaTwo.Name}\" came from ";
        Assert.StartsWith(sender + "VisualCommitSpeech (Text, class Static), not from", Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040) with { ClassName = "Static" }], AlphaTwoSaid, RowsWords)), StringComparison.Ordinal);
        Assert.StartsWith(sender + "VisualCommitSpeech (Pane, class VisualCommitSpeech), not from", Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040) with { ControlType = "Pane" }], AlphaTwoSaid, RowsWords)), StringComparison.Ordinal);
        Assert.StartsWith(sender + "OperationStatus (Text, class VisualCommitSpeech), not from", Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Said(U.AlphaTwo.Name, 1040) with { AutomationId = "OperationStatus" }], AlphaTwoSaid, RowsWords)), StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_fails_an_N_beside_a_focus_event_onto_the_row_where_the_focus_must_stay()
    {
        // With the row's words: a second channel.
        var twice = Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Onto(U.AlphaTwo.Name, 1030), Said(U.AlphaTwo.Name, 1040)], AlphaTwoSaid, RowsWords));
        Assert.StartsWith($"the search's Enter: one channel: a second channel: besides the (N) with \"{U.AlphaTwo.Name}\", 1 event(s)", twice, StringComparison.Ordinal);

        // With words the step does not name: still a focus event onto the row, which a text that takes no focus never gives.
        var moved = Assert.Single(ColdHearing.OneChannelProblems("the search's Enter", [Onto("Some other words", 1030), Said(U.AlphaTwo.Name, 1040)], AlphaTwoSaid, []));
        Assert.StartsWith("the search's Enter: one channel: 1 focus event(s) onto GraphSelectedRow in a step whose text takes no focus: the focus must stay where it was", moved, StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_fails_an_N_followed_within_the_wait_by_a_focus_event_of_the_apps_and_takes_one_after_it()
    {
        // 4.9 s after: within U.EventWait, which a screen reader lets cut the notification.
        var cut = Assert.Single(ColdHearing.OneChannelProblems("the palette's opening", [Said(U.AlphaTwo.Name, 1040), FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 5940)], AlphaTwoSaid, RowsWords));
        Assert.Equal(
            $"the palette's opening: one channel: 1 focus event(s) from the app came within 5 s after the notification \"{U.AlphaTwo.Name}\", and a focus change lets a screen reader cut what it says: 4900 ms after it, focus event onto SearchBox (Edit, class TextBox) \"Search\", live setting Off, runtime id 42.4329208.4.21147935.",
            cut);

        // At exactly U.EventWait: still within. 1 ms past it: not.
        var cutStart = $"the palette's opening: one channel: 1 focus event(s) from the app came within 5 s after the notification \"{U.AlphaTwo.Name}\"";
        Assert.StartsWith(cutStart, Assert.Single(ColdHearing.OneChannelProblems("the palette's opening", [Said(U.AlphaTwo.Name, 1040), FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 6040)], AlphaTwoSaid, RowsWords)), StringComparison.Ordinal);
        Assert.Empty(ColdHearing.OneChannelProblems("the palette's opening", [Said(U.AlphaTwo.Name, 1040), FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 6041)], AlphaTwoSaid, RowsWords));

        // At the same moment: after it when read after it, before it when read before it.
        Assert.StartsWith(cutStart, Assert.Single(ColdHearing.OneChannelProblems("the palette's opening", [Said(U.AlphaTwo.Name, 1040), FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 1040)], AlphaTwoSaid, RowsWords)), StringComparison.Ordinal);
        Assert.Empty(ColdHearing.OneChannelProblems("the palette's opening", [FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 1040), Said(U.AlphaTwo.Name, 1040)], AlphaTwoSaid, RowsWords));

        // Another program's focus event is not the app's.
        Assert.Empty(ColdHearing.OneChannelProblems("the palette's opening", [Said(U.AlphaTwo.Name, 1040), FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 2000) with { FromApp = false, ProcessId = 804 }], AlphaTwoSaid, RowsWords));
    }

    [Fact]
    public void One_channel_fails_an_N_beside_a_live_regions_event_of_its_words()
    {
        // The notification prototype's warm control (announce-child-run.txt): (L) then (N), two channels.
        var problem = Assert.Single(ColdHearing.OneChannelProblems("control, Enter", [Live(U.AlphaTwo.Name, 1038), Said(U.AlphaTwo.Name, 1040)], AlphaTwoSaid, RowsWords));

        Assert.StartsWith($"control, Enter: one channel: a second channel: besides the (N) with \"{U.AlphaTwo.Name}\", 1 event(s)", problem, StringComparison.Ordinal);
        Assert.Contains("live region's event from GraphSelectedRow", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void One_channel_with_no_words_takes_no_counted_event_with_the_steps_words_and_no_live_region()
    {
        ColdExpectation nothing = new(null, ColdHeard.Focus);

        // PageDown on the last row: nothing.
        Assert.Empty(ColdHearing.OneChannelProblems("step 5, PageDown", [Structure(1040)], nothing, RowsWords));
        Assert.Empty(ColdHearing.ChannelEvents([Onto(U.MainWork.Name, 1040)], nothing));

        var spoken = Assert.Single(ColdHearing.OneChannelProblems("step 5, PageDown", [Onto(ColdHearing.InitialCommitWords, 1040)], nothing, RowsWords));
        Assert.StartsWith("step 5, PageDown: one channel: expected no event a screen reader speaks with the step's words; 1 came: focus event onto GraphSelectedRow", spoken, StringComparison.Ordinal);

        // With the backend no live region may come, of any words.
        var live = Assert.Single(ColdHearing.OneChannelProblems("the folder's click", [Live(U.FetchedAll, 1040, U.OperationStatusId)], nothing, RowsWords));
        Assert.StartsWith("the folder's click: one channel: 1 live region's event(s) from the app; with the app's backend", live, StringComparison.Ordinal);
    }

    [Fact]
    public void With_the_backend_no_live_regions_event_comes_from_the_app_whatever_its_words_or_setting()
    {
        ColdEvent[] events =
        [
            Onto(U.MainWork.Name, 1040),
            Live(U.FetchedAll, 1100, U.OperationStatusId),
            Live(U.FetchRunning, 1200, U.OperationStatusId, live: "Off"),
        ];

        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", events, MainWorkFocused, RowsWords));
        Assert.StartsWith("step 4, Down: one channel: 2 live region's event(s) from the app; with the app's backend every announced element's live setting is Off and no live region's event may come: live region's event from OperationStatus (Text, class TextBlock)", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Events_of_other_processes_are_never_counted_and_one_whose_process_could_not_be_read_fails_with_the_apps_ids_or_words()
    {
        // Another program's, with the step's words: never counted, no problem.
        ColdEvent[] others =
        [
            Onto(U.MainWork.Name, 1040),
            Said(U.MainWork.Name, 1050) with { FromApp = false, ProcessId = 804 },
            Live(U.MainWork.Name, 1060) with { FromApp = false, ProcessId = 804 },
            Onto(U.MainWork.Name, 1070) with { FromApp = false, ProcessId = 804 },
        ];
        Assert.Empty(ColdHearing.OneChannelProblems("step 4, Down", others, MainWorkFocused, RowsWords));

        // Whose process could not be read, onto GraphSelectedRow: a screen reader would hear it, and whose it is cannot be told.
        var unknownRow = Onto(U.MainWork.Name, 1070) with { FromApp = false, ProcessId = null };
        var problem = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040), unknownRow], MainWorkFocused, RowsWords));
        Assert.StartsWith(
            $"step 4, Down: one channel: 1 event(s) whose sender's process could not be read carry the app's ids or the step's words: a screen reader would hear them, and the listener cannot tell whose they are: focus event onto GraphSelectedRow (ListItem, class CommitGraphRow) \"{U.MainWork.Name}\"",
            problem,
            StringComparison.Ordinal);
        Assert.EndsWith("(process unreadable).", problem, StringComparison.Ordinal);

        // From the speech window's id, or with a step's words as a display string or a name: the same.
        var unknownSpeech = Said("Anything at all", 1080) with { FromApp = false, ProcessId = null };
        var unknownWords = Live(U.AlphaTwo.Name, 1090, "SomethingElse") with { FromApp = false, ProcessId = null };
        Assert.StartsWith(
            "step 4, Down: one channel: 2 event(s) whose sender's process could not be read",
            Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040), unknownSpeech, unknownWords], MainWorkFocused, RowsWords)),
            StringComparison.Ordinal);

        // With none of the app's ids and none of the step's words: not the app's to judge.
        var stranger = FocusOn("Edit", "Edit", "Edit", "Another program", 1100) with { FromApp = false, ProcessId = null };
        Assert.Empty(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040), stranger], MainWorkFocused, RowsWords));
        Assert.False(ColdHearing.Unattributable(stranger, new HashSet<string>(RowsWords, StringComparer.Ordinal)));
        Assert.True(ColdHearing.Unattributable(unknownRow, new HashSet<string>(StringComparer.Ordinal)));
    }

    [Fact]
    public void One_channel_fails_another_focus_event_onto_the_row_whatever_its_words_and_any_in_a_step_that_must_give_none()
    {
        // In an (F) step: a second focus event onto GraphSelectedRow with words the step does not name, or whose type did not read.
        var other = Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040, CursorA), Onto(string.Empty, 1060, CursorB)], MainWorkFocused, RowsWords));
        Assert.StartsWith(
            $"step 4, Down: one channel: an event too many: 1 focus event(s) onto GraphSelectedRow other than the expected (F) with \"{U.MainWork.Name}\", each of which a screen reader speaks: focus event onto GraphSelectedRow (ListItem, class CommitGraphRow) \"\"",
            other,
            StringComparison.Ordinal);
        Assert.StartsWith(
            "step 4, Down: one channel: an event too many: 1 focus event(s) onto GraphSelectedRow other than the expected (F)",
            Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040, CursorA), Onto(U.MainWork.Name, 1060, CursorB) with { ControlType = RealApp.NotReadable }], MainWorkFocused, RowsWords)),
            StringComparison.Ordinal);

        // In a step that must give nothing (PageDown on the last row): any focus event onto the row.
        Assert.StartsWith(
            "step 5, PageDown: one channel: 1 focus event(s) onto GraphSelectedRow in a step that must give none: a screen reader speaks each: focus event onto GraphSelectedRow",
            Assert.Single(ColdHearing.OneChannelProblems("step 5, PageDown", [Onto(RealApp.NotReadable, 1040)], new ColdExpectation(null, ColdHeard.None), RowsWords)),
            StringComparison.Ordinal);

        // A focus event onto another element is no business of this rule.
        Assert.Empty(ColdHearing.OneChannelProblems("step 9, Shift+F10", [FocusOn("MenuItem", "MenuItem", "MenuItem", U.StageAllItem, 1040)], new ColdExpectation(null, ColdHeard.None), RowsWords));
    }

    [Fact]
    public void One_channel_fails_an_F_of_another_class_than_the_rows_cursors()
    {
        Assert.Equal(
            $"step 4, Down: one channel: the focus event onto GraphSelectedRow \"{U.MainWork.Name}\" comes from class ListBoxItem, not CommitGraphRow, the row's cursor's.",
            Assert.Single(ColdHearing.OneChannelProblems("step 4, Down", [Onto(U.MainWork.Name, 1040) with { ClassName = "ListBoxItem" }], MainWorkFocused, RowsWords)));
        Assert.Equal(U.SelectedRowClass, FocusOntoRow.ClassName);
    }

    [Fact]
    public void A_notification_the_step_does_not_expect_fails_and_one_it_expects_or_names_elsewhere_does_not()
    {
        // The fetch's two texts, both expected: nothing.
        ColdEvent[] fetch = [Said(U.FetchRunning, 1040, U.Activities.OperationStatus), Said(U.FetchedAll, 2040, U.Activities.OperationStatus)];
        Assert.Empty(ColdHearing.UnexpectedNotificationProblems("the cold fetch", fetch, [U.FetchRunning, U.FetchedAll], []));

        // A third text of the status bar, a stage: one problem naming it.
        var stage = Said("Fetching from origin…", 1500, U.Activities.OperationStatus);
        Assert.Equal(
            "the cold fetch: one channel: 1 notification(s) from the app that the step does not expect, with none of its words: (N) \"Fetching from origin…\" from VisualCommitSpeech (Text, class VisualCommitSpeech), activity VisualCommit.OperationStatus, processing MostRecent.",
            Assert.Single(ColdHearing.UnexpectedNotificationProblems("the cold fetch", [.. fetch, stage], [U.FetchRunning, U.FetchedAll], [])));

        // In a move with the focus in the graph, any notification of the app's; one with a step's words is the one-channel rule's.
        Assert.Single(ColdHearing.UnexpectedNotificationProblems("step 4, Down", [Onto(U.MainWork.Name, 1040), Said("Ready", 1100, U.Activities.OperationStatus)], [], RowsWords));
        Assert.Empty(ColdHearing.UnexpectedNotificationProblems("step 4, Down", [Onto(U.MainWork.Name, 1040), Said(U.Stash.Name, 1100)], [], RowsWords));

        // Another program's, or one with no words, is not the app's text.
        Assert.Empty(ColdHearing.UnexpectedNotificationProblems("step 4, Down", [Said("Elsewhere", 1100) with { FromApp = false, ProcessId = 804 }, Said(string.Empty, 1200)], [], RowsWords));
    }

    // ---- After a fact's last step (Phase8aColdListener's end) ----

    [Fact]
    public void After_the_last_step_a_row_focus_a_notification_and_with_the_backend_a_live_region_from_the_app_are_judged()
    {
        var row = Onto(U.MainWork.Name, 1040);
        var oddRow = Onto(U.Stash.Name, 1060) with { ControlType = "Custom" };
        var said = Said("Ready", 1100, U.Activities.OperationStatus);
        var live = Live(U.FetchRunning, 1200, U.OperationStatusId);
        ColdEvent[] after =
        [
            Structure(1000),
            row,
            FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 1050),
            oddRow,
            said,
            Said(string.Empty, 1150),
            Said("Elsewhere", 1160) with { FromApp = false, ProcessId = 804 },
            Onto(U.AlphaOne.Name, 1170) with { FromApp = false, ProcessId = null },
            live,
        ];

        // With the backend: a focus event onto the row by its id (whatever its type as read), a notification with words, any
        // live region's event of the app's; not the record-only event, a focus elsewhere, a notification with no words,
        // another program's, or one whose process could not be read.
        Assert.Equal([row, oddRow, said, live], ColdHearing.HeardAfterTheLastStep(after, ColdRoute.Backend));

        // Without the backend a live region's event there is noted, not judged: other polite live regions of the app may speak.
        Assert.Equal([row, oddRow, said], ColdHearing.HeardAfterTheLastStep(after, ColdRoute.LiveRegions));
        Assert.Empty(ColdHearing.HeardAfterTheLastStep([Structure(1000), FocusOn(U.SearchBoxId, "Edit", "TextBox", "Search", 1050)], ColdRoute.Backend));
    }

    // ---- Windows' Open dialog in Cold_first_run's Choose ----

    [Fact]
    public void Windows_Open_dialogs_own_events_while_it_is_open_are_left_out_and_those_whose_runtime_id_was_not_read_counted_apart()
    {
        // The app's window by its handle in decimal after 42, as run.txt read it: GraphSelectedRow 42.4329208.… under 0x420EF8.
        var window = ColdHearing.WindowRuntimeId(0x420EF8);
        Assert.Equal("42.4329208", window);
        const string dialog = "42.1311762.4";

        var beforeTheSpan = Live("Open", 999, "DialogStatus") with { RuntimeId = dialog + ".7" };
        var atTheEnter = Live("Look in", 1000, "DialogStatus") with { RuntimeId = dialog + ".8" };
        var mainWindows = Live(U.FetchRunning, 1100, U.OperationStatusId) with { RuntimeId = window + ".4.111" };
        var windowItself = Said("Ready", 1150, U.Activities.OperationStatus) with { AutomationId = "MainWindow", RuntimeId = window };
        var speech = Said("Checking…", 1200, U.Activities.GitSetupError);
        var dialogs = Said("3 items", 1300) with { AutomationId = string.Empty, ClassName = "DirectUIHWND", RuntimeId = dialog + ".9" };
        var windowsDigitsNoDot = Live("Searching", 1400, "SearchBox") with { RuntimeId = window + "1.4.5" };
        var notReadable = Live("Gone", 1500, "DialogStatus") with { RuntimeId = RealApp.NotReadable };
        var noRuntimeId = Said("Gone too", 1600) with { AutomationId = string.Empty, RuntimeId = null };
        var noValue = Live("No value", 1650, "DialogStatus") with { RuntimeId = "null" };
        var dialogsFocus = FocusOn("FileNameControlHost", "ComboBox", "ComboBox", "File name:", 1700) with { RuntimeId = dialog + ".10" };
        var othersProcess = Said("Elsewhere", 1800) with { FromApp = false, ProcessId = 804, AutomationId = string.Empty, RuntimeId = "42.77.1" };
        var atTheReturn = Live("Done", 2000, "DialogStatus") with { RuntimeId = RealApp.NotReadable };
        var afterTheSpan = Live("Later", 2001, "DialogStatus") with { RuntimeId = RealApp.NotReadable };
        ColdEvent[] all =
        [
            beforeTheSpan, atTheEnter, mainWindows, windowItself, speech, dialogs, windowsDigitsNoDot, notReadable, noRuntimeId,
            noValue, dialogsFocus, othersProcess, atTheReturn, afterTheSpan,
        ];

        var split = ColdHearing.SplitTheDialog(all, Ms(1000), Ms(2000), window);

        // Kept, in order: outside the span; inside it the app's window's (the window itself or below it), the speech window's
        // by its id whatever its runtime id, a focus event, another program's.
        Assert.Equal([beforeTheSpan, mainWindows, windowItself, speech, dialogsFocus, othersProcess, afterTheSpan], split.Kept);

        // Left out by a runtime id that was read and is not the window's: the span's ends included, and the window's digits
        // with no dot after them are another element's.
        Assert.Equal([atTheEnter, dialogs, windowsDigitsNoDot], split.ByRuntimeId);

        // Left out, by the lead's ruling, and counted apart: a runtime id that could not be read, none, or no value.
        Assert.Equal([notReadable, noRuntimeId, noValue, atTheReturn], split.RuntimeIdNotRead);

        // Outside the span nothing is left out.
        var outside = ColdHearing.SplitTheDialog(all, Ms(3000), Ms(4000), window);
        Assert.Equal(all, outside.Kept);
        Assert.Empty(outside.ByRuntimeId);
        Assert.Empty(outside.RuntimeIdNotRead);
    }

    [Fact]
    public void An_expectation_the_route_cannot_have_throws()
    {
        static void Throws(ColdExpectation expected, ColdRoute route, string reason) =>
            Assert.StartsWith(reason, Assert.Throws<ArgumentException>(() => ColdHearing.OneChannelProblems("step", [], expected, [], route)).Message, StringComparison.Ordinal);

        Throws(FetchStartLive, ColdRoute.Backend, "with the app's backend no step may give a live region's event");
        Throws(AlphaTwoSaid, ColdRoute.LiveRegions, "without the backend the app raises no notification");
        Throws(new ColdExpectation(U.AlphaTwo.Name, ColdHeard.Notification), ColdRoute.Backend, "a notification's step names its activity and its processing");
        Throws(new ColdExpectation(U.AlphaTwo.Name, ColdHeard.Notification, U.Activities.GraphRow), ColdRoute.Backend, "a notification's step names its activity and its processing");
        Throws(new ColdExpectation(U.FetchRunning, ColdHeard.LiveRegion), ColdRoute.LiveRegions, "a live region's step names its sender's automation id");
        Throws(new ColdExpectation(string.Empty, ColdHeard.Focus), ColdRoute.Backend, "the words of a step that must give one channel are not empty");
        Throws(new ColdExpectation(U.MainWork.Name, ColdHeard.None), ColdRoute.Backend, "a step with words names the kind that carries them");
        Throws(new ColdExpectation(U.MainWork.Name, ColdHeard.Focus, ActivityId: U.Activities.GraphRow), ColdRoute.Backend, "only a notification has an activity and a processing");
        Throws(new ColdExpectation(U.MainWork.Name, ColdHeard.Focus, SenderId: U.SelectedRowId), ColdRoute.LiveRegions, "only a live region's step names its sender");
        Throws(AlphaTwoSaid with { Selected = false }, ColdRoute.Backend, "only a focus event onto the row is selected or not");
        Assert.Throws<ArgumentException>(() => ColdHearing.ChannelEvents([], FetchStartLive, ColdRoute.Backend));

        // No words: no channel, nothing to contradict.
        Assert.Empty(ColdHearing.OneChannelProblems("step", [], new ColdExpectation(null, ColdHeard.Focus), [], ColdRoute.Backend));
        Assert.Empty(ColdHearing.OneChannelProblems("step", [], new ColdExpectation(null, ColdHeard.Focus), [], ColdRoute.LiveRegions));
    }

    // ---- The one-channel rule without the backend: ColdRoute.LiveRegions (Fallback_live_regions; design 15.4.2) ----

    [Fact]
    public void Without_the_backend_one_live_regions_event_from_its_sender_with_the_words_Polite_holds()
    {
        ColdEvent[] events =
        [
            Live(U.FetchRunning, 1040, U.OperationStatusId) with { Kind = ColdEventKind.Property, Detail = $"Name = \"{U.FetchRunning}\"" },
            Live(U.FetchRunning, 1041, U.OperationStatusId),
        ];

        Assert.Empty(ColdHearing.OneChannelProblems("the fetch's start", events, FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions));
        Assert.Same(events[1], Assert.Single(ColdHearing.ChannelEvents(events, FetchStartLive, ColdRoute.LiveRegions)));
    }

    [Fact]
    public void Without_the_backend_a_live_regions_event_from_another_element_fails()
    {
        Assert.Equal(
            $"the fetch's start: one channel without the backend: the live region's event \"{U.FetchRunning}\" came from StatusBar (Text, class TextBlock), not from OperationStatus.",
            Assert.Single(ColdHearing.OneChannelProblems("the fetch's start", [Live(U.FetchRunning, 1040, "StatusBar")], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions)));
    }

    [Fact]
    public void Without_the_backend_a_live_regions_event_whose_live_setting_is_Off_fails()
    {
        Assert.Equal(
            $"the fetch's start: one channel without the backend: the live region's event \"{U.FetchRunning}\" from OperationStatus has its live setting Off, not Polite: a screen reader speaks no live region whose setting is not Polite or Assertive, and the app's are Polite.",
            Assert.Single(ColdHearing.OneChannelProblems("the fetch's start", [Live(U.FetchRunning, 1040, U.OperationStatusId, live: "Off")], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions)));
    }

    [Fact]
    public void Without_the_backend_two_live_regions_events_with_the_words_fail()
    {
        Assert.StartsWith(
            "the fetch's start: one channel: an event too many: expected exactly one live region's event from OperationStatus named \"Fetching from all remotes…\", its live setting Polite; 2 came:",
            Assert.Single(ColdHearing.OneChannelProblems("the fetch's start", [Live(U.FetchRunning, 1040, U.OperationStatusId), Live(U.FetchRunning, 1300, U.OperationStatusId)], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions)),
            StringComparison.Ordinal);
    }

    [Fact]
    public void Without_the_backend_a_notification_from_the_app_of_any_words_fails()
    {
        var other = Assert.Single(ColdHearing.OneChannelProblems("the fetch's start", [Live(U.FetchRunning, 1040, U.OperationStatusId), Said("Anything at all", 1100, U.Activities.OperationStatus)], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions));
        Assert.StartsWith("the fetch's start: one channel without the backend: 1 notification(s) from the app; with VISUALCOMMIT_SPEECH=off the app has no backend and raises none: (N) \"Anything at all\" from VisualCommitSpeech", other, StringComparison.Ordinal);

        var same = Assert.Single(ColdHearing.OneChannelProblems("the fetch's start", [Live(U.FetchRunning, 1040, U.OperationStatusId), Said(U.FetchRunning, 1100, U.Activities.OperationStatus)], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions));
        Assert.StartsWith($"the fetch's start: one channel: a second channel: besides the (L) with \"{U.FetchRunning}\", 1 event(s)", same, StringComparison.Ordinal);

        // Even with no live region at all: the missing (L) and the (N) are two problems.
        var two = ColdHearing.OneChannelProblems("the fetch's start", [Said("Anything at all", 1100, U.Activities.OperationStatus)], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions);
        Assert.Equal(2, two.Count);
        Assert.StartsWith("the fetch's start: one channel: an event missing: expected exactly one live region's event from OperationStatus", two[0], StringComparison.Ordinal);
        Assert.StartsWith("the fetch's start: one channel without the backend: 1 notification(s) from the app;", two[1], StringComparison.Ordinal);
    }

    [Fact]
    public void Without_the_backend_a_live_regions_event_whose_live_setting_is_Assertive_fails_as_not_Polite()
    {
        Assert.Equal(
            $"the fetch's start: one channel without the backend: the live region's event \"{U.FetchRunning}\" from OperationStatus has its live setting Assertive, not Polite: a screen reader speaks no live region whose setting is not Polite or Assertive, and the app's are Polite.",
            Assert.Single(ColdHearing.OneChannelProblems("the fetch's start", [Live(U.FetchRunning, 1040, U.OperationStatusId, live: "Assertive")], FetchStartLive, [U.FetchedAll], ColdRoute.LiveRegions)));
    }

    [Fact]
    public void Without_the_backend_an_F_is_Polite_and_alone()
    {
        ColdExpectation addCore = new(ColdHearing.AddCoreWords, ColdHeard.Focus);

        Assert.Empty(ColdHearing.OneChannelProblems("Down in the graph", [Onto(ColdHearing.AddCoreWords, 1040, live: "Polite")], addCore, RowsWords, ColdRoute.LiveRegions));

        Assert.Equal(
            $"Down in the graph: one channel: the focus event onto GraphSelectedRow \"{ColdHearing.AddCoreWords}\" has its live setting Off, not Polite: without the backend (VISUALCOMMIT_SPEECH=off) the row's live region speaks, Polite, as on macOS and Linux.",
            Assert.Single(ColdHearing.OneChannelProblems("Down in the graph", [Onto(ColdHearing.AddCoreWords, 1040)], addCore, RowsWords, ColdRoute.LiveRegions)));

        // A move with the focus in the graph is a focus change alone, on every platform: an (L) of its words beside it fails.
        Assert.StartsWith(
            $"Down in the graph: one channel: a second channel: besides the (F) with \"{ColdHearing.AddCoreWords}\"",
            Assert.Single(ColdHearing.OneChannelProblems("Down in the graph", [Onto(ColdHearing.AddCoreWords, 1040, live: "Polite"), Live(ColdHearing.AddCoreWords, 1041)], addCore, RowsWords, ColdRoute.LiveRegions)),
            StringComparison.Ordinal);
    }

    // ---- The turns rule (D474 (1), D477) ----

    [Fact]
    public void The_turns_rule_takes_Fs_by_turns()
    {
        ColdEvent[] events =
        [
            Onto(U.WorkingRow.Name, 100, CursorA, selected: false),
            Structure(120),
            Onto(U.WorkingRow.Name, 200, CursorB),
            Onto(U.Stash.Name, 300, CursorA),
            Onto(U.ConflictingChange.Name, 400, CursorB),
        ];

        Assert.Empty(ColdHearing.TurnsProblems("Cold_rows", events));
        Assert.Empty(ColdHearing.TurnsProblems("Cold_rows", []));
    }

    [Fact]
    public void The_turns_rule_fails_two_Fs_from_one_runtime_id_with_no_focus_event_between()
    {
        ColdEvent[] events = [Onto(U.Stash.Name, 100, CursorA), Structure(150), Onto(U.ConflictingChange.Name, 200, CursorA)];

        Assert.Equal(
            $"Cold_rows: turns: the focus event onto GraphSelectedRow \"{U.ConflictingChange.Name}\" came from the same runtime id {CursorA} as the focus event onto it before, \"{U.Stash.Name}\" (100 ms earlier), with no other focus event between: the focus did not move to the other cursor, and a screen reader may not speak a focus change onto the element it is on.",
            Assert.Single(ColdHearing.TurnsProblems("Cold_rows", events)));

        // Each such (F) is one problem.
        Assert.Equal(2, ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 100, CursorA), Onto(U.Stash.Name, 200, CursorA), Onto(U.Stash.Name, 300, CursorA)]).Count);
    }

    [Fact]
    public void The_turns_rule_starts_again_after_any_other_focus_event()
    {
        // Onto GraphRows (the graph with no row), onto the menu's first item (step 9), from another process (D477: "no
        // other focus event"): each starts the turns again.
        Assert.Empty(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 100, CursorA), FocusOn(U.GraphRowsId, "List", "CommitGraphControl", U.GraphName, 150), Onto(U.Stash.Name, 200, CursorA)]));
        Assert.Empty(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.WorkingRow.Name, 100, CursorA), FocusOn("MenuItem", "MenuItem", "MenuItem", "Stage all", 150), Onto(U.WorkingRow.Name, 200, CursorA)]));
        Assert.Empty(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 100, CursorA), FocusOn("Edit", "Edit", "Edit", "Another program", 150) with { FromApp = false, ProcessId = 804 }, Onto(U.Stash.Name, 200, CursorA)]));

        // A live region's event or a notification is no focus event.
        Assert.StartsWith(
            $"Cold_rows: turns: the focus event onto GraphSelectedRow \"{U.Stash.Name}\" came from the same runtime id {CursorA}",
            Assert.Single(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 100, CursorA), Said(U.Stash.Name, 150), Live(U.Stash.Name, 160), Onto(U.Stash.Name, 200, CursorA)])),
            StringComparison.Ordinal);
    }

    [Fact]
    public void The_turns_rule_fails_an_F_whose_runtime_id_could_not_be_read()
    {
        Assert.Equal(
            $"Cold_rows: turns: the focus event onto GraphSelectedRow \"{U.Stash.Name}\" has no runtime id that could be read ((not readable)), so whether it came from the other cursor cannot be told.",
            Assert.Single(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.WorkingRow.Name, 100, CursorA), Onto(U.Stash.Name, 200, RealApp.NotReadable)])));
        Assert.Contains("could be read (null), so", Assert.Single(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 200) with { RuntimeId = null }])), StringComparison.Ordinal);
    }

    [Fact]
    public void The_turns_rule_fails_a_focus_event_onto_the_row_whose_type_did_not_read_and_takes_its_turn()
    {
        var untyped = Onto(U.ConflictingChange.Name, 200, CursorB) with { ControlType = RealApp.NotReadable };

        // Its own problem; by turns with the (F)s around it, nothing more.
        Assert.Equal(
            $"Cold_rows: turns: a focus event onto GraphSelectedRow \"{U.ConflictingChange.Name}\" whose control type reads (not readable), not ListItem: whether a screen reader hears it as the row cannot be told.",
            Assert.Single(ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 100, CursorA), untyped, Onto(U.FastForwardMe.Name, 300, CursorA)])));

        // It does not start the turns again: the (F) after it from its own runtime id breaks them.
        var both = ColdHearing.TurnsProblems("Cold_rows", [Onto(U.Stash.Name, 100, CursorA), untyped, Onto(U.FastForwardMe.Name, 300, CursorB)]);
        Assert.Equal(2, both.Count);
        Assert.StartsWith("Cold_rows: turns: a focus event onto GraphSelectedRow", both[0], StringComparison.Ordinal);
        Assert.StartsWith($"Cold_rows: turns: the focus event onto GraphSelectedRow \"{U.FastForwardMe.Name}\" came from the same runtime id {CursorB}", both[1], StringComparison.Ordinal);
    }

    // ---- Keys pressed in one input (R3, D478; design 15.4.4 fact 1) ----

    [Fact]
    public void Two_keys_in_one_input_give_exactly_two_Fs_in_order()
    {
        string[] two = [U.Stash.Name, U.ConflictingChange.Name];

        Assert.Empty(ColdHearing.KeysInOneInputProblems("two Downs", [Onto(U.Stash.Name, 100, CursorA), Structure(110), Onto(U.ConflictingChange.Name, 140, CursorB)], two, everyRow: true));

        // The two keys made one move: the stash's row was never heard.
        Assert.Equal(
            $"two Downs: keys in one input: expected exactly 2 focus events onto GraphSelectedRow, one for each row a key landed on (\"{U.Stash.Name}\" | \"{U.ConflictingChange.Name}\"), each before the next key is handled; 1 came: \"{U.ConflictingChange.Name}\".",
            Assert.Single(ColdHearing.KeysInOneInputProblems("two Downs", [Onto(U.ConflictingChange.Name, 140, CursorB)], two, everyRow: true)));

        // Out of order, each name read before the next focus event came: not in the rows' order, and the last is not the
        // row the selection rests on.
        var reversed = ColdHearing.KeysInOneInputProblems("two Downs", [Onto(U.ConflictingChange.Name, 100, CursorA), Onto(U.Stash.Name, 140, CursorB)], two, everyRow: true);
        Assert.Equal(2, reversed.Count);
        Assert.Equal(
            $"two Downs: keys in one input: the focus events whose names were read before the next one came carried \"{U.ConflictingChange.Name}\" | \"{U.Stash.Name}\", not in the rows' order with none twice (\"{U.Stash.Name}\" | \"{U.ConflictingChange.Name}\").",
            reversed[0]);
        Assert.StartsWith($"two Downs: keys in one input: the last focus event onto GraphSelectedRow carried \"{U.Stash.Name}\", not \"{U.ConflictingChange.Name}\"", reversed[1], StringComparison.Ordinal);

        // The first focus event's name and IsSelected read after the second came (the app had handled the second key): the
        // later row's words, not selected, as the cursor answered then. Its words and its IsSelected are not judged; its
        // count, its turn and its live setting are.
        var late = Onto(U.ConflictingChange.Name, 100, CursorA, selected: false) with { NameReadAt = Ms(150), ReadAt = Ms(160) };
        Assert.Empty(ColdHearing.KeysInOneInputProblems("two Downs", [late, Onto(U.ConflictingChange.Name, 140, CursorB)], two, everyRow: true));
        Assert.StartsWith(
            "two Downs: keys in one input: 1 focus event(s) onto a row the keys selected had a live setting other than Off:",
            Assert.Single(ColdHearing.KeysInOneInputProblems("two Downs", [late with { LiveSetting = "Polite" }, Onto(U.ConflictingChange.Name, 140, CursorB)], two, everyRow: true)),
            StringComparison.Ordinal);

        // The same words with the name read before the second came: the rows' order is broken, and that is judged.
        var early = late with { NameReadAt = Ms(120) };
        Assert.StartsWith(
            $"two Downs: keys in one input: the focus events whose names were read before the next one came carried \"{U.ConflictingChange.Name}\" | \"{U.ConflictingChange.Name}\", not in the rows' order with none twice",
            Assert.Single(ColdHearing.KeysInOneInputProblems("two Downs", [early, Onto(U.ConflictingChange.Name, 140, CursorB)], two, everyRow: true)),
            StringComparison.Ordinal);

        // The last focus event, whose cursor stays the active one, must read selected.
        Assert.Equal(
            $"two Downs: keys in one input: the last focus event onto GraphSelectedRow \"{U.ConflictingChange.Name}\" reads IsSelected false, not true: the row the selection rests on must be heard as selected.",
            Assert.Single(ColdHearing.KeysInOneInputProblems("two Downs", [Onto(U.Stash.Name, 100, CursorA), Onto(U.ConflictingChange.Name, 140, CursorB, selected: false)], two, everyRow: true)));

        // A notification beside them: each row is heard by its focus event alone.
        Assert.StartsWith(
            "two Downs: keys in one input: 1 notification(s) or live region's event(s) from the app",
            Assert.Single(ColdHearing.KeysInOneInputProblems("two Downs", [Onto(U.Stash.Name, 100, CursorA), Onto(U.ConflictingChange.Name, 140, CursorB), Said(U.ConflictingChange.Name, 150)], two, everyRow: true)),
            StringComparison.Ordinal);
    }

    [Fact]
    public void Five_keys_in_one_input_give_Fs_in_row_order_none_twice_the_last_on_the_row_the_selection_rests_on()
    {
        string[] five = [U.FastForwardMe.Name, U.MainWork.Name, U.AlphaTwo.Name, U.AlphaOne.Name, ColdHearing.AddCoreWords];

        Assert.Empty(ColdHearing.KeysInOneInputProblems("five Downs", [.. five.Select((row, index) => Onto(row, 100 + (40 * index), index % 2 == 0 ? CursorA : CursorB))], five, everyRow: false));

        // Their count is recorded, not judged: three of the five, in order, ending on Add core, hold.
        Assert.Empty(ColdHearing.KeysInOneInputProblems("five Downs", [Onto(five[0], 100, CursorA), Onto(five[2], 140, CursorB), Onto(five[4], 180, CursorA)], five, everyRow: false));

        Assert.Equal(
            $"five Downs: keys in one input: the last focus event onto GraphSelectedRow carried \"{U.AlphaTwo.Name}\", not \"{ColdHearing.AddCoreWords}\", the row the selection rests on.",
            Assert.Single(ColdHearing.KeysInOneInputProblems("five Downs", [Onto(five[0], 100, CursorA), Onto(five[1], 140, CursorB), Onto(five[2], 180, CursorA)], five, everyRow: false)));
        Assert.StartsWith(
            $"five Downs: keys in one input: the focus events whose names were read before the next one came carried \"{five[0]}\" | \"{five[1]}\" | \"{five[1]}\" | \"{five[4]}\", not in the rows' order with none twice",
            Assert.Single(ColdHearing.KeysInOneInputProblems("five Downs", [Onto(five[0], 100, CursorA), Onto(five[1], 140, CursorB), Onto(five[1], 160, CursorA), Onto(five[4], 180, CursorB)], five, everyRow: false)),
            StringComparison.Ordinal);
        Assert.Equal(
            $"five Downs: keys in one input: no focus event onto GraphSelectedRow came; the last must carry \"{ColdHearing.AddCoreWords}\", the row the selection rests on.",
            Assert.Single(ColdHearing.KeysInOneInputProblems("five Downs", [Structure(100)], five, everyRow: false)));

        // An earlier focus event read not selected is not judged so (its cursor may have given the focus away by its read);
        // the last one is.
        Assert.Empty(ColdHearing.KeysInOneInputProblems("five Downs", [Onto(five[3], 100, CursorA, selected: false), Onto(five[4], 140, CursorB)], five, everyRow: false));
        Assert.StartsWith(
            $"five Downs: keys in one input: the last focus event onto GraphSelectedRow \"{ColdHearing.AddCoreWords}\" reads IsSelected false, not true",
            Assert.Single(ColdHearing.KeysInOneInputProblems("five Downs", [Onto(five[3], 100, CursorA), Onto(five[4], 140, CursorB, selected: false)], five, everyRow: false)),
            StringComparison.Ordinal);

        // The first focus event's name read after its cursor was the active one again (the third key): a later row's
        // words, not judged; the others, read in time, in order.
        Assert.Empty(ColdHearing.KeysInOneInputProblems(
            "five Downs",
            [Onto(five[2], 100, CursorA) with { NameReadAt = Ms(190) }, Onto(five[1], 140, CursorB), Onto(five[2], 180, CursorA), Onto(five[3], 220, CursorB), Onto(five[4], 260, CursorA)],
            five,
            everyRow: false));

        // A name read late is still a row the keys pass, or a problem; and a broken order among those read in time says
        // how many were not judged by their words.
        var lateAndBroken = ColdHearing.KeysInOneInputProblems(
            "five Downs",
            [Onto(five[4], 100, CursorA) with { NameReadAt = Ms(150) }, Onto(five[2], 140, CursorB), Onto(five[1], 180, CursorA), Onto(five[4], 220, CursorB)],
            five,
            everyRow: false);
        Assert.Equal(
            $"five Downs: keys in one input: the focus events whose names were read before the next one came carried \"{five[2]}\" | \"{five[1]}\" | \"{five[4]}\", not in the rows' order with none twice (\"{five[0]}\" | \"{five[1]}\" | \"{five[2]}\" | \"{five[3]}\" | \"{five[4]}\"); 1 more, whose names were read after the next focus event came, are not judged by their words.",
            Assert.Single(lateAndBroken));
        Assert.StartsWith(
            "five Downs: keys in one input: 1 focus event(s) onto GraphSelectedRow carried no row the keys pass",
            Assert.Single(ColdHearing.KeysInOneInputProblems("five Downs", [Onto(ColdHearing.InitialCommitWords, 100, CursorA), Onto(five[4], 140, CursorB)], five, everyRow: false)),
            StringComparison.Ordinal);
    }

    [Fact]
    public void A_name_is_told_when_it_was_read_before_the_next_focus_event_came_and_the_last_always()
    {
        var first = Onto(U.Stash.Name, 100, CursorA);
        var second = Onto(U.ConflictingChange.Name, 140, CursorB);

        // Read before the next came (by NameReadAt, or by ReadAt where it was not recorded): told.
        Assert.Equal([true, true], ColdHearing.NameReadBeforeTheNext([first with { NameReadAt = Ms(120) }, second]));
        Assert.Equal([true, true], ColdHearing.NameReadBeforeTheNext([first, second]));

        // Read when the next came, or after: not told. The last is always told.
        Assert.Equal([false, true], ColdHearing.NameReadBeforeTheNext([first with { NameReadAt = Ms(140) }, second]));
        Assert.Equal([false, true], ColdHearing.NameReadBeforeTheNext([first with { NameReadAt = Ms(141), ReadAt = Ms(110) }, second]));
        Assert.Equal([true], ColdHearing.NameReadBeforeTheNext([first with { NameReadAt = Ms(900) }]));
        Assert.Empty(ColdHearing.NameReadBeforeTheNext([]));
    }

    // ---- The log rule (D475, D477; design 15.1.8) ----

    [Fact]
    public void The_speechs_log_lines_are_its_entries_with_their_exceptions_lines()
    {
        var lines = LogLines();

        Assert.Equal([lines[0], lines[1], lines[3], lines[4], lines[5]], ColdHearing.SpeechLines(lines));
        Assert.Equal(["speech: the window is in front; 2 held raised."], ColdHearing.SpeechLines(["speech: the window is in front; 2 held raised."]));
        Assert.Empty(ColdHearing.SpeechLines([]));
    }

    [Fact]
    public void The_log_rule_finds_an_expected_word_in_the_speechs_lines_alone()
    {
        var lines = LogLines();

        // In an exception's line under a speech entry: found. In another entry ("ops: Fetch: …"): not the speech's.
        Assert.Equal([lines[4]], ColdHearing.WordsInLog(lines, [U.FetchedAll, U.PaletteWords("Pull", "Ctrl+Shift+L"), string.Empty, U.WorkingRow.Name]));
        Assert.Empty(ColdHearing.WordsInLog(lines, [U.AlphaTwo.Name, U.FetchRunning]));

        // The message alone, not the line's time: a row's date never meets the time of an entry.
        Assert.Empty(ColdHearing.WordsInLog(lines, ["2026-11-30 12:00"]));

        // Compared exactly, as written.
        Assert.Empty(ColdHearing.WordsInLog(lines, ["pull, ctrl+shift+l"]));
        Assert.Equal([lines[1]], ColdHearing.WordsInLog(lines, ["98 characters"]));
    }

    // ---- The app's speech lines (design 15.8.2's table, "The log", as D490 left it) ----
    // Every line below is built by hand from design 15.8.2's table, character for character, behind the start FileAppLog
    // gives an entry (yyyy-MM-dd HH:mm:ss.fff zzz [LVL] ). The first-run screen's title is 22 characters and its body 145
    // (Phase8aExpectations.F's MissingTitle and MissingBodyWindows).

    /// <summary>
    /// The reading every rule on the app's speech lines rests on (design 15.8.2's table, "The log", as D490 left it): each
    /// line of the table that stays, the speech window's "is destroyed" line as SpeechWindow writes it, and a failure of the
    /// speech front, read by its fixed words with what its placeholders held, a line with no entry's start among them, and the
    /// withdrawal with and without the tries it counted before D490; and a line that differs from the table by one character,
    /// letters that are none of O, P, V and H, the lines of the start texts' tries, drop, delivery, guard and bound that D490
    /// retired, the front's Warning with another prefix, and another entry, read as none.
    /// </summary>
    [Fact]
    public void The_apps_speech_lines_are_read_by_their_fixed_words_and_no_other_line_is()
    {
        const string activity = "VisualCommit.GitSetup";
        var at = Stamp(46, 2, 801);
        string Entry(string message, string level = "DBG") => $"2026-11-30 21:46:02.801 -07:00 [{level}] {message}";

        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.RaisedConsulted, at, activity, 22, "All", "OOHOOO"),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.RaisedNotConsulted, at, "VisualCommit.OperationStatus", 30, "MostRecent", "no call"),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.OperationStatus: raised, 30 characters, MostRecent, hr=0x00000000, not consulted (no call).")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.RaisedConsulted, at, "VisualCommit.GitSetupError", 60, "MostRecent", "OOOOOOOOOOOOOOOO+2"),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetupError: raised, 60 characters, MostRecent, hr=0x00000000, consulted (OOOOOOOOOOOOOOOO+2).")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Withdrawn, at, activity, 145),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: withdrawn, 145 characters.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Withdrawn, at, activity, 145),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: withdrawn, 145 characters, 0 tries.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Held, at, activity, 22),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: held until the window is in front, 22 characters.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.NotRaised, at, activity),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: not raised, the window is not in front.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.FrontRaised, null, Count: 2),
            ColdHearing.ReadSpeechLine("speech: the window is in front; 2 held raised."));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.AskedFor, at, Count: 8),
            ColdHearing.ReadSpeechLine(Entry("speech: the speech window 0x2A0C14 is asked for its provider (8).")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Destroyed, at, Count: 0),
            ColdHearing.ReadSpeechLine(Entry("speech: the speech window 0x2A0C14 is destroyed; 0 WM_GETOBJECT answered; disconnect hr=0x00000000.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.FrontFailure, at, Detail: "speech: the speech front's window hook failed (COMException); logged once."),
            ColdHearing.ReadSpeechLine(Entry("speech: the speech front's window hook failed (COMException); logged once.", "WRN")));

        string[] none =
        [
            Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)"),
            Entry("speech: VisualCommit.GitSetup: raised, 98 characters, MostRecent, hr=0x00000000."),
            Entry("speech: a client listens."),
            Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOXO)."),
            Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x8004020a, not consulted (no call)."),
            Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHO) at try 3, 312 ms after the wait began."),
            Entry("speech: VisualCommit.GitSetup: not consulted at try 1, 145 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front."),
            Entry("speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 10032 ms in front, 68 tries."),
            Entry("speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, 2 kept dropped.", "WRN"),
            Entry("speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO); said again."),
            Entry("speech: the speech window was not contacted after 20 consulted raises; a start text ends at its consulted raise from now on.", "WRN"),
            Entry("speech: VisualCommit.GitSetup: withdrawn, 145 characters, tries."),
            Entry("automation: the speech front's window hook failed (COMException); logged once.", "WRN"),
            Entry("ops: Fetch: Succeeded after 1007 ms: Fetched from all remotes", "INF"),
            "System.Runtime.InteropServices.COMException (0x80040201): speech: raised",
        ];
        Assert.All(none, line => Assert.Null(ColdHearing.ReadSpeechLine(line)));
    }

    /// <summary>
    /// Since when the window may have been in front, in the note of its first read in front against the app's start focus
    /// line (the front's review, F1; the proof round's M3; <see cref="ColdHearing.InFrontSince"/>): with try3's registering-01
    /// reads (the reads at the first sight, after the topmost call and just before the click's down found it not in front,
    /// the read +50 ms after the click's end found it in front), since the read just before the click's down, never since
    /// its first sight; with rows-then-first-run-01's (the read at the first sight found it in front), since its first sight;
    /// with a read in front after the topmost call alone, since the read at the first sight.
    /// </summary>
    [Fact]
    public void InFrontSince_names_the_last_read_that_found_the_window_not_in_front()
    {
        const string openWith = "hwnd=0xC30F44 root=0xC30F44 class \"Open With\" of OpenWith (9020), another program's window";
        const string theApp = "hwnd=0x9612C8 root=0x9612C8 class \"Avalonia-61bc9af6-9912-4935-b510-e40605b81017\" of VisualCommit (24088), the app's main window";
        ColdFrontRead[] byTheClick =
        [
            new("at the window first seen", 7.2, false, openWith),
            new("after the window was made topmost", 45.1, false, openWith),
            new("just before the click's down", 61.9, false, openWith),
            new("+50 ms after the click's end", 139.4, true, theApp),
            new("+200 ms after the click's end", 295.5, true, theApp),
        ];
        Assert.Equal(
            "(it may have been in front since the read just before the click's down, made 61.9 ms after the window was first seen, the last that found it not in front)",
            ColdHearing.InFrontSince(byTheClick, byTheClick[3]));

        ColdFrontRead[] byItself =
        [
            new("at the window first seen", 3.4, true, theApp),
            new("after the window was made topmost", 97.4, true, theApp),
        ];
        Assert.Equal("(it may have been in front since its first sight)", ColdHearing.InFrontSince(byItself, byItself[0]));

        ColdFrontRead[] afterTheTopmostCall =
        [
            new("at the window first seen", 19.8, false, openWith),
            new("after the window was made topmost", 74.2, true, theApp),
        ];
        Assert.Equal(
            "(it may have been in front since the read at the window first seen, made 19.8 ms after the window was first seen, the last that found it not in front)",
            ColdHearing.InFrontSince(afterTheTopmostCall, afterTheTopmostCall[1]));
    }

    // ---- The start kept behind (Cold_first_run_behind; the lead's ruling R2 of D487, as D490 and D492 amend it) ----

    /// <summary>
    /// The start's condition before the click (<see cref="ColdHearing.BehindConditionProblems"/>): met when no read of the
    /// foreground after the window's first sight found the app's window in front, the looks of the start's wait for the app's
    /// wait's line and past it (D492) and the read just before the click among them; each read that found it in front is one
    /// problem that begins "the start's condition was not met: " and says what was read, and so is the want of any read. What
    /// the app did meanwhile is judged apart (<see cref="ColdHearing.BeforeTheClickProblems"/>).
    /// </summary>
    [Fact]
    public void BehindConditionProblems_reads_the_foreground_before_the_click()
    {
        const string chrome = "hwnd=0x509AA root=0x509AA class \"Chrome_WidgetWin_1\" of chrome (15832), another program's window";
        const string theApp = "hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window";
        ColdFrontRead[] behind =
        [
            new("at the window first seen", 0.2, false, chrome),
            new("+100 ms after the window first seen", 107.0, false, chrome),
            new("+500 ms after the window first seen", 514.1, false, chrome),
            new("+1,000 ms after the window first seen", 1013.6, false, chrome),
            new("+3,000 ms after the window first seen", 3002.5, false, chrome),
            new("just before the click", 4120.3, false, chrome),
        ];
        Assert.Empty(ColdHearing.BehindConditionProblems(behind));

        ColdFrontRead[] inFront = [.. behind[..3], behind[3] with { InFront = true, Foreground = theApp }, .. behind[4..]];
        var problem = Assert.Single(ColdHearing.BehindConditionProblems(inFront));
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read +1,000 ms after the window first seen (1013.6 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            problem);
        Assert.StartsWith(ColdHearing.BehindConditionNotMet, problem, StringComparison.Ordinal);

        // The last read, just before the click, found in front: named.
        ColdFrontRead[] lastInFront = [.. behind[..^1], behind[^1] with { InFront = true, Foreground = theApp }];
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read just before the click (4120.3 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            Assert.Single(ColdHearing.BehindConditionProblems(lastInFront)));

        // The start waited for the app's wait's line and a second past it (D492; the lead's ruling on F4): the reads of its
        // looks are judged as any read.
        ColdFrontRead[] waited =
        [
            .. behind[..5],
            new("+3,100 ms after the window first seen (a look of the wait for the app's wait's line)", 3101.7, false, chrome),
            new("+3,200 ms after the window first seen (a look of the wait for the app's wait's line)", 3201.2, false, chrome),
            new("+3,300 ms after the window first seen (a look past the wait's line)", 3300.4, false, chrome),
            behind[5],
        ];
        Assert.Empty(ColdHearing.BehindConditionProblems(waited));
        ColdFrontRead[] waitedInFront = [.. waited[..6], waited[6] with { InFront = true, Foreground = theApp }, .. waited[7..]];
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read +3,200 ms after the window first seen (a look of the wait for the app's wait's line) (3201.2 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            Assert.Single(ColdHearing.BehindConditionProblems(waitedInFront)));
        ColdFrontRead[] pastInFront = [.. waited[..7], waited[7] with { InFront = true, Foreground = theApp }, waited[8]];
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read +3,300 ms after the window first seen (a look past the wait's line) (3300.4 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            Assert.Single(ColdHearing.BehindConditionProblems(pastInFront)));

        Assert.Equal(
            "the start's condition was not met: no read of the foreground was made after the app's window was first seen.",
            Assert.Single(ColdHearing.BehindConditionProblems([])));
    }

    /// <summary>
    /// <c>Cold_first_run_behind</c>'s verdict (<see cref="ColdVerdictKind.ColdWithoutControl"/>): its steps called cold, no
    /// control of its own, the reason given; a held part gives no verdict to write, and a failed one says that no control
    /// vouches for anything, as the fallback's does, without calling its steps warm.
    /// </summary>
    [Fact]
    public void The_verdict_of_a_cold_fact_with_no_control_calls_its_steps_cold_and_vouches_for_nothing()
    {
        const string why = "the click that brings a window started behind to the front happens once per start, and a control would run after a client had reached the app.";
        Assert.Equal(string.Empty, ColdHearing.Verdict("the start kept behind", [], [], why, kind: ColdVerdictKind.ColdWithoutControl));
        var failed = ColdHearing.Verdict("the start kept behind", ["at the click: the start focus: UI Automation's focused element was not read …"], [], why, kind: ColdVerdictKind.ColdWithoutControl);
        Assert.Equal(
            "COLD PART (the start kept behind): FAILED, 1 problem(s); a screen reader that never reads below what it is handed does not hear it there on exactly one channel:\n"
            + "  - at the click: the start focus: UI Automation's focused element was not read …\n"
            + "CONTROL: none: " + why,
            failed);
        Assert.DoesNotContain("not cold by design", failed, StringComparison.Ordinal);
        Assert.DoesNotContain("NOT RUN", failed, StringComparison.Ordinal);
    }

    /// <summary>A made-up line of a start kept behind, as FileAppLog writes an entry: 2026-12-01 03:19:<paramref name="secondAndMillisecond"/> at -07:00.</summary>
    private static string Behind(string secondAndMillisecond, string message, string level = "DBG") =>
        $"2026-12-01 03:19:{secondAndMillisecond} -07:00 [{level}] {message}";

    // ---- The speech front's failures (D487, design 15.9; "speech: " since D488) ----

    /// <summary>
    /// The speech front's five failure Warnings (D487, design 15.9), "speech: " since D488, each read by its words with an
    /// exception's type in its brackets and its exception's lines after it, and the first also in its form with no
    /// exception, "(not a Win32 window)", as the raiser writes it for a top level that is not Avalonia's Win32 one (the
    /// proof round's M1); each a problem wherever a fact reads its speech lines, named with its words and its time
    /// (<see cref="ColdHearing.FrontFailureProblems"/>); the same words with the prefix before D488 are no speech line, and
    /// another Warning of the speech is none of the five.
    /// </summary>
    [Fact]
    public void The_fronts_five_failure_Warnings_are_read_by_their_words_and_each_is_a_problem()
    {
        string[] warnings =
        [
            Behind("40.001", "speech: the speech front's window hook could not be added (Win32Exception); the window's Activated alone tells the front.", "WRN"),
            "System.ComponentModel.Win32Exception (5): Access is denied.",
            Behind("40.002", "speech: the speech front's window hook could not be removed (Win32Exception).", "WRN"),
            Behind("40.003", "speech: the speech front's window hook failed (NullReferenceException); logged once.", "WRN"),
            "System.NullReferenceException: Object reference not set to an instance of an object.",
            "   at VisualCommit.App.Accessibility.Win32.UiaSpeechRaiser.OnTopLevelMessage(IntPtr hWnd, UInt32 msg, IntPtr wParam, IntPtr lParam, Boolean& handled)",
            Behind("40.004", "speech: the speech front's handler failed (InvalidOperationException); it is not called again.", "WRN"),
            Behind("40.005", "speech: the raiser's FrontGained could not be left (ObjectDisposedException).", "WRN"),
            Behind("40.006", "speech: the speech front's window hook could not be added (not a Win32 window); the window's Activated alone tells the front.", "WRN"),
        ];
        var read = warnings.Select(ColdHearing.ReadSpeechLine).OfType<ColdSpeechLine>().ToList();
        Assert.Equal(6, read.Count);
        Assert.All(read, line => Assert.Equal(ColdSpeechLineKind.FrontFailure, line.Kind));
        Assert.Equal("speech: the raiser's FrontGained could not be left (ObjectDisposedException).", read[^2].Detail);
        Assert.Equal("speech: the speech front's window hook could not be added (not a Win32 window); the window's Activated alone tells the front.", read[^1].Detail);

        static string Failure(string millisecond, string words) =>
            $"a failure of the speech front (D487, design 15.9), logged at 2026-12-01 03:19:40.{millisecond} -07:00: \"{words}\": what tells the app's speech that its window came to the front cannot be vouched for in this run.";
        Assert.Equal(
            [
                Failure("001", "speech: the speech front's window hook could not be added (Win32Exception); the window's Activated alone tells the front."),
                Failure("002", "speech: the speech front's window hook could not be removed (Win32Exception)."),
                Failure("003", "speech: the speech front's window hook failed (NullReferenceException); logged once."),
                Failure("004", "speech: the speech front's handler failed (InvalidOperationException); it is not called again."),
                Failure("005", "speech: the raiser's FrontGained could not be left (ObjectDisposedException)."),
                Failure("006", "speech: the speech front's window hook could not be added (not a Win32 window); the window's Activated alone tells the front."),
            ],
            ColdHearing.FrontFailureProblems(ColdHearing.SpeechLines(warnings)));

        string[] notTheFront =
        [
            Behind("41.000", "automation: the speech front's window hook failed (COMException); logged once.", "WRN"),
            Behind("41.001", "speech: the raiser's Dispose failed (COMException).", "WRN"),
            Behind("41.002", "speech: the speech front's window hook failed (COMException); logged twice.", "WRN"),
            Behind("41.003", "speech: the speech front's window hook could not be added (not a Win32 top level); the window's Activated alone tells the front.", "WRN"),
        ];
        Assert.Empty(ColdHearing.FrontFailureProblems(notTheFront));
        Assert.Equal([notTheFront[1], notTheFront[2], notTheFront[3]], ColdHearing.SpeechLines(notTheFront));
    }

    /// <summary>
    /// The log rule after the exit names the failures of the speech front logged after the verdict (the proof round's M2;
    /// <see cref="ColdHearing.FrontFailuresAfterTheVerdict"/>): the leave of the raiser's FrontGained and the hook's removal,
    /// written in that order at the backend's Dispose, which the window's close makes (the backend leaves the raiser's
    /// event, then disposes the raiser, whose Dispose removes the hook and then destroys the speech window), are named from
    /// the whole copy; one named on the log before the verdict is not named again, each taken away once; a Warning with the
    /// same words as one named before, logged after the verdict by another window's raiser, is named (a raiser logs its
    /// hook's failure once, and each window has one raiser: two windows, one line each), also when it was logged in the
    /// same millisecond, where the two lines are one text twice and one of them is left; a copy with no failure but those
    /// named before names none, and with none named before every one in the copy is named, in its order.
    /// </summary>
    [Fact]
    public void FrontFailuresAfterTheVerdict_names_the_failures_logged_since_the_verdict()
    {
        string[] beforeTheVerdict =
        [
            Behind("40.003", "speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."),
            Behind("40.010", "speech: the speech front's window hook failed (NullReferenceException); logged once.", "WRN"),
            "System.NullReferenceException: Object reference not set to an instance of an object.",
            "   at VisualCommit.App.Accessibility.Win32.UiaSpeechRaiser.OnTopLevelMessage(IntPtr hWnd, UInt32 msg, IntPtr wParam, IntPtr lParam, Boolean& handled)",
        ];
        string[] atTheClose =
        [
            Behind("45.100", "speech: the raiser's FrontGained could not be left (ObjectDisposedException).", "WRN"),
            Behind("45.101", "speech: the speech front's window hook could not be removed (InvalidOperationException).", "WRN"),
            "System.InvalidOperationException: Operation is not valid due to the current state of the object.",
            Behind("45.102", "speech: the speech window 0x2A0C14 is destroyed; 1 WM_GETOBJECT answered; disconnect hr=0x00000000."),
        ];
        string[] copy = [.. beforeTheVerdict, .. atTheClose];
        var namedBefore = ColdHearing.FrontFailureProblems(ColdHearing.SpeechLines(beforeTheVerdict));

        static string Failure(string secondAndMillisecond, string words) =>
            $"a failure of the speech front (D487, design 15.9), logged at 2026-12-01 03:19:{secondAndMillisecond} -07:00: \"{words}\": what tells the app's speech that its window came to the front cannot be vouched for in this run.";
        var failed = Failure("40.010", "speech: the speech front's window hook failed (NullReferenceException); logged once.");
        var notLeft = Failure("45.100", "speech: the raiser's FrontGained could not be left (ObjectDisposedException).");
        var notRemoved = Failure("45.101", "speech: the speech front's window hook could not be removed (InvalidOperationException).");
        Assert.Equal([failed], namedBefore);
        Assert.Equal([notLeft, notRemoved], ColdHearing.FrontFailuresAfterTheVerdict(ColdHearing.SpeechLines(copy), namedBefore));
        Assert.Empty(ColdHearing.FrontFailuresAfterTheVerdict(ColdHearing.SpeechLines(beforeTheVerdict), namedBefore));
        Assert.Equal([failed, notLeft, notRemoved], ColdHearing.FrontFailuresAfterTheVerdict(ColdHearing.SpeechLines(copy), []));

        // Two windows, one line each: a raiser logs its hook's failure once, and each window has one raiser. The first
        // window's line, named before the verdict, is not named again; another window's, with the same words a millisecond
        // later, logged after the verdict, is named.
        const string hookFailed = "speech: the speech front's window hook failed (NullReferenceException); logged once.";
        string[] twoWindows = [.. beforeTheVerdict, Behind("40.011", hookFailed, "WRN")];
        Assert.Equal([Failure("40.011", hookFailed)], ColdHearing.FrontFailuresAfterTheVerdict(ColdHearing.SpeechLines(twoWindows), namedBefore));

        // Each one named before is taken away once: when two windows' hooks fail in the same millisecond, the copy holds the
        // same line twice (one raiser each), one of them named before the verdict; the other is named, and only that one.
        string[] sameMillisecond = [.. beforeTheVerdict, Behind("40.010", hookFailed, "WRN")];
        Assert.Equal([failed], ColdHearing.FrontFailuresAfterTheVerdict(ColdHearing.SpeechLines(sameMillisecond), namedBefore));
    }

    // ---- The first-run screen's start focus (D490; docs/phase-8a-design.md 15.13.2 S1 to S4 and G1 as amended, 15.13.4) ----
    // The made-up starts are the laptop's: git missing, winget found, so that the screen's first button is
    // GitSetupWingetButton; the screen's message its title and its body (Phase8aExpectations.F's MissingTitle and
    // MissingBodyWindows); its ScrollViewer an unnamed Pane between the buttons and the screen in UI Automation's control view.

    /// <summary>The first-run screen's message with git missing on Windows: the title, ". " and the body.</summary>
    private static readonly string Message = ColdHearing.ScreenName(F.MissingTitle, F.MissingBodyWindows, path: null);

    /// <summary>UI Automation's focused element at a start whose focus is given: the winget button, the app's.</summary>
    private static readonly ColdElement WingetFocused = new(FromApp: true, 4242, F.WingetId, "Button", "button", F.InstallWithWinget, string.Empty);

    /// <summary>The screen's ScrollViewer as UI Automation's control view holds it between the buttons and the screen: an unnamed Pane with no id.</summary>
    private static readonly ColdElement ScrollPane = new(FromApp: true, 4242, string.Empty, "Pane", "scroll viewer", string.Empty, string.Empty);

    /// <summary>The screen as D490 makes it: GitSetup, a Group, "group", named with its message, with no help text.</summary>
    private static readonly ColdElement Screen = new(FromApp: true, 4242, F.ScreenId, "Group", "group", Message, string.Empty);

    /// <summary>The app's log up to the first key at a start whose focus is given, as FileAppLog writes it: the backend's line, then the start focus line.</summary>
    private static readonly string[] StartLog =
    [
        "2026-12-06 14:02:10.101 -07:00 [INF] speech: notifications for the window 0x1C0B9E (MainWindow).",
        "2026-12-06 14:02:11.240 -07:00 [INF] Start focus: GitSetupWingetButton.",
    ];

    /// <summary>
    /// The start focus given and heard (<see cref="ColdHearing.StartFocusProblems"/>): one focus event of the app's onto the
    /// screen's first button, UI Automation's focused element that button, its context the screen past the unnamed scroll
    /// pane, the log's line, nothing announced: no problem, and the event and the pane passed over noted. Another program's
    /// focus event counts for nothing; with no pane between, the parent itself is the group.
    /// </summary>
    [Fact]
    public void StartFocusProblems_holds_one_focus_event_onto_the_first_button_in_its_group()
    {
        var judged = ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)), F.WingetId, Message);
        Assert.Empty(judged.Problems);
        Assert.Contains("at start: the start focus: 1 focus event(s) of the app's onto GitSetupWingetButton, at 1200 ms on the listener's clock", judged.Notes);
        Assert.Contains("at start: the start focus: 1 ancestor(s) of GitSetupWingetButton in UI Automation's control view passed over as layout, as a reader passes them over when it says the focus's context: (no id) (Pane, \"scroll viewer\") \"\", help text \"\"", judged.Notes);
        Assert.Contains($"at start: the start focus: its context in UI Automation's control view GitSetup (Group, \"group\") \"{Message}\", help text \"\"", judged.Notes);
        Assert.Contains("at start: the start focus: the app's start focus line \"Start focus: GitSetupWingetButton.\" at INF, logged at 2026-12-06 14:02:11.240 -07:00", judged.Notes);

        var anotherProgram = FocusOn("Edit", "Edit", "Edit", "Another program", 300) with { FromApp = false, ProcessId = 804 };
        Assert.Empty(ColdHearing.StartFocusProblems("at start", Seen(anotherProgram, OntoButton(1200)), F.WingetId, Message).Problems);
        Assert.Empty(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { Ancestors = [Screen] }, F.WingetId, Message).Problems);
    }

    /// <summary>
    /// No focus event at all, with the button focused: allowed, and noted (the focus came before a client asked for the
    /// window's root). Since D492 the note names S1 alone: a window behind another gets no focus until it is in front, so no
    /// reader is left to find a focus given behind (design 15.14.4).
    /// </summary>
    [Fact]
    public void StartFocusProblems_holds_no_focus_event_with_the_button_focused_and_notes_it()
    {
        var judged = ColdHearing.StartFocusProblems("at start", Seen(), F.WingetId, Message);
        Assert.Empty(judged.Problems);
        Assert.Contains("at start: the start focus: no focus event of the app's onto GitSetupWingetButton among these events: allowed (the focus was given before a client asked for the window's root; D490, design 15.13.2 S1)", judged.Notes);
    }

    /// <summary>A focus event of the app's onto another element than the first button fails: a reader speaks it ("New tab, button").</summary>
    [Fact]
    public void StartFocusProblems_fails_a_focus_event_onto_another_element()
    {
        var newTab = FocusOn("RepoTab", "Button", "Button", "New tab", 900);
        Assert.Equal(
            $"at start: the start focus: 1 focus event(s) of the app's onto another element than GitSetupWingetButton, each of which a screen reader speaks: {ColdHearing.Brief(newTab)}.",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(newTab, OntoButton(1200)), F.WingetId, Message).Problems));
    }

    /// <summary>
    /// Two focus events onto the button with no click that brought the window back fail, one too many; with such a click
    /// (the check before the first key's), one before it and one after it hold, noted with the click's time; two after it, or
    /// two before it, fail all the same.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_two_focus_events_without_a_click_that_brought_the_window_back_and_holds_them_with_one()
    {
        ColdEvent[] twice = [OntoButton(1200), OntoButton(2600)];
        Assert.Equal(
            $"at start: the start focus: an event too many: 2 focus events onto GitSetupWingetButton, where at most one may come (one more only after a click on the title bar that had to bring the window back, and none was made): {ColdHearing.Brief(twice[0])}; {ColdHearing.Brief(twice[1])}.",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(twice), F.WingetId, Message).Problems));

        var clicked = ColdHearing.StartFocusProblems("at start", Seen(twice) with { ReactivatedAt = Ms(2500) }, F.WingetId, Message);
        Assert.Empty(clicked.Problems);
        Assert.Contains("at start: the start focus: 2 focus event(s) of the app's onto GitSetupWingetButton, at 1200 ms, 2600 ms on the listener's clock (the click that brought the window back at 2500 ms)", clicked.Notes);

        ColdEvent[] bothAfter = [OntoButton(2600), OntoButton(2700)];
        Assert.Equal(
            $"at start: the start focus: an event too many: 2 focus events onto GitSetupWingetButton, 0 before the click on the title bar that brought the window back (2500 ms on the listener's clock) and 2 at or after it, where at most one may come before it and one after it, as the activation gives the remembered focus back: {ColdHearing.Brief(bothAfter[0])}; {ColdHearing.Brief(bothAfter[1])}.",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(bothAfter) with { ReactivatedAt = Ms(2500) }, F.WingetId, Message).Problems));
        Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200), OntoButton(1300)) with { ReactivatedAt = Ms(2500) }, F.WingetId, Message).Problems);
    }

    /// <summary>
    /// A focus event of the app's onto its own window (no id, a Window named with the window's title), as UI Automation
    /// would report a window's activation were it to report one, fails as one onto another element: after a click that
    /// brought the window back, where one more event onto the button holds, and at a start with no click alike (design
    /// 15.13.4 allows none; none came at the activations the listener has heard, the run of 2026-12-06 at 05:14).
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_a_focus_event_onto_the_apps_own_window_also_after_a_click_that_brought_it_back()
    {
        var window = FocusOn(string.Empty, "Window", "MainWindow", "VisualCommit", 2550);
        var elsewhere = $"at start: the start focus: 1 focus event(s) of the app's onto another element than GitSetupWingetButton, each of which a screen reader speaks: {ColdHearing.Brief(window)}.";
        Assert.Equal(
            elsewhere,
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200), window, OntoButton(2600)) with { ReactivatedAt = Ms(2500) }, F.WingetId, Message).Problems));
        Assert.Equal(
            elsewhere,
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200), window), F.WingetId, Message).Problems));
    }

    /// <summary>
    /// A notification of <c>VisualCommit.GitSetup</c> at a start whose focus is given fails (G1 as amended: nothing is asked
    /// when the focus is inside the screen), and so does a live region's event of the app's; a notification whose sender's
    /// process could not be read, carrying GitSetup's activity, fails as one whose source cannot be told.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_a_notification_of_GitSetup_and_a_live_regions_event_at_a_start()
    {
        var title = Said(F.MissingTitle, 1300, U.Activities.GitSetup, U.Processings.All);
        Assert.Equal(
            $"at start: the start focus: 1 notification(s) from the app, where a start whose focus is given announces nothing and the focus's context says the screen's message (D490, design 15.13.2 G1 as amended): {ColdHearing.Brief(title)}.",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200), title), F.WingetId, Message).Problems));

        var live = Live(F.MissingTitle, 1300, F.TitleId);
        Assert.Equal(
            $"at start: the start focus: 1 live region's event(s) from the app; with the app's backend every announced element's live setting is Off and no live region's event may come (D474 (2)): {ColdHearing.Brief(live)}.",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200), live), F.WingetId, Message).Problems));

        var unknown = title with { FromApp = false, ProcessId = null };
        Assert.Equal(
            $"at start: the start focus: 1 event(s) whose sender's process could not be read carry the first button's, the screen's or the speech window's id, or VisualCommit.GitSetup's activity: a screen reader would hear them, and the listener cannot tell whose they are: {ColdHearing.Brief(unknown)}.",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200), unknown), F.WingetId, Message).Problems));
    }

    /// <summary>
    /// The group a reader says with the focus: named with the title alone, of the type Custom ("custom") as before D490, or
    /// with the body as its help text, each fails on its own; the screen as it was before D490 fails all three.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_a_wrong_name_a_wrong_type_or_a_help_text_on_the_group()
    {
        static IReadOnlyList<string> Judged(ColdElement screen) =>
            ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { Ancestors = [ScrollPane, screen] }, F.WingetId, Message).Problems;

        Assert.Equal(
            $"at start: the start focus: GitSetup is named \"{F.MissingTitle}\", not the screen's message \"{Message}\" (the title, then \". \" and the body, then \" \" and the path when one shows; D490, design 15.13.2 S4).",
            Assert.Single(Judged(Screen with { Name = F.MissingTitle })));
        Assert.Equal(
            "at start: the start focus: GitSetup is a Custom (\"custom\"), not a Group (\"group\"): a reader names the container's type with its name, and NVDA speaks a named Group as the context, never a Custom or a Pane (D490, design 15.13.2 S4).",
            Assert.Single(Judged(Screen with { ControlType = "Custom", LocalizedControlType = "custom" })));
        Assert.Single(Judged(Screen with { LocalizedControlType = "custom" }));
        Assert.Equal(
            $"at start: the start focus: GitSetup has the help text \"{F.MissingBodyWindows}\", where it has none since D490: a reader that speaks a container's help text would say the body twice (design 15.13.2 S4).",
            Assert.Single(Judged(Screen with { HelpText = F.MissingBodyWindows })));
        Assert.Equal(3, Judged(Screen with { Name = F.MissingTitle, ControlType = "Custom", LocalizedControlType = "custom", HelpText = F.MissingBodyWindows }).Count);
    }

    /// <summary>
    /// The focus's context: an unnamed Pane of the app's with no id is passed over as layout (<see cref="ColdHearing.IsPassedOver"/>),
    /// and nothing else is: a named pane, a pane with an id, or another program's element is the context, and fails as not
    /// the screen; a chain that ends at the pane names the context missing.
    /// </summary>
    [Fact]
    public void StartFocusProblems_passes_over_an_unnamed_pane_alone_and_fails_any_other_context()
    {
        Assert.True(ColdHearing.IsPassedOver(ScrollPane));
        Assert.False(ColdHearing.IsPassedOver(ScrollPane with { Name = "Buttons" }));
        Assert.False(ColdHearing.IsPassedOver(ScrollPane with { AutomationId = "GitSetupScroll" }));
        Assert.False(ColdHearing.IsPassedOver(ScrollPane with { FromApp = false, ProcessId = 804 }));
        Assert.False(ColdHearing.IsPassedOver(Screen));

        var named = ScrollPane with { Name = "Buttons" };
        Assert.Equal(
            $"at start: the start focus: the context of GitSetupWingetButton in UI Automation's control view is {ColdHearing.ElementInWords(named)}, not GitSetup: a reader says the screen's message with the focus only when the screen is the focus's container (D490, design 15.13.2 S4).",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { Ancestors = [named, Screen] }, F.WingetId, Message).Problems));
        Assert.Equal(
            "at start: the start focus: no ancestor of GitSetupWingetButton in UI Automation's control view past the unnamed pane(s) noted could be read, where its context must be GitSetup, a Group named with the screen's message (D490, design 15.13.2 S4).",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { Ancestors = [ScrollPane] }, F.WingetId, Message).Problems));
    }

    /// <summary>
    /// UI Automation's focused element: another element of the app's fails and its context is not judged (noted); none read,
    /// and another program's, fail; a screen that shows none of its main buttons fails, since the button cannot be told.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_the_focus_elsewhere_or_unread_and_a_screen_with_no_button()
    {
        var tab = new ColdElement(FromApp: true, 4242, "RepoTab", "Button", "button", "New tab", string.Empty);
        var onTheTab = ColdHearing.StartFocusProblems("at start", Seen() with { Focused = tab, Ancestors = [] }, F.WingetId, Message);
        Assert.Equal(
            "at start: the start focus: UI Automation's focused element is RepoTab (Button, \"button\") \"New tab\", help text \"\", not GitSetupWingetButton, the screen's first button (D490, design 15.13.2 S1).",
            Assert.Single(onTheTab.Problems));
        Assert.Contains("at start: the start focus: the focus's context in UI Automation's control view not judged: the focused element is not GitSetupWingetButton", onTheTab.Notes);

        Assert.Equal(
            "at start: the start focus: UI Automation's focused element was not read (none, a read that failed, or the app's window not in front at the read), where it must be GitSetupWingetButton (D490, design 15.13.2 S1).",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen() with { Focused = null, Ancestors = [] }, F.WingetId, Message).Problems));
        Assert.Equal(
            "at start: the start focus: UI Automation's focused element is an element of another program (process 804), not the app's, where it must be the app's GitSetupWingetButton (D490, design 15.13.2 S1).",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen() with { Focused = new ColdElement(FromApp: false, 804, null, null, null, null, null), Ancestors = [] }, F.WingetId, Message).Problems));

        Assert.Equal(
            $"at start: the start focus: the screen shows none of its main buttons ({string.Join(", ", F.ButtonOrder)}) below GitSetup, so the button that takes the focus at a start cannot be told (D490, design 15.13.2 S1).",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(), firstButton: null, Message).Problems));
    }

    /// <summary>
    /// The app's start focus line: missing, it fails; a line with no button fails with its reason, and says so when the reason
    /// is none of the design's four; a line in neither form, a second line and a line naming another button each fail.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_the_missing_log_line_a_line_with_no_button_and_another_buttons_line()
    {
        IReadOnlyList<string> Judged(params string[] lines) =>
            ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { LogLines = [StartLog[0], .. lines] }, F.WingetId, Message).Problems;

        Assert.Equal(
            "at start: the start focus: the app's log holds no \"Start focus: …\" line, where the screen's first button takes the focus at a start and the app writes \"Start focus: GitSetupWingetButton.\" at Info, or at Debug why none took it (D490, design 15.13.2 S1).",
            Assert.Single(Judged()));
        Assert.Equal(
            "at start: the start focus: the app's log says that no button took the focus at the start: \"Start focus: none (a dialog is open).\" at DBG, logged at 2026-12-06 14:02:11.240 -07:00 (D490, design 15.13.2 S1).",
            Assert.Single(Judged("2026-12-06 14:02:11.240 -07:00 [DBG] Start focus: none (a dialog is open).")));
        Assert.Equal(
            "at start: the start focus: the app's log says that no button took the focus at the start: \"Start focus: none (the window is not active).\" at DBG, logged at 2026-12-06 14:02:11.240 -07:00, a reason that is none of design 15.13.2 S1's four (an element has had the focus; the focus is on an element; a dialog is open; no button to take it) (D490, design 15.13.2 S1).",
            Assert.Single(Judged("2026-12-06 14:02:11.240 -07:00 [DBG] Start focus: none (the window is not active).")));
        Assert.Equal(
            "at start: the start focus: a line of the app's log starts \"Start focus: \" in neither of design 15.13.2 S1's forms: \"Start focus: GitSetupWingetButton (Unspecified).\" at INF, logged at 2026-12-06 14:02:11.240 -07:00.",
            Assert.Single(Judged("2026-12-06 14:02:11.240 -07:00 [INF] Start focus: GitSetupWingetButton (Unspecified).")));
        Assert.Equal(
            "at start: the start focus: 2 start focus lines with a button in the app's log, where the start focus is given once in a window's life (D490, design 15.13.2 S1): \"Start focus: GitSetupWingetButton.\" at INF, logged at 2026-12-06 14:02:11.240 -07:00; \"Start focus: GitSetupWingetButton.\" at INF, logged at 2026-12-06 14:02:12.000 -07:00.",
            Assert.Single(Judged(StartLog[1], "2026-12-06 14:02:12.000 -07:00 [INF] Start focus: GitSetupWingetButton.")));
        Assert.Equal(
            "at start: the start focus: the app's log says \"Start focus: GitSetupDownloadButton.\" at INF, logged at 2026-12-06 14:02:11.240 -07:00, not \"Start focus: GitSetupWingetButton.\": the focus was given to another button than the screen's first (D490, design 15.13.2 S1).",
            Assert.Single(Judged("2026-12-06 14:02:11.240 -07:00 [INF] Start focus: GitSetupDownloadButton.")));
    }

    /// <summary>
    /// A speech line of <c>VisualCommit.GitSetup</c> in the log before the first key fails (G1 asked at a start whose focus is
    /// inside the screen), a held line among them; another activity's line, <c>VisualCommit.GitSetupError</c>'s, does not.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_a_line_of_GitSetup_before_the_first_key()
    {
        string[] raised = [.. StartLog, "2026-12-06 14:02:11.300 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."];
        Assert.Equal(
            "at start: the start focus: the app's log holds 1 speech line(s) of VisualCommit.GitSetup, where a start whose focus is inside the screen asks nothing of it (D490, design 15.13.2 G1 as amended): \"speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).\".",
            Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { LogLines = raised }, F.WingetId, Message).Problems));

        string[] held = [.. StartLog, "2026-12-06 14:02:11.300 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 22 characters."];
        Assert.Contains("1 speech line(s) of VisualCommit.GitSetup", Assert.Single(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { LogLines = held }, F.WingetId, Message).Problems), StringComparison.Ordinal);

        string[] another = [.. StartLog, "2026-12-06 14:02:11.300 -07:00 [DBG] speech: VisualCommit.GitSetupError: raised, 60 characters, MostRecent, hr=0x00000000, consulted (OOHOOO)."];
        Assert.Empty(ColdHearing.StartFocusProblems("at start", Seen(OntoButton(1200)) with { LogLines = another }, F.WingetId, Message).Problems);
    }

    /// <summary>
    /// The start focus lines read by their words (design 15.13.2 S1): the given one with its button, its time and its level;
    /// the one with no button with its reason, read also with no entry's start; a speech line and a line of another words read
    /// as none; and the design's four reasons in its order.
    /// </summary>
    [Fact]
    public void The_start_focus_lines_are_read_by_their_words_and_no_other_line_is()
    {
        Assert.Equal(
            new ColdStartFocusLine(new DateTimeOffset(2026, 12, 6, 14, 2, 11, 240, TimeSpan.FromHours(-7)), "INF", "Start focus: GitSetupWingetButton.", F.WingetId, null),
            ColdHearing.ReadStartFocusLine(StartLog[1]));
        Assert.Equal(
            new ColdStartFocusLine(null, null, "Start focus: none (no button to take it).", null, "no button to take it"),
            ColdHearing.ReadStartFocusLine("Start focus: none (no button to take it)."));
        Assert.Null(ColdHearing.ReadStartFocusLine(StartLog[0]));
        Assert.Null(ColdHearing.ReadStartFocusLine("2026-12-06 14:02:11.240 -07:00 [INF] focus: Start focus: GitSetupWingetButton."));
        Assert.Equal(ColdHearing.ReadStartFocusLine(StartLog[1]), Assert.Single(ColdHearing.StartFocusLines(StartLog)));
        Assert.Equal(["an element has had the focus", "the focus is on an element", "a dialog is open", "no button to take it"], ColdHearing.StartFocusNoneReasons);
    }

    /// <summary>
    /// The screen's message as its automation name holds it (design 15.13.2 S4): the title, ". " and the body, as the owner's
    /// page has step 20's words; the path after a space; the title alone with no body.
    /// </summary>
    [Fact]
    public void The_screens_message_is_its_title_then_its_body_then_its_path()
    {
        Assert.Equal(
            "VisualCommit needs Git. VisualCommit works through the Git installed on this computer, and it found none: not on the PATH, nor in Git for Windows' usual install folders.",
            Message);
        Assert.Equal(@"Git is not working. VisualCommit cannot run the Git it found: C:\Git\bin\git.exe", ColdHearing.ScreenName("Git is not working", "VisualCommit cannot run the Git it found:", @"C:\Git\bin\git.exe"));
        Assert.Equal("Check again", ColdHearing.ScreenName("Check again", null, null));
        Assert.Equal(@"Title C:\git.exe", ColdHearing.ScreenName("Title", string.Empty, @"C:\git.exe"));
    }

    /// <summary>
    /// A start kept behind, before its click (<see cref="ColdHearing.BeforeTheClickProblems"/>; D492, design 15.14.2's S2,
    /// 15.14.4): the start focus waits for the window's front and raises nothing behind, so the log up to the wait's line with
    /// no event of the app's holds, the wait's line noted; a focus event of the app's onto the button, and one onto the app's
    /// window, each fail (another program's is no problem); a focus event onto the button and a notification of
    /// <c>VisualCommit.GitSetup</c> whose sender's process could not be read each fail (one onto another element is no
    /// problem); a look's line in either form, a missing wait's line, two wait's lines, an in-front line at the look and a
    /// front line before the click each fail; a notification of <c>VisualCommit.GitSetup</c> and a live region's event of the
    /// app's each fail, as before D492.
    /// </summary>
    [Fact]
    public void BeforeTheClickProblems_fails_a_focus_event_or_a_look_behind_and_needs_the_wait_line()
    {
        string[] waiting = [KeptBehindLog[0], KeptBehindLog[1]];
        var held = ColdHearing.BeforeTheClickProblems("before the click", [], waiting);
        Assert.Empty(held.Problems);
        Assert.Equal(
            [
                "before the click: no focus event of the app's while the window was behind",
                "before the click: the app's wait for its window's front, in the log just before the click: \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.512 -07:00",
            ],
            held.Notes);

        static IReadOnlyList<string> Judged(IReadOnlyList<ColdEvent> events, params string[] log) =>
            ColdHearing.BeforeTheClickProblems("before the click", events, log).Problems;

        // The focus events of the app's while behind: each a problem, onto the button or onto the window.
        var onTheButton = OntoButton(1400);
        Assert.Equal(
            $"before the click: 1 focus event(s) of the app's while the window was behind, where the start focus waits for the window's front and raises nothing behind (D492, design 15.14.2's S2): {ColdHearing.Brief(onTheButton)}.",
            Assert.Single(Judged([onTheButton], waiting)));
        var onTheWindow = FocusOn(string.Empty, "Window", "MainWindow", "VisualCommit", 1400);
        Assert.Equal(
            $"before the click: 1 focus event(s) of the app's while the window was behind, where the start focus waits for the window's front and raises nothing behind (D492, design 15.14.2's S2): {ColdHearing.Brief(onTheWindow)}.",
            Assert.Single(Judged([onTheWindow], waiting)));
        Assert.Empty(Judged([FocusOn("Edit", "Edit", "Edit", "Another program", 1300) with { FromApp = false, ProcessId = 804 }], waiting));

        // An event whose sender's process could not be read and that carries the screen's button's id, or GitSetup's
        // activity: each a problem, as StartFocusProblems' rule 2 has it after the click; one of another element's is none.
        const string unreadable = "before the click: 1 event(s) whose sender's process could not be read carry one of the screen's main buttons' ids, the screen's or the speech window's id, or VisualCommit.GitSetup's activity, while the window was behind: a screen reader would hear them, and the listener cannot tell whose they are (D492, design 15.14.2's S2): ";
        var unreadOnTheButton = OntoButton(1400) with { FromApp = false, ProcessId = null };
        Assert.Equal(unreadable + ColdHearing.Brief(unreadOnTheButton) + ".", Assert.Single(Judged([unreadOnTheButton], waiting)));
        var unreadSaid = Said(F.MissingTitle, 1300, U.Activities.GitSetup, U.Processings.All) with { FromApp = false, ProcessId = null };
        Assert.Equal(unreadable + ColdHearing.Brief(unreadSaid) + ".", Assert.Single(Judged([unreadSaid], waiting)));
        Assert.Empty(Judged([FocusOn("Edit", "Edit", "Edit", "Another program", 1300) with { FromApp = false, ProcessId = null }], waiting));

        // A look's line in either form: the look ran behind.
        Assert.Equal(
            "before the click: the app's log just before the click holds 1 start focus line(s), where the look runs only once the window is in front and the window was behind at every read of the start (D492, design 15.14.2's S2): \"Start focus: GitSetupWingetButton.\" at INF, logged at 2026-12-06 16:04:10.513 -07:00.",
            Assert.Single(Judged([], [.. waiting, At1604("10.513", Look)])));
        Assert.Equal(
            "before the click: the app's log just before the click holds 1 start focus line(s), where the look runs only once the window is in front and the window was behind at every read of the start (D492, design 15.14.2's S2): \"Start focus: none (an element has had the focus).\" at DBG, logged at 2026-12-06 16:04:10.513 -07:00.",
            Assert.Single(Judged([], [.. waiting, At1604("10.513", "Start focus: none (an element has had the focus).", "DBG")])));

        // The wait's line: missing, or twice.
        Assert.Equal(
            "before the click: the app's log just before the click holds no wait's line, \"Start focus front: the window is not in front; the start focus waits for its front.\", where a start behind writes it at INF as its wait for the front begins (D492, design 15.14.2's log).",
            Assert.Single(Judged([], KeptBehindLog[0])));
        Assert.Equal(
            "before the click: the app's log just before the click holds 2 wait's lines, where a start kept behind waits once (D492, design 15.14.2's log): \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.512 -07:00; \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:12.000 -07:00.",
            Assert.Single(Judged([], [.. waiting, At1604("12.000", ColdHearing.StartFrontNotInFront)])));

        // The app read itself in front before the click: at the look, or as the wait's end.
        Assert.Equal(
            "before the click: the app's log just before the click holds \"Start focus front: the window is in front.\" at DBG, logged at 2026-12-06 16:04:12.500 -07:00, where the window was behind at every read of the start: the app read itself in front before the click (D492, design 15.14.2's S2).",
            Assert.Single(Judged([], [.. waiting, At1604("12.500", ColdHearing.StartFrontInFront, "DBG")])));
        Assert.Equal(
            "before the click: the app's log just before the click holds \"Start focus front: the window is in front after 1988 ms.\" at INF, logged at 2026-12-06 16:04:12.500 -07:00, where the window was behind at every read of the start: the app read itself in front before the click (D492, design 15.14.2's S2).",
            Assert.Single(Judged([], [.. waiting, At1604("12.500", "Start focus front: the window is in front after 1988 ms.")])));

        // A notification of GitSetup, and a live region's event of the app's: each a problem, as before D492.
        var said = Said(F.MissingTitle, 1300, U.Activities.GitSetup, U.Processings.All);
        Assert.Equal(
            $"before the click: 1 notification(s) from the app while the window was behind, where nothing of the screen goes out while the window is behind (D492, design 15.14.2's S2): {ColdHearing.Brief(said)}.",
            Assert.Single(Judged([said], waiting)));
        var live = Live(F.MissingTitle, 1300, F.TitleId);
        Assert.Equal(
            $"before the click: 1 live region's event(s) from the app; with the app's backend no live region's event may come (D474 (2)): {ColdHearing.Brief(live)}.",
            Assert.Single(Judged([live], waiting)));
    }

    /// <summary>
    /// A start kept behind's events split at its click (<see cref="ColdHearing.SplitAtTheClick"/>) by when each came, not
    /// by when the listener's reader read it: a focus event and a notification that came before the button's down are the
    /// start's while behind, the notification read after the down among them; an event at the click's own time and one
    /// after it are the click's; each side in its order.
    /// </summary>
    [Fact]
    public void SplitAtTheClick_places_each_event_by_when_it_came_not_by_when_it_was_read()
    {
        var behind = OntoButton(1200);
        var readAfterTheDown = Said(F.MissingTitle, 1990, U.Activities.GitSetup, U.Processings.All) with { ReadAt = Ms(2040) };
        var atTheClick = OntoButton(2000);
        var afterIt = FocusOn(string.Empty, "Window", "MainWindow", "VisualCommit", 2100);
        var (before, atOrAfter) = ColdHearing.SplitAtTheClick([behind, readAfterTheDown, atTheClick, afterIt], Ms(2000));
        Assert.Equal([behind, readAfterTheDown], before);
        Assert.Equal([atTheClick, afterIt], atOrAfter);

        var (none, noneAfter) = ColdHearing.SplitAtTheClick([], Ms(2000));
        Assert.Empty(none);
        Assert.Empty(noneAfter);
    }

    /// <summary>
    /// The start as the product made it before D490 (the cold listener's run of 2026-12-06 at 05:14: nothing focused at the
    /// start, UI Automation's focused element the window itself, the title and the body announced by two notifications of
    /// <c>VisualCommit.GitSetup</c>, their speech lines in the log, no start focus line): the rule fails it four times, the
    /// notifications, the focus, the missing line and the speech lines, in that order.
    /// </summary>
    [Fact]
    public void StartFocusProblems_fails_the_start_as_it_was_before_D490()
    {
        var window = new ColdElement(FromApp: true, 4242, string.Empty, "Window", "window", "VisualCommit", string.Empty);
        ColdEvent[] said = [Said(F.MissingTitle, 1040, U.Activities.GitSetup, U.Processings.All), Said(F.MissingBodyWindows, 1042, U.Activities.GitSetup, U.Processings.All)];
        string[] log =
        [
            StartLog[0],
            "2026-12-06 05:14:31.040 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).",
            "2026-12-06 05:14:31.042 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO).",
        ];
        var problems = ColdHearing.StartFocusProblems("at start", new ColdStartSeen(said, window, [], log), F.WingetId, Message).Problems;
        Assert.Equal(4, problems.Count);
        Assert.StartsWith("at start: the start focus: 2 notification(s) from the app, where a start whose focus is given announces nothing", problems[0], StringComparison.Ordinal);
        Assert.StartsWith("at start: the start focus: UI Automation's focused element is (no id) (Window, \"window\") \"VisualCommit\", help text \"\", not GitSetupWingetButton", problems[1], StringComparison.Ordinal);
        Assert.StartsWith("at start: the start focus: the app's log holds no \"Start focus: …\" line", problems[2], StringComparison.Ordinal);
        Assert.StartsWith("at start: the start focus: the app's log holds 2 speech line(s) of VisualCommit.GitSetup", problems[3], StringComparison.Ordinal);
    }

    /// <summary>What a start whose focus is given would show, before the first key: <paramref name="events"/>, the winget button focused in its group past the scroll pane, <see cref="StartLog"/>.</summary>
    private static ColdStartSeen Seen(params ColdEvent[] events) => new(events, WingetFocused, [ScrollPane, Screen], StartLog);

    /// <summary>A focus event of the app's onto the button <paramref name="id"/> at <paramref name="at"/> ms.</summary>
    private static ColdEvent OntoButton(double at, string id = F.WingetId) => FocusOn(id, "Button", "Button", F.InstallWithWinget, at);

    // ---- The start focus's front (D492; docs/phase-8a-design.md 15.14.2's S2 and log, 15.14.4) ----
    // The made-up starts are on 2026-12-06 at 16:04, the hour of the cold listener's run on 140d794 that D492 answers: the
    // window first seen at 16:04:10.000; the backend's line; then the front lines and the look's line as 15.14.2's orders
    // have them. A start in front reads its front once at the look; one kept behind writes the wait's line about half a
    // second after the window's first sight, and the click on its title bar comes three seconds after that sight.

    /// <summary>The backend's line, the first of the app's log at a start on Windows with the backend.</summary>
    private const string Backend = "speech: notifications for the window 0x1C0B9E (MainWindow).";

    /// <summary>The look's line at a start whose focus is given to the winget button (D490, design 15.13.2 S1).</summary>
    private const string Look = "Start focus: GitSetupWingetButton.";

    /// <summary>A start in front, the first form: the look's read found the window in front.</summary>
    private static readonly string[] InFrontLog =
    [
        At1604("10.101", Backend),
        At1604("10.497", ColdHearing.StartFrontInFront, "DBG"),
        At1604("10.498", Look),
    ];

    /// <summary>A start in front, the second form: the look's read found the window not yet in front, and the wait's next read found it so.</summary>
    private static readonly string[] WaitedInFrontLog =
    [
        At1604("10.101", Backend),
        At1604("10.497", ColdHearing.StartFrontNotInFront),
        At1604("10.530", "Start focus front: the window is in front after 33 ms."),
        At1604("10.531", Look),
    ];

    /// <summary>The start kept behind, as D492 makes it: the wait's line behind; the front line and the look's line after the click.</summary>
    private static readonly string[] KeptBehindLog =
    [
        At1604("10.101", Backend),
        At1604("10.512", ColdHearing.StartFrontNotInFront),
        At1604("13.031", "Start focus front: the window is in front after 2519 ms."),
        At1604("13.032", Look),
    ];

    /// <summary>The start kept behind's click: the wall clock just before the left button's down, finer than the log's stamps.</summary>
    private static readonly DateTimeOffset KeptBehindClick = Wall1604(13, 0.3);

    /// <summary>A made-up line of the app's log, as FileAppLog writes an entry: 2026-12-06 16:04:<paramref name="secondAndMillisecond"/> at -07:00.</summary>
    private static string At1604(string secondAndMillisecond, string message, string level = "INF") =>
        $"2026-12-06 16:04:{secondAndMillisecond} -07:00 [{level}] {message}";

    /// <summary>A made-up wall clock: 2026-12-06 16:04:<paramref name="second"/> and <paramref name="milliseconds"/> more, a fraction among them, at -07:00.</summary>
    private static DateTimeOffset Wall1604(int second, double milliseconds) =>
        new DateTimeOffset(2026, 12, 6, 16, 4, second, TimeSpan.FromHours(-7)).AddTicks((long)Math.Round(milliseconds * TimeSpan.TicksPerMillisecond));

    /// <summary>
    /// The app's front lines read by their words (<see cref="ColdHearing.ReadStartFrontLine"/>; D492, design 15.14.2's log):
    /// each form with its time, its level, its kind and, for the front line, its milliseconds; a line with no entry's start
    /// with neither time nor level; a line of the prefix in no form reads <see cref="ColdStartFrontKind.Other"/>, an
    /// unreadable number and an empty type among them. None is a start focus line, and a start focus line is no front line;
    /// the front lines among a log in their order, and one in run.txt's words.
    /// </summary>
    [Fact]
    public void The_start_front_lines_are_read_by_their_words_and_none_is_a_start_focus_line()
    {
        var minus7 = TimeSpan.FromHours(-7);
        var waitLine = new ColdStartFrontLine(new DateTimeOffset(2026, 12, 6, 16, 4, 10, 512, minus7), "INF", ColdHearing.StartFrontNotInFront, ColdStartFrontKind.NotInFront, null);
        var frontLine = new ColdStartFrontLine(new DateTimeOffset(2026, 12, 6, 16, 4, 13, 31, minus7), "INF", "Start focus front: the window is in front after 2519 ms.", ColdStartFrontKind.InFrontAfter, 2519);
        Assert.Equal(
            new ColdStartFrontLine(new DateTimeOffset(2026, 12, 6, 16, 4, 10, 497, minus7), "DBG", ColdHearing.StartFrontInFront, ColdStartFrontKind.InFront, null),
            ColdHearing.ReadStartFrontLine(InFrontLog[1]));
        Assert.Equal(waitLine, ColdHearing.ReadStartFrontLine(KeptBehindLog[1]));
        Assert.Equal(frontLine, ColdHearing.ReadStartFrontLine(KeptBehindLog[2]));
        Assert.Equal(
            new ColdStartFrontLine(null, null, ColdHearing.StartFrontClosed, ColdStartFrontKind.Closed, null),
            ColdHearing.ReadStartFrontLine(ColdHearing.StartFrontClosed));
        Assert.Equal(
            new ColdStartFrontLine(new DateTimeOffset(2026, 12, 6, 16, 4, 12, 0, minus7), "DBG", ColdHearing.StartFrontClosed, ColdStartFrontKind.Closed, null),
            ColdHearing.ReadStartFrontLine(At1604("12.000", ColdHearing.StartFrontClosed, "DBG")));
        var failed = At1604("12.000", "Start focus front: the foreground could not be read (Win32Exception); the start focus looks as if the window were in front.", "WRN");
        Assert.Equal(
            new ColdStartFrontLine(new DateTimeOffset(2026, 12, 6, 16, 4, 12, 0, minus7), "WRN", "Start focus front: the foreground could not be read (Win32Exception); the start focus looks as if the window were in front.", ColdStartFrontKind.ReadFailed, null),
            ColdHearing.ReadStartFrontLine(failed));

        string[] inNoForm =
        [
            "Start focus front: the window is in front after 12a ms.",
            "Start focus front: the window is in front after ms.",
            "Start focus front: the window is in front after 99999999999999999999 ms.",
            "Start focus front: the window is in front",
            "Start focus front: the foreground could not be read (); the start focus looks as if the window were in front.",
            "Start focus front: the window is not in front.",
        ];
        Assert.All(inNoForm, line => Assert.Equal(new ColdStartFrontLine(null, null, line, ColdStartFrontKind.Other, null), ColdHearing.ReadStartFrontLine(line)));
        Assert.Equal(ColdStartFrontKind.Other, ColdHearing.ReadStartFrontLine(At1604("12.100", "Start focus front: the window is in front at last.", "DBG"))?.Kind);

        // A front line is no start focus line, and the other way round; a line whose message only holds the prefix is neither.
        string[] frontLines = [InFrontLog[1], KeptBehindLog[1], KeptBehindLog[2], failed, ColdHearing.StartFrontClosed];
        Assert.All(frontLines, line => Assert.Null(ColdHearing.ReadStartFocusLine(line)));
        Assert.Null(ColdHearing.ReadStartFrontLine(Look));
        Assert.Null(ColdHearing.ReadStartFrontLine(KeptBehindLog[3]));
        Assert.Null(ColdHearing.ReadStartFrontLine(KeptBehindLog[0]));
        Assert.Null(ColdHearing.ReadStartFrontLine("2026-12-06 16:04:10.512 -07:00 [INF] focus: Start focus front: the window is in front."));
        Assert.Equal(ColdHearing.ReadStartFocusLine(KeptBehindLog[3]), Assert.Single(ColdHearing.StartFocusLines(KeptBehindLog)));

        Assert.Equal([waitLine, frontLine], ColdHearing.StartFrontLines(KeptBehindLog));
        Assert.Equal(
            "\"Start focus front: the window is in front after 2519 ms.\" at INF, logged at 2026-12-06 16:04:13.031 -07:00",
            ColdHearing.StartFrontLineInWords(frontLine));
        Assert.Equal(
            "\"Start focus front: the window closed before it came to the front.\" at no level, logged at no time",
            ColdHearing.StartFrontLineInWords(new ColdStartFrontLine(null, null, ColdHearing.StartFrontClosed, ColdStartFrontKind.Closed, null)));
    }

    /// <summary>
    /// The harness reads the front lines in the app's own words (design 15.14.4): its copies are the app's constants, and
    /// <see cref="ColdHearing.ReadStartFrontLine"/> over the lines <c>StartFrontWait</c> writes gives each kind, the front
    /// line's milliseconds among them. This ties the harness's copies to the product's words: a change of either fails here.
    /// </summary>
    [Fact]
    public void The_harness_reads_the_front_lines_in_the_apps_own_words()
    {
        Assert.Equal(ColdStartFrontKind.InFront, ColdHearing.ReadStartFrontLine(StartFrontWait.InFrontLine)?.Kind);
        Assert.Equal(ColdStartFrontKind.NotInFront, ColdHearing.ReadStartFrontLine(StartFrontWait.NotInFrontLine)?.Kind);
        var after = ColdHearing.ReadStartFrontLine(StartFrontWait.InFrontAfterLine(12587));
        Assert.Equal(ColdStartFrontKind.InFrontAfter, after?.Kind);
        Assert.Equal(12587L, after?.AfterMs);
        Assert.Equal(ColdStartFrontKind.Closed, ColdHearing.ReadStartFrontLine(StartFrontWait.ClosedLine)?.Kind);
        Assert.Equal(ColdStartFrontKind.ReadFailed, ColdHearing.ReadStartFrontLine(StartFrontWait.ReadFailedLine("Win32Exception"))?.Kind);

        Assert.Equal(StartFrontWait.InFrontLine, ColdHearing.StartFrontInFront);
        Assert.Equal(StartFrontWait.NotInFrontLine, ColdHearing.StartFrontNotInFront);
        Assert.Equal(StartFrontWait.ClosedLine, ColdHearing.StartFrontClosed);
        string[] lines = [StartFrontWait.InFrontLine, StartFrontWait.NotInFrontLine, StartFrontWait.InFrontAfterLine(12587), StartFrontWait.ClosedLine, StartFrontWait.ReadFailedLine("Win32Exception")];
        Assert.All(lines, line =>
        {
            Assert.StartsWith(ColdHearing.StartFrontPrefix, line, StringComparison.Ordinal);
            Assert.Null(ColdHearing.ReadStartFocusLine(line));
        });
    }

    /// <summary>
    /// A start in front holds in either form (<see cref="ColdHearing.StartFrontProblems"/> with <see cref="ColdFrontRule.InFront"/>),
    /// and the notes say which: the first, the window in front at the look; the second, the look before the window was in
    /// front, with no click after the wait's line, or with one before the front line, its order noted; and the second form
    /// twice over (the window behind again at an activation after its front), its count noted and the click's order not
    /// judged, a click between the first front line and the second wait's line among them (the lead's ruling 135).
    /// </summary>
    [Fact]
    public void StartFrontProblems_holds_a_start_in_front_in_either_form_and_notes_which()
    {
        var first = ColdHearing.StartFrontProblems("at start", InFrontLog, ColdFrontRule.InFront, []);
        Assert.Empty(first.Problems);
        Assert.Equal(
            ["at start: the front lines: the first form of a start in front, the window in front at the look: \"Start focus front: the window is in front.\" at DBG, logged at 2026-12-06 16:04:10.497 -07:00"],
            first.Notes);

        const string waited = "at start: the front lines: the window waited 33 ms for its front, by the app's own count: \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00";
        const string secondForm = "at start: the front lines: the second form of a start in front, the look before the window was in front: \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00, then \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00; ";
        var byItself = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, []);
        Assert.Empty(byItself.Problems);
        Assert.Equal([waited, secondForm + "no click on the title bar came after the wait's line (the window came in front by itself, or by a click before that line)"], byItself.Notes);

        var clickedBefore = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, [Wall1604(10, 100.2)]);
        Assert.Empty(clickedBefore.Problems);
        Assert.Equal(byItself.Notes, clickedBefore.Notes);

        var clickedAfter = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, [Wall1604(10, 100.2), Wall1604(10, 512.6)]);
        Assert.Empty(clickedAfter.Problems);
        Assert.Equal([waited, secondForm + "a click on the title bar came after the wait's line, at 2026-12-06 16:04:10.512 -07:00, and the front line +18 ms from it (to the millisecond, as the log cuts its stamps)"], clickedAfter.Notes);

        string[] twice =
        [
            At1604("10.101", Backend),
            At1604("10.497", ColdHearing.StartFrontNotInFront),
            At1604("10.530", "Start focus front: the window is in front after 33 ms."),
            At1604("10.541", ColdHearing.StartFrontNotInFront),
            At1604("10.662", "Start focus front: the window is in front after 121 ms."),
            At1604("10.663", Look),
        ];
        var again = ColdHearing.StartFrontProblems("at start", twice, ColdFrontRule.InFront, [Wall1604(10, 600.0)]);
        Assert.Empty(again.Problems);
        Assert.Equal(
            [
                waited,
                "at start: the front lines: the window waited 121 ms for its front, by the app's own count: \"Start focus front: the window is in front after 121 ms.\" at INF, logged at 2026-12-06 16:04:10.662 -07:00",
                "at start: the front lines: the second form of a start in front, 2 times: the window was behind again at an activation after its front, and waited again (design 15.14.2's orders; the lead's ruling 135): "
                + "\"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00; "
                + "\"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00; "
                + "\"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.541 -07:00; "
                + "\"Start focus front: the window is in front after 121 ms.\" at INF, logged at 2026-12-06 16:04:10.662 -07:00; the clicks' order not judged",
            ],
            again.Notes);
    }

    /// <summary>
    /// A start in front fails with no front line (on Windows the app reads its front before the look), with both forms, and
    /// with a wait that never ended; and a front line after the look's line fails on its own, also where the lines' form
    /// holds (the look ran before the read that found the window in front); an in-front line written again after the look
    /// fails twice, after the look and in neither form.
    /// </summary>
    [Fact]
    public void StartFrontProblems_fails_a_start_in_front_with_no_form_both_forms_or_an_unended_wait()
    {
        static IReadOnlyList<string> Judged(params string[] log) => ColdHearing.StartFrontProblems("at start", log, ColdFrontRule.InFront, []).Problems;

        Assert.Equal(
            "at start: the front lines: the app's log holds no front line, where on Windows the app reads its window's front before the look and writes \"Start focus front: the window is in front.\" at DBG, or \"Start focus front: the window is not in front; the start focus waits for its front.\" and then \"Start focus front: the window is in front after {n} ms.\" at INF (D492, design 15.14.2's log).",
            Assert.Single(Judged(At1604("10.101", Backend), At1604("10.498", Look))));

        const string neither = "at start: the front lines: the app's front lines are in neither form of a start in front, the window in front at the look (\"Start focus front: the window is in front.\") or the wait's line and after it the front line, a pair that may repeat (D492, design 15.14.4; the lead's ruling 135): ";
        Assert.Equal(
            neither
            + "\"Start focus front: the window is in front.\" at DBG, logged at 2026-12-06 16:04:10.496 -07:00; "
            + "\"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00; "
            + "\"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00.",
            Assert.Single(Judged([WaitedInFrontLog[0], At1604("10.496", ColdHearing.StartFrontInFront, "DBG"), .. WaitedInFrontLog[1..]])));
        Assert.Equal(
            neither + "\"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00.",
            Assert.Single(Judged(WaitedInFrontLog[0], WaitedInFrontLog[1], WaitedInFrontLog[3])));

        // The look ran before the read that found the window in front: the form holds, the order does not.
        Assert.Equal(
            "at start: the front lines: \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00 comes after the app's first start focus line, \"Start focus: GitSetupWingetButton.\" at INF, logged at 2026-12-06 16:04:10.498 -07:00, where the window reads its front before its look (D492, design 15.14.2's log).",
            Assert.Single(Judged(WaitedInFrontLog[0], WaitedInFrontLog[1], At1604("10.498", Look), WaitedInFrontLog[2])));

        var writtenAgain = Judged([.. InFrontLog, At1604("10.700", ColdHearing.StartFrontInFront, "DBG")]);
        Assert.Equal(2, writtenAgain.Count);
        Assert.Contains(writtenAgain, problem => problem.Contains("logged at 2026-12-06 16:04:10.700 -07:00 comes after the app's first start focus line", StringComparison.Ordinal));
        Assert.Contains(writtenAgain, problem => problem.StartsWith(neither, StringComparison.Ordinal));
    }

    /// <summary>
    /// A start in front whose look came before the window was in front, with a click on the title bar after the wait's line:
    /// the front line stamped before that click's down fails (the window comes in front by that click), the first click after
    /// the wait's line taken where a click before it came too; a click before the wait's line judges nothing, and a front line
    /// in the click's own millisecond counts as at or after it.
    /// </summary>
    [Fact]
    public void StartFrontProblems_fails_a_front_found_before_a_click_that_came_after_the_wait()
    {
        static IReadOnlyList<string> Judged(params DateTimeOffset[] clicksAt) => ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, clicksAt).Problems;

        const string beforeTheClick = "at start: the front lines: the front line \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00 is stamped before the click on the title bar at 2026-12-06 16:04:10.540 -07:00, which came after the wait's line \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00: after such a click the window comes in front by it (D492, design 15.14.4).";
        Assert.Equal(beforeTheClick, Assert.Single(Judged(Wall1604(10, 540.4))));
        Assert.Equal(beforeTheClick, Assert.Single(Judged(Wall1604(10, 100.2), Wall1604(10, 540.4), Wall1604(10, 900.0))));
        Assert.Empty(Judged(Wall1604(10, 100.2)));
        Assert.Empty(Judged(Wall1604(10, 530.9)));
    }

    /// <summary>
    /// The check's click before the first key (<c>EnsureForeground</c>'s, the rule's <c>checkClickAt</c>) is noted against
    /// the front line and never judged (D492, design 15.14.4; the review of the proof's side): the check clicks only when it
    /// finds the window behind just before the first key, which can be well after the window came in front, its wait ended
    /// and it left the front again. So a start in front in the second form holds with the check's click after the front
    /// line, with no click of the start's and with the start's click before the wait's line, and with the check's click
    /// between the wait's line and the front line, its order noted each time; the start's own click after the wait's line
    /// is judged as before, the check's click beside it; the start kept behind takes no check's click.
    /// </summary>
    [Fact]
    public void StartFrontProblems_notes_the_checks_click_and_judges_the_starts_alone()
    {
        var check = Wall1604(11, 400.0);
        const string waited = "at start: the front lines: the window waited 33 ms for its front, by the app's own count: \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00";
        const string secondForm = "at start: the front lines: the second form of a start in front, the look before the window was in front: \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00, then \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00; ";
        const string noStartClick = "no click of the start's on the title bar came after the wait's line (the window came in front by itself, by a click before that line or by the check's click, noted apart)";
        const string notJudged = " (to the millisecond, as the log cuts its stamps); not judged: the check clicks only when it finds the window behind just before the first key, which can be after the window came in front, its wait ended and it left the front again (D492, design 15.14.4)";
        const string checkAfter = "at start: the front lines: the check's click on the title bar before the first key, its call begun at 2026-12-06 16:04:11.400 -07:00, came after the wait's line, and the front line -870 ms from it" + notJudged;

        // The window came in front by itself after the look, and left the front before the check: no click of the start's.
        var byItself = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, [], check);
        Assert.Empty(byItself.Problems);
        Assert.Equal([waited, secondForm + noStartClick, checkAfter], byItself.Notes);

        // The start's click before the wait's line, the check's after the front line.
        var startBefore = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, [Wall1604(10, 100.2)], check);
        Assert.Empty(startBefore.Problems);
        Assert.Equal([waited, secondForm + noStartClick, checkAfter], startBefore.Notes);

        // The check's click between the wait's line and the front line: the window came in front by it.
        var broughtIn = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, [], Wall1604(10, 512.6));
        Assert.Empty(broughtIn.Problems);
        Assert.Equal(
            [
                waited,
                secondForm + noStartClick,
                "at start: the front lines: the check's click on the title bar before the first key, its call begun at 2026-12-06 16:04:10.512 -07:00, came after the wait's line, and the front line +18 ms from it" + notJudged,
            ],
            broughtIn.Notes);

        // The start's own click after the wait's line is judged as before, the check's click beside it.
        Assert.Equal(
            "at start: the front lines: the front line \"Start focus front: the window is in front after 33 ms.\" at INF, logged at 2026-12-06 16:04:10.530 -07:00 is stamped before the click on the title bar at 2026-12-06 16:04:10.540 -07:00, which came after the wait's line \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00: after such a click the window comes in front by it (D492, design 15.14.4).",
            Assert.Single(ColdHearing.StartFrontProblems("at start", WaitedInFrontLog, ColdFrontRule.InFront, [Wall1604(10, 540.4)], check).Problems));

        Assert.Throws<ArgumentException>(() => ColdHearing.StartFrontProblems("at the click", KeptBehindLog, ColdFrontRule.KeptBehind, [KeptBehindClick], check));
    }

    /// <summary>
    /// The start kept behind as D492 makes it (<see cref="ColdFrontRule.KeptBehind"/>): one wait's line before the click's
    /// down, one front line at or after it, the look's line after the front line: no problem; noted, the wait's age by the
    /// app's own count and the front line's time from the click's down on the wall clock.
    /// </summary>
    [Fact]
    public void StartFrontProblems_holds_a_start_kept_behind_by_its_wait_ended_after_the_click()
    {
        var judged = ColdHearing.StartFrontProblems("at the click", KeptBehindLog, ColdFrontRule.KeptBehind, [KeptBehindClick]);
        Assert.Empty(judged.Problems);
        Assert.Equal(
            [
                "at the click: the front lines: the window waited 2519 ms for its front, by the app's own count: \"Start focus front: the window is in front after 2519 ms.\" at INF, logged at 2026-12-06 16:04:13.031 -07:00",
                "at the click: the front lines: the start kept behind: the wait's line \"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:10.512 -07:00; the click's down at 2026-12-06 16:04:13.000 -07:00; the front line +31 ms from that down on the wall clock (the log cuts its stamps to whole milliseconds)",
            ],
            judged.Notes);
    }

    /// <summary>
    /// The start kept behind fails, one problem each: an in-front line (the app read itself in front at the look), no wait's
    /// line, two wait's lines, a wait's line after the click, the wait's line with no front line, two front lines, a front line
    /// before the click, the look's line before the front line; a front line stamped in the millisecond of the click's down
    /// counts as at or after it and holds. The rule needs the one click it is judged against.
    /// </summary>
    [Fact]
    public void StartFrontProblems_fails_a_start_kept_behind_read_in_front_or_out_of_order()
    {
        static IReadOnlyList<string> Judged(params string[] log) => ColdHearing.StartFrontProblems("at the click", log, ColdFrontRule.KeptBehind, [KeptBehindClick]).Problems;
        var (backend, wait, front, look) = (KeptBehindLog[0], KeptBehindLog[1], KeptBehindLog[2], KeptBehindLog[3]);
        const string waitWords = "\"Start focus front: the window is not in front; the start focus waits for its front.\" at INF, logged at 2026-12-06 16:04:";
        const string frontWords = "\"Start focus front: the window is in front after 2519 ms.\" at INF, logged at 2026-12-06 16:04:13.031 -07:00";

        Assert.Equal(
            "at the click: the front lines: \"Start focus front: the window is in front.\" at DBG, logged at 2026-12-06 16:04:10.511 -07:00: the app read its window in front at the look, where every read of the start found another window in front (D492, design 15.14.4).",
            Assert.Single(Judged(backend, At1604("10.511", ColdHearing.StartFrontInFront, "DBG"), wait, front, look)));
        Assert.Equal(
            "at the click: the front lines: the app's log holds no wait's line, \"Start focus front: the window is not in front; the start focus waits for its front.\", where a start kept behind writes it at INF as its wait for the front begins (D492, design 15.14.2's log).",
            Assert.Single(Judged(backend, front, look)));
        Assert.Equal(
            $"at the click: the front lines: 2 wait's lines in the app's log, where a start kept behind waits once, behind until its click (D492, design 15.14.4): {waitWords}10.512 -07:00; {waitWords}12.000 -07:00.",
            Assert.Single(Judged(backend, wait, At1604("12.000", ColdHearing.StartFrontNotInFront), front, look)));
        Assert.Equal(
            $"at the click: the front lines: the wait's line {waitWords}13.010 -07:00 is not stamped before the click's down at 2026-12-06 16:04:13.000 -07:00, where the window waits behind from its look until that click (D492, design 15.14.4).",
            Assert.Single(Judged(backend, At1604("13.010", ColdHearing.StartFrontNotInFront), front, look)));
        Assert.Equal(
            "at the click: the front lines: the app's log holds no front line, \"Start focus front: the window is in front after {n} ms.\", where the wait ends at the window's front, which the click on its title bar gives (D492, design 15.14.2's log).",
            Assert.Single(Judged(backend, wait, look)));
        Assert.Equal(
            $"at the click: the front lines: 2 front lines in the app's log, where the one wait ends once (D492, design 15.14.4): {frontWords}; \"Start focus front: the window is in front after 2528 ms.\" at INF, logged at 2026-12-06 16:04:13.040 -07:00.",
            Assert.Single(Judged(backend, wait, front, At1604("13.040", "Start focus front: the window is in front after 2528 ms."), look)));
        Assert.Equal(
            "at the click: the front lines: the front line \"Start focus front: the window is in front after 2478 ms.\" at INF, logged at 2026-12-06 16:04:12.990 -07:00 is stamped before the click's down at 2026-12-06 16:04:13.000 -07:00, where the window comes in front only by that click (D492, design 15.14.4).",
            Assert.Single(Judged(backend, wait, At1604("12.990", "Start focus front: the window is in front after 2478 ms."), look)));
        Assert.Equal(
            $"at the click: the front lines: {frontWords} comes after the app's first start focus line, \"Start focus: GitSetupWingetButton.\" at INF, logged at 2026-12-06 16:04:13.030 -07:00, where the window reads its front before its look (D492, design 15.14.2's log).",
            Assert.Single(Judged(backend, wait, At1604("13.030", Look), front)));

        // A front line in the millisecond of the click's down (13.000, the down at 13.000.3) counts as at or after it.
        Assert.Empty(Judged(backend, wait, At1604("13.000", "Start focus front: the window is in front after 2488 ms."), At1604("13.001", Look)));

        Assert.Throws<ArgumentException>(() => ColdHearing.StartFrontProblems("at the click", KeptBehindLog, ColdFrontRule.KeptBehind, []));
        Assert.Throws<ArgumentException>(() => ColdHearing.StartFrontProblems("at the click", KeptBehindLog, ColdFrontRule.KeptBehind, [KeptBehindClick, KeptBehindClick]));
    }

    /// <summary>
    /// For both rules: a line of the window's close, one of a failed read and one in no form each fail, at any level; the
    /// in-front line at INF and the wait's line or the front line at DBG each fail on their level; a log with the wait's line
    /// and the front line and no look's line holds under this rule, the want of the look's line noted (it is
    /// <see cref="ColdHearing.StartFocusProblems"/>' problem, which requires exactly one start focus line).
    /// </summary>
    [Fact]
    public void StartFrontProblems_fails_a_closed_wait_a_failed_read_a_wrong_level_and_a_line_in_no_form()
    {
        static IReadOnlyList<string> InFront(params string[] log) => ColdHearing.StartFrontProblems("at start", log, ColdFrontRule.InFront, []).Problems;
        static IReadOnlyList<string> KeptBehind(params string[] log) => ColdHearing.StartFrontProblems("at the click", log, ColdFrontRule.KeptBehind, [KeptBehindClick]).Problems;

        foreach (var level in new[] { "DBG", "INF" })
        {
            Assert.Equal(
                $"at start: the front lines: the app's log says that the window closed while the start focus waited for its front: \"Start focus front: the window closed before it came to the front.\" at {level}, logged at 2026-12-06 16:04:10.497 -07:00 (D492, design 15.14.2's log).",
                Assert.Single(InFront(InFrontLog[0], At1604("10.497", ColdHearing.StartFrontClosed, level), InFrontLog[1], InFrontLog[2])));
        }

        foreach (var level in new[] { "WRN", "INF" })
        {
            Assert.Equal(
                $"at start: the front lines: the app's log says that a read of the foreground failed and the start focus looked as if the window were in front: \"Start focus front: the foreground could not be read (Win32Exception); the start focus looks as if the window were in front.\" at {level}, logged at 2026-12-06 16:04:10.496 -07:00; the start's front cannot be vouched for (D492, design 15.14.2's log).",
                Assert.Single(InFront(InFrontLog[0], At1604("10.496", "Start focus front: the foreground could not be read (Win32Exception); the start focus looks as if the window were in front.", level), InFrontLog[1], InFrontLog[2])));
        }

        Assert.Equal(
            "at start: the front lines: a line of the app's log starts \"Start focus front: \" in none of design 15.14.2's forms: \"Start focus front: the window is in front at last.\" at DBG, logged at 2026-12-06 16:04:10.497 -07:00.",
            Assert.Single(InFront(InFrontLog[0], At1604("10.497", "Start focus front: the window is in front at last.", "DBG"), InFrontLog[1], InFrontLog[2])));
        Assert.Single(KeptBehind([.. KeptBehindLog[..3], At1604("13.031", ColdHearing.StartFrontClosed, "DBG"), KeptBehindLog[3]]));

        // The levels: the in-front line at DBG, the wait's line and the front line at INF.
        Assert.Equal(
            "at start: the front lines: \"Start focus front: the window is in front.\" at INF, logged at 2026-12-06 16:04:10.497 -07:00, where the app writes that line at DBG (D492, design 15.14.2's log).",
            Assert.Single(InFront(InFrontLog[0], At1604("10.497", ColdHearing.StartFrontInFront), InFrontLog[2])));
        Assert.Equal(
            "at start: the front lines: \"Start focus front: the window is not in front; the start focus waits for its front.\" at DBG, logged at 2026-12-06 16:04:10.497 -07:00, where the app writes that line at INF (D492, design 15.14.2's log).",
            Assert.Single(InFront(WaitedInFrontLog[0], At1604("10.497", ColdHearing.StartFrontNotInFront, "DBG"), WaitedInFrontLog[2], WaitedInFrontLog[3])));
        Assert.Equal(
            "at the click: the front lines: \"Start focus front: the window is in front after 2519 ms.\" at DBG, logged at 2026-12-06 16:04:13.031 -07:00, where the app writes that line at INF (D492, design 15.14.2's log).",
            Assert.Single(KeptBehind(KeptBehindLog[0], KeptBehindLog[1], At1604("13.031", "Start focus front: the window is in front after 2519 ms.", "DBG"), KeptBehindLog[3])));

        // No look's line: the front lines judged by their forms alone, the want noted.
        const string noLook = "the front lines: the app's log holds no start focus line, so its front lines are judged by their forms alone (the want of that line is the start focus's problem: StartFocusProblems requires exactly one)";
        var waitedNoLook = ColdHearing.StartFrontProblems("at start", WaitedInFrontLog[..3], ColdFrontRule.InFront, []);
        Assert.Empty(waitedNoLook.Problems);
        Assert.Contains($"at start: {noLook}", waitedNoLook.Notes);
        var behindNoLook = ColdHearing.StartFrontProblems("at the click", KeptBehindLog[..3], ColdFrontRule.KeptBehind, [KeptBehindClick]);
        Assert.Empty(behindNoLook.Problems);
        Assert.Contains($"at the click: {noLook}", behindNoLook.Notes);
    }

    /// <summary>
    /// <see cref="ColdStartSeen.FocusEventRequired"/> (the start kept behind from its click on; D492, design 15.14.4): no
    /// focus event of the app's onto the first button fails, where the look at the front gives it the focus; one passes and is
    /// noted; two fail, an event too many. Without it, none is allowed and noted as before.
    /// </summary>
    [Fact]
    public void StartFocusProblems_needs_one_focus_event_when_it_is_required()
    {
        Assert.Equal(
            "at the click: the start focus: no focus event of the app's onto GitSetupWingetButton at or after the click, where the look at the front gives it the focus (D492, design 15.14.2's S2).",
            Assert.Single(ColdHearing.StartFocusProblems("at the click", Seen() with { FocusEventRequired = true }, F.WingetId, Message).Problems));

        var once = ColdHearing.StartFocusProblems("at the click", Seen(OntoButton(4130)) with { FocusEventRequired = true }, F.WingetId, Message);
        Assert.Empty(once.Problems);
        Assert.Contains("at the click: the start focus: 1 focus event(s) of the app's onto GitSetupWingetButton, at 4130 ms on the listener's clock", once.Notes);

        ColdEvent[] twice = [OntoButton(4130), OntoButton(4210)];
        Assert.Equal(
            $"at the click: the start focus: an event too many: 2 focus events onto GitSetupWingetButton, where the look at the front gives it the focus once (D492, design 15.14.2's S2): {ColdHearing.Brief(twice[0])}; {ColdHearing.Brief(twice[1])}.",
            Assert.Single(ColdHearing.StartFocusProblems("at the click", Seen(twice) with { FocusEventRequired = true }, F.WingetId, Message).Problems));

        Assert.Empty(ColdHearing.StartFocusProblems("at the click", Seen(), F.WingetId, Message).Problems);
    }

    /// <summary>
    /// The start kept behind as D490 made it (the cold listener's run of 2026-12-06 at 16:04 on 140d794, as made-up events:
    /// one focus event of the app's onto the winget button 0.4 s after the window's first sight, at 1,000 ms on the
    /// listener's clock; the look's line before the click; nothing after the click) fails the new rules on both sides of
    /// the click: before it the focus event behind, the look's line behind and the missing wait's line; after it the missing
    /// focus event (<see cref="ColdStartSeen.FocusEventRequired"/>) and the missing front lines (<see cref="ColdFrontRule.KeptBehind"/>).
    /// </summary>
    [Fact]
    public void The_start_kept_behind_as_D490_made_it_fails_before_and_after_the_click()
    {
        var behind = OntoButton(1400);
        string[] log = [At1604("10.101", Backend), At1604("10.398", Look)];

        var before = ColdHearing.BeforeTheClickProblems("before the click", [behind], log).Problems;
        Assert.Equal(3, before.Count);
        Assert.StartsWith("before the click: 1 focus event(s) of the app's while the window was behind, where the start focus waits for the window's front", before[0], StringComparison.Ordinal);
        Assert.StartsWith("before the click: the app's log just before the click holds 1 start focus line(s), where the look runs only once the window is in front", before[1], StringComparison.Ordinal);
        Assert.StartsWith("before the click: the app's log just before the click holds no wait's line", before[2], StringComparison.Ordinal);

        var after = ColdHearing.StartFocusProblems("at the click", new ColdStartSeen([], WingetFocused, [ScrollPane, Screen], log, FocusEventRequired: true), F.WingetId, Message).Problems;
        Assert.StartsWith("at the click: the start focus: no focus event of the app's onto GitSetupWingetButton at or after the click", Assert.Single(after), StringComparison.Ordinal);

        var front = ColdHearing.StartFrontProblems("at the click", log, ColdFrontRule.KeptBehind, [Wall1604(13, 100.0)]).Problems;
        Assert.Equal(2, front.Count);
        Assert.StartsWith("at the click: the front lines: the app's log holds no wait's line", front[0], StringComparison.Ordinal);
        Assert.StartsWith("at the click: the front lines: the app's log holds no front line", front[1], StringComparison.Ordinal);
    }

    // ---- The palette's words, phase 6's K10 entries (design 15.4.4 fact 6, 15.4.9) ----

    [Fact]
    public void The_palettes_opening_and_moves_are_phase_6s_first_three_entries_and_their_words_the_apps_join()
    {
        var fetch = PartK.OpsCommands[0];
        var pull = PartK.OpsCommands[1];
        var push = PartK.OpsCommands[2];
        Assert.Equal((fetch.Label, fetch.Key), (U.PaletteOpening.Label, U.PaletteOpening.KeyText));
        Assert.Equal(
            [("Down", pull.Label, pull.Key), ("Down", push.Label, push.Key), ("Up", pull.Label, pull.Key)],
            U.PaletteMoves.Select(move => (move.Key, move.Label, move.KeyText)));
        Assert.Equal(U.PaletteQueryLabels[0], fetch.Label);

        Assert.Equal("Fetch all remotes, Ctrl+Shift+F", U.PaletteOpening.Words);
        Assert.Equal(U.PaletteWords(fetch.Label, fetch.Key), U.PaletteOpening.Words);
        Assert.Equal(["Pull, Ctrl+Shift+L", "Push, Ctrl+Shift+K", "Pull, Ctrl+Shift+L"], U.PaletteMoves.Select(move => move.Words));

        // A disabled entry speaks its reason after its key: K10's seventh, Undo.
        var undo = PartK.OpsCommands[6];
        Assert.Equal("Undo, Ctrl+Z, Nothing to undo", U.PaletteWords(undo.Label, undo.Key, undo.Reason));
    }

    [Fact]
    public void The_palettes_opening_is_one_N_after_the_boxs_focus_and_a_move_ImportantMostRecent()
    {
        ColdExpectation opening = new(U.PaletteOpening.Words, ColdHeard.Notification, U.Activities.Palette, U.Processings.MostRecent);
        ColdEvent[] opened =
        [
            FocusOn(U.PaletteBoxId, "Edit", "TextBox", "Search commands", 1000),
            Said(U.PaletteOpening.Words, 1040, U.Activities.Palette, U.Processings.MostRecent),
        ];
        Assert.Empty(ColdHearing.OneChannelProblems("Ctrl+Shift+P", opened, opening, [.. U.PaletteMoves.Select(move => move.Words)]));

        ColdExpectation down = new(U.PaletteMoves[0].Words, ColdHeard.Notification, U.Activities.Palette, U.Processings.ImportantMostRecent);
        Assert.Empty(ColdHearing.OneChannelProblems("Down", [Said(U.PaletteMoves[0].Words, 1040, U.Activities.Palette, U.Processings.ImportantMostRecent)], down, []));
        Assert.Equal(
            "Down: one channel: the notification \"Pull, Ctrl+Shift+L\" has the processing MostRecent, not ImportantMostRecent.",
            Assert.Single(ColdHearing.OneChannelProblems("Down", [Said(U.PaletteMoves[0].Words, 1040, U.Activities.Palette, U.Processings.MostRecent)], down, [])));
    }

    // ---- The walk, the rows' words, the labels, the ids read raw ----

    [Fact]
    public void The_two_rows_part_U_does_not_name_have_the_reports_words_in_part_Us_form()
    {
        // The report's step 7 and step 5 (docs/test-reports/phase-8a.md), with the dates of its "Scenarios and
        // sessions": the form of part U's rows, as Alpha one (no label) and Main work (a tag last) have it.
        Assert.Equal("Add core, Test Author, 2026-01-01 12:01, tag v1.0", ColdHearing.AddCoreWords);
        Assert.Equal("Initial commit, Test Author, 2026-01-01 12:00", ColdHearing.InitialCommitWords);
        Assert.StartsWith("Alpha one, Test Author, 2026-01-01 ", U.AlphaOne.Name, StringComparison.Ordinal);
        Assert.EndsWith(", tag v1.1", U.MainWork.Name, StringComparison.Ordinal);
    }

    [Fact]
    public void The_property_ids_read_raw_are_the_SDKs_and_none_is_SelectionContainer()
    {
        // UIAutomationClient.h: UIA_SelectionItemSelectionContainerPropertyId 30080, UIA_PositionInSetPropertyId 30152,
        // UIA_SizeOfSetPropertyId 30153, by their names in the Interop assembly FlaUI ships (no UI Automation call).
        Assert.Equal(30152, RealApp.ColdListener.PositionInSetPropertyId);
        Assert.Equal(30153, RealApp.ColdListener.SizeOfSetPropertyId);
        Assert.Equal(30080, RealApp.ColdListener.SelectionContainerPropertyId);
        Assert.DoesNotContain(RealApp.ColdListener.SelectionContainerPropertyId, new[] { RealApp.ColdListener.PositionInSetPropertyId, RealApp.ColdListener.SizeOfSetPropertyId });
    }

    [Fact]
    public void The_walk_of_steps_3_to_8_lands_on_the_reports_rows()
    {
        var walk = ColdHearing.Steps3To8(lastRow: 8, headRow: U.MainWork.DisplayRow);

        Assert.Equal(22, walk.Count);
        Assert.Equal([3, 3, 3, 3, 4, 5, 5, 5, 6, 6, 6, 6, 6, 6, 7, 8, 8, 8, 8, 8, 8, 8], walk.Select(move => move.Step));
        Assert.Equal(
            ["Down", "Down", "Down", "Down", "Down", "Home", "End", "PageDown", "Up", "Up", "Up", "Up", "Shift+Down", "Shift+Down", "Down", "Up", "Up", "Up", "Up", "Up", "Up", "Up"],
            walk.Select(move => move.Key));
        Assert.Equal([0, 1, 2, 3, 4, 0, 8, null, 7, 6, 5, 4, 5, 6, 7, 6, 5, 4, 3, 2, 1, 0], walk.Select(move => move.Row));

        // The report's rows: step 3's four from the working-changes row, HEAD's row at step 4, step 6's two
        // Shift+Downs onto Alpha two and Alpha one (part U's OpsMoves), step 8 ending on the working-changes row.
        Assert.Equal(
            [U.WorkingRow.DisplayRow, U.Stash.DisplayRow, U.ConflictingChange.DisplayRow, U.FastForwardMe.DisplayRow, U.MainWork.DisplayRow],
            walk.Take(5).Select(move => move.Row!.Value));
        Assert.Equal(
            U.OpsMoves.Where(move => move.Key == "Shift+Down").Select(move => move.Row.DisplayRow),
            walk.Where(move => move.Key == ColdHearing.ShiftDown).Select(move => move.Row!.Value));
        Assert.Equal(U.WorkingRow.DisplayRow, walk[^1].Row);
    }

    [Fact]
    public void The_labels_of_a_commit_are_in_drawing_order_with_HEADs_branch_current()
    {
        var labels = ColdHearing.LabelsOf(["refs/tags/v1.1", "refs/remotes/origin/main", "refs/heads/main", "refs/remotes/origin/HEAD", "refs/stash", " "], "main");
        Assert.Equal(
            [new RefLabel("main", RefLabelKind.CurrentBranch, "refs/heads/main"), new RefLabel("origin/main", RefLabelKind.RemoteBranch, "refs/remotes/origin/main"), new RefLabel("v1.1", RefLabelKind.Tag, "refs/tags/v1.1")],
            labels);

        var alpha = ColdHearing.LabelsOf(["refs/remotes/origin/feature/alpha", "refs/heads/feature/alpha"], "main");
        Assert.Equal([RefLabelKind.LocalBranch, RefLabelKind.RemoteBranch], alpha.Select(label => label.Kind));
        Assert.Equal(["feature/alpha", "origin/feature/alpha"], alpha.Select(label => label.Text));
        Assert.Empty(ColdHearing.LabelsOf([], "main"));
    }

    // ---- run.txt's words ----

    [Fact]
    public void An_event_in_words_names_its_kind_sender_live_setting_runtime_id_and_what_it_speaks()
    {
        var mark = TimeSpan.FromSeconds(1);
        var focus = ColdHearing.Describe(FocusOntoRow, mark, counted: true);
        Assert.StartsWith("+40 ms Focus from GraphSelectedRow (ListItem, class CommitGraphRow) \"Working changes\", live setting Off, runtime id 3.1234, read at +50 ms", focus, StringComparison.Ordinal);
        Assert.Contains("PositionInSet not supported, SizeOfSet not supported, SelectionItem.IsSelected true", focus, StringComparison.Ordinal);
        Assert.EndsWith("(F) speaks \"Working changes\" [COUNTED]", focus, StringComparison.Ordinal);
        Assert.DoesNotContain("help text", focus, StringComparison.Ordinal);

        // The typed read stands beside the raw one, for the record.
        var live = ColdHearing.Describe(PoliteRow with { LiveSettingTyped = "Polite" }, mark, counted: false);
        Assert.Contains("\"Working changes\", live setting Polite (FlaUI's typed read Polite), runtime id 3.1234", live, StringComparison.Ordinal);

        var notification = ColdHearing.Describe(Notification, mark, counted: false);
        Assert.Contains("notification kind ActionCompleted, processing MostRecent, display string \"Working changes\", activity id \"VisualCommit.GraphRow\"", notification, StringComparison.Ordinal);
        Assert.DoesNotContain("[COUNTED]", notification, StringComparison.Ordinal);

        var structure = ColdHearing.Describe(PoliteRow with { Kind = ColdEventKind.Structure, Detail = "ChildrenInvalidated" }, mark, counted: false);
        Assert.EndsWith("; ChildrenInvalidated; speaks nothing by the rules", structure, StringComparison.Ordinal);

        Assert.Equal("+40 ms Focus from another process (804), not the app's", ColdHearing.Describe(FocusOntoRow with { FromApp = false, ProcessId = 804 }, mark, counted: false));

        // An event before the mark (the front's review, N4): its sign written once, never "+-147 ms".
        Assert.Equal("-147 ms Focus from another process (804), not the app's", ColdHearing.Describe(FocusOntoRow with { FromApp = false, ProcessId = 804, At = mark - Ms(147) }, mark, counted: false));
        Assert.StartsWith("-147 ms Focus from GraphSelectedRow (ListItem, class CommitGraphRow) \"Working changes\", live setting Off, runtime id 3.1234, read at -137 ms", ColdHearing.Describe(FocusOntoRow with { At = mark - Ms(147), ReadAt = mark - Ms(137) }, mark, counted: false), StringComparison.Ordinal);
        Assert.Equal(["+147 ms", "-147 ms", "+0 ms"], new[] { 147.0, -147.0, 0.0 }.Select(ColdHearing.SignedMilliseconds));
        Assert.Equal(
            "LiveRegion from GraphSelectedRow \"Working changes\" (live setting Polite); Structure ChildrenInvalidated from GraphRows; 1 from other processes",
            ColdHearing.Briefly([PoliteRow, PoliteRow with { Kind = ColdEventKind.Structure, AutomationId = U.GraphRowsId, Detail = "ChildrenInvalidated" }, FocusOntoRow with { FromApp = false }]));
        Assert.Equal("none", ColdHearing.Briefly([]));
    }

    [Fact]
    public void A_focus_events_help_text_is_in_its_words_after_its_name()
    {
        var mark = TimeSpan.FromSeconds(1);
        Assert.StartsWith(
            $"+40 ms Focus from GraphSelectedRow (ListItem, class CommitGraphRow) \"{U.MainWork.Name}\", help text \"{U.MainWork.Hint}\", live setting Off, runtime id 3.1234, read at +50 ms",
            ColdHearing.Describe(FocusOntoRow with { Name = U.MainWork.Name, HelpText = U.MainWork.Hint }, mark, counted: true),
            StringComparison.Ordinal);

        // The entry row's empty hint is written as read; a button's help text (D463 (3)) the same way.
        Assert.Contains("\"Working changes\", help text \"\", live setting Off", ColdHearing.Describe(FocusOntoRow with { HelpText = string.Empty }, mark, counted: false), StringComparison.Ordinal);
        Assert.Contains(
            "Focus from GitSetupCheckAgainButton (Button, class Button) \"Check again\", help text \"Git was not found\", live setting Off",
            ColdHearing.Describe(FocusOn("GitSetupCheckAgainButton", "Button", "Button", "Check again", 1040) with { HelpText = "Git was not found" }, mark, counted: false),
            StringComparison.Ordinal);
    }

    [Fact]
    public void A_notification_from_another_process_keeps_its_own_arguments_in_words()
    {
        var other = ColdHearing.Describe(Notification with { FromApp = false, ProcessId = 804 }, TimeSpan.FromSeconds(1), counted: false);
        Assert.Equal(
            "+40 ms Notification from another process (804), not the app's; notification kind ActionCompleted, processing MostRecent, display string \"Working changes\", activity id \"VisualCommit.GraphRow\"",
            other);
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(Notification with { FromApp = false, ProcessId = 804 }));
    }

    [Fact]
    public void A_sender_whose_process_could_not_be_read_is_described_by_its_own_properties_and_never_counted()
    {
        var lost = Notification with { FromApp = false, ProcessId = null, AutomationId = "Announcer", ControlType = "Pane", ReadAt = TimeSpan.FromMilliseconds(1046) };
        var words = ColdHearing.Describe(lost, TimeSpan.FromSeconds(1), counted: false);
        Assert.StartsWith("+40 ms Notification from a sender whose process could not be read (process unreadable): Announcer (Pane, class none) \"\", live setting Off, runtime id , read at +46 ms", words, StringComparison.Ordinal);
        Assert.Contains("display string \"Working changes\", activity id \"VisualCommit.GraphRow\"", words, StringComparison.Ordinal);
        Assert.EndsWith("; never counted: its process is not known to be the app's", words, StringComparison.Ordinal);

        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(lost));
        Assert.False(ColdHearing.Counts(lost, Words));
        Assert.False(ColdHearing.Counts(PoliteRow with { FromApp = false, ProcessId = null }, Words));
        Assert.Equal(
            "Notification \"Working changes\" from Announcer (process unreadable); 1 from other processes",
            ColdHearing.Briefly([lost, Notification with { FromApp = false, ProcessId = 804 }]));
    }

    [Fact]
    public void Values_are_put_into_words_without_asking_UI_Automation()
    {
        Assert.Equal("Off", ColdHearing.LiveSettingName(0));
        Assert.Equal("Polite", ColdHearing.LiveSettingName(1));
        Assert.Equal("Assertive", ColdHearing.LiveSettingName(2));
        Assert.Equal("7", ColdHearing.LiveSettingName(7));
        Assert.Equal("3.42.7", ColdHearing.Words(new[] { 3, 42, 7 }));
        Assert.Equal("an array of 2", ColdHearing.Words(new object[] { "a", "b" }));
        Assert.Equal("true", ColdHearing.Words(true));
        Assert.Equal("null", ColdHearing.Words(null));
        Assert.Equal("1.5", ColdHearing.Words(1.5));
    }

    [Fact]
    public void A_live_setting_read_raw_is_put_into_words_by_the_rules_mapping()
    {
        // The listener reads LiveSetting raw (GetCurrentPropertyValueEx gives the VT_I4 as a boxed int) and judges (L) by
        // these words; a value no setting has is kept as it came and never reads as Polite.
        Assert.Equal(ColdHeard.LiveRegion, ColdHearing.Speaks(PoliteRow with { LiveSetting = ColdHearing.LiveSettingName(1) }));
        Assert.Equal(ColdHeard.LiveRegion, ColdHearing.Speaks(PoliteRow with { LiveSetting = ColdHearing.LiveSettingName(2) }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(PoliteRow with { LiveSetting = ColdHearing.LiveSettingName(0) }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(PoliteRow with { LiveSetting = ColdHearing.LiveSettingName(3) }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(PoliteRow with { LiveSetting = "not supported" }));
        Assert.Equal(ColdHeard.None, ColdHearing.Speaks(PoliteRow with { LiveSetting = ColdHearing.LiveSettingName(null) }));
    }

    // ---- The verdict (design 15.4.2, 15.4.5) ----

    [Fact]
    public void The_control_held_says_what_was_read_what_was_done_and_the_one_kind_heard()
    {
        Assert.Equal(
            "after OperationStatus was read on purpose, a second fetch gave exactly one notification (N) and no live region, and its live setting read Off.",
            ColdHearing.ControlHeld(U.OperationStatusId, "a second fetch", ColdHeard.Notification));
        Assert.Equal(
            "after GraphRows' first child was read on purpose, Up gave exactly one focus event onto the row (F) and no live region, and its live setting read Off.",
            ColdHearing.ControlHeld("GraphRows' first child", "Up", ColdHeard.Focus));
    }

    [Fact]
    public void The_verdict_tells_a_cold_failure_beside_a_one_channel_control_that_held_as_the_apps()
    {
        var held = ColdHearing.ControlHeld("GraphRows' first child", "Up", ColdHeard.Focus);
        Assert.Equal(string.Empty, ColdHearing.Verdict("the rows", [], [], held));

        var failed = ColdHearing.Verdict("the rows", ["step 2, F6 2: one channel: an event missing: …"], [], held);
        Assert.Equal(
            "COLD PART (the rows): FAILED, 1 problem(s); a screen reader that never reads below what it is handed does not hear it there on exactly one channel:\n"
            + "  - step 2, F6 2: one channel: an event missing: …\n"
            + "CONTROL (one channel): held: after GraphRows' first child was read on purpose, Up gave exactly one focus event onto the row (F) and no live region, and its live setting read Off. The listener hears the element on one channel once it has been read, so the failure above is the app's, not the listener's.",
            failed);
        Assert.DoesNotContain("WARM CONTROL", failed, StringComparison.Ordinal);
    }

    [Fact]
    public void The_verdict_of_a_control_that_failed_says_a_client_that_read_the_element_hears_it_twice_or_not_at_all()
    {
        var verdict = ColdHearing.Verdict("the status bar's fetch", [], ["control, a second fetch: one channel: a second channel: …"], string.Empty);

        Assert.StartsWith("COLD PART (the status bar's fetch): held, every step heard on exactly one channel, as a screen reader that never reads below what it is handed would hear it.\n", verdict, StringComparison.Ordinal);
        Assert.EndsWith(
            "CONTROL (one channel): FAILED, 1 problem(s): a client that has read the element hears it twice, or not at all:\n  - control, a second fetch: one channel: a second channel: …",
            verdict,
            StringComparison.Ordinal);

        var both = ColdHearing.Verdict("the status bar's fetch", ["the cold fetch: one channel: an event missing: …"], ["control: one channel: an event missing: …"], string.Empty);
        Assert.Contains("COLD PART (the status bar's fetch): FAILED, 1 problem(s)", both, StringComparison.Ordinal);
        Assert.Contains("CONTROL (one channel): FAILED, 1 problem(s)", both, StringComparison.Ordinal);
        Assert.DoesNotContain("the failure above is the app's", both, StringComparison.Ordinal);
    }

    [Fact]
    public void A_control_that_was_not_run_fails_the_verdict_and_says_why_even_after_a_cold_part_that_held()
    {
        var stopped = ColdHearing.Verdict("the rows", ["step 2: 6 F6 presses gave no focus event from the app onto GraphSelectedRow"], [], string.Empty, "the focus never reached the row");
        Assert.Contains("COLD PART (the rows): FAILED, 1 problem(s)", stopped, StringComparison.Ordinal);
        Assert.Contains("CONTROL (one channel): NOT RUN: the focus never reached the row. Without it the cold part's result cannot be told from a deaf listener's.", stopped, StringComparison.Ordinal);
        Assert.DoesNotContain("CONTROL (one channel): held", stopped, StringComparison.Ordinal);
        Assert.DoesNotContain("twice, or not at all", stopped, StringComparison.Ordinal);

        var heldAlone = ColdHearing.Verdict("the rows", [], [], string.Empty, "the app's window is not the foreground window, so no key is sent");
        Assert.NotEqual(string.Empty, heldAlone);
        Assert.StartsWith("COLD PART (the rows): held", heldAlone, StringComparison.Ordinal);
        Assert.Contains("CONTROL (one channel): NOT RUN: the app's window is not the foreground window", heldAlone, StringComparison.Ordinal);
    }

    [Fact]
    public void A_control_that_gave_no_held_line_and_no_problem_fails_the_verdict_as_not_run()
    {
        var verdict = ColdHearing.Verdict("the rows", [], [], string.Empty);
        Assert.Equal(
            "COLD PART (the rows): held, every step heard on exactly one channel, as a screen reader that never reads below what it is handed would hear it.\n"
            + "CONTROL (one channel): NOT RUN: the control gave no held line and no problem. Without it the cold part's result cannot be told from a deaf listener's.",
            verdict);
        Assert.Contains("NOT RUN: the control gave no held line", ColdHearing.Verdict("the rows", [], [], "  "), StringComparison.Ordinal);
    }

    [Fact]
    public void The_verdict_words_a_fact_not_cold_by_design_the_notices_control_that_hears_and_a_fact_with_no_control()
    {
        // The rows found through UI Automation (Cold_ref_click): its steps are not called cold.
        var refs = ColdHearing.Verdict("a branch clicked", ["a click on main: one channel: an event missing: …"], [], "after … a click on main gave exactly one notification (N) …", kind: ColdVerdictKind.WarmStepsWithControl);
        Assert.StartsWith("STEPS (a branch clicked, not cold by design): FAILED, 1 problem(s); not heard there on exactly one channel:\n", refs, StringComparison.Ordinal);
        Assert.DoesNotContain("never reads below", refs, StringComparison.Ordinal);
        Assert.EndsWith("so the failure above is the app's, not the listener's.", refs, StringComparison.Ordinal);
        Assert.Equal(string.Empty, ColdHearing.Verdict("a branch clicked", [], [], "held", kind: ColdVerdictKind.WarmStepsWithControl));

        // The notice's control, a second unanswered try, hears the status once more since D489: a held control vouches for
        // the listener's hearing, as any one-channel control does.
        var notice = ColdHearing.Verdict("the notice's status", ["Enter on Try again: one channel: an event missing: …"], [], "after InstanceNoticeStatus was read on purpose, … gave exactly one notification (N) …");
        Assert.Contains("COLD PART (the notice's status): FAILED, 1 problem(s)", notice, StringComparison.Ordinal);
        Assert.EndsWith("so the failure above is the app's, not the listener's.", notice, StringComparison.Ordinal);

        // No control of its own (the fallback's): its steps not called cold, the reason given, nothing vouched for.
        const string why = "the fact is warm by design, and it is the listener's hearing of (L) in every pass.";
        Assert.Equal(string.Empty, ColdHearing.Verdict("the polite live regions", [], [], why, kind: ColdVerdictKind.WarmWithoutControl));
        Assert.Equal(
            "STEPS (the polite live regions, not cold by design): FAILED, 1 problem(s); not heard there on exactly one channel:\n"
            + "  - F3: one channel: an event missing: …\n"
            + "CONTROL: none: " + why,
            ColdHearing.Verdict("the polite live regions", ["F3: one channel: an event missing: …"], [], why, kind: ColdVerdictKind.WarmWithoutControl));
    }

    /// <summary>
    /// <c>Cold_first_run</c>'s verdict (design 15.13.4): its steps are counted as cold steps, and a control that held,
    /// beside a cold part that failed, adds that it ran after a client had reached the app, in place of the sentence that
    /// makes the failure the app's; a cold part that held and a control that held give no verdict to write, and a control
    /// that failed is worded as any one-channel control's.
    /// </summary>
    [Fact]
    public void The_verdict_of_a_fact_whose_control_ran_after_the_start_does_not_say_whose_the_failure_is()
    {
        Assert.Equal("The control ran after a client had reached the app, so it does not say whose a failure at the start is.", ColdHearing.LateControlHeld);
        const string held = "after GitSetupTitle and GitSetupError were read on purpose, … no live region.";
        var failed = ColdHearing.Verdict("the first-run screen, steps 20 to 21a", ["at start: the start focus: UI Automation's focused element was not read …"], [], held, kind: ColdVerdictKind.ColdWithLateControl);
        Assert.Equal(
            "COLD PART (the first-run screen, steps 20 to 21a): FAILED, 1 problem(s); a screen reader that never reads below what it is handed does not hear it there on exactly one channel:\n"
            + "  - at start: the start focus: UI Automation's focused element was not read …\n"
            + "CONTROL (one channel): held: after GitSetupTitle and GitSetupError were read on purpose, … no live region. The control ran after a client had reached the app, so it does not say whose a failure at the start is.",
            failed);
        Assert.DoesNotContain("the failure above is the app's", failed, StringComparison.Ordinal);
        Assert.DoesNotContain("not cold by design", failed, StringComparison.Ordinal);

        Assert.Equal(string.Empty, ColdHearing.Verdict("the first-run screen, steps 20 to 21a", [], [], held, kind: ColdVerdictKind.ColdWithLateControl));

        var control = ColdHearing.Verdict("the first-run screen, steps 20 to 21a", [], ["control: one channel: an event missing: …"], string.Empty, kind: ColdVerdictKind.ColdWithLateControl);
        Assert.Equal(
            "COLD PART (the first-run screen, steps 20 to 21a): held, every step heard on exactly one channel, as a screen reader that never reads below what it is handed would hear it.\n"
            + "CONTROL (one channel): FAILED, 1 problem(s): a client that has read the element hears it twice, or not at all:\n"
            + "  - control: one channel: an event missing: …",
            control);
        Assert.DoesNotContain(ColdHearing.LateControlHeld, control, StringComparison.Ordinal);
    }

    [Fact]
    public void A_fact_with_the_backend_finds_the_backends_line_among_the_speech_lines()
    {
        Assert.Equal("speech: notifications for the window 0x", ColdHearing.BackendLine);
        Assert.Contains(ColdHearing.SpeechLines(LogLines()), line => line.Contains(ColdHearing.BackendLine, StringComparison.Ordinal));
        Assert.DoesNotContain(ColdHearing.SpeechLines(LogLines().Skip(1)), line => line.Contains(ColdHearing.BackendLine, StringComparison.Ordinal));
    }

    // ---- The facts' order (Phase8aColdOrder; design 15.4.3) ----

    [Fact]
    public void The_order_names_the_nine_facts_of_the_designs_table_the_start_kept_behind_and_the_start_met_while_registering_each_once()
    {
        // Design 15.4.4's table, and after its fact 7 the start kept behind (the lead's ruling R2 of D487), then the start met
        // by a client still registering (the lead's ruling 10.9 of ruling 125): eleven launches (D477 as D490 amends it).
        Assert.Equal(
            ["Cold_rows", "Cold_tab_switch", "Cold_row_elsewhere", "Cold_ref_click", "Cold_status_bar", "Cold_palette", "Cold_first_run", "Cold_first_run_behind", "Cold_first_run_registering", "Cold_notice_status", "Fallback_live_regions"],
            ColdHearing.FactOrder);
        Assert.Equal(11, ColdHearing.FactOrder.Count);
        Assert.Equal(ColdHearing.FactOrder.Count, ColdHearing.FactOrder.Distinct(StringComparer.Ordinal).Count());
    }

    /// <summary>
    /// The order names exactly the <c>[Fact]</c>s of <see cref="Phase8aColdListener"/>, each once, and the class runs them
    /// by <c>Phase8aColdOrder</c> (design 15.4.3), as <see cref="Phase8aOrderTests"/> holds <see cref="Phase8aOrder"/>: no
    /// fact runs outside the order, and the order names no method that is not a fact.
    /// </summary>
    [Fact]
    public void The_order_names_exactly_the_listeners_facts_and_orders_its_class()
    {
        var facts = typeof(Phase8aColdListener).GetMethods()
            .Where(method => method.GetCustomAttributes(inherit: true).OfType<IFactAttribute>().Any())
            .Select(method => method.Name)
            .ToList();
        Assert.Equal(ColdHearing.FactOrder.Order(StringComparer.Ordinal), facts.Order(StringComparer.Ordinal));

        var orderer = Assert.Single(typeof(Phase8aColdListener).GetCustomAttributes(inherit: false).OfType<TestCaseOrdererAttribute>());
        Assert.Equal("Phase8aColdOrder", orderer.OrdererType.Name);
        Assert.True(typeof(ITestCaseOrderer).IsAssignableFrom(orderer.OrdererType), $"{orderer.OrdererType} is no ITestCaseOrderer.");
    }

    // ---- Made-up events ----

    private static TimeSpan Ms(double milliseconds) => TimeSpan.FromMilliseconds(milliseconds);

    /// <summary>A made-up log line's time stamp: 2026-11-30 21:<paramref name="minute"/>:<paramref name="second"/>.<paramref name="millisecond"/> at the offset -07:00.</summary>
    private static DateTimeOffset Stamp(int minute, int second, int millisecond) => new(2026, 11, 30, 21, minute, second, millisecond, TimeSpan.FromHours(-7));

    /// <summary>An (F) from the app onto the row with <paramref name="words"/>, at <paramref name="at"/> ms, from the cursor <paramref name="runtimeId"/>.</summary>
    private static ColdEvent Onto(string words, double at, string runtimeId = CursorA, bool selected = true, string live = "Off") =>
        FocusOntoRow with { Name = words, At = Ms(at), ReadAt = Ms(at + 3), RuntimeId = runtimeId, IsSelected = selected ? "true" : "false", LiveSetting = live };

    /// <summary>An (N) from the speech window with <paramref name="words"/>, at <paramref name="at"/> ms.</summary>
    private static ColdEvent Said(string words, double at, string activity = U.Activities.GraphRow, string processing = U.Processings.MostRecent) =>
        Spoken with { DisplayString = words, At = Ms(at), ReadAt = Ms(at + 2), ActivityId = activity, NotificationProcessing = processing };

    /// <summary>A LiveRegionChanged from the app's element <paramref name="id"/> named <paramref name="words"/>, at <paramref name="at"/> ms: the row's, or a text's.</summary>
    private static ColdEvent Live(string words, double at, string id = U.SelectedRowId, string live = "Polite") =>
        PoliteRow with
        {
            Name = words,
            At = Ms(at),
            ReadAt = Ms(at + 4),
            AutomationId = id,
            ControlType = id == U.SelectedRowId ? "ListItem" : "Text",
            ClassName = id == U.SelectedRowId ? U.SelectedRowClass : "TextBlock",
            LiveSetting = live,
        };

    /// <summary>A focus event from the app onto an element that is not the row, at <paramref name="at"/> ms.</summary>
    private static ColdEvent FocusOn(string id, string controlType, string className, string name, double at) => new()
    {
        Kind = ColdEventKind.Focus,
        At = Ms(at),
        ReadAt = Ms(at + 3),
        ProcessId = 4242,
        FromApp = true,
        AutomationId = id,
        ControlType = controlType,
        ClassName = className,
        Name = name,
        LiveSetting = "Off",
        RuntimeId = "42.4329208.4.21147935",
    };

    /// <summary>A StructureChanged from the graph at <paramref name="at"/> ms: recorded, never counted.</summary>
    private static ColdEvent Structure(double at) =>
        PoliteRow with { Kind = ColdEventKind.Structure, AutomationId = U.GraphRowsId, ControlType = "List", ClassName = "CommitGraphControl", Name = U.GraphName, LiveSetting = "Off", Detail = "ChildrenInvalidated", At = Ms(at) };

    /// <summary>
    /// Log lines as FileAppLog writes them: two speech entries, another entry, a speech Warning with its exception's two
    /// lines (one holding an expected word, made up), and another entry with a line of its own after it.
    /// </summary>
    private static string[] LogLines() =>
    [
        "2026-11-30 12:00:01.123 -07:00 [INF] speech: notifications for the window 0x1C0B9E (MainWindow).",
        "2026-11-30 12:00:02.000 -07:00 [DBG] speech: VisualCommit.GraphRow: raised, 98 characters, MostRecent, hr=0x00000000, consulted (OOHOOO).",
        "2026-11-30 12:00:03.000 -07:00 [INF] ops: Fetch: Succeeded after 1007 ms: Fetched from all remotes",
        "2026-11-30 12:00:04.000 -07:00 [WRN] speech: VisualCommit.Palette: failed (COMException); the window's live regions speak from now on.",
        "System.Runtime.InteropServices.COMException (0x80040201): Pull, Ctrl+Shift+L",
        "   at VisualCommit.App.Accessibility.Win32.UiaSpeechRaiser.Raise(SpeechRequest request)",
        "2026-11-30 12:00:05.000 -07:00 [DBG] ops: loaded 9 rows",
        "   at Something.Else()",
    ];
}
