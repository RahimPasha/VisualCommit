using VisualCommit.App.ViewModels.Graph;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// The cold listener's rules (<see cref="ColdHearing"/>; Phase8aColdListener), with made-up events and no app and no
/// window: what counts as heard ((F), (N), (L)) and what never does, the words compared, the warm clients that void a
/// cold listen, the switch that turns the listener on, step 2's focus event, the walk of part U's steps 3 to 8, the
/// report's words of the two rows part U does not name, the labels a commit's words are built from, the property ids read
/// raw, an event in run.txt's words (a sender of another process, or of a process that could not be read, among them) and
/// the verdict's. As <see cref="WaitForRuleTests"/>, the class constructs no fixture of a pass, makes no UI Automation call
/// and touches nothing of the desktop; it runs in the whole pass, whatever the switch, and alone with
/// <c>--filter-class "*ColdListenerRuleTests"</c>.
/// </summary>
public class ColdListenerRuleTests
{
    private const string Words = "Working changes";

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
    public void An_F_counts_in_the_graph_only_while_the_focus_after_the_move_is_the_graphs_or_the_rows()
    {
        Assert.True(ColdHearing.CountsInGraph(FocusOntoRow, Words, U.SelectedRowId));
        Assert.True(ColdHearing.CountsInGraph(FocusOntoRow, Words, U.GraphRowsId));
        Assert.False(ColdHearing.CountsInGraph(FocusOntoRow, Words, "SearchBox"));
        Assert.False(ColdHearing.CountsInGraph(FocusOntoRow, Words, null));

        // (N) and (L) count wherever the focus is.
        Assert.True(ColdHearing.CountsInGraph(PoliteRow, Words, "SearchBox"));
        Assert.True(ColdHearing.CountsInGraph(Notification, Words, null));
    }

