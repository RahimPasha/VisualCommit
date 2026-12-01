using VisualCommit.App.ViewModels.Graph;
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
/// step, Windows' Open dialog's own events left out of Choose's step, the turns rule, keys pressed in one input, the log rule, the app's speech lines of D486 read by their fixed words, the start texts they tell and what Cold_first_run and Cold_first_run_unconsulted hold of them (design 15.8.6), the Windows the notifications need, the palette's words as phase 6's K10 lists its entries,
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

    // ---- The app's speech lines of D486 and the start texts (design 15.8.2's table, 15.8.6) ----
    // Every line below is built by hand from design 15.8.2's table, "The log", character for character, behind the start
    // FileAppLog gives an entry (yyyy-MM-dd HH:mm:ss.fff zzz [LVL] ). The first-run screen's title is 22 characters and its
    // body 145 (Phase8aExpectations.F's MissingTitle and MissingBodyWindows).

    /// <summary>
    /// A start text consulted at its first raise (a reader running before the app: the line with no "at try") and one
    /// consulted at a later try (the race met: the title kept at try 1, consulted at try 3; the body behind it raised for the
    /// first time in that try and consulted, "at try 1"); an "asked for" line within 500 ms after a consulted raise, the
    /// bound itself included, and none 501 ms after; another activity's lines are not the activity's texts.
    /// </summary>
    [Fact]
    public void StartTexts_reads_a_text_consulted_at_its_first_raise_and_one_consulted_at_a_later_try()
    {
        string[] beforeTheApp =
        [
            "2026-11-30 21:46:01.950 -07:00 [INF] speech: notifications for the window 0x1C0B9E (MainWindow).",
            "2026-11-30 21:46:02.801 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).",
            "2026-11-30 21:46:02.809 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO).",
            "2026-11-30 21:46:02.832 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (1).",
            "2026-11-30 21:46:02.834 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (2).",
        ];
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 1, null, "OOHOOO", true) { EndedAt = Stamp(46, 2, 801) },
                new ColdStartText(145, "consulted", 1, null, "OOHOOO", true) { EndedAt = Stamp(46, 2, 809) },
            ],
            ColdHearing.StartTexts(beforeTheApp, "VisualCommit.GitSetup"));
        Assert.Empty(ColdHearing.StartTextProblems(beforeTheApp, "VisualCommit.GitSetup", 2));

        string[] raceMet =
        [
            "2026-11-30 21:46:02.401 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:46:02.402 -07:00 [DBG] speech: VisualCommit.OperationStatus: raised, 30 characters, MostRecent, hr=0x00000000, consulted (OOHOOO).",
            "2026-11-30 21:46:02.713 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 3, 312 ms after the wait began.",
            "2026-11-30 21:46:02.714 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHO) at try 1, 313 ms after the wait began.",
            "2026-11-30 21:46:03.214 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (1).",
        ];
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 3, 312, "OOHOOO", false) { EndedAt = Stamp(46, 2, 713) },
                new ColdStartText(145, "consulted", 1, 313, "OOHO", true) { EndedAt = Stamp(46, 2, 714) },
            ],
            ColdHearing.StartTexts(raceMet, "VisualCommit.GitSetup"));
        Assert.Empty(ColdHearing.StartTextProblems(raceMet, "VisualCommit.GitSetup", 2));
        Assert.Equal(
            [new ColdStartText(30, "consulted", 1, null, "OOHOOO", false) { EndedAt = Stamp(46, 2, 402) }],
            ColdHearing.StartTexts(raceMet, "VisualCommit.OperationStatus"));

        // In run.txt's words.
        Assert.Equal(
            "22 characters, consulted at try 3, 312 ms after the wait began (OOHOOO), no \"asked for\" line within 500 ms after it",
            ColdHearing.StartTextInWords(ColdHearing.StartTexts(raceMet, "VisualCommit.GitSetup")[0]));
    }

    /// <summary>
    /// A text dropped at the wait's limit is paired, in order, with its "not consulted at try 1" line, and the body that
    /// waited behind it, never raised, is dropped with 0 tries and paired with nothing, although both have the same length:
    /// the pairing goes by order alone (R14). A "not consulted at try 1" line that nothing ends is left unpaired, a text "not
    /// consulted" at try 1; and a pair whose lengths differ is a problem.
    /// </summary>
    [Fact]
    public void StartTexts_reads_a_dropped_text_and_one_that_waited_behind()
    {
        string[] lines =
        [
            "2026-11-30 21:50:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 40 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:50:10.260 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 40 characters: no raise consulted in 10032 ms in front, 68 tries.",
            "2026-11-30 21:50:10.260 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 40 characters: no raise consulted in 10032 ms in front, 0 tries.",
            "2026-11-30 21:50:12.000 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 40 characters, All, hr=0x00000000 (OO); said again until a raise is consulted, for at most 10 s in front.",
        ];
        Assert.Equal(
            [
                new ColdStartText(40, "dropped", 68, null, "no call", false) { EndedAt = Stamp(50, 10, 260) },
                new ColdStartText(40, "dropped", 0, null, string.Empty, false) { EndedAt = Stamp(50, 10, 260) },
                new ColdStartText(40, "not consulted", 1, null, "OO", false) { EndedAt = Stamp(50, 12, 0) },
            ],
            ColdHearing.StartTexts(lines, "VisualCommit.GitSetup"));
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): 40 characters, dropped after 68 tries (no call); 40 characters, dropped after 0 tries (never raised); 40 characters, not consulted at try 1 (OO).",
                "VisualCommit.GitSetup: a text of 40 characters was dropped after 68 tries, no raise of it consulted in 10032 ms in front: no client was reached within the wait's limit (design 15.8.2's cap).",
                "VisualCommit.GitSetup: a text of 40 characters was dropped after 0 tries, no raise of it consulted in 10032 ms in front: no client was reached within the wait's limit (design 15.8.2's cap).",
                "VisualCommit.GitSetup: a \"not consulted at try 1\" line of 40 characters (OO) is left unpaired: the text was kept and never ended by a consulted raise, a drop or a withdrawal in these lines (the guard's drop, which its Warning names; a later request of the activity not of processing All, which takes its place with no line, design 15.8.2's rule 4; the app's end while it waited; or the lines read while it still waited).",
            ],
            ColdHearing.StartTextProblems(lines, "VisualCommit.GitSetup", 2));

        // A kept text whose window left the front after its first raise: the "held" line after it (not the one before it,
        // the hold before the first raise) names that, which stops the wait's budget (design 15.8.2, "The front lost").
        string[] leftTheFront =
        [
            "2026-11-30 21:54:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 22 characters.",
            "2026-11-30 21:54:00.300 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:54:02.500 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 22 characters.",
        ];
        Assert.Equal(
            [new ColdStartText(22, "not consulted", 1, null, "no call", false) { EndedAt = Stamp(54, 0, 300) }],
            ColdHearing.StartTexts(leftTheFront, "VisualCommit.GitSetup"));
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, not consulted at try 1 (no call).",
                "VisualCommit.GitSetup: a \"not consulted at try 1\" line of 22 characters (no call) is left unpaired: the text was still kept when the lines were read, and 1 \"held until the window is in front\" line(s) of its length after it, the first logged at 2026-11-30 21:54:02.500 -07:00, say that the window left the front after its first raise, which stops the wait's budget and its tries until the window is in front again (design 15.8.2, \"The front lost\").",
            ],
            ColdHearing.StartTextProblems(leftTheFront, "VisualCommit.GitSetup", 2));

        // Ending lines with no "not consulted at try 1" line before them: a consulted raise at try 3 and a drop after 5 tries,
        // each named and each a text of its own, the drop's letters unknown, not "never raised"; a withdrawal with 0 tries, a
        // text of its own that was never raised.
        string[] unpairedEnds =
        [
            "2026-11-30 21:53:00.400 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 3, 300 ms after the wait began.",
            "2026-11-30 21:53:01.000 -07:00 [DBG] speech: VisualCommit.GitSetup: withdrawn, 145 characters, 0 tries.",
            "2026-11-30 21:53:02.000 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 10011 ms in front, 5 tries.",
        ];
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 3, 300, "OOHOOO", false) { EndedAt = Stamp(53, 0, 400) },
                new ColdStartText(145, "withdrawn", 0, null, string.Empty, false) { EndedAt = Stamp(53, 1, 0) },
                new ColdStartText(145, "dropped", 5, null, string.Empty, false) { EndedAt = Stamp(53, 2, 0) },
            ],
            ColdHearing.StartTexts(unpairedEnds, "VisualCommit.GitSetup"));
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 1 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, consulted at try 3, 300 ms after the wait began (OOHOOO), no \"asked for\" line within 500 ms after it; 145 characters, withdrawn after 0 tries (never raised); 145 characters, dropped after 5 tries (no \"not consulted at try 1\" or \"not delivered at try 1\" line found).",
                "VisualCommit.GitSetup: a \"consulted\" line of 22 characters at try 3 has no first line before it (a \"not consulted at try 1\" or a \"not delivered at try 1\" line) to pair with (design 15.8.6, 15.10.6).",
                "VisualCommit.GitSetup: a text of 145 characters was withdrawn after 0 tries: the screen hid before a raise of it was consulted with a delivery's calls or seen delivered (design 15.8.2, 15.10.2).",
                "VisualCommit.GitSetup: a text of 145 characters was dropped after 5 tries, no raise of it consulted in 10011 ms in front: no client was reached within the wait's limit (design 15.8.2's cap).",
                "VisualCommit.GitSetup: a \"dropped\" line of 145 characters after 5 tries has no first line before it (a \"not consulted at try 1\" or a \"not delivered at try 1\" line) to pair with (design 15.8.6, 15.10.6).",
            ],
            ColdHearing.StartTextProblems(unpairedEnds, "VisualCommit.GitSetup", 2));

        // A withdrawal after one try is paired as a drop is; a consulted raise at try 2 whose first line has another
        // length is paired all the same, in order, and named.
        string[] mismatched =
        [
            "2026-11-30 21:52:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:52:00.400 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 2, 300 ms after the wait began.",
            "2026-11-30 21:52:01.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:52:01.200 -07:00 [DBG] speech: VisualCommit.GitSetup: withdrawn, 22 characters, 1 tries.",
        ];
        Assert.Equal(
            [
                new ColdStartText(145, "consulted", 2, 300, "OOHOOO", false) { EndedAt = Stamp(52, 0, 400) },
                new ColdStartText(22, "withdrawn", 1, null, "no call", false) { EndedAt = Stamp(52, 1, 200) },
            ],
            ColdHearing.StartTexts(mismatched, "VisualCommit.GitSetup"));
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 1 text(s) ended by a consulted raise, not 2 (design 15.8.6): 145 characters, consulted at try 2, 300 ms after the wait began (OOHOOO), no \"asked for\" line within 500 ms after it; 22 characters, withdrawn after 1 tries (no call).",
                "VisualCommit.GitSetup: a \"not consulted at try 1\" line of 22 characters is paired, in order, with a \"consulted\" line of 145 characters at try 2: the lengths differ, so the texts' lines are not in the order asked (design 15.8.6).",
                "VisualCommit.GitSetup: a text of 22 characters was withdrawn after 1 tries: the screen hid before a raise of it was consulted with a delivery's calls or seen delivered (design 15.8.2, 15.10.2).",
            ],
            ColdHearing.StartTextProblems(mismatched, "VisualCommit.GitSetup", 2));
    }

    /// <summary>
    /// What <c>Cold_first_run</c> holds of its start texts (design 15.8.6): a text missing (fewer than two ended by a
    /// consulted raise), a raise not consulted, the guard's Warning and a kept line left unpaired are each named, the count
    /// first, then the lines' problems in their order, the unpaired line last; a clean start has none.
    /// </summary>
    [Fact]
    public void StartTextProblems_names_a_missing_text_a_raise_not_consulted_and_the_guards_warning()
    {
        string[] guarded =
        [
            "2026-11-30 21:55:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:55:00.260 -07:00 [WRN] speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, 1 kept dropped.",
            "2026-11-30 21:55:00.261 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, not consulted (no call).",
        ];
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, not consulted at try 1 (no call); 145 characters, not consulted at try 1 (no call).",
                "the guard's Warning: the speech window was contacted after a raise that was not consulted, 1 kept text(s) dropped, and each text is raised once from then on (design 15.8.2).",
                "VisualCommit.GitSetup: a text of 145 characters was raised once and not consulted (no call): a start text is said again until a raise of it is consulted, unless the guard has turned the tries off (design 15.8.2).",
                "VisualCommit.GitSetup: a \"not consulted at try 1\" line of 22 characters (no call) is left unpaired: the text was kept and never ended by a consulted raise, a drop or a withdrawal in these lines (the guard's drop, which its Warning names; a later request of the activity not of processing All, which takes its place with no line, design 15.8.2's rule 4; the app's end while it waited; or the lines read while it still waited).",
            ],
            ColdHearing.StartTextProblems(guarded, "VisualCommit.GitSetup", 2));

        // The body missing: one text ended by a consulted raise, not two.
        string[] titleAlone = ["2026-11-30 21:56:00.801 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."];
        Assert.Equal(
            "VisualCommit.GitSetup: 1 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, consulted at try 1 (OOHOOO), no \"asked for\" line within 500 ms after it.",
            Assert.Single(ColdHearing.StartTextProblems(titleAlone, "VisualCommit.GitSetup", 2)));
        Assert.Equal(
            "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): no start text in the app's speech lines.",
            Assert.Single(ColdHearing.StartTextProblems([], "VisualCommit.GitSetup", 2)));

        // Another activity's raise not consulted is not this activity's problem; the expected count is the caller's.
        string[] clean =
        [
            "2026-11-30 21:57:00.801 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).",
            "2026-11-30 21:57:00.809 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO).",
            "2026-11-30 21:57:05.000 -07:00 [DBG] speech: VisualCommit.GitSetupError: raised, 60 characters, MostRecent, hr=0x00000000, not consulted (OO).",
        ];
        Assert.Empty(ColdHearing.StartTextProblems(clean, "VisualCommit.GitSetup", 2));
        Assert.Single(ColdHearing.StartTextProblems(clean, "VisualCommit.GitSetup", 1));
    }

    /// <summary>
    /// The reading every rule above rests on (design 15.8.2's table, "The log"; not one of design 15.8.6's four tests, the
    /// builder's addition): each line of the table, the speech window's "is destroyed" line as SpeechWindow writes it, D488's
    /// two lines (design 15.10.3) and a failure of the speech front, read by its fixed words with what its placeholders held,
    /// a line with no entry's start among them; and a line that differs from the table by one character, the raise's line as
    /// it was before D486, the line D486 removed, letters that are none of O, P, V and H, the new lines cut short, the
    /// front's Warning with its prefix before D488, and another entry, read as none.
    /// </summary>
    [Fact]
    public void The_apps_speech_lines_are_read_by_their_fixed_words_and_no_other_line_is()
    {
        const string activity = "VisualCommit.GitSetup";
        var at = Stamp(46, 2, 801);
        string Entry(string message, string level = "DBG") => $"2026-11-30 21:46:02.801 -07:00 [{level}] {message}";

        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.RaisedConsulted, at, activity, 22, "All", "OOHOOO", 1),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.RaisedConsultedAfterWait, at, activity, 22, "All", "OOHO", 3, 312),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHO) at try 3, 312 ms after the wait began.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.RaisedNotConsulted, at, "VisualCommit.OperationStatus", 30, "MostRecent", "no call", 1),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.OperationStatus: raised, 30 characters, MostRecent, hr=0x00000000, not consulted (no call).")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.KeptAtTry1, at, activity, 145, "All", "OOOOOOOOOOOOOOOO+2", 1),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: not consulted at try 1, 145 characters, All, hr=0x00000000 (OOOOOOOOOOOOOOOO+2); said again until a raise is consulted, for at most 10 s in front.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Dropped, at, activity, 22, Tries: 68, Ms: 10032),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 10032 ms in front, 68 tries.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Withdrawn, at, activity, 145, Tries: 0),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: withdrawn, 145 characters, 0 tries.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Guard, at, Count: 2),
            ColdHearing.ReadSpeechLine(Entry("speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, 2 kept dropped.", "WRN")));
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

        // D488's two lines (design 15.10.3), and one of the speech front's five Warnings, "speech: " since D488.
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.NotDelivered, at, activity, 22, "All", "OOHO", 2),
            ColdHearing.ReadSpeechLine(Entry("speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO); said again.")));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Bound, at, Count: 20),
            ColdHearing.ReadSpeechLine(Entry("speech: the speech window was not contacted after 20 consulted raises; a start text ends at its consulted raise from now on.", "WRN")));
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
            Entry("speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 10,032 ms in front, 68 tries."),
            Entry("speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO)."),
            Entry("speech: the speech window was not contacted after 20 consulted raises.", "WRN"),
            Entry("automation: the speech front's window hook failed (COMException); logged once.", "WRN"),
            Entry("ops: Fetch: Succeeded after 1007 ms: Fetched from all remotes", "INF"),
            "System.Runtime.InteropServices.COMException (0x80040201): speech: raised",
        ];
        Assert.All(none, line => Assert.Null(ColdHearing.ReadSpeechLine(line)));
    }

    /// <summary>
    /// What <c>Cold_first_run_unconsulted</c> holds from the log alone at a start with no client (design 15.8.6, the lead's
    /// ruling 10.4; not one of design 15.8.6's four tests, the builder's addition): the title not consulted at try 1, then
    /// dropped after 10 s in front and 2 tries or more; the body dropped with 0 tries; no raise consulted; no guard's
    /// Warning; the speech window destroyed with 0 WM_GETOBJECT answered. Each way of breaking it is named: the speech
    /// window's answers split by the close's instant into those of the start and the wait and those of the harness's own
    /// close; a title still kept with a "held" line after its first raise and before the close named as a window that left
    /// the front during the wait.
    /// </summary>
    [Fact]
    public void A_start_with_no_client_is_read_from_the_log_alone()
    {
        const string activity = "VisualCommit.GitSetup";
        var closeBegan = new DateTimeOffset(2026, 11, 30, 22, 0, 12, 600, TimeSpan.FromHours(-7)).AddTicks(4_000);
        string[] passing =
        [
            "2026-11-30 22:00:00.500 -07:00 [INF] speech: notifications for the window 0x1C0B9E (MainWindow).",
            "2026-11-30 22:00:00.510 -07:00 [DBG] speech: the speech window 0x2A0C14 under 0x1C0B9E is made; host provider hr=0x00000000.",
            "2026-11-30 22:00:01.000 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 22 characters.",
            "2026-11-30 22:00:01.001 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 145 characters.",
            "2026-11-30 22:00:01.300 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 22:00:11.460 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 10011 ms in front, 68 tries.",
            "2026-11-30 22:00:11.460 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 10011 ms in front, 0 tries.",
            "2026-11-30 22:00:12.700 -07:00 [DBG] speech: the speech window 0x2A0C14 is destroyed; 0 WM_GETOBJECT answered; disconnect hr=0x00000000.",
        ];
        Assert.Empty(ColdHearing.UnconsultedStartProblems(passing, activity, 22, 145, closeBegan));

        // A client made the title's first raise consulted: no kept line, no drop of it, the raise named with the clients that
        // could have made it so.
        string[] consulted =
        [
            .. passing[..4],
            "2026-11-30 22:00:01.300 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).",
            .. passing[6..],
        ];
        Assert.Equal(
            [
                "VisualCommit.GitSetup: no \"not consulted at try 1\" line of the title (22 characters): with no client its first raise in front is not consulted (design 15.8.6).",
                "VisualCommit.GitSetup: no \"dropped\" line of the title (22 characters): with no client the wait's limit drops it (design 15.8.2's cap).",
                "VisualCommit.GitSetup: a raise of 22 characters was consulted (OOHOOO) with no listener of the fact's own: a client reached the speech window, the harness's own UI Automation reads (a client that only reads makes raises consulted, which reopens limit 3), a listener's handler still registered in the test process, or another program registered for notifications (design 15.8.6, 15.8.8).",
            ],
            ColdHearing.UnconsultedStartProblems(consulted, activity, 22, 145, closeBegan));

        // Dropped too soon and with no try after the first raise; the body raised before its drop; the guard's Warning; the
        // window asked for its provider once in the wait and once in the same millisecond as the close's instant, which counts
        // as the close's (the log cuts its stamps to whole milliseconds, and run.txt writes the instant so too).
        string[] broken =
        [
            .. passing[..5],
            "2026-11-30 22:00:05.000 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (1).",
            "2026-11-30 22:00:11.150 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 9850 ms in front, 1 tries.",
            "2026-11-30 22:00:11.150 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 9850 ms in front, 3 tries.",
            "2026-11-30 22:00:11.200 -07:00 [WRN] speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, 0 kept dropped.",
            "2026-11-30 22:00:12.600 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (2).",
            "2026-11-30 22:00:12.700 -07:00 [DBG] speech: the speech window 0x2A0C14 is destroyed; 2 WM_GETOBJECT answered; disconnect hr=0x00000000.",
        ];
        Assert.Equal(
            [
                "VisualCommit.GitSetup: the title (22 characters) was dropped after 9850 ms in front, less than the limit's 10000 ms (design 15.8.4).",
                "VisualCommit.GitSetup: the title (22 characters) was dropped after 1 tries, fewer than 2: no try was made after its first raise (design 15.8.2's period and last try).",
                "VisualCommit.GitSetup: no \"dropped\" line of the body (145 characters) with 0 tries; its \"dropped\" lines have 3 tries: the body waits behind the kept title, unraised, and is dropped with it (design 15.8.2).",
                "the guard's Warning with no client (0 kept dropped): the speech window was contacted after a raise that was not consulted (design 15.8.2).",
                "a speech window answered 2 WM_GETOBJECT, not 0 (design 15.8.6): 1 \"is asked for its provider\" line(s) logged before the close began at 2026-11-30 22:00:12.600 -07:00 (the start and the wait, with no listener), and 1 at or after it, during the harness's own close (FlaUI's Window.Close searches the window's children for its title bar through UI Automation: an answer there shows that such a search reaches the hidden speech window, which limit 5 of design 15.8.8 leaves unmeasured).",
            ],
            ColdHearing.UnconsultedStartProblems(broken, activity, 22, 145, closeBegan));

        // More answers than the window writes lines for: the eight lines all at the close, the ninth answer with none.
        string[] manyAtTheClose =
        [
            .. passing[..^1],
            .. Enumerable.Range(1, 8).Select(answer => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"2026-11-30 22:00:12.65{answer} -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider ({answer}).")),
            "2026-11-30 22:00:12.700 -07:00 [DBG] speech: the speech window 0x2A0C14 is destroyed; 9 WM_GETOBJECT answered; disconnect hr=0x00000000.",
        ];
        Assert.Equal(
            "a speech window answered 9 WM_GETOBJECT, not 0 (design 15.8.6): 0 \"is asked for its provider\" line(s) logged before the close began at 2026-11-30 22:00:12.600 -07:00 (the start and the wait, with no listener), and 8 at or after it, during the harness's own close (FlaUI's Window.Close searches the window's children for its title bar through UI Automation: an answer there shows that such a search reaches the hidden speech window, which limit 5 of design 15.8.8 leaves unmeasured); a speech window writes a line for its first 8 answers only.",
            Assert.Single(ColdHearing.UnconsultedStartProblems(manyAtTheClose, activity, 22, 145, closeBegan)));

        // The window left the front during the wait: the title still kept, a "held" line of its length after its first raise
        // and before the close (the one after the close's instant, and the two before its first raise, not counted), no drop
        // of either text.
        string[] leftTheFront =
        [
            .. passing[..5],
            "2026-11-30 22:00:04.000 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 22 characters.",
            "2026-11-30 22:00:12.650 -07:00 [DBG] speech: VisualCommit.GitSetup: held until the window is in front, 22 characters.",
            "2026-11-30 22:00:12.700 -07:00 [DBG] speech: the speech window 0x2A0C14 is destroyed; 0 WM_GETOBJECT answered; disconnect hr=0x00000000.",
        ];
        Assert.Equal(
            [
                "VisualCommit.GitSetup: no \"dropped\" line of the title (22 characters) after its \"not consulted at try 1\" line: it was still kept when the wait ended, and 1 \"held until the window is in front\" line(s) of its length after its first raise, the first logged at 2026-11-30 22:00:04.000 -07:00, before the close began, say that the window left the front during the wait: the wait's budget counts time in front only, so the limit that drops it with no client may not have been reached (design 15.8.2, \"The front lost\").",
                "VisualCommit.GitSetup: no \"dropped\" line of the body (145 characters) with 0 tries: the body waits behind the kept title, unraised, and is dropped with it (design 15.8.2), and the title has no \"dropped\" line either (above).",
            ],
            ColdHearing.UnconsultedStartProblems(leftTheFront, activity, 22, 145, closeBegan));

        // The lines read before the app's exit: no "is destroyed" line.
        Assert.Equal(
            "no speech window's \"is destroyed\" line: the app had not exited when its lines were read, or its speech window was never made.",
            Assert.Single(ColdHearing.UnconsultedStartProblems(passing[..^1], activity, 22, 145, closeBegan)));
    }

    /// <summary>
    /// The wait for the body's "dropped" line in <c>Cold_first_run_unconsulted</c> (design 15.8.6; the lead's ask): the reads
    /// of the foreground counted; nothing to say when the drop came or every read found the app's window in front; a wait
    /// that ran out with the window out of the front at the last read says so with that read; one that ran out after the
    /// window left the front and came back says that too. Either way the app's wait counts time in front only, so the run
    /// says nothing of the rule.
    /// </summary>
    [Fact]
    public void The_wait_for_the_bodys_drop_says_when_the_apps_window_was_out_of_the_front()
    {
        static TimeSpan S(double seconds) => TimeSpan.FromSeconds(seconds);
        var inFront = new ColdFrontReads();
        inFront.Add(true, S(0));
        inFront.Add(true, S(10.1));
        inFront.Add(true, S(20.1));
        Assert.Equal((3, 0, (TimeSpan?)null, (bool?)true, (TimeSpan?)S(20.1)), (inFront.Reads, inFront.NotInFront, inFront.FirstNotInFrontAt, inFront.LastInFront, inFront.LastAt));
        Assert.Null(ColdHearing.FrontDuringTheWait(inFront, dropSeen: false, S(20.1)));
        Assert.Null(ColdHearing.FrontDuringTheWait(new ColdFrontReads(), dropSeen: false, S(20.1)));

        var refused = new ColdFrontReads();
        refused.Add(true, S(0));
        refused.Add(false, S(2.5));
        refused.Add(false, S(20.1));
        Assert.Equal((3, 2, (TimeSpan?)S(2.5), (bool?)false, (TimeSpan?)S(20.1)), (refused.Reads, refused.NotInFront, refused.FirstNotInFrontAt, refused.LastInFront, refused.LastAt));
        Assert.Null(ColdHearing.FrontDuringTheWait(refused, dropSeen: true, S(12.4)));
        Assert.Equal(
            "the wait for the body's \"dropped\" line ran out 20.1 s after the app's window was in front, without it, and the app's window was not the foreground window at the last read of the foreground, 20.1 s after it was in front (2 of 3 reads of the foreground during the wait found another window in front, the first 2.5 s after the app's window was in front): the app's wait for a client counts time in front only (design 15.8.2's budget), so its 10 s in front may not have run out, and the missing drops say nothing of the rule; run the fact again on a desktop that leaves the app's window in front.",
            ColdHearing.FrontDuringTheWait(refused, dropSeen: false, S(20.1)));

        var back = new ColdFrontReads();
        back.Add(true, S(0));
        back.Add(false, S(3));
        back.Add(true, S(20.1));
        Assert.Equal(
            "the wait for the body's \"dropped\" line ran out 20.1 s after the app's window was in front, without it, and the app's window left the front during the wait (1 of 3 reads of the foreground during the wait found another window in front, the first 3.0 s after the app's window was in front); the last read of the foreground, 20.1 s after it was in front, found it in front again: the app's wait for a client counts time in front only (design 15.8.2's budget), so its 10 s in front may not have run out, and the missing drops say nothing of the rule; run the fact again on a desktop that leaves the app's window in front.",
            ColdHearing.FrontDuringTheWait(back, dropSeen: false, S(20.1)));
    }

    /// <summary>
    /// Since when the window may have been in front, in the note of its first read in front against the app's first line
    /// (the front's review, F1; the proof round's M3; <see cref="ColdHearing.InFrontSince"/>): with try3's registering-01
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

    // ---- The start kept behind (Cold_first_run_behind; the lead's rulings R2 and R4 of D487) ----

    /// <summary>The activity of the first-run screen's start texts.</summary>
    private const string GitSetup = "VisualCommit.GitSetup";

    /// <summary>The click's begin in these tests: 03:19:33.618 and 0.4 ms, which the log's cut stamps write as 03:19:33.618.</summary>
    private static readonly DateTimeOffset ClickBegan = new DateTimeOffset(2026, 12, 1, 3, 19, 33, 618, TimeSpan.FromHours(-7)).AddTicks(4_000);

    /// <summary>
    /// The lines of a start kept behind and released once at the click, each built from the app's format strings
    /// (RuledSpeechBackend: the "held" line, a raise consulted with no wait under way, the "in front" line), as FileAppLog
    /// writes an entry: the backend's line and the two texts held before the click at 03:19:33.618, then both raised and
    /// consulted and the window's "in front" line after it.
    /// </summary>
    private static readonly string[] ReleasedOnce =
    [
        Behind("30.234", "speech: notifications for the window 0x681162 (MainWindow).", "INF"),
        Behind("31.497", "speech: VisualCommit.GitSetup: held until the window is in front, 22 characters."),
        Behind("31.499", "speech: VisualCommit.GitSetup: held until the window is in front, 145 characters."),
        Behind("33.640", "speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."),
        Behind("33.642", "speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO)."),
        Behind("33.643", "speech: the window is in front; 2 held raised."),
    ];

    /// <summary>
    /// A start kept behind whose texts were held and released once at the click, both consulted at their first raise: no
    /// problem; the two texts consulted at try 1; and the "in front" line is read as the release of two.
    /// </summary>
    [Fact]
    public void BehindStartProblems_holds_a_start_held_behind_and_released_once_at_the_click()
    {
        Assert.Empty(ColdHearing.BehindStartProblems(ReleasedOnce, GitSetup, ClickBegan));
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 1, null, "OOHOOO", false) { EndedAt = BehindStamp(33, 640) },
                new ColdStartText(145, "consulted", 1, null, "OOHOOO", false) { EndedAt = BehindStamp(33, 642) },
            ],
            ColdHearing.StartTexts(ReleasedOnce, GitSetup));
        Assert.Equal(new ColdSpeechLine(ColdSpeechLineKind.FrontRaised, BehindStamp(33, 643), Count: 2), ColdHearing.ReadSpeechLine(ReleasedOnce[^1]));
    }

    /// <summary>
    /// The release missing: the two texts held before the click and nothing after it. D475's release is named (no "in front"
    /// line at or after the click), and the texts' count after it; the condition held, so no problem says it was not met.
    /// </summary>
    [Fact]
    public void BehindStartProblems_names_D475s_release_when_no_in_front_line_follows_the_click()
    {
        Assert.Equal(
            [
                "D475's release at the front: no \"the window is in front; {n} held raised.\" line at or after the click at 2026-12-01 03:19:33.618 -07:00: the start texts held for the front were not released at the click on the title bar (D487).",
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): no start text in the app's speech lines.",
            ],
            ColdHearing.BehindStartProblems(ReleasedOnce[..3], GitSetup, ClickBegan));
    }

    /// <summary>
    /// The texts raised before the click (the window came in front by itself at 03:19:32.1): one problem that says the
    /// start's condition was not met and what the log held, and the release not judged, though no "in front" line follows the
    /// click; the two texts, each consulted, are no problem of their own. Only one text held before the click: the condition
    /// not met either, whatever the lines after the click say.
    /// </summary>
    [Fact]
    public void BehindStartProblems_says_the_starts_condition_was_not_met_when_the_texts_were_raised_before_the_click()
    {
        string[] inFrontByItself =
        [
            .. ReleasedOnce[..3],
            Behind("32.100", "speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."),
            Behind("32.101", "speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO)."),
            Behind("32.102", "speech: the window is in front; 2 held raised."),
        ];
        var problem = Assert.Single(ColdHearing.BehindStartProblems(inFrontByItself, GitSetup, ClickBegan));
        Assert.Equal(
            "the start's condition was not met: before the click at 2026-12-01 03:19:33.618 -07:00 the app's log holds 3 line(s) that say a start text of VisualCommit.GitSetup was raised or the window in front: a raise of 22 characters consulted, logged at 2026-12-01 03:19:32.100 -07:00; a raise of 145 characters consulted, logged at 2026-12-01 03:19:32.101 -07:00; \"the window is in front; 2 held raised.\", logged at 2026-12-01 03:19:32.102 -07:00; the release at the click cannot be told apart from it, so it is not judged.",
            problem);
        Assert.StartsWith(ColdHearing.BehindConditionNotMet, problem, StringComparison.Ordinal);

        string[] oneHeld = [ReleasedOnce[0], ReleasedOnce[1], .. ReleasedOnce[3..]];
        Assert.Equal(
            "the start's condition was not met: before the click at 2026-12-01 03:19:33.618 -07:00 the app's log holds 1 \"held until the window is in front\" line(s) of VisualCommit.GitSetup, not 2 (D475's hold of the title and the body).",
            Assert.Single(ColdHearing.BehindStartProblems(oneHeld, GitSetup, ClickBegan)));
    }

    /// <summary>
    /// A dropped text: the title not consulted at try 1 at the click, the release of one ("1 held raised.", the walk stopped
    /// at the kept title), then both dropped at the wait's limit. The release holds; the texts' problems name the drops.
    /// </summary>
    [Fact]
    public void BehindStartProblems_names_a_dropped_text()
    {
        string[] dropped =
        [
            .. ReleasedOnce[..3],
            Behind("33.640", "speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front."),
            Behind("33.641", "speech: the window is in front; 1 held raised."),
            Behind("43.700", "speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 10011 ms in front, 68 tries."),
            Behind("43.700", "speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 10011 ms in front, 0 tries."),
        ];
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, dropped after 68 tries (no call); 145 characters, dropped after 0 tries (never raised).",
                "VisualCommit.GitSetup: a text of 22 characters was dropped after 68 tries, no raise of it consulted in 10011 ms in front: no client was reached within the wait's limit (design 15.8.2's cap).",
                "VisualCommit.GitSetup: a text of 145 characters was dropped after 0 tries, no raise of it consulted in 10011 ms in front: no client was reached within the wait's limit (design 15.8.2's cap).",
            ],
            ColdHearing.BehindStartProblems(dropped, GitSetup, ClickBegan));
    }

    /// <summary>
    /// A text heard at a later try: the title not consulted at try 1 at the click and the release of one, then the title
    /// consulted at try 2 and the body at its first raise, both while the wait was under way, and a second "in front" line
    /// (the window's second WM_NCACTIVATE walks the kept list again). Allowed: no problem; the title's text reads consulted
    /// at try 2, which the fact notes as the fix exercised.
    /// </summary>
    [Fact]
    public void BehindStartProblems_allows_a_text_heard_at_a_later_try_and_a_second_release_then()
    {
        string[] laterTry =
        [
            .. ReleasedOnce[..3],
            Behind("33.640", "speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (OO); said again until a raise is consulted, for at most 10 s in front."),
            Behind("33.641", "speech: the window is in front; 1 held raised."),
            Behind("33.792", "speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 2, 152 ms after the wait began."),
            Behind("33.793", "speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 1, 153 ms after the wait began."),
            Behind("33.794", "speech: the window is in front; 2 held raised."),
        ];
        Assert.Empty(ColdHearing.BehindStartProblems(laterTry, GitSetup, ClickBegan));
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 2, 152, "OOHOOO", false) { EndedAt = BehindStamp(33, 792) },
                new ColdStartText(145, "consulted", 1, 153, "OOHOOO", false) { EndedAt = BehindStamp(33, 793) },
            ],
            ColdHearing.StartTexts(laterTry, GitSetup));
    }

    /// <summary>
    /// The front's review, N1: the title consulted at its raise at the release, the body behind it not consulted at try 1
    /// (the walk stops there, after both raises: "2 held raised."), then a second "in front" line, whose walk raises the kept
    /// body again and has it consulted at try 2: no problem, since a text was kept at try 1 after the click. And a "held"
    /// line of another activity before the click is not counted among the two of the start texts.
    /// </summary>
    [Fact]
    public void BehindStartProblems_allows_a_second_release_after_the_body_kept_at_try_1_and_counts_the_activitys_held_lines_alone()
    {
        string[] bodyKept =
        [
            .. ReleasedOnce[..3],
            Behind("33.640", "speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."),
            Behind("33.642", "speech: VisualCommit.GitSetup: not consulted at try 1, 145 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front."),
            Behind("33.643", "speech: the window is in front; 2 held raised."),
            Behind("33.701", "speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 2, 59 ms after the wait began."),
            Behind("33.701", "speech: the window is in front; 1 held raised."),
        ];
        Assert.Empty(ColdHearing.BehindStartProblems(bodyKept, GitSetup, ClickBegan));
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 1, null, "OOHOOO", false) { EndedAt = BehindStamp(33, 640) },
                new ColdStartText(145, "consulted", 2, 59, "OOHOOO", false) { EndedAt = BehindStamp(33, 701) },
            ],
            ColdHearing.StartTexts(bodyKept, GitSetup));

        string[] otherHeld = [.. ReleasedOnce[..3], Behind("32.000", "speech: VisualCommit.OperationStatus: held until the window is in front, 30 characters."), .. ReleasedOnce[3..]];
        Assert.Empty(ColdHearing.BehindStartProblems(otherHeld, GitSetup, ClickBegan));
        string[] otherInPlaceOfTheBody = [ReleasedOnce[0], ReleasedOnce[1], Behind("32.000", "speech: VisualCommit.OperationStatus: held until the window is in front, 30 characters."), .. ReleasedOnce[3..]];
        Assert.Equal(
            "the start's condition was not met: before the click at 2026-12-01 03:19:33.618 -07:00 the app's log holds 1 \"held until the window is in front\" line(s) of VisualCommit.GitSetup, not 2 (D475's hold of the title and the body).",
            Assert.Single(ColdHearing.BehindStartProblems(otherInPlaceOfTheBody, GitSetup, ClickBegan)));
    }

    /// <summary>
    /// The release's count: "1 held raised." when the first raise after the click was consulted (both texts were held, so
    /// two); and a second "in front" line when no text was kept at try 1. Each is named.
    /// </summary>
    [Fact]
    public void BehindStartProblems_names_a_release_of_another_count_or_a_second_one_with_nothing_kept()
    {
        string[] one = [.. ReleasedOnce[..^1], Behind("33.643", "speech: the window is in front; 1 held raised.")];
        Assert.Equal(
            "D475's release at the front: the first \"the window is in front\" line after the click, logged at 2026-12-01 03:19:33.643 -07:00, says 1 held raised, not 2 (the title and the body, both held for the front).",
            Assert.Single(ColdHearing.BehindStartProblems(one, GitSetup, ClickBegan)));

        string[] twice = [.. ReleasedOnce, Behind("33.800", "speech: the window is in front; 2 held raised.")];
        Assert.Equal(
            "D475's release at the front: 2 \"the window is in front\" lines after the click (\"the window is in front; 2 held raised.\", logged at 2026-12-01 03:19:33.643 -07:00; \"the window is in front; 2 held raised.\", logged at 2026-12-01 03:19:33.800 -07:00), not one: with no text kept at try 1 and none not delivered at try 1 the release raises both held texts once, and a later activation finds nothing held.",
            Assert.Single(ColdHearing.BehindStartProblems(twice, GitSetup, ClickBegan)));
    }

    /// <summary>
    /// The start's condition before the click (<see cref="ColdHearing.BehindConditionProblems"/>): met when no read found the
    /// app's window in front and the log as the start last read it (at +3,000 ms, or at a look of its wait for the held
    /// lines, the lead's ruling on F4) held the two texts held and nothing raised, nor just before the click; each way of
    /// breaking it is one problem that begins "the start's condition was not met: " and says what was read, the log's read
    /// with its time from the window's first sight; a raise already in the start's log is named once, there, not again just
    /// before the click. A held line of another activity is not counted (N1), and the last read, just before the click,
    /// found in front is named as any read is (N1).
    /// </summary>
    [Fact]
    public void BehindConditionProblems_reads_the_foreground_and_the_log_before_the_click()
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
        var held = ReleasedOnce[..3];
        Assert.Empty(ColdHearing.BehindConditionProblems(behind, held, 3012.4, held, GitSetup));

        ColdFrontRead[] inFront = [.. behind[..3], behind[3] with { InFront = true, Foreground = theApp }, .. behind[4..]];
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read +1,000 ms after the window first seen (1013.6 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            Assert.Single(ColdHearing.BehindConditionProblems(inFront, held, 3012.4, held, GitSetup)));

        // N1: the last read, just before the click, found in front: named.
        ColdFrontRead[] lastInFront = [.. behind[..^1], behind[^1] with { InFront = true, Foreground = theApp }];
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read just before the click (4120.3 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            Assert.Single(ColdHearing.BehindConditionProblems(lastInFront, held, 3012.4, held, GitSetup)));

        Assert.Equal(
            "the start's condition was not met: the app's log as the start last read it, 3012.4 ms after the window was first seen, holds 1 \"held until the window is in front\" line(s) of VisualCommit.GitSetup, not 2 (D475's hold of the title and the body).",
            Assert.Single(ColdHearing.BehindConditionProblems(behind, held[..2], 3012.4, held, GitSetup)));

        // N1: a held line of another activity is not counted: with the body's missing, one of GitSetup's, not two; with both,
        // no problem.
        var otherHeld = Behind("31.600", "speech: VisualCommit.OperationStatus: held until the window is in front, 30 characters.");
        Assert.Equal(
            "the start's condition was not met: the app's log as the start last read it, 3012.4 ms after the window was first seen, holds 1 \"held until the window is in front\" line(s) of VisualCommit.GitSetup, not 2 (D475's hold of the title and the body).",
            Assert.Single(ColdHearing.BehindConditionProblems(behind, [.. held[..2], otherHeld], 3012.4, held, GitSetup)));
        Assert.Empty(ColdHearing.BehindConditionProblems(behind, [.. held, otherHeld], 3012.4, held, GitSetup));
        Assert.Equal(2, ColdHearing.HeldLinesOf([.. held, otherHeld], GitSetup));
        Assert.Equal(1, ColdHearing.HeldLinesOf([.. held, otherHeld], "VisualCommit.OperationStatus"));

        // The start waited for the held lines (F4): the reads of its looks are judged as any read, and the log it last read,
        // at the look that found them, is the one the condition holds.
        ColdFrontRead[] waited = [.. behind[..5], new("+3,100 ms after the window first seen (a look of the wait for the held lines)", 3101.7, false, chrome), new("+3,200 ms after the window first seen (a look of the wait for the held lines)", 3201.2, false, chrome), behind[5]];
        Assert.Empty(ColdHearing.BehindConditionProblems(waited, held, 3203.9, held, GitSetup));
        ColdFrontRead[] waitedInFront = [.. waited[..6], waited[6] with { InFront = true, Foreground = theApp }, waited[7]];
        Assert.Equal(
            "the start's condition was not met: the app's window was the foreground window at the read +3,200 ms after the window first seen (a look of the wait for the held lines) (3201.2 ms after it was first seen): hwnd=0x681162 root=0x681162 class \"Avalonia-51108579\" of VisualCommit (28280), the app's main window.",
            Assert.Single(ColdHearing.BehindConditionProblems(waitedInFront, held, 3203.9, held, GitSetup)));
        Assert.Equal(
            "the start's condition was not met: the app's log as the start last read it, 15003.1 ms after the window was first seen, holds 0 \"held until the window is in front\" line(s) of VisualCommit.GitSetup, not 2 (D475's hold of the title and the body).",
            Assert.Single(ColdHearing.BehindConditionProblems(waited, held[..1], 15003.1, held[..1], GitSetup)));

        string[] raisedLate = [.. held, ReleasedOnce[3], ReleasedOnce[5]];
        Assert.Equal(
            "the start's condition was not met: just before the click the app's log holds 2 line(s) that say a start text of VisualCommit.GitSetup was raised or the window in front: a raise of 22 characters consulted, logged at 2026-12-01 03:19:33.640 -07:00; \"the window is in front; 2 held raised.\", logged at 2026-12-01 03:19:33.643 -07:00.",
            Assert.Single(ColdHearing.BehindConditionProblems(behind, held, 3012.4, raisedLate, GitSetup)));

        string[] raisedEarly = [.. held, Behind("32.100", "speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.")];
        Assert.Equal(
            "the start's condition was not met: the app's log as the start last read it, 3012.4 ms after the window was first seen, holds 1 line(s) that say a start text of VisualCommit.GitSetup was raised or the window in front: a raise of 22 characters not consulted at try 1, logged at 2026-12-01 03:19:32.100 -07:00.",
            Assert.Single(ColdHearing.BehindConditionProblems(behind, raisedEarly, 3012.4, [.. raisedEarly, ReleasedOnce[5]], GitSetup)));

        Assert.Equal(
            "the start's condition was not met: no read of the foreground was made after the app's window was first seen.",
            Assert.Single(ColdHearing.BehindConditionProblems([], held, 3012.4, held, GitSetup)));
    }

    /// <summary>
    /// <c>Cold_first_run_behind</c>'s verdict (<see cref="ColdVerdictKind.ColdWithoutControl"/>, D487): its steps called
    /// cold, no control of its own, the reason given; a held part gives no verdict to write, and a failed one says that no
    /// control vouches for anything, as the fallback's does, without calling its steps warm.
    /// </summary>
    [Fact]
    public void The_verdict_of_a_cold_fact_with_no_control_calls_its_steps_cold_and_vouches_for_nothing()
    {
        const string why = "the release at the click happens once per start, and a control would run after a client had reached the app.";
        Assert.Equal(string.Empty, ColdHearing.Verdict("the start kept behind", [], [], why, kind: ColdVerdictKind.ColdWithoutControl));
        var failed = ColdHearing.Verdict("the start kept behind", ["at the click, the body: one channel: an event missing: …"], [], why, kind: ColdVerdictKind.ColdWithoutControl);
        Assert.Equal(
            "COLD PART (the start kept behind): FAILED, 1 problem(s); a screen reader that never reads below what it is handed does not hear it there on exactly one channel:\n"
            + "  - at the click, the body: one channel: an event missing: …\n"
            + "CONTROL: none: " + why,
            failed);
        Assert.DoesNotContain("not cold by design", failed, StringComparison.Ordinal);
        Assert.DoesNotContain("NOT RUN", failed, StringComparison.Ordinal);
    }

    /// <summary>A made-up line of a start kept behind, as FileAppLog writes an entry: 2026-12-01 03:19:<paramref name="secondAndMillisecond"/> at -07:00.</summary>
    private static string Behind(string secondAndMillisecond, string message, string level = "DBG") =>
        $"2026-12-01 03:19:{secondAndMillisecond} -07:00 [{level}] {message}";

    /// <summary>A made-up line's time stamp of a start kept behind: 2026-12-01 03:19:<paramref name="second"/>.<paramref name="millisecond"/> at -07:00.</summary>
    private static DateTimeOffset BehindStamp(int second, int millisecond) => new(2026, 12, 1, 3, 19, second, millisecond, TimeSpan.FromHours(-7));

    // ---- D488's lines: a partial consult not delivered, the bound, the front's failures (design 15.10.3, 15.10.6) ----
    // Every sample is in the product's order (design 15.10.2): a full consult writes its line at its raise; a partial consult
    // writes none at its raise, its "not delivered" line at the try's look about one period (150 ms) after it, and the raise
    // that follows that look writes its line in the same millisecond or the next; a wait that begins at a look is dated at the
    // end of the partial raise it looked at. The bound's {k} is the product's UndeliveredConsultLimit, twenty (the lead's
    // ruling 10.3, made after the runs of try3 on 2026-12-01: a registering run needed five undelivered looks over 792 ms,
    // and the bound must stand clear of every measured start); the proof reads whatever number the line holds. The bound
    // is met at the twentieth look in the backend's life that finds no delivery: the nineteen before it each write a "not
    // delivered" line, and it writes its Warning, then the ended text's consulted line. A raiser's making writes its speech
    // window's "is made" line, then a Warning of its hook's add; the backend's Dispose leaves the raiser's FrontGained, then
    // disposes the raiser, whose Dispose removes the hook and then destroys the speech window. A raiser logs its hook's
    // failure once.

    /// <summary>
    /// A partial consult's title, as rows-then-first-run-02 would have run under D488 (design 15.10.2's 2.10), its partial
    /// phase two looks long: raised at 21:57:59.950 with <c>OOHO</c> (no line), "not delivered at try 1" at the look 150 ms
    /// later and raised again, "not delivered at try 2" at the next look and raised again, now consulted with a delivery's
    /// calls "at try 3, 300 ms after the wait began"; the body behind it raised in that walk, "at try 1, 301 ms". The first
    /// "not delivered" line opens the title's pair as "not consulted at try 1" does, the later one is a note of it, no pair.
    /// </summary>
    private static readonly string[] PartialPhaseOfTwoLooks =
    [
        "2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again.",
        "2026-11-30 21:58:00.250 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO); said again.",
        "2026-11-30 21:58:00.251 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 3, 300 ms after the wait began.",
        "2026-11-30 21:58:00.252 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 1, 301 ms after the wait began.",
        "2026-11-30 21:58:00.262 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (1).",
        "2026-11-30 21:58:00.263 -07:00 [DBG] speech: the speech window 0x2A0C14 is asked for its provider (2).",
    ];

    /// <summary>
    /// The new lines read by their fixed words (design 15.10.3): "not delivered at try {n}" with its try, length, processing
    /// and letters (the letters past the sixteenth among them), the bound's Warning with its count; a line with no entry's
    /// start read too, its time null; and each line cut or changed by a word read as none.
    /// </summary>
    [Fact]
    public void ReadSpeechLine_reads_the_not_delivered_line_and_the_bounds_Warning()
    {
        var at = Stamp(58, 0, 100);
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.NotDelivered, at, GitSetup, 22, "All", "OOHO", 1),
            ColdHearing.ReadSpeechLine(PartialPhaseOfTwoLooks[0]));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.NotDelivered, at, GitSetup, 145, "All", "OOOOOOOOOOOOOOOH+2", 5),
            ColdHearing.ReadSpeechLine("2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 5, 145 characters, All, hr=0x00000000 (OOOOOOOOOOOOOOOH+2); said again."));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.Bound, at, Count: 20),
            ColdHearing.ReadSpeechLine("2026-11-30 21:58:00.100 -07:00 [WRN] speech: the speech window was not contacted after 20 consulted raises; a start text ends at its consulted raise from now on."));
        Assert.Equal(
            new ColdSpeechLine(ColdSpeechLineKind.NotDelivered, null, GitSetup, 22, "All", "OOHO", 1),
            ColdHearing.ReadSpeechLine("speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again."));

        string[] none =
        [
            "2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again",
            "2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000, (OOHO); said again.",
            "2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOXO); said again.",
            "2026-11-30 21:58:00.100 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x8004020a (OOHO); said again.",
            "2026-11-30 21:58:00.100 -07:00 [WRN] speech: the speech window was not contacted after twenty consulted raises; a start text ends at its consulted raise from now on.",
            "2026-11-30 21:58:00.100 -07:00 [WRN] speech: the speech window was not contacted after 20 consulted raises; a start text ends at its raise from now on.",
        ];
        Assert.All(none, line => Assert.Null(ColdHearing.ReadSpeechLine(line)));
    }

    /// <summary>
    /// A "not delivered at try 1" line opens a text's pair as "not consulted at try 1" does, and a later one is a note of
    /// the open text, no pair (design 15.10.6): the title's pair ends at its consulted raise at try 3 and the body's raise at
    /// try 1 is a text of its own, both followed by an "asked for" line within 500 ms; no problem. A text whose first line is
    /// "not delivered at try 1" and that never ended in the lines (read while it waited) is a text "not delivered" at try 1,
    /// left unpaired, named; a "not delivered" line at a later try with no first line before it is named; a withdrawal after
    /// a partial consult is paired with its "not delivered at try 1" line and named in D488's words (F11).
    /// </summary>
    [Fact]
    public void StartTexts_pairs_a_not_delivered_first_line_with_its_consulted_line()
    {
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 3, 300, "OOHOOO", true) { EndedAt = Stamp(58, 0, 251) },
                new ColdStartText(145, "consulted", 1, 301, "OOHOOO", true) { EndedAt = Stamp(58, 0, 252) },
            ],
            ColdHearing.StartTexts(PartialPhaseOfTwoLooks, GitSetup));
        Assert.Empty(ColdHearing.StartTextProblems(PartialPhaseOfTwoLooks, GitSetup, 2));

        string[] waiting = PartialPhaseOfTwoLooks[..2];
        Assert.Equal([new ColdStartText(22, "not delivered", 1, null, "OOHO", false) { EndedAt = Stamp(58, 0, 100) }], ColdHearing.StartTexts(waiting, GitSetup));
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, not delivered at try 1 (OOHO).",
                "VisualCommit.GitSetup: a \"not delivered at try 1\" line of 22 characters (OOHO) is left unpaired: the text was raised again and never ended by a consulted raise, a drop or a withdrawal in these lines (a later request of the activity not of processing All, which takes its place with no line, design 15.8.2's rule 4; the app's end while it waited; or the lines read while it still waited).",
            ],
            ColdHearing.StartTextProblems(waiting, GitSetup, 2));

        string[] orphan = PartialPhaseOfTwoLooks[1..3];
        Assert.Equal(
            [
                "VisualCommit.GitSetup: a \"not delivered at try 2\" line of 22 characters (OOHO) has no first line before it (a \"not consulted at try 1\" or a \"not delivered at try 1\" line) to belong to (design 15.10.3).",
                "VisualCommit.GitSetup: a \"consulted\" line of 22 characters at try 3 has no first line before it (a \"not consulted at try 1\" or a \"not delivered at try 1\" line) to pair with (design 15.8.6, 15.10.6).",
            ],
            ColdHearing.StartTextProblems(orphan, GitSetup, 1));

        string[] withdrawn =
        [
            PartialPhaseOfTwoLooks[0],
            "2026-11-30 21:58:00.180 -07:00 [DBG] speech: VisualCommit.GitSetup: withdrawn, 22 characters, 2 tries.",
            "2026-11-30 21:58:00.180 -07:00 [DBG] speech: VisualCommit.GitSetup: withdrawn, 145 characters, 0 tries.",
        ];
        Assert.Equal(
            [
                new ColdStartText(22, "withdrawn", 2, null, "OOHO", false) { EndedAt = Stamp(58, 0, 180) },
                new ColdStartText(145, "withdrawn", 0, null, string.Empty, false) { EndedAt = Stamp(58, 0, 180) },
            ],
            ColdHearing.StartTexts(withdrawn, GitSetup));
        Assert.Equal(
            [
                "VisualCommit.GitSetup: 0 text(s) ended by a consulted raise, not 2 (design 15.8.6): 22 characters, withdrawn after 2 tries (OOHO); 145 characters, withdrawn after 0 tries (never raised).",
                "VisualCommit.GitSetup: a text of 22 characters was withdrawn after 2 tries: the screen hid before a raise of it was consulted with a delivery's calls or seen delivered (design 15.8.2, 15.10.2).",
                "VisualCommit.GitSetup: a text of 145 characters was withdrawn after 0 tries: the screen hid before a raise of it was consulted with a delivery's calls or seen delivered (design 15.8.2, 15.10.2).",
            ],
            ColdHearing.StartTextProblems(withdrawn, GitSetup, 2));
    }

    /// <summary>
    /// The bound met (design 15.10.2's 2.5, with twenty: the lead's ruling 10.3 after the runs of try3): the title's first
    /// raise, a partial consult at 21:57:00.000, writes no line; nineteen looks, one period (150 ms) apart, find no delivery
    /// ("not delivered" at tries 1 to 19, the last at 21:57:02.850, each followed by its raise again); the twentieth writes
    /// the bound's Warning and ends the title with its stored raise's consulted line, "at try 20, 2850 ms after the wait
    /// began" (the wait dated at the end of the first raise); the body behind it, consulted in part in the bound's mode,
    /// ends at its raise. Both texts end consulted, and the Warning is the one problem, worded as the guard's: a start text
    /// ends at its consulted raise from then on, heard or not.
    /// </summary>
    [Fact]
    public void StartTextProblems_names_the_bounds_Warning()
    {
        string[] bounded =
        [
            .. Enumerable.Range(1, 19).Select(look => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"2026-11-30 21:57:{150 * look / 1000:00}.{150 * look % 1000:000} -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try {look}, 22 characters, All, hr=0x00000000 (OOHO); said again.")),
            "2026-11-30 21:57:03.000 -07:00 [WRN] speech: the speech window was not contacted after 20 consulted raises; a start text ends at its consulted raise from now on.",
            "2026-11-30 21:57:03.000 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHO) at try 20, 2850 ms after the wait began.",
            "2026-11-30 21:57:03.001 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHO) at try 1, 3001 ms after the wait began.",
        ];
        Assert.Equal("2026-11-30 21:57:02.850 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 19, 22 characters, All, hr=0x00000000 (OOHO); said again.", bounded[18]);
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 20, 2850, "OOHO", false) { EndedAt = Stamp(57, 3, 0) },
                new ColdStartText(145, "consulted", 1, 3001, "OOHO", false) { EndedAt = Stamp(57, 3, 1) },
            ],
            ColdHearing.StartTexts(bounded, GitSetup));
        Assert.Equal(
            "the bound's Warning: the speech window was not contacted after 20 consulted raises, and a start text ends at its consulted raise from then on, heard or not (design 15.10.2).",
            Assert.Single(ColdHearing.StartTextProblems(bounded, GitSetup, 2)));
        Assert.Equal(new ColdFirstLine(ColdSpeechLineKind.NotDelivered, "OOHO", Stamp(57, 0, 150), 19, Stamp(57, 0, 150), Stamp(57, 2, 850)), ColdHearing.FirstLines(bounded, GitSetup)[0]);
    }

    /// <summary>
    /// With no client nothing consults a raise (design 15.10.6, <c>Cold_first_run_unconsulted</c>): a "not delivered" line is
    /// a problem beside a start that is otherwise as the fact requires; and a start that met the bound, in the product's
    /// order (a failure of the speech front at the raiser's making, nineteen "not delivered" lines a period apart, the bound's
    /// Warning, the title's consulted line at try 20 and the body's at try 1), names what it breaks: no "not consulted at try
    /// 1" line of the title and no drop, then in the lines' order the front's failure, each "not delivered" line, the bound's
    /// Warning and each consulted raise. The product writes a "not delivered" line for start texts alone (requests marked
    /// SaidUntilConsulted: GitSetup's title and body, processing All), so no such line of another activity is sampled.
    /// </summary>
    [Fact]
    public void UnconsultedStartProblems_names_a_not_delivered_line()
    {
        var closeBegan = new DateTimeOffset(2026, 11, 30, 22, 10, 12, 600, TimeSpan.FromHours(-7));
        string[] partial =
        [
            "2026-11-30 22:10:00.500 -07:00 [INF] speech: notifications for the window 0x1C0B9E (MainWindow).",
            "2026-11-30 22:10:01.300 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 22:10:01.750 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 3, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-11-30 22:10:11.460 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 22 characters: no raise consulted in 10011 ms in front, 68 tries.",
            "2026-11-30 22:10:11.460 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 10011 ms in front, 0 tries.",
            "2026-11-30 22:10:12.700 -07:00 [DBG] speech: the speech window 0x2A0C14 is destroyed; 0 WM_GETOBJECT answered; disconnect hr=0x00000000.",
        ];
        static string NotDeliveredProblem(int tries) =>
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"VisualCommit.GitSetup: a \"not delivered at try {tries}\" line of 22 characters (OOHO) with no listener of the fact's own: a raise of it was consulted in part, so a client was registering for the app's events or had reached its speech window (design 15.10.2, 15.8.6).");
        Assert.Equal([NotDeliveredProblem(3)], ColdHearing.UnconsultedStartProblems(partial, GitSetup, 22, 145, closeBegan));

        // The bound met with no listener of the fact's own, in the product's order (design 15.10.2's 2.5): the raiser's making
        // writes its speech window's "is made" line and, its hook not added, the front's Warning; the title's first raise, a
        // partial consult at 22:10:01.300, writes no line; nineteen looks a period (150 ms) apart find no delivery, each
        // writing "not delivered at try {n}" and raising the title again, again in part; the twentieth writes the bound's
        // Warning and ends the title with its stored raise's consulted line, "at try 20, 2850 ms after the wait began" (the
        // wait dated at the end of the first raise); the body behind it, consulted in part in the bound's mode, ends at its
        // raise in the same walk, 3001 ms after the wait began.
        static string Look(int look) =>
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"2026-11-30 22:10:{(1300 + 150 * look) / 1000:00}.{(1300 + 150 * look) % 1000:000} -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try {look}, 22 characters, All, hr=0x00000000 (OOHO); said again.");
        string[] warned =
        [
            partial[0],
            "2026-11-30 22:10:00.510 -07:00 [DBG] speech: the speech window 0x2A0C14 under 0x1C0B9E is made; host provider hr=0x00000000.",
            "2026-11-30 22:10:00.510 -07:00 [WRN] speech: the speech front's window hook could not be added (Win32Exception); the window's Activated alone tells the front.",
            "System.ComponentModel.Win32Exception (5): Access is denied.",
            .. Enumerable.Range(1, 19).Select(Look),
            "2026-11-30 22:10:04.300 -07:00 [WRN] speech: the speech window was not contacted after 20 consulted raises; a start text ends at its consulted raise from now on.",
            "2026-11-30 22:10:04.300 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHO) at try 20, 2850 ms after the wait began.",
            "2026-11-30 22:10:04.301 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHO) at try 1, 3001 ms after the wait began.",
            partial[^1],
        ];
        Assert.Equal("2026-11-30 22:10:01.450 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again.", warned[4]);
        Assert.Equal("2026-11-30 22:10:04.150 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 19, 22 characters, All, hr=0x00000000 (OOHO); said again.", warned[22]);

        static string ConsultedProblem(int length) =>
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"VisualCommit.GitSetup: a raise of {length} characters was consulted (OOHO) with no listener of the fact's own: a client reached the speech window, the harness's own UI Automation reads (a client that only reads makes raises consulted, which reopens limit 3), a listener's handler still registered in the test process, or another program registered for notifications (design 15.8.6, 15.8.8).");
        string[] boundProblems =
        [
            "VisualCommit.GitSetup: no \"not consulted at try 1\" line of the title (22 characters): with no client its first raise in front is not consulted (design 15.8.6).",
            "VisualCommit.GitSetup: no \"dropped\" line of the title (22 characters): with no client the wait's limit drops it (design 15.8.2's cap).",
            "VisualCommit.GitSetup: no \"dropped\" line of the body (145 characters) with 0 tries: the body waits behind the kept title, unraised, and is dropped with it (design 15.8.2), and the title has no \"dropped\" line either (above).",
            "a failure of the speech front (D487, design 15.9), logged at 2026-11-30 22:10:00.510 -07:00: \"speech: the speech front's window hook could not be added (Win32Exception); the window's Activated alone tells the front.\": what tells the app's speech that its window came to the front cannot be vouched for in this run.",
            .. Enumerable.Range(1, 19).Select(NotDeliveredProblem),
            "the bound's Warning with no client (20 consulted raises): raises of start texts were consulted with no listener of the fact's own, and none was seen delivered (design 15.10.2).",
            ConsultedProblem(22),
            ConsultedProblem(145),
        ];
        Assert.Equal(boundProblems, ColdHearing.UnconsultedStartProblems(warned, GitSetup, 22, 145, closeBegan));
    }

    /// <summary>
    /// A release whose title is consulted in part (design 15.10.6, F9): the title raised at the click with <c>OOHO</c> awaits
    /// its look and stops the walk, so the first "in front" line says 1; the try's look writes "not delivered at try 1" and
    /// raises it again, now consulted at try 2, and the body behind it at try 1. No problem; a second "in front" line while
    /// the title awaited (a second activation, its look finding no contact) is allowed as for a text kept at try 1. A first
    /// "in front" line that says 2 before such a first line is named.
    /// </summary>
    [Fact]
    public void BehindStartProblems_allows_one_held_raised_before_a_not_delivered_first_line()
    {
        string[] partialAtTheRelease =
        [
            .. ReleasedOnce[..3],
            Behind("33.641", "speech: the window is in front; 1 held raised."),
            Behind("33.792", "speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again."),
            Behind("33.793", "speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 2, 152 ms after the wait began."),
            Behind("33.794", "speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 1, 153 ms after the wait began."),
        ];
        Assert.Empty(ColdHearing.BehindStartProblems(partialAtTheRelease, GitSetup, ClickBegan));
        Assert.Equal(
            [
                new ColdStartText(22, "consulted", 2, 152, "OOHOOO", false) { EndedAt = BehindStamp(33, 793) },
                new ColdStartText(145, "consulted", 1, 153, "OOHOOO", false) { EndedAt = BehindStamp(33, 794) },
            ],
            ColdHearing.StartTexts(partialAtTheRelease, GitSetup));

        string[] secondActivation = [.. partialAtTheRelease[..4], Behind("33.700", "speech: the window is in front; 0 held raised."), .. partialAtTheRelease[4..]];
        Assert.Empty(ColdHearing.BehindStartProblems(secondActivation, GitSetup, ClickBegan));

        string[] two = [.. partialAtTheRelease[..3], Behind("33.641", "speech: the window is in front; 2 held raised."), .. partialAtTheRelease[4..]];
        Assert.Equal(
            "D475's release at the front: the first \"the window is in front\" line after the click, logged at 2026-12-01 03:19:33.641 -07:00, says 2 held raised, not 1 (the title's raise at the release a partial consult, which awaits its look and stops the walk, the body waiting behind it; its \"not delivered at try 1\" line follows, design 15.10.2).",
            Assert.Single(ColdHearing.BehindStartProblems(two, GitSetup, ClickBegan)));
    }

    /// <summary>
    /// Each start text's first line and its partial phase, in the texts' order (design 15.10.6; <see cref="ColdHearing.FirstLines"/>):
    /// a "not delivered at try 1" first line with two "not delivered" lines 150 ms apart; a body ended at its first raise; a
    /// "not consulted at try 1" first line with one "not delivered" line at try 2, its phase 0 ms; texts consulted at their
    /// first raise with no "not delivered" line; a body never raised, with no first line. And each in run.txt's words.
    /// </summary>
    [Fact]
    public void FirstLines_reads_each_texts_first_line_and_its_partial_phase()
    {
        var firsts = ColdHearing.FirstLines(PartialPhaseOfTwoLooks, GitSetup);
        Assert.Equal(
            [
                new ColdFirstLine(ColdSpeechLineKind.NotDelivered, "OOHO", Stamp(58, 0, 100), 2, Stamp(58, 0, 100), Stamp(58, 0, 250)),
                new ColdFirstLine(ColdSpeechLineKind.RaisedConsultedAfterWait, "OOHOOO", Stamp(58, 0, 252), 0, null, null),
            ],
            firsts);
        Assert.Equal(TimeSpan.FromMilliseconds(150), firsts[0].PartialPhase);
        Assert.Null(firsts[1].PartialPhase);
        Assert.Equal(
            "its first line \"not delivered at try 1\" (OOHO), logged at 2026-11-30 21:58:00.100 -07:00; 2 \"not delivered\" line(s), the first logged at 2026-11-30 21:58:00.100 -07:00, the last at 2026-11-30 21:58:00.250 -07:00, 150 ms from the first to the last (each stamped at its look, about one period after the partial consult it reports)",
            ColdHearing.FirstLineInWords(firsts[0]));
        Assert.Equal(
            "its first line ended it at its first raise (OOHOOO), logged at 2026-11-30 21:58:00.252 -07:00; no \"not delivered\" line",
            ColdHearing.FirstLineInWords(firsts[1]));

        string[] keptThenPartial =
        [
            "2026-11-30 21:59:00.300 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:59:00.600 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-11-30 21:59:00.600 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 3, 300 ms after the wait began.",
            "2026-11-30 21:59:00.601 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 1, 301 ms after the wait began.",
        ];
        var kept = ColdHearing.FirstLines(keptThenPartial, GitSetup);
        Assert.Equal(
            [
                new ColdFirstLine(ColdSpeechLineKind.KeptAtTry1, "no call", Stamp(59, 0, 300), 1, Stamp(59, 0, 600), Stamp(59, 0, 600)),
                new ColdFirstLine(ColdSpeechLineKind.RaisedConsultedAfterWait, "OOHOOO", Stamp(59, 0, 601), 0, null, null),
            ],
            kept);
        Assert.Equal(TimeSpan.Zero, kept[0].PartialPhase);
        Assert.Equal(
            "its first line \"not consulted at try 1\" (no call), logged at 2026-11-30 21:59:00.300 -07:00; 1 \"not delivered\" line(s), the first logged at 2026-11-30 21:59:00.600 -07:00, the last at 2026-11-30 21:59:00.600 -07:00, 0 ms from the first to the last (each stamped at its look, about one period after the partial consult it reports)",
            ColdHearing.FirstLineInWords(kept[0]));
        Assert.Empty(ColdHearing.StartTextProblems(keptThenPartial, GitSetup, 2));

        string[] beforeTheApp =
        [
            "2026-11-30 21:46:02.801 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO).",
            "2026-11-30 21:46:02.809 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO).",
        ];
        Assert.Equal(
            [
                new ColdFirstLine(ColdSpeechLineKind.RaisedConsulted, "OOHOOO", Stamp(46, 2, 801), 0, null, null),
                new ColdFirstLine(ColdSpeechLineKind.RaisedConsulted, "OOHOOO", Stamp(46, 2, 809), 0, null, null),
            ],
            ColdHearing.FirstLines(beforeTheApp, GitSetup));

        string[] neverRaised = ["2026-11-30 21:50:10.260 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 10032 ms in front, 0 tries."];
        var none = Assert.Single(ColdHearing.FirstLines(neverRaised, GitSetup));
        Assert.Equal(new ColdFirstLine(null, string.Empty, null, 0, null, null), none);
        Assert.Equal("no first line in these lines (never raised, or its first raise's line not among them); no \"not delivered\" line", ColdHearing.FirstLineInWords(none));
    }

    /// <summary>
    /// When the first start text was first raised, as its lines date it (the proof round's N4; <see cref="ColdHearing.FirstRaiseAt"/>,
    /// for <c>Cold_first_run_registering</c>'s note of the race): try3's registering-01, whose title's first line is "not
    /// delivered at try 1" at 48.678 (the look's stamp) and whose ending line, consulted at try 6 at 49.304, is 792 ms after
    /// the wait began, dated at the end of the first raise: 48.512, that line written at its raise with a delivery's calls;
    /// a title ended at a look, its ending line the stored partial raise's (OOHO, no delivery's calls) written a period after
    /// that raise, dated a period late (the proof round's NF2); a "not consulted at try 1" first line and a text ended at its
    /// first raise, each at its own line's stamp; a "not delivered" text that never ended in the lines, a text never raised
    /// and no line at all: null.
    /// </summary>
    [Fact]
    public void FirstRaiseAt_dates_a_partial_consults_first_raise_by_its_ending_line()
    {
        string[] registering01 =
        [
            "2026-12-01 07:38:48.522 -07:00 [DBG] speech: the window is in front; 0 held raised.",
            "2026-12-01 07:38:48.678 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-12-01 07:38:48.831 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-12-01 07:38:48.986 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 3, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-12-01 07:38:49.144 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 4, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-12-01 07:38:49.300 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 5, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-12-01 07:38:49.304 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 6, 792 ms after the wait began.",
            "2026-12-01 07:38:49.307 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 1, 795 ms after the wait began.",
        ];
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 7, 38, 48, 512, TimeSpan.FromHours(-7)), ColdHearing.FirstRaiseAt(registering01, GitSetup));
        Assert.True(ColdHearing.HasDeliveryCalls(ColdHearing.StartTexts(registering01, GitSetup)[0].Calls));

        // A title ended at a look (the proof round's NF2): its first raise, a partial consult at 21:56:00.000, writes no line;
        // the look a period later writes "not delivered at try 1" and raises it again, again in part; the next look sees its
        // delivery (a call of the provider's outside a raise, which writes no line) and writes the stored raise's consulted
        // line, at the look's time with the raise's milliseconds, "at try 2, 150 ms after the wait began"; the body behind it
        // is raised in that walk with a delivery's calls. The date is the ending line's stamp less 150 ms, 21:56:00.150, a
        // period after the first raise; the ending line has no delivery's calls, so run.txt's note says it may be late.
        string[] endedAtALook =
        [
            "2026-11-30 21:56:00.150 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 1, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-11-30 21:56:00.300 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHO) at try 2, 150 ms after the wait began.",
            "2026-11-30 21:56:00.301 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 145 characters, All, hr=0x00000000, consulted (OOHOOO) at try 1, 301 ms after the wait began.",
        ];
        Assert.Equal(Stamp(56, 0, 150), ColdHearing.FirstRaiseAt(endedAtALook, GitSetup));
        Assert.False(ColdHearing.HasDeliveryCalls(ColdHearing.StartTexts(endedAtALook, GitSetup)[0].Calls));

        string[] keptThenPartial =
        [
            "2026-11-30 21:59:00.300 -07:00 [DBG] speech: VisualCommit.GitSetup: not consulted at try 1, 22 characters, All, hr=0x00000000 (no call); said again until a raise is consulted, for at most 10 s in front.",
            "2026-11-30 21:59:00.600 -07:00 [DBG] speech: VisualCommit.GitSetup: not delivered at try 2, 22 characters, All, hr=0x00000000 (OOHO); said again.",
            "2026-11-30 21:59:00.600 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO) at try 3, 300 ms after the wait began.",
        ];
        Assert.Equal(Stamp(59, 0, 300), ColdHearing.FirstRaiseAt(keptThenPartial, GitSetup));
        Assert.Equal(Stamp(46, 2, 801), ColdHearing.FirstRaiseAt(["2026-11-30 21:46:02.801 -07:00 [DBG] speech: VisualCommit.GitSetup: raised, 22 characters, All, hr=0x00000000, consulted (OOHOOO)."], GitSetup));

        Assert.Null(ColdHearing.FirstRaiseAt(PartialPhaseOfTwoLooks[..2], GitSetup));
        Assert.Null(ColdHearing.FirstRaiseAt(["2026-11-30 21:50:10.260 -07:00 [DBG] speech: VisualCommit.GitSetup: dropped, 145 characters: no raise consulted in 10032 ms in front, 0 tries."], GitSetup));
        Assert.Null(ColdHearing.FirstRaiseAt([], GitSetup));
    }

    /// <summary>
    /// A raise's letters hold a delivery's calls with three calls or more after the first H, as the app counts them (design
    /// 15.10.2; D488; <see cref="ColdHearing.HasDeliveryCalls"/>), the calls past the sixteenth letter, written "+{more}",
    /// counted as that many: a full consult's OOHOOO, and HOOO, OOHOOOH, an H as the sixteenth letter with three more, and
    /// thirteen letters before the H, two after it and one more, have them; a partial consult's OOHO and OOHOO, an H as the
    /// sixteenth letter with two more, letters with no H, "no call", and a text never raised (no letters) have none.
    /// </summary>
    [Fact]
    public void HasDeliveryCalls_counts_the_calls_after_the_first_H_as_the_app_does()
    {
        string[] full = ["OOHOOO", "HOOO", "OOHOOOH", "OOOOOOOOOOOOOOOH+3", "OOOOOOOOOOOOOHOO+1"];
        Assert.All(full, calls => Assert.True(ColdHearing.HasDeliveryCalls(calls), calls));
        string[] partialOrNone = ["OOHO", "OOHOO", "OOOOOOOOOOOOOOOH+2", "OOOO", "no call", ""];
        Assert.All(partialOrNone, calls => Assert.False(ColdHearing.HasDeliveryCalls(calls), calls));
    }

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
    public void The_verdict_words_a_fact_not_cold_by_design_a_silent_control_and_a_fact_with_no_control()
    {
        // The rows found through UI Automation (Cold_ref_click): its steps are not called cold.
        var refs = ColdHearing.Verdict("a branch clicked", ["a click on main: one channel: an event missing: …"], [], "after … a click on main gave exactly one notification (N) …", kind: ColdVerdictKind.WarmStepsWithControl);
        Assert.StartsWith("STEPS (a branch clicked, not cold by design): FAILED, 1 problem(s); not heard there on exactly one channel:\n", refs, StringComparison.Ordinal);
        Assert.DoesNotContain("never reads below", refs, StringComparison.Ordinal);
        Assert.EndsWith("so the failure above is the app's, not the listener's.", refs, StringComparison.Ordinal);
        Assert.Equal(string.Empty, ColdHearing.Verdict("a branch clicked", [], [], "held", kind: ColdVerdictKind.WarmStepsWithControl));

        // A control that expects no event (the notice's second try) does not vouch for the listener's hearing.
        var notice = ColdHearing.Verdict("the notice's status", ["Enter on Try again: one channel: an event missing: …"], [], "after InstanceNoticeStatus was read on purpose, … gave no notification …", kind: ColdVerdictKind.ColdWithSilentControl);
        Assert.Contains("COLD PART (the notice's status): FAILED, 1 problem(s)", notice, StringComparison.Ordinal);
        Assert.EndsWith("CONTROL (one channel): held: after InstanceNoticeStatus was read on purpose, … gave no notification …", notice, StringComparison.Ordinal);
        Assert.DoesNotContain("the failure above is the app's", notice, StringComparison.Ordinal);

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
    /// <c>Cold_first_run</c>'s verdict (design 15.8.6; D486): its steps are counted as cold steps, and a control that held,
    /// beside a cold part that failed, adds that it ran after a client had reached the app, in place of the sentence that
    /// makes the failure the app's; a cold part that held and a control that held give no verdict to write, and a control
    /// that failed is worded as any one-channel control's.
    /// </summary>
    [Fact]
    public void The_verdict_of_a_fact_whose_control_ran_after_the_start_does_not_say_whose_the_failure_is()
    {
        Assert.Equal("The control ran after a client had reached the app, so it does not say whose a failure at the start is.", ColdHearing.LateControlHeld);
        const string held = "after GitSetupTitle and GitSetupError were read on purpose, … no live region.";
        var failed = ColdHearing.Verdict("the first-run screen, steps 20 to 21a", ["at start, the body: one channel: an event missing: …"], [], held, kind: ColdVerdictKind.ColdWithLateControl);
        Assert.Equal(
            "COLD PART (the first-run screen, steps 20 to 21a): FAILED, 1 problem(s); a screen reader that never reads below what it is handed does not hear it there on exactly one channel:\n"
            + "  - at start, the body: one channel: an event missing: …\n"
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
    public void The_order_names_the_nine_facts_of_the_designs_table_the_start_with_no_client_the_start_kept_behind_and_the_start_met_while_registering_each_once()
    {
        // Design 15.4.4's table, and after its fact 7 design 15.8.6's start with no client (the lead's ruling 10.4), then the
        // start kept behind (the lead's ruling R2 of D487), then the start met by a client still registering (the lead's
        // ruling 10.9 of ruling 125, D488): twelve launches.
        Assert.Equal(
            ["Cold_rows", "Cold_tab_switch", "Cold_row_elsewhere", "Cold_ref_click", "Cold_status_bar", "Cold_palette", "Cold_first_run", "Cold_first_run_unconsulted", "Cold_first_run_behind", "Cold_first_run_registering", "Cold_notice_status", "Fallback_live_regions"],
            ColdHearing.FactOrder);
        Assert.Equal(12, ColdHearing.FactOrder.Count);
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