    [Fact]
    public void A_notification_from_the_app_whose_display_string_is_the_words_is_heard_as_N()
    {
        Assert.Equal(ColdHeard.Notification, ColdHearing.Speaks(Notification));
        Assert.True(ColdHearing.Counts(Notification, Words));
        Assert.True(ColdHearing.CountsAwayFromFocus(Notification, Words));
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
        Assert.True(ColdHearing.CountsAwayFromFocus(PoliteRow, Words));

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
    public void Away_from_the_focus_a_focus_event_onto_the_row_never_counts()
    {
        Assert.True(ColdHearing.Counts(FocusOntoRow, Words));
        Assert.False(ColdHearing.CountsAwayFromFocus(FocusOntoRow, Words));
        Assert.True(ColdHearing.IsFocusOnto(FocusOntoRow, U.SelectedRowId));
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
        Assert.Empty(ColdHearing.WarmClientsAmong(["explorer", "dotnet", "VisualCommit", "NarratorHelper", "Inspector", "FlaUInspector", "sapi"]));
        Assert.Equal(["Narrator", "inspect"], ColdHearing.WarmClientsAmong(["explorer", "narrator", "INSPECT", "Narrator"]));
        Assert.Equal(["FlaUInspect", "natspeak", "ZoomText", "sapisvr"], ColdHearing.WarmClientsAmong(["SAPISVR", "zoomtext", "Natspeak", "flauinspect"]));
        Assert.Equal(
            ColdHearing.WarmClientNames,
            ColdHearing.WarmClientsAmong(["Narrator", "Magnify", "inspect", "AccEvent", "AccessibilityInsights", "nvda", "jfw", "VoiceAccess", "FlaUInspect", "natspeak", "ZoomText", "sapisvr"]));
        Assert.Equal(12, ColdHearing.WarmClientNames.Count);
    }

    [Fact]
    public void Only_the_value_1_turns_the_listener_on()
    {
        Assert.Equal("VISUALCOMMIT_COLD_LISTENER", ColdHearing.ListenerVariable);
        Assert.True(ColdHearing.IsTurnedOn("1"));
        Assert.False(ColdHearing.IsTurnedOn(null));
        Assert.False(ColdHearing.IsTurnedOn(string.Empty));
        Assert.False(ColdHearing.IsTurnedOn("0"));
        Assert.False(ColdHearing.IsTurnedOn("true"));
        Assert.False(ColdHearing.IsTurnedOn(" 1"));
        Assert.StartsWith("VISUALCOMMIT_COLD_LISTENER=1 turns on the cold listener", ColdHearing.SkipReason, StringComparison.Ordinal);
    }

    [Fact]
    public void Step_2_takes_only_a_focus_event_from_a_List_named_Commit_graph()
    {
        var graph = FocusOntoRow with { AutomationId = U.GraphRowsId, ControlType = "List", ClassName = "CommitGraphControl", Name = U.GraphName };
        Assert.True(ColdHearing.IsStep2GraphFocus(graph));
        Assert.False(ColdHearing.IsStep2GraphFocus(graph with { ControlType = "Pane" }));
        Assert.False(ColdHearing.IsStep2GraphFocus(graph with { Name = "Commit graph, list" }));
        Assert.False(ColdHearing.IsStep2GraphFocus(graph with { Name = RealApp.NotReadable }));
        Assert.False(ColdHearing.IsStep2GraphFocus(graph with { Kind = ColdEventKind.LiveRegion }));
        Assert.False(ColdHearing.IsStep2GraphFocus(graph with { FromApp = false, ProcessId = 804 }));
        Assert.False(ColdHearing.IsStep2GraphFocus(FocusOntoRow));
    }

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

    [Fact]
    public void An_event_in_words_names_its_kind_sender_live_setting_runtime_id_and_what_it_speaks()
    {
        var mark = TimeSpan.FromSeconds(1);
        var focus = ColdHearing.Describe(FocusOntoRow, mark, counted: true);
        Assert.StartsWith("+40 ms Focus from GraphSelectedRow (ListItem, class CommitGraphRow) \"Working changes\", live setting Off, runtime id 3.1234, read at +50 ms", focus, StringComparison.Ordinal);
        Assert.Contains("PositionInSet not supported, SizeOfSet not supported, SelectionItem.IsSelected true", focus, StringComparison.Ordinal);
        Assert.EndsWith("(F) speaks \"Working changes\" [COUNTED]", focus, StringComparison.Ordinal);

        // The typed read stands beside the raw one, for the record.
        var live = ColdHearing.Describe(PoliteRow with { LiveSettingTyped = "Polite" }, mark, counted: false);
        Assert.Contains("\"Working changes\", live setting Polite (FlaUI's typed read Polite), runtime id 3.1234", live, StringComparison.Ordinal);

        var notification = ColdHearing.Describe(Notification, mark, counted: false);
        Assert.Contains("notification kind ActionCompleted, processing MostRecent, display string \"Working changes\", activity id \"VisualCommit.GraphRow\"", notification, StringComparison.Ordinal);
        Assert.DoesNotContain("[COUNTED]", notification, StringComparison.Ordinal);

        var structure = ColdHearing.Describe(PoliteRow with { Kind = ColdEventKind.Structure, Detail = "ChildrenInvalidated" }, mark, counted: false);
        Assert.EndsWith("; ChildrenInvalidated; speaks nothing by the rules", structure, StringComparison.Ordinal);

        Assert.Equal("+40 ms Focus from another process (804), not the app's", ColdHearing.Describe(FocusOntoRow with { FromApp = false, ProcessId = 804 }, mark, counted: false));
        Assert.Equal(
            "LiveRegion from GraphSelectedRow \"Working changes\" (live setting Polite); Structure ChildrenInvalidated from GraphRows; 1 from other processes",
            ColdHearing.Briefly([PoliteRow, PoliteRow with { Kind = ColdEventKind.Structure, AutomationId = U.GraphRowsId, Detail = "ChildrenInvalidated" }, FocusOntoRow with { FromApp = false }]));
        Assert.Equal("none", ColdHearing.Briefly([]));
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
        Assert.False(ColdHearing.CountsAwayFromFocus(PoliteRow with { FromApp = false, ProcessId = null }, Words));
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
    public void The_verdict_tells_a_silent_cold_part_beside_a_control_that_heard_from_a_deaf_listener()
    {
        Assert.Equal(string.Empty, ColdHearing.Verdict("the rows", [], [], "Down gave (L)."));

        var silent = ColdHearing.Verdict("the rows", ["step 3, move 1 of 22, Down: no event a screen reader speaks carried \"Working changes\""], [], "Down gave (L) from GraphSelectedRow.");
        Assert.StartsWith("COLD PART (the rows): FAILED, 1 problem(s)", silent, StringComparison.Ordinal);
        Assert.Contains("  - step 3, move 1 of 22, Down: no event", silent, StringComparison.Ordinal);
        Assert.Contains("WARM CONTROL: held: Down gave (L) from GraphSelectedRow. The listener hears what a warm element raises, so the silence above is the app's", silent, StringComparison.Ordinal);

        var deaf = ColdHearing.Verdict("the rows", ["step 3: silent"], ["warm control, Down: silent"], string.Empty);
        Assert.Contains("WARM CONTROL: FAILED, 1 problem(s): the listener heard nothing either", deaf, StringComparison.Ordinal);
        Assert.Contains("the cold part proves nothing", deaf, StringComparison.Ordinal);

        var warmOnly = ColdHearing.Verdict("the rows", [], ["warm control, Down: silent"], string.Empty);
        Assert.StartsWith("COLD PART (the rows): held", warmOnly, StringComparison.Ordinal);
    }

    [Fact]
    public void A_warm_control_that_was_not_run_fails_the_verdict_and_says_why_even_after_a_cold_part_that_held()
    {
        var stopped = ColdHearing.Verdict("the rows", ["step 2: 6 F6 presses gave no focus event from the app onto GraphRows"], [], string.Empty, "the focus never reached GraphRows");
        Assert.Contains("COLD PART (the rows): FAILED, 1 problem(s)", stopped, StringComparison.Ordinal);
        Assert.Contains("WARM CONTROL: NOT RUN: the focus never reached GraphRows. Without it the cold part's result cannot be told from a deaf listener's.", stopped, StringComparison.Ordinal);
        Assert.DoesNotContain("WARM CONTROL: held", stopped, StringComparison.Ordinal);
        Assert.DoesNotContain("may be deaf", stopped, StringComparison.Ordinal);

        var heldAlone = ColdHearing.Verdict("the rows", [], [], string.Empty, "the app's window is not the foreground window, so no key is sent");
        Assert.NotEqual(string.Empty, heldAlone);
        Assert.StartsWith("COLD PART (the rows): held", heldAlone, StringComparison.Ordinal);
        Assert.Contains("WARM CONTROL: NOT RUN: the app's window is not the foreground window", heldAlone, StringComparison.Ordinal);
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
}
