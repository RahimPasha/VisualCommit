using System.Reflection;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Controls;
using VisualCommit.App.ViewModels.Graph;
using VisualCommit.App.Views;
using VisualCommit.App.Views.Shell;
using VisualCommit.Core;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.App.Tests.CommitGraphControlTests;

namespace VisualCommit.App.Tests;

/// <summary>
/// The graph row's keyboard focus (D474 (1); docs/phase-8a-design.md 15.1.2's rules R1 to R8 and
/// 15.2.10's facts F1 to F40, F11b, F13b and F16b): while the graph has a row, the keyboard focus in
/// the graph rests on the active one of its two <see cref="GraphRowCursor"/> children, keyed to the
/// exposed row (the selected row, or with nothing selected the entry row, not selected, D481), and
/// each move of the row is one focus event onto the other cursor, as a list box moves the focus
/// from item to item; the graph itself holds the focus only while it has no row.
/// </summary>
/// <remarks>
/// <para>
/// A bare graph in a headless window between a text box above it and one below it, where Tab is
/// pressed (<see cref="Scene"/>), with no git: <see cref="CommitGraphControlTests"/>' <c>Host</c>
/// and <c>Linear</c>, UTC dates. What a client is told is read the way a client reads it: the
/// window's focus events through <see cref="FocusEventRecorder"/>, the peers through
/// <see cref="ControlAutomationPeer.CreatePeerForElement"/> (a client's first read makes them) and
/// their events, the announcements through <see cref="RecordingSpeech"/>. The cursors are reached
/// through the graph's public members alone (<see cref="CommitGraphControl.RowCursors"/>,
/// <see cref="CommitGraphControl.ActiveRowCursor"/>), their peer through the automation tree: the app
/// has no InternalsVisibleTo.
/// </para>
/// <para>
/// The facts were written before the rows package's code (15.5.3): on the contract commit, where
/// the cursors exist but are no children and the graph itself takes the focus, every fact fails
/// by an assertion but F25, F33, F34 and F35, which hold behaviour the contract has already. Each
/// fact that says what is not announced or not moved holds it beside something that is (15.2.10).
/// </para>
/// <para>
/// The readers' first round added F29b (R8's old value after a time with no row on the focused
/// graph) and sharpened F4, F10, F20, F28, F29 and F39 (a move raises no help text change; the
/// order of the children, focus and Selection changes against the announcement and the Name change;
/// the recorders behind F39's silences shown to hear).
/// </para>
/// <para>
/// The lead's ruling at the package's final check (2026-11-30) added F41: a stale element a client
/// kept acts on nothing.
/// </para>
/// </remarks>
public sealed class GraphRowFocusTests
{
    /// <summary>The graph area at 1100×700, as <see cref="CommitGraphControlTests"/> shows it.</summary>
    private const double AreaWidth = 440;

    private const double RowsHeight = 558;

    private static readonly DateDisplay Utc = new(TimeZoneInfo.Utc);

    private static readonly DateDisplay PlusTwo = new(TimeZoneInfo.CreateCustomTimeZone("Plus two", TimeSpan.FromHours(2), "Plus two", "Plus two"));

    /// <summary>The working-changes row's words, as the graph speaks them with its default text.</summary>
    private static readonly string WorkingWords = GraphRowSpeech.WorkingRowName(CommitGraphControl.DefaultWorkingRowText);

    /// <summary>F1 (R1, R5, R6; D474 (1)): Tab enters on the row's cursor, one focus event, and no peer of the graph is made.</summary>
    [AvaloniaFact]
    public void F1_Tab_into_the_graph_with_a_row_is_one_focus_event_on_the_row_and_makes_no_peer_of_the_graph()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(5), Dates = Utc, SelectedIndex = 2 });
        scene.FocusAbove();

        // A handler of the window's focus event before the recorder's, so that it sees the graph's peer
        // as the event finds it, before any property of the focused peer is read.
        var graphPeerAtEvents = new List<bool>();
        var window = (WindowBaseAutomationPeer)ControlAutomationPeer.CreatePeerForElement(scene.Window);
        window.FocusChanged += (_, _) => graphPeerAtEvents.Add(ControlAutomationPeer.FromElement(scene.Graph) is not null);
        using var events = scene.RecordFocus();

        scene.Tab();

        AssertRow(Assert.Single(events.Events), Words(scene.Graph, 2), selected: true);
        Assert.Equal([false], graphPeerAtEvents);
        Assert.Null(ControlAutomationPeer.FromElement(scene.Graph));
        Assert.Same(scene.Graph.ActiveRowCursor, scene.Focused);
        Assert.True(scene.Graph.HoldsFocus);
        Assert.False(scene.Graph.IsFocused);
        Assert.Contains(":focus-visible", scene.Graph.ActiveRowCursor.Classes);
        Assert.Equal(GraphFocus.Row, scene.Shape);
    }

    /// <summary>F2 (R1, R3, R5): each key that lands on another row is one focus event, onto the cursors by turns.</summary>
    [AvaloniaFact]
    public void F2_Each_key_that_lands_on_another_row_is_one_focus_event_on_the_other_cursor_by_turns()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(scene.Graph, 2), selected: true);

        foreach (var (key, row) in new[] { (Key.Down, 3), (Key.Down, 4), (Key.Down, 5), (Key.Up, 4) })
        {
            var mark = events.Count;
            scene.Press(key);
            AssertRow(Assert.Single(events.Since(mark)), Words(scene.Graph, row), selected: true);
        }

        // By turns: each event on another peer than the one before, and on the one two before.
        var all = events.Events;
        for (var index = 1; index < all.Count; index++)
        {
            Assert.NotSame(all[index - 1].Peer, all[index].Peer);
            if (index >= 2)
            {
                Assert.Same(all[index - 2].Peer, all[index].Peer);
            }
        }

        var graph = ControlAutomationPeer.CreatePeerForElement(scene.Graph);
        var child = Assert.Single(graph.GetChildren());
        Assert.Same(all[^1].Peer, child);
        Assert.Same(graph, child.GetParent());
        Assert.True(child.HasKeyboardFocus());
    }

    /// <summary>F3 (R3): End and Home move once each, Page Down on the last row not at all.</summary>
    [AvaloniaFact]
    public void F3_End_and_Home_move_once_each_and_PageDown_on_the_last_row_not_at_all()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(100), Dates = Utc, SelectedIndex = 50 });
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(scene.Graph, 50), selected: true);

        scene.Press(Key.End);
        Assert.Equal(2, events.Count);
        scene.Press(Key.PageDown);
        Assert.Equal(2, events.Count);
        scene.Press(Key.Home);

        Assert.Equal([Words(scene.Graph, 50), Words(scene.Graph, 99), Words(scene.Graph, 0)], events.Events.Select(focus => focus.Name));
        Assert.All(events.Events, focus => AssertRowShape(focus));
    }

    /// <summary>
    /// F4 (R3, R5): Shift with an arrow moves the focus with the focus row, whose hint counts the
    /// selection; and a move back onto a cursor last keyed to that row under another count (Up alone
    /// after two Shift+Downs, onto the row now selected alone) gives the hint by its focus event alone,
    /// with no help text change after it (15.2.6: a move raises none; the readers' P-1 and F-2).
    /// </summary>
    [AvaloniaFact]
    public void F4_Shift_and_an_arrow_move_the_focus_with_the_focus_row_and_its_hint_counts_the_selection()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 4 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(graph, 4), selected: true);
        var changes = new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));

        foreach (var (key, modifiers, row, count) in new[]
        {
            (Key.Down, RawInputModifiers.Shift, 5, 2),
            (Key.Down, RawInputModifiers.Shift, 6, 3),
            (Key.Up, RawInputModifiers.Shift, 5, 2),
            (Key.Down, RawInputModifiers.Shift, 6, 3),

            // Up alone selects row 5 alone: back onto the cursor last keyed to row 5 with two selected.
            (Key.Up, RawInputModifiers.None, 5, 1),
        })
        {
            var mark = events.Count;
            scene.Press(key, modifiers);
            var moved = Assert.Single(events.Since(mark));
            AssertRow(moved, Words(graph, row), selected: true);
            Assert.Equal(GraphRowSpeech.Hint(graph.Data!.CommitAt(row), count, matchesSearch: false), moved.HelpText);
            Assert.Equal(count, graph.Selection.Count);
            Assert.Equal(GraphFocus.Row, scene.Shape);
        }

        Assert.Same(events.Last.Peer, Assert.Single(SelectionOf(ControlAutomationPeer.CreatePeerForElement(graph))));
        Assert.Empty(changes.HelpTexts);
        Assert.Empty(changes.Names);
    }

    /// <summary>
    /// F5 (D481; R1, R5, R6): with nothing selected Tab is one focus event onto the entry row, not
    /// selected, and the first Down one onto the other cursor, the same row selected.
    /// </summary>
    [AvaloniaFact]
    public void F5_With_nothing_selected_Tab_is_one_focus_event_on_the_entry_row_not_selected_and_the_first_Down_one_on_it_selected()
    {
        foreach (var showsWorkingRow in new[] { false, true })
        {
            using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, ShowsWorkingRow = showsWorkingRow });
            var graph = scene.Graph;
            var entryWords = showsWorkingRow ? WorkingWords : Words(graph, 0);
            scene.FocusAbove();
            using var events = scene.RecordFocus();

            scene.Tab();

            var entered = Assert.Single(events.Events);
            AssertRow(entered, entryWords, selected: false);
            Assert.Equal(showsWorkingRow ? string.Empty : Hint(graph, 0), entered.HelpText);
            var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);
            Assert.Same(entered.Peer, Assert.Single(graphPeer.GetChildren()));
            Assert.Empty(SelectionOf(graphPeer));
            Assert.True(graph.ExposesRow);
            Assert.False(graph.ExposedRowIsSelected);
            Assert.Equal(GraphFocus.Row, scene.Shape);

            // The focus selected nothing.
            Assert.Equal((-1, false), (graph.SelectedIndex, graph.IsWorkingRowSelected));

            var mark = events.Count;
            scene.Press(Key.Down);

            var selected = Assert.Single(events.Since(mark));
            Assert.NotSame(entered.Peer, selected.Peer);
            AssertRow(selected, entryWords, selected: true);
            Assert.Equal(showsWorkingRow ? (-1, true) : (0, false), (graph.SelectedIndex, graph.IsWorkingRowSelected));
            Assert.Same(selected.Peer, Assert.Single(SelectionOf(graphPeer)));
            Assert.True(graph.ExposedRowIsSelected);

            mark = events.Count;
            scene.Press(Key.Down);
            AssertRow(Assert.Single(events.Since(mark)), Words(graph, showsWorkingRow ? 0 : 1), selected: true);
            Assert.DoesNotContain(events.Events, focus => focus.AutomationId == GraphRowsId);
        }
    }

    /// <summary>
    /// F6 (D481; 15.2.4 step 2; D479): a selection that goes away while the focus is in the graph is
    /// one focus event onto the entry row, not selected; one made by code is one onto the selected row;
    /// a Ctrl+click on the one selected row empties the selection and is one onto the entry row.
    /// </summary>
    [AvaloniaFact]
    public void F6_A_selection_that_goes_while_the_focus_is_in_the_graph_is_one_focus_event_on_the_entry_row_not_selected()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        scene.Press(Key.Down);
        Assert.Equal(3, graph.SelectedIndex);
        Assert.Equal(GraphFocus.Row, scene.Shape);

        var mark = events.Count;
        var before = events.Last.Peer;
        graph.SelectedIndex = -1;
        RunJobs();

        var gone = Assert.Single(events.Since(mark));
        Assert.NotSame(before, gone.Peer);
        AssertRow(gone, Words(graph, 0), selected: false);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.False(graph.ExposedRowIsSelected);

        mark = events.Count;
        graph.SelectedIndex = 3;
        RunJobs();

        var back = Assert.Single(events.Since(mark));
        Assert.NotSame(gone.Peer, back.Peer);
        AssertRow(back, Words(graph, 3), selected: true);

        // A Ctrl+click on the one selected row removes it: nothing is selected (Toggle, 15.2.2).
        mark = events.Count;
        scene.Click(graph.RowBounds(3).Center, Raw(graph.CommandModifiers));

        Assert.True(graph.Selection.IsEmpty);
        Assert.Equal(-1, graph.SelectedIndex);
        var toggled = Assert.Single(events.Since(mark));
        Assert.NotSame(back.Peer, toggled.Peer);
        AssertRow(toggled, Words(graph, 0), selected: false);
        Assert.DoesNotContain(events.Events, focus => focus.AutomationId == GraphRowsId);
    }

    /// <summary>F7 (R2, case A4): the graph asked for the focus with a row hands it to the active cursor, and its Focus() answers false.</summary>
    [AvaloniaFact]
    public void F7_The_graph_asked_for_with_a_row_hands_the_focus_to_the_active_cursor_and_answers_false()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();

        var answered = graph.Focus(NavigationMethod.Tab);
        RunJobs();

        Assert.False(answered);
        Assert.Same(graph.ActiveRowCursor, scene.Focused);
        AssertRow(Assert.Single(events.Events), Words(graph, 2), selected: true);
        Assert.Equal(new Visual[] { graph }, Adorned(graph));
        Assert.Contains(":focus-visible", graph.ActiveRowCursor.Classes);
    }

    /// <summary>F8 (R2, case A2 and the cancel): the graph or its cursor asked for again while the cursor holds the focus changes nothing.</summary>
    [AvaloniaFact]
    public void F8_The_graph_or_its_cursor_asked_for_again_while_the_cursor_holds_the_focus_changes_nothing()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var focused = scene.Focused;
        var frame = Adorned(graph);
        var (got, lost) = (0, 0);
        graph.AddHandler(InputElement.GotFocusEvent, (_, _) => got++, RoutingStrategies.Bubble, handledEventsToo: true);
        graph.AddHandler(InputElement.LostFocusEvent, (_, _) => lost++, RoutingStrategies.Bubble, handledEventsToo: true);
        using var events = scene.RecordFocus();
        var mark = events.Count;

        graph.Focus();
        graph.Focus(NavigationMethod.Tab);
        graph.ActiveRowCursor.Focus();
        RunJobs();

        Assert.Empty(events.Since(mark));
        Assert.Equal((0, 0), (got, lost));
        Assert.Same(focused, scene.Focused);
        Assert.Equal(frame, Adorned(graph));
        Assert.Contains(":focus-visible", graph.ActiveRowCursor.Classes);
    }

    /// <summary>
    /// F9 (R2, cases B1 and B2; D481): a cursor asked for while the graph has no row gives the graph
    /// the focus, or nothing when the graph has it; with rows and nothing selected the same cursor
    /// takes the focus, keyed to the entry row, not selected.
    /// </summary>
    [AvaloniaFact]
    public void F9_A_cursor_asked_for_while_the_graph_has_no_row_gives_the_graph_the_focus_or_nothing_when_the_graph_has_it()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(0), Dates = Utc, ShowsWorkingRow = false });
        var graph = scene.Graph;
        var cursor = graph.RowCursors[0];
        scene.FocusAbove();
        using var events = scene.RecordFocus();

        cursor.Focus();
        RunJobs();

        AssertGraphRows(Assert.Single(events.Events));
        Assert.Same(graph, scene.Focused);
        Assert.Equal(GraphFocus.Graph, scene.Shape);

        // The graph has the focus: a cursor asked for again changes nothing.
        var mark = events.Count;
        cursor.Focus();
        graph.RowCursors[1].Focus();
        RunJobs();
        Assert.Empty(events.Since(mark));
        Assert.Same(graph, scene.Focused);

        // Rows, nothing selected: the same cursor asked for from the box takes the focus, on the entry row.
        scene.FocusAbove();
        graph.Data = Linear(10);
        RunJobs();
        mark = events.Count;

        cursor.Focus();
        RunJobs();

        Assert.Same(cursor, scene.Focused);
        Assert.Same(cursor, graph.ActiveRowCursor);
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 0), selected: false);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.False(graph.ExposedRowIsSelected);
        Assert.Equal(-1, graph.SelectedIndex);
    }

    /// <summary>
    /// F10 (R2, case B2; 15.2.3; R5, R6): the other cursor asked for from outside becomes the active
    /// one, keyed to the row; the graph's children are renewed before its focus event and its
    /// Selection change, the selection now its peer, follows the event (15.2.6; the readers' F-3, P-2).
    /// </summary>
    [AvaloniaFact]
    public void F10_The_other_cursor_asked_for_from_outside_becomes_the_active_one_keyed_to_the_row()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        scene.Press(Key.Down);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var stale = scene.Other;
        scene.FocusAbove();
        var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);
        var order = InOrder(graphPeer, scene.Window);
        var mark = events.Count;

        stale.Focus(NavigationMethod.Tab);
        RunJobs();

        Assert.Same(stale, scene.Focused);
        Assert.Same(stale, graph.ActiveRowCursor);
        var arrived = Assert.Single(events.Since(mark));
        AssertRow(arrived, Words(graph, 3), selected: true);
        Assert.Same(arrived.Peer, Assert.Single(graphPeer.GetChildren()));
        Assert.Same(arrived.Peer, Assert.Single(SelectionOf(graphPeer)));
        Assert.Equal(["Children", "Focus", "Selection"], order);
        AssertTabStops(graph);
        Assert.True(KeyboardNavigation.GetIsTabStop(stale));
    }

    /// <summary>F11 (R2, case A3; D479): a click from outside on a row is one focus event on that row, without the frame.</summary>
    [AvaloniaFact]
    public void F11_A_click_from_outside_on_a_row_is_one_focus_event_on_that_row_without_the_frame()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(8), Dates = Utc, SelectedIndex = 1 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();

        scene.Click(graph.RowBounds(4).Center);

        AssertRow(Assert.Single(events.Events), Words(graph, 4), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Empty(Adorned(graph));

        var mark = events.Count;
        scene.Click(graph.RowBounds(2).Center);

        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 2), selected: true);
        Assert.Empty(Adorned(graph));
    }

    /// <summary>
    /// F11b (D479; 15.2.2, the press on a multi-selection): a press from outside on a row of a
    /// multi-selection is one focus event onto its focus row and the release one onto the row; a drag
    /// begun from the press leaves the press's alone; a Ctrl+click that removes the focus row is one
    /// event onto the nearest selected row.
    /// </summary>
    [AvaloniaFact]
    public void F11b_A_press_from_outside_on_a_row_of_a_multi_selection_is_one_event_on_its_focus_row_and_the_release_one_on_the_row()
    {
        // A branch label on row 2, so that a drag can begin from a press on that row (4g).
        var sha2 = Linear(10).CommitAt(2).Sha;
        var data = Linear(10, [_ => Branch("feature/drag")(sha2)]);
        using var scene = Scene.Show(new CommitGraphControl { Data = data, Dates = Utc }, withDragLayer: true);
        var graph = scene.Graph;
        void SelectTwoToFour()
        {
            graph.Selection = new GraphSelection([data.CommitAt(2).Sha, data.CommitAt(3).Sha, data.CommitAt(4).Sha], anchor: data.CommitAt(2).Sha, focus: data.CommitAt(4).Sha);
            graph.SelectedIndex = -1;
            scene.FocusAbove();
        }

        SelectTwoToFour();
        using var events = scene.RecordFocus();
        var onRow2 = graph.RowBounds(2).Center;

        // The press keeps the multi-selection: one event onto its focus row, row 4, with the count.
        scene.PressAt(onRow2);
        var pressed = Assert.Single(events.Events);
        AssertRow(pressed, Words(graph, 4), selected: true);
        Assert.Equal(GraphRowSpeech.Hint(data.CommitAt(4), 3, matchesSearch: false), pressed.HelpText);
        Assert.Equal(3, graph.Selection.Count);

        // The release without a drag selects row 2 alone: one event more.
        var mark = events.Count;
        scene.ReleaseAt(onRow2);
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 2), selected: true);
        Assert.Equal(2, graph.SelectedIndex);

        // Again from the box, with a drag begun from the press on row 2's branch label.
        SelectTwoToFour();
        mark = events.Count;
        var onLabel = Assert.Single(graph.LabelsInRow(2)).Bounds.Center;
        scene.PressAt(onLabel);
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 4), selected: true);
        scene.DragFromThePress(onLabel, onLabel + new Vector(24, 0));
        Assert.Single(events.Since(mark));
        Assert.Equal(3, graph.Selection.Count);
        Assert.Equal(GraphFocus.Row, scene.Shape);

        // A Ctrl+click from the box that removes row 4, the focus row: the nearest selected row above.
        SelectTwoToFour();
        mark = events.Count;
        scene.Click(graph.RowBounds(4).Center, Raw(graph.CommandModifiers));
        var toggled = Assert.Single(events.Since(mark));
        AssertRow(toggled, Words(graph, 3), selected: true);
        Assert.Equal(GraphRowSpeech.Hint(data.CommitAt(3), 2, matchesSearch: false), toggled.HelpText);
        Assert.Equal(2, graph.Selection.Count);
    }

    /// <summary>
    /// F12 (R2, cases A3, A4 and A1; D481): a click from outside below the last row is one focus event
    /// onto the selected row, with none selected onto the entry row, and with no row at all onto the
    /// graph itself.
    /// </summary>
    [AvaloniaFact]
    public void F12_A_click_from_outside_below_the_last_row_focuses_the_selected_row_or_with_none_selected_the_entry_row()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(5), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        var belowTheRows = new Point(200, graph.RowBounds(4).Bottom + 20);
        scene.FocusAbove();
        using var events = scene.RecordFocus();

        scene.Click(belowTheRows);
        AssertRow(Assert.Single(events.Events), Words(graph, 2), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Equal(2, graph.SelectedIndex);

        scene.FocusAbove();
        graph.SelectedIndex = -1;
        RunJobs();
        var mark = events.Count;
        scene.Click(belowTheRows);
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 0), selected: false);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Equal(-1, graph.SelectedIndex);

        // No row at all, the control taller than its rows: the graph itself.
        scene.FocusAbove();
        graph.Data = Linear(0);
        RunJobs();
        mark = events.Count;
        scene.Click(belowTheRows);
        AssertGraphRows(Assert.Single(events.Since(mark)));
        Assert.Equal(GraphFocus.Graph, scene.Shape);
    }

    /// <summary>F13 (D479; 15.2.2): a right-click from outside selects and focuses the row before the menu is asked for.</summary>
    [AvaloniaFact]
    public void F13_A_right_click_from_outside_selects_and_focuses_the_row_before_the_menu_is_asked_for()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 1 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        var atRequest = new List<(int Events, IInputElement? Focused, GraphFocus Shape, int Selected, string? Name)>();
        graph.ContextRequestedAt += (_, e) =>
        {
            atRequest.Add((events.Count, scene.Focused, scene.Shape, graph.SelectedIndex, events.Count > 0 ? events.Last.Name : null));
            e.Handled = true;
        };

        scene.RightClick(graph.RowBounds(4).Center);

        var request = Assert.Single(atRequest);
        Assert.Equal((1, GraphFocus.Row, 4, Words(graph, 4)), (request.Events, request.Shape, request.Selected, request.Name));
        Assert.Same(graph.ActiveRowCursor, request.Focused);
        AssertRow(Assert.Single(events.Events), Words(graph, 4), selected: true);
    }

    /// <summary>
    /// F13b (D479; R3's update run at once in the context request; R8): a right-click on another row
    /// with the focus in the graph is one focus event onto that row, recorded before the menu is
    /// asked for, and no announcement.
    /// </summary>
    [AvaloniaFact]
    public void F13b_A_right_click_on_another_row_with_the_focus_in_the_graph_is_one_focus_event_on_that_row_before_the_menu_and_no_announcement()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 1 });
        var graph = scene.Graph;
        scene.FocusAbove();
        scene.Tab();
        scene.Press(Key.Down);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var before = scene.Focused;
        var speech = scene.RecordSpeech();
        using var events = scene.RecordFocus();
        var atRequest = new List<(int Events, IInputElement? Focused, GraphFocus Shape, int Selected, string? Name)>();
        graph.ContextRequestedAt += (_, e) =>
        {
            atRequest.Add((events.Count, scene.Focused, scene.Shape, graph.SelectedIndex, events.Count > 0 ? events.Last.Name : null));
            e.Handled = true;
        };

        scene.RightClick(graph.RowBounds(5).Center);

        var request = Assert.Single(atRequest);
        Assert.Equal((1, GraphFocus.Row, 5, Words(graph, 5)), (request.Events, request.Shape, request.Selected, request.Name));
        Assert.NotSame(before, request.Focused);
        Assert.Same(graph.ActiveRowCursor, request.Focused);

        // After the handler, no further event, and nothing announced: the focus was in the graph.
        AssertRow(Assert.Single(events.Events), Words(graph, 5), selected: true);
        Assert.Empty(speech.Requests);
    }

    /// <summary>
    /// F14 (R3): the row update runs at Default, after the Loaded jobs: a key raised on the focused
    /// cursor without the dispatcher moves no focus at Loaded and moves it once at Default.
    /// </summary>
    [AvaloniaFact]
    public void F14_The_row_update_runs_at_Default_after_the_Loaded_jobs()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var mark = events.Count;
        int? atLoaded = null;

        // Routed on the focused element without the dispatcher: Avalonia.Headless's KeyPress runs the
        // dispatcher before and after its input.
        RaiseKeyDown(scene.Focused, Key.Down);
        Dispatcher.UIThread.Post(() => atLoaded = events.Count - mark, DispatcherPriority.Loaded);

        Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        Assert.Equal(0, atLoaded);
        Assert.Empty(events.Since(mark));
        Assert.Equal(3, graph.SelectedIndex);

        Dispatcher.UIThread.RunJobs(DispatcherPriority.Default);
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 3), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
    }

    /// <summary>F15 (R3): two keys handled in one dispatcher turn are one focus event, onto the last row.</summary>
    [AvaloniaFact]
    public void F15_Two_keys_in_one_dispatcher_turn_are_one_focus_event_on_the_last_row()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var mark = events.Count;

        RaiseKeyDown(scene.Focused, Key.Down);
        RaiseKeyDown(scene.Focused, Key.Down);
        RunJobs();

        Assert.Equal(4, graph.SelectedIndex);
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 4), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
    }

    /// <summary>F16 (R4, D478): a new data context whose row has the same key moves the focus to the other cursor.</summary>
    [AvaloniaFact]
    public void F16_A_new_data_context_whose_row_has_the_same_key_moves_the_focus_to_the_other_cursor()
    {
        using var scene = Scene.Show(new CommitGraphControl
        {
            Data = Linear(5),
            Dates = Utc,
            ShowsWorkingRow = true,
            IsWorkingRowSelected = true,
            DataContext = new object(),
        });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), WorkingWords, selected: true);

        // Another tab, the working-changes row selected there too, and back: one event each, by turns.
        foreach (var data in new[] { Linear(7), Linear(5) })
        {
            var mark = events.Count;
            var before = events.Last.Peer;
            graph.DataContext = new object();
            graph.Data = data;
            RunJobs();

            var switched = Assert.Single(events.Since(mark));
            Assert.NotSame(before, switched.Peer);
            AssertRow(switched, WorkingWords, selected: true);
            Assert.Equal(GraphFocus.Row, scene.Shape);
        }

        var moved = events.Count;
        scene.Press(Key.Down);
        AssertRow(Assert.Single(events.Since(moved)), Words(graph, 0), selected: true);
    }

    /// <summary>
    /// F16b (R4, D478, D481; 15.2.4 step 2, whose re-key in place needs the same generation): a new
    /// data context with nothing selected moves the focus from one entry row to the other, also with
    /// the same key, and with entry rows that differ.
    /// </summary>
    [AvaloniaFact]
    public void F16b_A_new_data_context_with_nothing_selected_moves_the_focus_from_one_entry_row_to_the_other_also_with_the_same_key()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(5), Dates = Utc, ShowsWorkingRow = true, DataContext = new object() });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), WorkingWords, selected: false);
        var speech = scene.RecordSpeech();

        // Both entry rows the working-changes row, not selected: the same key, and still one event each.
        foreach (var data in new[] { Linear(7), Linear(5) })
        {
            var mark = events.Count;
            var before = events.Last.Peer;
            graph.DataContext = new object();
            graph.Data = data;
            RunJobs();

            var switched = Assert.Single(events.Since(mark));
            Assert.NotSame(before, switched.Peer);
            AssertRow(switched, WorkingWords, selected: false);
            Assert.Equal(GraphFocus.Row, scene.Shape);
            Assert.False(graph.ExposedRowIsSelected);
        }

        var all = events.Events;
        Assert.Same(all[^3].Peer, all[^1].Peer);

        // Entry rows that differ: the working-changes row shown in one data context and not in the other.
        foreach (var (data, shows) in new[] { (Linear(6), false), (Linear(5), true) })
        {
            var mark = events.Count;
            graph.DataContext = new object();
            graph.Data = data;
            graph.ShowsWorkingRow = shows;
            RunJobs();

            AssertRow(Assert.Single(events.Since(mark)), shows ? WorkingWords : Words(data, 0), selected: false);
            Assert.Equal(GraphFocus.Row, scene.Shape);
        }

        Assert.Empty(speech.Requests);
    }

    /// <summary>
    /// F17 (R4, R8): a new data context with the focus elsewhere moves no focus and announces no row;
    /// the next change of the selected row there is announced; without the backend, one Name change of
    /// the active cursor's peer when the new data context's row is selected and its key changed.
    /// </summary>
    [AvaloniaFact]
    public void F17_A_new_data_context_with_the_focus_elsewhere_moves_no_focus_and_announces_no_row()
    {
        var first = Linear(10);
        using var scene = Scene.Show(new CommitGraphControl { Data = first, Dates = Utc, SelectedIndex = 2, DataContext = new object() });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        var changes = new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));
        var active = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);
        var keyedWords = Words(first, 2);

        // Without the backend: another tab whose selected row is another commit, one Name change.
        var second = Linear(12);
        SwitchTo(graph, second, selectedIndex: 5);
        var change = Assert.Single(changes.Names);
        Assert.Same(active, change.Peer);
        Assert.Equal((keyedWords, Words(second, 5)), (change.Old, change.New));

        // The same key (the same commit, selected): none; nothing selected there (its entry row): none.
        SwitchTo(graph, Linear(12), selectedIndex: 5);
        SwitchTo(graph, Linear(12), selectedIndex: -1);
        Assert.Single(changes.Names);

        // With the backend: no request at the switch, then one for a change of the row there.
        var speech = scene.RecordSpeech();
        var mark = changes.Names.Count;
        var third = Linear(10);
        SwitchTo(graph, third, selectedIndex: 3);
        Assert.Empty(speech.Requests);

        graph.SelectedIndex = 6;
        RunJobs();
        Assert.Equal(Words(third, 6), Assert.Single(speech.Requests).Text);
        Assert.Equal(mark, changes.Names.Count);

        Assert.Empty(events.Events);
        Assert.Same(scene.Above, scene.Focused);
    }

    /// <summary>
    /// F18 (R4, D478, the generation): a focus given to the graph after a new data context, at Loaded
    /// as the window's FocusAfterSwitch gives it, is one event, onto the new row.
    /// </summary>
    [AvaloniaFact]
    public void F18_A_focus_given_to_the_graph_after_a_new_data_context_is_one_event()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2, DataContext = new object() });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        var data = Linear(12);

        graph.DataContext = new object();
        graph.Data = data;
        graph.SelectedIndex = 4;
        Dispatcher.UIThread.Post(() => graph.Focus(NavigationMethod.Tab), DispatcherPriority.Loaded);
        RunJobs();

        AssertRow(Assert.Single(events.Events), Words(data, 4), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
    }

    /// <summary>
    /// F19 (R1, R3; 15.2.9's reloads; D481): a reload that keeps the row moves no focus, and one that
    /// drops it, the selection gone in the same turn as SwapGraph sets it, moves the focus to the
    /// other cursor, on the new graph's entry row.
    /// </summary>
    [AvaloniaFact]
    public void F19_A_reload_that_keeps_the_row_moves_no_focus_and_one_that_drops_it_moves_the_focus_to_the_entry_row()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 3 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(graph, 3), selected: true);

        var mark = events.Count;
        graph.Data = Linear(10);
        RunJobs();
        Assert.Empty(events.Since(mark));
        Assert.Equal(GraphFocus.Row, scene.Shape);

        // Linear(5) lacks row 3's commit of Linear(10).
        var dropped = Linear(5);
        var before = events.Last.Peer;
        graph.Data = dropped;
        graph.SelectedIndex = -1;
        RunJobs();

        var moved = Assert.Single(events.Since(mark));
        Assert.NotSame(before, moved.Peer);
        AssertRow(moved, Words(dropped, 0), selected: false);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.False(graph.ExposedRowIsSelected);
    }

    /// <summary>
    /// F20 (R5; 15.2.3 step 4; 15.2.6's order): the graph's children are the active cursor's peer
    /// alone, and are renewed before each focus event: from the entry row, each Down adds Children,
    /// then Focus, then the graph's Selection change (the readers' P-4); the rows' going, Children, the
    /// focus event onto the list, then Selection.
    /// </summary>
    [AvaloniaFact]
    public void F20_The_graphs_children_are_the_active_cursors_peer_alone_and_are_renewed_before_each_focus_event()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc });
        var graph = scene.Graph;
        scene.FocusAbove();
        var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);
        var window = (WindowBaseAutomationPeer)ControlAutomationPeer.CreatePeerForElement(scene.Window);
        var order = InOrder(graphPeer, scene.Window);
        var childrenAtFocus = new List<(int Count, bool IsTheFocused)>();
        window.FocusChanged += (_, _) =>
        {
            var children = graphPeer.GetChildren();
            childrenAtFocus.Add((children.Count, children.Count == 1 && ReferenceEquals(children[0], window.GetFocus())));
        };

        // The entry row focused, nothing selected (the walk-through's step 2).
        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.False(graph.ExposedRowIsSelected);
        Assert.Same(window.GetFocus(), Assert.Single(graphPeer.GetChildren()));
        Assert.Empty(SelectionOf(graphPeer));
        order.Clear();
        childrenAtFocus.Clear();

        // The first Down selects that same row; each Down after it, another row.
        for (var move = 1; move <= 3; move++)
        {
            scene.Press(Key.Down);
            Assert.Equal(Enumerable.Repeat(new[] { "Children", "Focus", "Selection" }, move).SelectMany(each => each), order);
            var child = Assert.Single(graphPeer.GetChildren());
            Assert.Same(window.GetFocus(), child);
            Assert.Same(child, Assert.Single(SelectionOf(graphPeer)));
        }

        Assert.Equal(3, childrenAtFocus.Count);
        Assert.All(childrenAtFocus, atFocus => Assert.Equal((1, true), atFocus));

        // No row at all: both empty; the children renewed, the focus event onto the list, then the
        // Selection change of a selection gone (15.2.6, no rows after some).
        order.Clear();
        graph.Data = Linear(0);
        graph.SelectedIndex = -1;
        RunJobs();
        Assert.Equal(["Children", "Focus", "Selection"], order);
        Assert.Empty(graphPeer.GetChildren());
        Assert.Empty(SelectionOf(graphPeer));
        Assert.Equal(GraphFocus.Graph, scene.Shape);
    }

    /// <summary>F21 (R5; 15.2.6's GetParentCore): a cursor's peer has the graph's peer as its parent before the graph's children were read.</summary>
    [AvaloniaFact]
    public void F21_A_cursors_peer_has_the_graph_as_its_parent_before_the_graphs_children_were_read()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        var focused = Assert.Single(events.Events).Peer;
        Assert.NotNull(focused);

        // Nothing has read the graph's children: its peer is not even made.
        Assert.Null(ControlAutomationPeer.FromElement(graph));
        var parent = focused.GetParent();

        Assert.NotNull(parent);
        Assert.Same(ControlAutomationPeer.FromElement(graph), parent);
        Assert.Equal((GraphRowsId, AutomationControlType.List), (parent.GetAutomationId(), parent.GetAutomationControlType()));
        Assert.Same(focused, Assert.Single(parent.GetChildren()));
        Assert.Same(ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor), focused);
    }

    /// <summary>
    /// F22 (R5; 15.2.6's GetNameCore and the other cursor): the active cursor's words are read fresh;
    /// the other's stay as it was keyed, with an empty help text, empty bounds, off screen and not selected.
    /// </summary>
    [AvaloniaFact]
    public void F22_The_active_cursors_words_are_read_fresh_and_the_others_stay_as_it_was_keyed()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        scene.Press(Key.Down);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var active = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);
        var other = ControlAutomationPeer.CreatePeerForElement(scene.Other);
        var changes = new PeerChanges([active, other]);
        var mark = events.Count;

        graph.Dates = PlusTwo;
        RunJobs();

        Assert.Equal(Words(graph.Data!, 3, PlusTwo), active.GetName());
        Assert.NotEqual(Words(graph.Data!, 3), active.GetName());
        Assert.Equal(true, IsSelectedOf(active));
        Assert.Empty(events.Since(mark));
        Assert.Empty(changes.Names);

        Assert.Equal(Words(graph.Data!, 2), other.GetName());
        Assert.Equal(string.Empty, other.GetHelpText());
        Assert.Equal(default(Rect), other.GetBoundingRectangle());
        Assert.True(other.IsOffscreen());
        Assert.Equal(false, IsSelectedOf(other));
    }

    /// <summary>
    /// F23 (R5; 15.2.6's table): the active cursor's peer is a selected list item with the row's words
    /// and hint, its live setting by the window's backend, no children, keyboard focusable, the drawn
    /// row's bounds clipped, the graph's peer as its selection container, Select the row alone, Add and
    /// Remove nothing, and the keyboard's menu; on the entry row, Add selects it alone.
    /// </summary>
    [AvaloniaFact]
    public void F23_The_cursors_peer_is_a_selected_list_item_with_the_rows_hint_bounds_selection_and_keyboard_menu()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(60), Dates = Utc, SelectedIndex = 3 });
        var graph = scene.Graph;
        scene.FocusAbove();
        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);
        var row = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);

        Assert.Same(row, Assert.Single(graphPeer.GetChildren()));
        Assert.Equal((SelectedRowId, SelectedRowClass, AutomationControlType.ListItem), (row.GetAutomationId(), row.GetClassName(), row.GetAutomationControlType()));
        Assert.Equal(Words(graph, 3), row.GetName());
        Assert.Equal(Hint(graph, 3), row.GetHelpText());
        Assert.Equal(AutomationLiveSetting.Polite, row.GetLiveSetting());
        Assert.Null(row.GetLabeledBy());
        Assert.Null(row.GetAcceleratorKey());
        Assert.Null(row.GetAccessKey());
        Assert.Null(row.GetItemStatus());
        Assert.Empty(row.GetChildren());
        Assert.Same(graphPeer, row.GetParent());
        Assert.True(row.IsKeyboardFocusable());
        Assert.True(row.HasKeyboardFocus());
        var item = row.GetProvider<ISelectionItemProvider>();
        Assert.NotNull(item);
        Assert.True(item.IsSelected);
        Assert.Same(graphPeer, item.SelectionContainer);

        // The bounds: the drawn row, clipped to the graph; half scrolled; off screen; brought into view.
        scene.Host.Capture();
        Assert.Equal(scene.InWindow(graph.RowBounds(3)), row.GetBoundingRectangle());
        Assert.False(row.IsOffscreen());
        graph.ScrollOffset = (3 * CommitGraphControl.RowHeight) + 13;
        scene.Host.Capture();
        Assert.Equal(new Rect(scene.InWindow(new Point(0, 0)), new Size(graph.Bounds.Width, 13)), row.GetBoundingRectangle());
        Assert.False(row.IsOffscreen());
        graph.ScrollOffset = 20 * CommitGraphControl.RowHeight;
        scene.Host.Capture();
        Assert.True(row.IsOffscreen());
        Assert.Equal(default(Rect), row.GetBoundingRectangle());
        row.BringIntoView();
        scene.Host.Capture();
        Assert.InRange(graph.RowBounds(3).Top, 0, graph.ViewportHeight - CommitGraphControl.RowHeight);
        Assert.False(row.IsOffscreen());

        // The keyboard's menu: the request at the bottom-left of the row's message cell.
        var asked = new List<GraphContextRequestedEventArgs>();
        graph.ContextRequestedAt += (_, e) =>
        {
            asked.Add(e);
            e.Handled = true;
        };
        Assert.True(row.ShowContextMenu());
        var request = Assert.Single(asked);
        Assert.Equal((GraphHitKind.Commit, 3), (request.Hit.Kind, request.Hit.Row));
        Assert.Equal(new Point(graph.Columns.Message.IsVisible ? graph.Columns.Message.X : 0, graph.RowBounds(3).Bottom), request.Position);

        // The live setting with a backend in the window: Off (15.1.5).
        scene.RecordSpeech();
        Assert.Equal(AutomationLiveSetting.Off, row.GetLiveSetting());

        // Add and Remove do nothing to a selected row; Select selects it alone.
        scene.Press(Key.Down, RawInputModifiers.Shift);
        scene.Press(Key.Down, RawInputModifiers.Shift);
        Assert.Equal(3, graph.Selection.Count);
        var several = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor).GetProvider<ISelectionItemProvider>();
        Assert.NotNull(several);
        several.AddToSelection();
        several.RemoveFromSelection();
        RunJobs();
        Assert.Equal(3, graph.Selection.Count);
        several.Select();
        RunJobs();
        Assert.Equal((5, 1), (graph.SelectedIndex, graph.Selection.Count));

        // On the entry row, nothing selected: Add selects it alone, Remove does nothing.
        graph.Selection = GraphSelection.Empty;
        graph.SelectedIndex = -1;
        RunJobs();
        var entry = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor).GetProvider<ISelectionItemProvider>();
        Assert.NotNull(entry);
        Assert.False(entry.IsSelected);
        entry.AddToSelection();
        RunJobs();
        Assert.Equal(0, graph.SelectedIndex);

        graph.Selection = GraphSelection.Empty;
        graph.SelectedIndex = -1;
        RunJobs();
        var entryAgain = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor).GetProvider<ISelectionItemProvider>();
        Assert.NotNull(entryAgain);
        entryAgain.RemoveFromSelection();
        RunJobs();
        Assert.Equal((-1, false), (graph.SelectedIndex, graph.IsWorkingRowSelected));
        Assert.True(graph.Selection.IsEmpty);
    }

    /// <summary>
    /// F24 (R6): Tab and Shift+Tab stop once on the graph each way: on the row, on the entry row, or on
    /// the graph itself with no row at all, with 15.2.1's tab stops after each move.
    /// </summary>
    [AvaloniaFact]
    public void F24_Tab_and_Shift_Tab_stop_once_on_the_graph_each_way_on_the_row_or_the_entry_row_or_on_the_graph_with_no_row()
    {
        foreach (var (data, selectedIndex, shape) in new[] { (Linear(10), 2, GraphFocus.Row), (Linear(10), -1, GraphFocus.Row), (Linear(0), -1, GraphFocus.Graph) })
        {
            using var scene = Scene.Show(new CommitGraphControl { Data = data, Dates = Utc, SelectedIndex = selectedIndex });
            var graph = scene.Graph;
            scene.FocusAbove();
            AssertTabStops(graph);

            scene.Tab();
            Assert.Equal(shape, scene.Shape);
            AssertTabStops(graph);
            if (selectedIndex >= 0)
            {
                // A move gives another cursor the focus, and the tab stop with it.
                scene.Press(Key.Down);
                Assert.Equal(GraphFocus.Row, scene.Shape);
                AssertTabStops(graph);
            }

            var inside = scene.Focused;
            scene.Tab();
            Assert.Same(scene.Below, scene.Focused);
            scene.Tab(shift: true);
            Assert.Equal(shape, scene.Shape);
            Assert.Same(inside, scene.Focused);
            AssertTabStops(graph);
            scene.Tab(shift: true);
            Assert.Same(scene.Above, scene.Focused);
            AssertTabStops(graph);
        }
    }

    /// <summary>
    /// F25 (15.2.8, entry 7): Left and Right leave the focus where it is, with a row selected, on the
    /// entry row and with no row at all. It holds behaviour the contract has already.
    /// </summary>
    [AvaloniaFact]
    public void F25_Left_and_Right_leave_the_focus_where_it_is()
    {
        foreach (var (data, selectedIndex) in new[] { (Linear(10), 2), (Linear(10), -1), (Linear(0), -1) })
        {
            using var scene = Scene.Show(new CommitGraphControl { Data = data, Dates = Utc, SelectedIndex = selectedIndex });
            var graph = scene.Graph;
            scene.FocusAbove();
            scene.Tab();
            Assert.True(graph.HoldsFocus, scene.Describe);
            var focused = scene.Focused;
            using var events = scene.RecordFocus();

            scene.Press(Key.Left);
            scene.Press(Key.Right);

            Assert.Same(focused, scene.Focused);
            Assert.Empty(events.Events);
            Assert.Equal((selectedIndex, false), (graph.SelectedIndex, graph.IsWorkingRowSelected));
        }
    }

    /// <summary>F26 (15.2.9, the frame): the frame is drawn round the graph once, follows each move, and a click draws none.</summary>
    [AvaloniaFact]
    public void F26_The_frame_is_drawn_round_the_graph_once_and_follows_each_move_and_a_click_draws_none()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        var layer = AdornerLayer.GetAdornerLayer(graph);
        Assert.NotNull(layer);
        scene.FocusAbove();

        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Equal(new Visual[] { graph }, Adorned(graph));
        Assert.Single(layer.Children);

        scene.Press(Key.Down);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Equal(new Visual[] { graph }, Adorned(graph));
        Assert.Single(layer.Children);

        scene.FocusAbove();
        Assert.Empty(Adorned(graph));
        graph.Focus(NavigationMethod.Tab);
        RunJobs();
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Equal(new Visual[] { graph }, Adorned(graph));
        Assert.Single(layer.Children);

        Assert.All(graph.RowCursors, cursor => Assert.False(cursor.IsSet(Control.FocusAdornerProperty)));
        Assert.All(graph.RowCursors, cursor => Assert.Null(cursor.Theme));

        scene.FocusAbove();
        scene.Click(graph.RowBounds(5).Center);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.Empty(Adorned(graph));
    }

    /// <summary>
    /// F27 (15.2.9, the frame; 15.2.13): the frame round the row is the theme's default adorner on the
    /// graph, byte for byte: with a row selected, and with nothing selected (phase 6's k12a state).
    /// The element above the graph is a plain focusable control that draws nothing: a text box there
    /// draws its bottom corners otherwise once it has lost the focus by Tab than after the focus is put
    /// on nothing (measured on the contract commit: 14 bytes at its bottom edge, the frame's own pixels
    /// the same), which is no part of the frame round the row.
    /// </summary>
    [AvaloniaFact]
    public void F27_The_frame_round_the_row_is_the_themes_default_adorner_on_the_graph_byte_for_byte()
    {
        foreach (var selectedIndex in new[] { 2, -1 })
        {
            using var scene = Scene.Show(new CommitGraphControl { Data = Linear(30, [Branch("main", head: true)]), Dates = Utc, SelectedIndex = selectedIndex }, plainAbove: true);
            var graph = scene.Graph;
            scene.FocusAbove();
            scene.Tab();
            Assert.Equal(GraphFocus.Row, scene.Shape);
            Assert.Equal(selectedIndex >= 0, graph.ExposedRowIsSelected);
            Assert.Equal(new Visual[] { graph }, Adorned(graph));
            var framed = FrameBytes(scene.Host);

            // The focus on nothing, and the theme's default adorner put on the graph by hand, as
            // Control.OnGotFocus puts it (Control.cs:405-419).
            scene.Window.FocusManager!.Focus(null);
            RunJobs();
            Assert.Null(scene.Focused);
            Assert.Empty(Adorned(graph));
            var layer = AdornerLayer.GetAdornerLayer(graph);
            Assert.NotNull(layer);
            var template = layer.DefaultFocusAdorner;
            Assert.NotNull(template);
            var adorner = template.Build()!;
            AdornerLayer.SetAdornedElement(adorner, graph);
            layer.Children.Add(adorner);
            var byHand = FrameBytes(scene.Host);
            layer.Children.Remove(adorner);

            Assert.True(framed.AsSpan().SequenceEqual(byHand), $"The frame with the row's cursor framed by Tab (selected index {selectedIndex}) is not the theme's default adorner on the graph, byte for byte.");
        }
    }

    /// <summary>
    /// F28 (R8, with the backend): a move with the focus on another element is no focus event and one
    /// announcement of the row's words, no Name change; nothing is asked while no client listens. The
    /// graph's Selection change comes before the announcement (15.2.4 step 4, 15.2.6; the readers' P-4).
    /// </summary>
    [AvaloniaFact]
    public void F28_A_move_with_the_focus_on_another_element_is_no_focus_event_and_one_announcement_of_the_rows_words()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        var speech = scene.RecordSpeech();
        using var events = scene.RecordFocus();
        var changes = new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));

        // How many requests had come at each of the graph's Selection changes.
        var requestsAtSelection = new List<int>();
        ControlAutomationPeer.CreatePeerForElement(graph).PropertyChanged += (_, e) =>
        {
            if (e.Property == SelectionPatternIdentifiers.SelectionProperty)
            {
                requestsAtSelection.Add(speech.Count);
            }
        };

        graph.SelectedIndex = 5;
        RunJobs();

        Assert.Empty(events.Events);
        Assert.Equal(new SpeechRequest(Words(graph, 5), SpeechActivities.GraphRow, SpeechProcessing.MostRecent), Assert.Single(speech.Requests));
        Assert.False(speech.Last.WaitsForFront);
        Assert.Empty(changes.Names);
        Assert.Equal([0], requestsAtSelection);

        // No client listens: the graph builds and asks nothing (the recorder records whatever it is asked).
        speech.ClientsAreListening = false;
        graph.SelectedIndex = 6;
        RunJobs();
        Assert.Single(speech.Requests);

        speech.ClientsAreListening = true;
        graph.SelectedIndex = 7;
        RunJobs();
        Assert.Equal(Words(graph, 7), Assert.Single(speech.Since(1)).Text);
        Assert.Equal([0, 1, 1], requestsAtSelection);

        Assert.Empty(changes.Names);
        Assert.Empty(events.Events);
        Assert.Same(scene.Above, scene.Focused);
    }

    /// <summary>
    /// F29 (R8 without the backend, D435's live region): a move elsewhere is one Name change of the
    /// active cursor's peer, its old value the cursor's last words: the previous row's, the entry
    /// row's after a time with nothing selected, null after no row at all; none before a client made
    /// the peer; Polite. Each Name change follows the graph's Selection change (15.2.4 step 4, 15.2.6;
    /// the readers' P-4).
    /// </summary>
    [AvaloniaFact]
    public void F29_Without_the_backend_a_move_elsewhere_is_one_Name_change_its_old_value_the_cursors_last_words()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();

        // No client has made a cursor's peer or the graph's: the update makes none.
        graph.SelectedIndex = 3;
        RunJobs();
        Assert.Null(ControlAutomationPeer.FromElement(graph));
        Assert.All(graph.RowCursors, cursor => Assert.Null(ControlAutomationPeer.FromElement(cursor)));

        var active = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);
        var changes = new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));

        // The graph's Selection changes and the cursors' Name changes, in one list, in order.
        var order = new List<string>();
        ControlAutomationPeer.CreatePeerForElement(graph).PropertyChanged += (_, e) =>
        {
            if (e.Property == SelectionPatternIdentifiers.SelectionProperty)
            {
                order.Add("Selection");
            }
        };
        foreach (var cursor in graph.RowCursors)
        {
            ControlAutomationPeer.CreatePeerForElement(cursor).PropertyChanged += (_, e) =>
            {
                if (e.Property == AutomationElementIdentifiers.NameProperty)
                {
                    order.Add("Name");
                }
            };
        }

        graph.SelectedIndex = 5;
        RunJobs();
        Assert.Equal([(active, Words(graph, 3), Words(graph, 5))], changes.Names);

        // Nothing selected (the entry row, in silence), then a row selected from it.
        graph.SelectedIndex = -1;
        RunJobs();
        Assert.Single(changes.Names);
        graph.SelectedIndex = 7;
        RunJobs();
        Assert.Equal((active, Words(graph, 0), Words(graph, 7)), changes.Names[^1]);

        // No row at all, then rows with one selected.
        graph.Data = Linear(0);
        graph.SelectedIndex = -1;
        RunJobs();
        Assert.Equal(2, changes.Names.Count);
        graph.Data = Linear(10);
        graph.SelectedIndex = 4;
        RunJobs();
        Assert.Equal(3, changes.Names.Count);
        Assert.Equal((active, (string?)null, Words(graph, 4)), changes.Names[^1]);

        // Rows 5 and 7 and the rows after none each a Selection change, then the Name change; the
        // selection gone, twice, a Selection change alone.
        Assert.Equal(["Selection", "Name", "Selection", "Selection", "Name", "Selection", "Selection", "Name"], order);
        Assert.Equal(AutomationLiveSetting.Polite, active.GetLiveSetting());
        Assert.Empty(events.Events);
    }

    /// <summary>
    /// F29b (R8, "null when the graph had no row"; 15.2.6, rows after none with the focus elsewhere;
    /// the readers' F-1): a time with no row spent with the graph itself focused leaves the active
    /// cursor standing for no row, in the graph's generation, so that rows that come later with the
    /// focus elsewhere are told as rows after none: with the backend one announcement, also when the
    /// row selected before the rows went comes back, and after a switch of tabs made while the graph
    /// had no row (no switch happens at the rows' arrival); without it one Name change of the active
    /// cursor whose old value is null. Each part fails on a graph that leaves the cursor keyed to the
    /// row from before the rows went; the one assertion shows all three.
    /// </summary>
    [AvaloniaFact]
    public void F29b_Rows_that_come_with_the_focus_elsewhere_after_the_graph_held_it_with_no_row_are_told_as_rows_after_none()
    {
        var sameRow = ToldOfRowsAfterTheFocusedGraphHadNone(withBackend: true, switchMeanwhile: false, selectedAfter: 2);
        var withoutBackend = ToldOfRowsAfterTheFocusedGraphHadNone(withBackend: false, switchMeanwhile: false, selectedAfter: 5);
        var afterSwitch = ToldOfRowsAfterTheFocusedGraphHadNone(withBackend: true, switchMeanwhile: true, selectedAfter: 4);

        var rows = Linear(10);
        Assert.Equal(
            ($"announced {Words(rows, 2)}", $"the active cursor's Name: null -> {Words(rows, 5)}", $"announced {Words(rows, 4)}"),
            (sameRow, withoutBackend, afterSwitch));
    }

    /// <summary>
    /// For F29b: ten rows, row 2 focused by Tab; the rows taken away with the focus on it, which the
    /// update moves onto the list; a switch of tabs with no row when asked, the list keeping the focus;
    /// the box focused; then ten rows with row <paramref name="selectedAfter"/> selected, one update:
    /// what a client was told of that, the announcements with the backend, the cursors' Name changes
    /// without it (no focus event, the box keeping the focus).
    /// </summary>
    private static string ToldOfRowsAfterTheFocusedGraphHadNone(bool withBackend, bool switchMeanwhile, int selectedAfter)
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(graph, 2), selected: true);

        // No rows after some, the focus in the graph: onto the list itself.
        graph.Data = Linear(0);
        graph.SelectedIndex = -1;
        RunJobs();
        AssertGraphRows(events.Last);
        Assert.Equal(GraphFocus.Graph, scene.Shape);
        if (switchMeanwhile)
        {
            SwitchTo(graph, Linear(0), -1);
            Assert.Equal(GraphFocus.Graph, scene.Shape);
        }

        scene.FocusAbove();
        var speech = withBackend ? scene.RecordSpeech() : null;
        var names = withBackend ? null : new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));
        var mark = events.Count;

        graph.Data = Linear(10);
        graph.SelectedIndex = selectedAfter;
        RunJobs();

        Assert.Empty(events.Since(mark));
        Assert.Same(scene.Above, scene.Focused);
        var active = ControlAutomationPeer.FromElement(graph.ActiveRowCursor);
        return speech is not null
            ? string.Join(" / ", speech.Requests.Select(request => $"announced {request.Text}"))
            : string.Join(" / ", names!.Names.Select(change => $"{(ReferenceEquals(change.Peer, active) ? "the active cursor's" : "the other cursor's")} Name: {change.Old ?? "null"} -> {change.New}"));
    }

    /// <summary>
    /// F30 (R8, D480): nothing is announced for a selection that goes away, the same row with new
    /// words, a new hint, the focus on nothing or a hidden graph, beside a move that is.
    /// </summary>
    [AvaloniaFact]
    public void F30_Nothing_is_announced_for_a_selection_that_goes_the_same_row_new_words_a_new_hint_the_focus_on_nothing_or_a_hidden_graph()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        var speech = scene.RecordSpeech();
        using var events = scene.RecordFocus();

        graph.SelectedIndex = 3;
        RunJobs();
        Assert.Equal(Words(graph, 3), Assert.Single(speech.Requests).Text);

        // A selection that goes away.
        var mark = speech.Count;
        graph.SelectedIndex = -1;
        RunJobs();
        Assert.Empty(speech.Since(mark));
        graph.SelectedIndex = 3;
        RunJobs();

        // The same row with new words.
        mark = speech.Count;
        graph.Dates = PlusTwo;
        RunJobs();
        Assert.Empty(speech.Since(mark));

        // The same row with a new hint.
        mark = speech.Count;
        graph.Search = new GraphSearchMarks([graph.Data!.CommitAt(3).Sha], isActive: true);
        RunJobs();
        Assert.Empty(speech.Since(mark));

        // The focus on nothing.
        scene.Window.FocusManager!.Focus(null);
        RunJobs();
        Assert.Null(scene.Focused);
        mark = speech.Count;
        graph.SelectedIndex = 5;
        RunJobs();
        Assert.Empty(speech.Since(mark));

        // A hidden graph, the focus on the box.
        scene.FocusAbove();
        graph.IsVisible = false;
        RunJobs();
        mark = speech.Count;
        graph.SelectedIndex = 6;
        RunJobs();
        Assert.Empty(speech.Since(mark));
        graph.IsVisible = true;
        RunJobs();

        Assert.DoesNotContain(events.Events, focus => focus.AutomationId == SelectedRowId);
    }

    /// <summary>F31 (15.2.9, the graph hidden; R2's A4): a hidden graph gives up the focus and takes it back on the row it then shows.</summary>
    [AvaloniaFact]
    public void F31_A_hidden_graph_gives_up_the_focus_and_takes_it_back_on_the_row_it_then_shows()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        Assert.Equal(GraphFocus.Row, scene.Shape);

        graph.IsVisible = false;
        RunJobs();
        Assert.Null(scene.Focused);
        Assert.False(graph.HoldsFocus);
        Assert.Equal(GraphFocus.Elsewhere, scene.Shape);

        // A page moves the selection behind it.
        graph.SelectedIndex = 5;
        RunJobs();
        var mark = events.Count;

        // Shown again, the view's own placement gives the graph the focus.
        graph.IsVisible = true;
        RunJobs();
        graph.Focus();
        RunJobs();

        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 5), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
    }

    /// <summary>
    /// F32 (15.2.9, the window deactivated and activated; R2's B2): the activation gives the focus back
    /// to the row the graph shows then, one focus event. The headless window's platform callbacks are
    /// called by reflection, as <c>MainWindowBringForwardTests.Deactivate</c> calls one (the lead,
    /// 2026-11-30; 15.7.2 item 14).
    /// </summary>
    [AvaloniaFact]
    public void F32_The_window_deactivated_and_activated_gives_the_focus_back_to_the_row_it_shows_then()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(graph, 2), selected: true);

        CallPlatform(scene.Window, "LostFocus");
        CallPlatform(scene.Window, "Deactivated");
        RunJobs();
        Assert.Null(scene.Focused);
        Assert.False(scene.Window.IsActive);

        // A move meanwhile: no event onto a row.
        graph.SelectedIndex = 5;
        RunJobs();
        Assert.DoesNotContain(events.Events.Skip(1), focus => focus.AutomationId == SelectedRowId);
        var mark = events.Count;

        CallPlatform(scene.Window, "Activated");
        RunJobs();

        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 5), selected: true);
        Assert.Equal(GraphFocus.Row, scene.Shape);
        Assert.True(scene.Window.IsActive);
    }

    /// <summary>F33 (15.2.9, a disabled graph): a disabled graph and its cursors take no focus. It holds behaviour the contract has already.</summary>
    [AvaloniaFact]
    public void F33_A_disabled_graph_and_its_cursors_take_no_focus()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        scene.Tab();
        Assert.True(graph.HoldsFocus, scene.Describe);

        graph.IsEnabled = false;
        RunJobs();

        Assert.False(graph.HoldsFocus);
        Assert.Null(scene.Focused);
        Assert.False(graph.Focus());
        Assert.False(graph.Focus(NavigationMethod.Tab));
        Assert.All(graph.RowCursors, cursor => Assert.False(cursor.Focus(NavigationMethod.Tab)));
        RunJobs();
        Assert.Null(scene.Focused);
        Assert.Equal(GraphFocus.Elsewhere, scene.Shape);

        // Tab steps over the disabled graph.
        scene.FocusAbove();
        scene.Tab();
        Assert.Same(scene.Below, scene.Focused);
    }

    /// <summary>F34 (R3: the update never makes a peer): without an automation client no peer is made, however the focus moves. It holds behaviour the contract has already.</summary>
    [AvaloniaFact]
    public void F34_Without_an_automation_client_no_peer_is_made_however_the_focus_moves()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(200), Dates = Utc, SelectedIndex = 0 });
        var graph = scene.Graph;
        scene.FocusAbove();

        scene.Tab();
        for (var move = 0; move < 100; move++)
        {
            scene.Press(Key.Down);
        }

        Assert.Equal(100, graph.SelectedIndex);
        scene.Click(graph.RowBounds(99).Center);
        Assert.Equal(99, graph.SelectedIndex);
        scene.Tab(shift: true);
        Assert.Same(scene.Above, scene.Focused);

        Assert.Null(ControlAutomationPeer.FromElement(graph));
        Assert.All(graph.RowCursors, cursor => Assert.Null(ControlAutomationPeer.FromElement(cursor)));
    }

    /// <summary>F35 (15.2.1: keys and requests bubble to the graph): the context request from the focused row reaches the graph for that row. It holds behaviour the contract has already.</summary>
    [AvaloniaFact]
    public void F35_The_context_request_from_the_focused_row_reaches_the_graph_for_that_row()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(8), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        scene.FocusAbove();
        scene.Tab();
        Assert.True(graph.HoldsFocus, scene.Describe);
        var asked = new List<GraphContextRequestedEventArgs>();
        graph.ContextRequestedAt += (_, e) =>
        {
            asked.Add(e);
            e.Handled = true;
        };

        // As MainWindow's Shift+F10 raises it on the focused element.
        RaiseContextRequest(scene.Focused);

        var request = Assert.Single(asked);
        Assert.Equal((GraphHitKind.Commit, 2), (request.Hit.Kind, request.Hit.Row));
    }

    /// <summary>F36 (R7): FocusReturn's LostFrom takes the graph and its cursors for one element.</summary>
    [AvaloniaFact]
    public void F36_FocusReturns_LostFrom_takes_the_graph_and_its_cursors_for_one_element()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 });
        var graph = scene.Graph;
        var (pressed, sibling) = (graph.RowCursors[0], graph.RowCursors[1]);
        var stands = true;
        var lost = FocusReturn.LostFrom(scene.Window, pressed, () => stands);

        // The element pressed still stands: the focus on any part of it is not lost, nor on another element.
        Assert.False(lost(pressed));
        Assert.False(lost(sibling));
        Assert.False(lost(graph));
        Assert.False(lost(scene.Above));

        // It no longer stands: the focus on any part of it is lost; on another element it is not.
        stands = false;
        Assert.True(lost(pressed));
        Assert.True(lost(sibling));
        Assert.True(lost(graph));
        Assert.False(lost(scene.Above));
    }

    /// <summary>
    /// F37 (D481; 15.1.2, the entry row): with nothing selected the graph exposes the row the first
    /// Down selects, not selected; each key that selects from no selection gives one focus event onto
    /// the other cursor, selected; the menu key on the entry row asks for the empty area's menu and
    /// moves nothing.
    /// </summary>
    [AvaloniaFact]
    public void F37_With_nothing_selected_the_exposed_row_is_the_row_the_first_Down_selects_not_selected()
    {
        // The graph's one child, the box focused.
        using (var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc }))
        {
            var graph = scene.Graph;
            scene.FocusAbove();
            scene.Host.Capture();
            var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);

            var child = Assert.Single(graphPeer.GetChildren());
            Assert.Equal((Words(graph, 0), (bool?)false, Hint(graph, 0)), (child.GetName(), IsSelectedOf(child), child.GetHelpText()));
            Assert.Equal(scene.InWindow(graph.RowBounds(0)), child.GetBoundingRectangle());
            Assert.Empty(SelectionOf(graphPeer));
            Assert.True(graph.ExposesRow);
            Assert.False(graph.ExposedRowIsSelected);

            graph.ShowsWorkingRow = true;
            scene.Host.Capture();
            child = Assert.Single(graphPeer.GetChildren());
            Assert.Equal((WorkingWords, (bool?)false, string.Empty), (child.GetName(), IsSelectedOf(child), child.GetHelpText()));
            Assert.Equal(scene.InWindow(graph.WorkingRowBounds), child.GetBoundingRectangle());

            graph.ShowsWorkingRow = false;
            graph.Search = new GraphSearchMarks([graph.Data!.CommitAt(0).Sha], isActive: true);
            scene.Host.Capture();
            child = Assert.Single(graphPeer.GetChildren());
            Assert.Equal(Hint(graph, 0, matches: true), child.GetHelpText());
            Assert.Empty(SelectionOf(graphPeer));
        }

        // Each key from no selection, from a fresh graph with the entry row focused by Tab.
        var keys = new[]
        {
            (Key.Down, RawInputModifiers.None), (Key.Up, RawInputModifiers.None), (Key.PageDown, RawInputModifiers.None),
            (Key.PageUp, RawInputModifiers.None), (Key.Home, RawInputModifiers.None), (Key.Down, RawInputModifiers.Shift), (Key.End, RawInputModifiers.None),
        };
        foreach (var showsWorkingRow in new[] { false, true })
        {
            foreach (var (key, modifiers) in keys)
            {
                using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, ShowsWorkingRow = showsWorkingRow });
                var graph = scene.Graph;
                var entryWords = showsWorkingRow ? WorkingWords : Words(graph, 0);
                scene.FocusAbove();
                using var events = scene.RecordFocus();
                scene.Tab();
                var entered = Assert.Single(events.Events);
                AssertRow(entered, entryWords, selected: false);
                var mark = events.Count;

                scene.Press(key, modifiers);

                var moved = Assert.Single(events.Since(mark));
                Assert.NotSame(entered.Peer, moved.Peer);
                if (key == Key.End)
                {
                    AssertRow(moved, Words(graph, 9), selected: true);
                    Assert.Equal(9, graph.SelectedIndex);
                }
                else
                {
                    AssertRow(moved, entryWords, selected: true);
                    Assert.Equal(showsWorkingRow ? (-1, true) : (0, false), (graph.SelectedIndex, graph.IsWorkingRowSelected));
                }
            }
        }

        // The menu key on the entry row: Shift+F10 as MainWindow raises it, then the row's peer's ShowContextMenu.
        foreach (var showsWorkingRow in new[] { false, true })
        {
            using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, ShowsWorkingRow = showsWorkingRow });
            var graph = scene.Graph;
            scene.FocusAbove();
            using var events = scene.RecordFocus();
            scene.Tab();
            Assert.Equal(GraphFocus.Row, scene.Shape);
            var cursor = scene.Focused;
            var entryPeer = Assert.Single(events.Events).Peer;
            Assert.NotNull(entryPeer);
            var mark = events.Count;
            var asked = new List<GraphContextRequestedEventArgs>();
            graph.ContextRequestedAt += (_, e) =>
            {
                asked.Add(e);
                e.Handled = true;
            };

            RaiseContextRequest(scene.Focused);
            RunJobs();
            Assert.True(entryPeer.ShowContextMenu());
            RunJobs();

            Assert.Equal(2, asked.Count);
            Assert.All(asked, request => Assert.Equal((GraphHit.None, default(Point)), (request.Hit, request.Position)));
            Assert.Equal((-1, false), (graph.SelectedIndex, graph.IsWorkingRowSelected));
            Assert.Same(cursor, scene.Focused);
            Assert.Empty(events.Since(mark));
        }
    }

    /// <summary>
    /// F38 (R1, D481; 15.2.6's rows after none and no rows after some): with no row at all the graph
    /// takes the focus itself; rows that arrive move it to the entry row, and their going moves it back.
    /// </summary>
    [AvaloniaFact]
    public void F38_With_no_row_at_all_the_graph_takes_the_focus_and_rows_arriving_move_it_to_the_entry_row_and_their_going_back()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(0), Dates = Utc, ShowsWorkingRow = false });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();

        scene.Tab();
        var list = Assert.Single(events.Events);
        AssertGraphRows(list);
        Assert.NotNull(list.Peer);
        Assert.Empty(list.Peer.GetChildren());
        Assert.Equal(GraphFocus.Graph, scene.Shape);
        Assert.False(graph.ExposesRow);

        // Rows after none, nothing selected, the focus on the graph: onto the entry row.
        var mark = events.Count;
        graph.Data = Linear(10);
        RunJobs();
        AssertRow(Assert.Single(events.Since(mark)), Words(graph, 0), selected: false);
        Assert.Equal(GraphFocus.Row, scene.Shape);

        // No rows after some: onto the list.
        mark = events.Count;
        graph.Data = Linear(0);
        RunJobs();
        AssertGraphRows(Assert.Single(events.Since(mark)));
        Assert.Equal(GraphFocus.Graph, scene.Shape);

        // A repository with no commit but a working change: its one row, the working-changes row.
        mark = events.Count;
        graph.ShowsWorkingRow = true;
        RunJobs();
        AssertRow(Assert.Single(events.Since(mark)), WorkingWords, selected: false);
        Assert.Equal(GraphFocus.Row, scene.Shape);
    }

    /// <summary>
    /// F39 (D481; 15.2.4 step 2): an entry row that changes with the focus on it is re-keyed in place:
    /// no focus event, no announcement, no Name, HelpText, children or Selection change; a search's
    /// mark on it then is its HelpText change alone; the next Down is one focus event onto the other
    /// cursor, one children change and one Selection change.
    /// </summary>
    [AvaloniaFact]
    public void F39_An_entry_row_that_changes_with_the_focus_on_it_is_re_keyed_in_place_with_no_focus_event()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(graph, 0), selected: false);
        var cursor = graph.ActiveRowCursor;
        Assert.Same(cursor, scene.Focused);
        var speech = scene.RecordSpeech();
        var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);
        var graphEvents = new GraphPeerEvents(graphPeer);
        var changes = new PeerChanges(graph.RowCursors.Select(each => ControlAutomationPeer.CreatePeerForElement(each)));
        var peer = ControlAutomationPeer.CreatePeerForElement(cursor);
        var mark = events.Count;

        void AssertReKeyedInPlace(string words, string hint, Rect bounds)
        {
            Assert.Empty(events.Since(mark));
            Assert.Same(cursor, scene.Focused);
            Assert.Same(cursor, graph.ActiveRowCursor);
            Assert.Empty(speech.Requests);
            Assert.Empty(changes.Names);
            Assert.Empty(changes.HelpTexts);
            Assert.Equal((0, 0), (graphEvents.ChildrenChanged, graphEvents.SelectionChanges));
            Assert.Equal((words, hint, (bool?)false), (peer.GetName(), peer.GetHelpText(), IsSelectedOf(peer)));
            Assert.Equal(bounds, peer.GetBoundingRectangle());
            Assert.Equal(GraphFocus.Row, scene.Shape);
            Assert.False(graph.ExposedRowIsSelected);
        }

        graph.ShowsWorkingRow = true;
        scene.Host.Capture();
        AssertReKeyedInPlace(WorkingWords, string.Empty, scene.InWindow(graph.WorkingRowBounds));

        graph.ShowsWorkingRow = false;
        scene.Host.Capture();
        AssertReKeyedInPlace(Words(graph, 0), Hint(graph, 0), scene.InWindow(graph.RowBounds(0)));

        // A new first commit, nothing selected.
        graph.Data = Linear(11);
        scene.Host.Capture();
        AssertReKeyedInPlace(Words(graph, 0), Hint(graph, 0), scene.InWindow(graph.RowBounds(0)));

        // The same entry row with a new hint, a search's mark: the active cursor's HelpText change
        // alone (15.2.6, the same row, a new hint), so that the recorders behind the silences above
        // are shown to hear (the readers' T-1).
        graph.Search = new GraphSearchMarks([graph.Data!.CommitAt(0).Sha], isActive: true);
        RunJobs();
        Assert.Equal([(peer, Hint(graph, 0), Hint(graph, 0, matches: true))], changes.HelpTexts);
        Assert.Empty(events.Since(mark));
        Assert.Empty(changes.Names);
        Assert.Empty(speech.Requests);
        Assert.Equal((0, 0), (graphEvents.ChildrenChanged, graphEvents.SelectionChanges));

        scene.Press(Key.Down);
        var selected = Assert.Single(events.Since(mark));
        Assert.NotSame(peer, selected.Peer);
        AssertRow(selected, Words(graph, 0), selected: true);

        // The move: the children renewed once (another active cursor) and the selection changed once
        // (a selection made from the entry row); no help text change more.
        Assert.Equal((1, 1), (graphEvents.ChildrenChanged, graphEvents.SelectionChanges));
        Assert.Single(changes.HelpTexts);
    }

    /// <summary>
    /// F40 (R8, D480): with the focus elsewhere only a selected row is announced; the entry row comes,
    /// changes and goes in silence; a selection made from the entry row is announced. Without the
    /// backend, the same steps raise a Name change only from that selection on.
    /// </summary>
    [AvaloniaFact]
    public void F40_With_the_focus_elsewhere_only_a_selected_row_is_announced_and_the_entry_row_comes_changes_and_goes_in_silence()
    {
        // With the backend.
        using (var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 }))
        {
            var graph = scene.Graph;
            scene.FocusAbove();
            var speech = scene.RecordSpeech();
            using var events = scene.RecordFocus();
            var changes = new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));

            graph.SelectedIndex = -1;
            RunJobs();
            Assert.Empty(speech.Requests);
            var entry = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);
            Assert.Equal((Words(graph, 0), (bool?)false), (entry.GetName(), IsSelectedOf(entry)));

            EntryRowChangesComesAndGoes(graph);
            Assert.Empty(speech.Requests);

            graph.SelectedIndex = 0;
            RunJobs();
            Assert.Equal(Words(graph, 0), Assert.Single(speech.Requests).Text);
            graph.SelectedIndex = 3;
            RunJobs();
            Assert.Equal([Words(graph, 0), Words(graph, 3)], speech.Requests.Select(request => request.Text));

            Assert.Empty(changes.Names);
            Assert.Empty(events.Events);
        }

        // Without the backend, the cursors' peers made.
        using (var scene = Scene.Show(new CommitGraphControl { Data = Linear(10), Dates = Utc, SelectedIndex = 2 }))
        {
            var graph = scene.Graph;
            scene.FocusAbove();
            using var events = scene.RecordFocus();
            var active = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);
            var changes = new PeerChanges(graph.RowCursors.Select(cursor => ControlAutomationPeer.CreatePeerForElement(cursor)));

            graph.SelectedIndex = -1;
            RunJobs();
            EntryRowChangesComesAndGoes(graph);
            Assert.Empty(changes.Names);

            graph.SelectedIndex = 0;
            RunJobs();
            Assert.Equal([(active, Words(graph, 0), Words(graph, 0))], changes.Names);
            graph.SelectedIndex = 3;
            RunJobs();
            Assert.Equal((active, Words(graph, 0), Words(graph, 3)), changes.Names[^1]);
            Assert.Equal(2, changes.Names.Count);

            Assert.Empty(events.Events);
        }

        static void EntryRowChangesComesAndGoes(CommitGraphControl graph)
        {
            // The entry row changes: the working-changes row comes and goes.
            graph.ShowsWorkingRow = true;
            RunJobs();
            graph.ShowsWorkingRow = false;
            RunJobs();

            // The entry row goes (no row at all) and comes.
            graph.Data = Linear(0);
            RunJobs();
            graph.Data = Linear(10);
            RunJobs();
        }
    }

    /// <summary>
    /// F41 (R5; 15.2.6's other cursor, D480): the other cursor's peer, a stale element a client kept
    /// from an earlier focus event and still naming the row it was keyed to, acts on nothing: its
    /// Select, AddToSelection, RemoveFromSelection, BringIntoView and ShowContextMenu change no
    /// selection, move no focus, raise no children or Selection change of the graph's peer, scroll
    /// nothing and ask for no menu; the same calls on the active cursor's peer still scroll, ask for
    /// the keyboard's menu and select. The lead ruled so on 2026-11-30 at the package's final check
    /// (the readers' P-3, the final check's FC-2).
    /// </summary>
    [AvaloniaFact]
    public void F41_The_other_cursors_peer_a_stale_element_acts_on_nothing_and_the_active_ones_still_acts()
    {
        using var scene = Scene.Show(new CommitGraphControl { Data = Linear(60), Dates = Utc, SelectedIndex = 3 });
        var graph = scene.Graph;
        scene.FocusAbove();
        using var events = scene.RecordFocus();
        scene.Tab();
        AssertRow(Assert.Single(events.Events), Words(graph, 3), selected: true);

        // The peer of the cursor that is not the active one. Down focuses its cursor on row 4: the
        // focus event a client keeps the element from. Shift+Down moves the focus on to the other
        // cursor, rows 4 and 5 selected, so that the kept element names row 4 while row 5 is exposed.
        var stale = ControlAutomationPeer.CreatePeerForElement(scene.Other);
        scene.Press(Key.Down);
        Assert.Same(stale, events.Last.Peer);
        scene.Press(Key.Down, RawInputModifiers.Shift);
        var active = ControlAutomationPeer.CreatePeerForElement(graph.ActiveRowCursor);
        Assert.Equal(3, events.Count);
        Assert.Same(active, events.Last.Peer);
        Assert.NotSame(stale, active);
        Assert.Equal((Words(graph, 4), (bool?)false), (stale.GetName(), IsSelectedOf(stale)));
        Assert.Equal((Words(graph, 5), (bool?)true), (active.GetName(), IsSelectedOf(active)));
        Assert.Equal(2, graph.Selection.Count);

        // Row 5 scrolled out of view, so that a BringIntoView that acted would move the offset.
        graph.ScrollOffset = 20 * CommitGraphControl.RowHeight;
        scene.Host.Capture();
        Assert.True(active.IsOffscreen());

        var graphPeer = ControlAutomationPeer.CreatePeerForElement(graph);
        Assert.Same(active, Assert.Single(graphPeer.GetChildren()));
        var graphEvents = new GraphPeerEvents(graphPeer);
        var asked = new List<GraphContextRequestedEventArgs>();
        graph.ContextRequestedAt += (_, e) =>
        {
            asked.Add(e);
            e.Handled = true;
        };
        var item = stale.GetProvider<ISelectionItemProvider>();
        Assert.NotNull(item);
        var (selection, selectedIndex, offset, mark) = (graph.Selection, graph.SelectedIndex, graph.ScrollOffset, events.Count);
        var calls = new (string Call, Action Act)[]
        {
            ("Select", item.Select),
            ("AddToSelection", item.AddToSelection),
            ("RemoveFromSelection", item.RemoveFromSelection),
            ("BringIntoView", stale.BringIntoView),
            ("ShowContextMenu", () => Assert.False(stale.ShowContextMenu())),
        };

        foreach (var (call, act) in calls)
        {
            act();
            RunJobs();
            scene.Host.Capture();

            // The call is named in each comparison, so that a failure says which call acted.
            Assert.Equal((call, selection, selection.Count, selectedIndex, offset), (call, graph.Selection, graph.Selection.Count, graph.SelectedIndex, graph.ScrollOffset));
            Assert.Equal((call, 0, 0, 0, 0), (call, events.Since(mark).Count, graphEvents.ChildrenChanged, graphEvents.SelectionChanges, asked.Count));
            Assert.Equal((call, true, true), (call, ReferenceEquals(graph.ActiveRowCursor, scene.Focused), ReferenceEquals(active, Assert.Single(graphPeer.GetChildren()))));
        }

        // The active cursor's peer still acts: row 5 brought into view, the keyboard's menu for it,
        // and Select selects it alone.
        active.BringIntoView();
        scene.Host.Capture();
        Assert.InRange(graph.RowBounds(5).Top, 0, graph.ViewportHeight - CommitGraphControl.RowHeight);
        Assert.False(active.IsOffscreen());
        Assert.True(active.ShowContextMenu());
        var request = Assert.Single(asked);
        Assert.Equal((GraphHitKind.Commit, 5), (request.Hit.Kind, request.Hit.Row));
        var activeItem = active.GetProvider<ISelectionItemProvider>();
        Assert.NotNull(activeItem);
        activeItem.Select();
        RunJobs();
        Assert.Equal((5, 1), (graph.SelectedIndex, graph.Selection.Count));
    }

    private const string GraphRowsId = "GraphRows";

    private const string SelectedRowId = CommitGraphControl.SelectedRowAutomationId;

    private const string SelectedRowClass = CommitGraphControl.SelectedRowClassName;

    private static void RunJobs() => Dispatcher.UIThread.RunJobs();

    /// <summary>What a row's cursor should say for commit row <paramref name="row"/> of the graph's data, from the words' own class.</summary>
    private static string Words(CommitGraphControl graph, int row) => Words(graph.Data!, row);

    private static string Words(CommitGraphData data, int row, DateDisplay? dates = null) =>
        GraphRowSpeech.Name(data.CommitAt(row), data.LabelsAt(row), (dates ?? Utc).Format);

    /// <summary>The hint of commit row <paramref name="row"/> with one row selected, or without a selection (the entry row).</summary>
    private static string Hint(CommitGraphControl graph, int row, bool matches = false) =>
        GraphRowSpeech.Hint(graph.Data!.CommitAt(row), 1, matches);

    /// <summary>The focus event is onto a row's cursor: the list item <c>GraphSelectedRow</c> of class <c>CommitGraphRow</c>.</summary>
    private static void AssertRowShape(RecordedFocus focus) =>
        Assert.Equal((SelectedRowId, SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem), (focus.AutomationId, focus.ClassName, focus.ControlType));

    /// <summary>The focus event is onto a row's cursor with <paramref name="words"/>, selected or not.</summary>
    private static void AssertRow(RecordedFocus focus, string words, bool selected) =>
        Assert.Equal(
            (SelectedRowId, SelectedRowClass, (AutomationControlType?)AutomationControlType.ListItem, words, (bool?)selected),
            (focus.AutomationId, focus.ClassName, focus.ControlType, focus.Name, focus.IsSelected));

    /// <summary>The focus event is onto the graph itself, the list <c>GraphRows</c>.</summary>
    private static void AssertGraphRows(RecordedFocus focus) =>
        Assert.Equal((GraphRowsId, (AutomationControlType?)AutomationControlType.List, "Commit graph"), (focus.AutomationId, focus.ControlType, focus.Name));

    /// <summary>15.2.1's tab stops: while a row is exposed the active cursor alone, the graph's Once group's active element; with no row the graph.</summary>
    private static void AssertTabStops(CommitGraphControl graph)
    {
        var active = graph.ActiveRowCursor;
        var other = graph.RowCursors.Single(cursor => !ReferenceEquals(cursor, active));
        var exposed = graph.ExposesRow;
        Assert.Equal(KeyboardNavigationMode.Once, KeyboardNavigation.GetTabNavigation(graph));
        Assert.Equal(
            (!exposed, exposed, false, (IInputElement?)(exposed ? active : null)),
            (KeyboardNavigation.GetIsTabStop(graph), KeyboardNavigation.GetIsTabStop(active), KeyboardNavigation.GetIsTabStop(other), KeyboardNavigation.GetTabOnceActiveElement(graph)));
    }

    private static bool? IsSelectedOf(AutomationPeer peer) => peer.GetProvider<ISelectionItemProvider>()?.IsSelected;

    private static IReadOnlyList<AutomationPeer> SelectionOf(AutomationPeer graph) =>
        graph.GetProvider<ISelectionProvider>()?.GetSelection() ?? [];

    /// <summary>The elements the graph's adorner layer adorns, in its order.</summary>
    private static List<Visual> Adorned(CommitGraphControl graph) =>
        AdornerLayer.GetAdornerLayer(graph) is { } layer
            ? [.. layer.Children.Select(AdornerLayer.GetAdornedElement).OfType<Visual>()]
            : [];

    /// <summary>A KeyDown routed on <paramref name="focused"/>, without the dispatcher.</summary>
    private static void RaiseKeyDown(IInputElement? focused, Key key)
    {
        var element = Assert.IsAssignableFrom<Interactive>(focused);
        element.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, Source = element });
    }

    /// <summary>The context request MainWindow's Shift+F10 raises on the focused element, without a position.</summary>
    private static void RaiseContextRequest(IInputElement? focused) =>
        Assert.IsAssignableFrom<Interactive>(focused).RaiseEvent(new ContextRequestedEventArgs());

    /// <summary>Another tab: the data context and the data replaced in one turn, the selection as the new tab has it.</summary>
    private static void SwitchTo(CommitGraphControl graph, CommitGraphData data, int selectedIndex)
    {
        graph.DataContext = new object();
        graph.Data = data;
        graph.SelectedIndex = selectedIndex;
        RunJobs();
    }

    private static RawInputModifiers Raw(KeyModifiers modifiers)
    {
        var raw = RawInputModifiers.None;
        if (modifiers.HasFlag(KeyModifiers.Control))
        {
            raw |= RawInputModifiers.Control;
        }

        if (modifiers.HasFlag(KeyModifiers.Meta))
        {
            raw |= RawInputModifiers.Meta;
        }

        if (modifiers.HasFlag(KeyModifiers.Shift))
        {
            raw |= RawInputModifiers.Shift;
        }

        if (modifiers.HasFlag(KeyModifiers.Alt))
        {
            raw |= RawInputModifiers.Alt;
        }

        return raw;
    }

    /// <summary>
    /// Calls one of the headless window's platform callbacks, as a platform reports the window losing
    /// the keyboard, deactivated or activated; read by reflection, as
    /// <c>MainWindowBringForwardTests.Deactivate</c> reads one: Avalonia does not let code outside it
    /// reach the callbacks.
    /// </summary>
    private static void CallPlatform(Window window, string callback)
    {
        var impl = window.PlatformImpl ?? throw new InvalidOperationException("The window has no platform implementation.");
        if (impl.GetType().FullName != "Avalonia.Headless.HeadlessWindowImpl"
            || impl.GetType().GetProperty(callback, BindingFlags.Instance | BindingFlags.Public)?.GetValue(impl) is not Action action)
        {
            throw new InvalidOperationException(
                $"The window's {impl.GetType().FullName} has no public {callback} callback: not a headless window, or Avalonia.Headless changed, and the test needs another way to call it.");
        }

        action();
    }

    /// <summary>The window's rendered frame, every byte of it.</summary>
    private static byte[] FrameBytes(Host host)
    {
        RunJobs();
        using var frame = host.Window.CaptureRenderedFrame() ?? throw new InvalidOperationException("The window has not rendered a frame.");
        using var pixels = frame.Lock();
        var bytes = new byte[pixels.RowBytes * pixels.Size.Height];
        Marshal.Copy(pixels.Address, bytes, 0, bytes.Length);
        return bytes;
    }

    /// <summary>
    /// A bare graph between a text box above it and one below it, where Tab is pressed, in a headless
    /// window at the graph area's size; with a drag layer over them when asked, so that a branch label
    /// can be dragged (4g). For a fact that compares whole frames, the element above can be a plain
    /// focusable control that draws nothing (<see cref="Above"/>), so that its own look, which a text
    /// box changes when it loses the focus, is no part of the frames compared.
    /// </summary>
    private sealed class Scene : IDisposable
    {
        private Scene(Host host, Control above, CommitGraphControl graph, Control below)
        {
            Host = host;
            Above = above;
            Graph = graph;
            Below = below;
        }

        public Host Host { get; }

        public Window Window => Host.Window;

        /// <summary>The element before the graph in the Tab order: a text box, or a plain focusable control that draws nothing.</summary>
        public Control Above { get; }

        public CommitGraphControl Graph { get; }

        /// <summary>The text box after the graph in the Tab order.</summary>
        public Control Below { get; }

        /// <summary>The window's focused element.</summary>
        public IInputElement? Focused => Window.FocusManager?.GetFocusedElement();

        /// <summary>Where the focus is against R1 (15.1.6's helper).</summary>
        public GraphFocus Shape => ShellDriver.GraphFocusOf(Graph);

        /// <summary>The focus in the graph's terms, for a failure's message.</summary>
        public string Describe => ShellDriver.DescribeGraphFocus(Graph);

        /// <summary>The cursor that is not the active one.</summary>
        public GraphRowCursor Other => Graph.RowCursors.Single(cursor => !ReferenceEquals(cursor, Graph.ActiveRowCursor));

        public static Scene Show(CommitGraphControl graph, bool withDragLayer = false, bool plainAbove = false)
        {
            Control above = plainAbove
                ? new Border { Focusable = true, Height = 29, HorizontalAlignment = HorizontalAlignment.Stretch }
                : new TextBox { HorizontalAlignment = HorizontalAlignment.Stretch };
            var below = new TextBox { HorizontalAlignment = HorizontalAlignment.Stretch };
            Grid.SetRow(above, 0);
            Grid.SetRow(graph, 1);
            Grid.SetRow(below, 2);
            var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto"), Children = { above, graph, below } };
            Control content = withDragLayer ? new Panel { Children = { grid, new DragLayer() } } : grid;
            return new Scene(Host.Show(content, AreaWidth, RowsHeight, ThemeVariant.Dark), above, graph, below);
        }

        /// <summary>The window's focus events from now on (a client's first read makes the window's peer).</summary>
        public FocusEventRecorder RecordFocus() => FocusEventRecorder.Of(Window);

        /// <summary>A recorder put in as the window's speech backend.</summary>
        public RecordingSpeech RecordSpeech() => RecordingSpeech.On(Window);

        /// <summary>The focus on the box above the graph, as code gives it (no frame).</summary>
        public void FocusAbove()
        {
            Above.Focus();
            RunJobs();
        }

        public void Tab(bool shift = false)
        {
            var modifiers = shift ? RawInputModifiers.Shift : RawInputModifiers.None;
            Window.KeyPress(Key.Tab, modifiers, PhysicalKey.Tab, null);
            Window.KeyRelease(Key.Tab, modifiers, PhysicalKey.Tab, null);
            RunJobs();
        }

        public void Press(Key key, RawInputModifiers modifiers = RawInputModifiers.None)
        {
            Window.KeyPress(key, modifiers, PhysicalKey.None, null);
            Window.KeyRelease(key, modifiers, PhysicalKey.None, null);
            RunJobs();
        }

        /// <summary>A left click at <paramref name="point"/> of the graph, with <paramref name="modifiers"/> held throughout.</summary>
        public void Click(Point point, RawInputModifiers modifiers = RawInputModifiers.None)
        {
            var position = Host.ToWindow(Graph, point);
            Window.MouseMove(position, modifiers);
            Window.MouseDown(position, MouseButton.Left, modifiers);
            Window.MouseUp(position, MouseButton.Left, modifiers);
            RunJobs();
        }

        /// <summary>A left press at <paramref name="point"/> of the graph, not released.</summary>
        public void PressAt(Point point)
        {
            var position = Host.ToWindow(Graph, point);
            Window.MouseMove(position);
            Window.MouseDown(position, MouseButton.Left);
            RunJobs();
        }

        /// <summary>The release of the left button at <paramref name="point"/> of the graph.</summary>
        public void ReleaseAt(Point point)
        {
            Window.MouseUp(Host.ToWindow(Graph, point), MouseButton.Left);
            RunJobs();
        }

        /// <summary>From a press held at <paramref name="pressedAt"/>, moves to <paramref name="point"/> of the graph in steps with the button held, and releases there.</summary>
        public void DragFromThePress(Point pressedAt, Point point)
        {
            var from = Host.ToWindow(Graph, pressedAt);
            var to = Host.ToWindow(Graph, point);
            for (var step = 1; step <= 4; step++)
            {
                Window.MouseMove(from + ((to - from) * step / 4), RawInputModifiers.LeftMouseButton);
                RunJobs();
            }

            Window.MouseUp(to, MouseButton.Left);
            RunJobs();
        }

        /// <summary>A right click at <paramref name="point"/> of the graph.</summary>
        public void RightClick(Point point)
        {
            var position = Host.ToWindow(Graph, point);
            Window.MouseMove(position);
            Window.MouseDown(position, MouseButton.Right);
            Window.MouseUp(position, MouseButton.Right);
            RunJobs();
        }

        /// <summary><paramref name="rect"/> of the graph in the window's coordinates.</summary>
        public Rect InWindow(Rect rect) => new(Host.ToWindow(Graph, rect.TopLeft), rect.Size);

        /// <summary>The graph's point <paramref name="point"/> in the window's coordinates.</summary>
        public Point InWindow(Point point) => Host.ToWindow(Graph, point);

        public void Dispose() => Host.Dispose();
    }

    /// <summary>Stands for a client's handlers of the peers' property changes, in order: which peer, which property, the old and the new value.</summary>
    private sealed class PeerChanges
    {
        private readonly List<(AutomationPeer Peer, AutomationProperty Property, object? Old, object? New)> _changes = [];

        public PeerChanges(IEnumerable<AutomationPeer> peers)
        {
            foreach (var peer in peers)
            {
                peer.PropertyChanged += (_, e) => _changes.Add((peer, e.Property, e.OldValue, e.NewValue));
            }
        }

        public IReadOnlyList<(AutomationPeer Peer, string? Old, string? New)> Names => Of(AutomationElementIdentifiers.NameProperty);

        public IReadOnlyList<(AutomationPeer Peer, string? Old, string? New)> HelpTexts => Of(AutomationElementIdentifiers.HelpTextProperty);

        private List<(AutomationPeer Peer, string? Old, string? New)> Of(AutomationProperty property) =>
            [.. _changes.Where(change => change.Property == property).Select(change => (change.Peer, change.Old as string, change.New as string))];
    }

    /// <summary>
    /// One list, in the order raised, of the graph peer's children changes ("Children"), the window's
    /// focus events ("Focus") and the graph peer's Selection changes ("Selection"), as a client's
    /// handlers of the three would see them (15.2.6's order).
    /// </summary>
    private static List<string> InOrder(AutomationPeer graphPeer, Window window)
    {
        var order = new List<string>();
        graphPeer.ChildrenChanged += (_, _) => order.Add("Children");
        graphPeer.PropertyChanged += (_, e) =>
        {
            if (e.Property == SelectionPatternIdentifiers.SelectionProperty)
            {
                order.Add("Selection");
            }
        };
        ((WindowBaseAutomationPeer)ControlAutomationPeer.CreatePeerForElement(window)).FocusChanged += (_, _) => order.Add("Focus");
        return order;
    }

    /// <summary>Stands for a client's handlers of the graph peer's children changes (StructureChanged) and its Selection changes.</summary>
    private sealed class GraphPeerEvents
    {
        public GraphPeerEvents(AutomationPeer graph)
        {
            graph.ChildrenChanged += (_, _) => ChildrenChanged++;
            graph.PropertyChanged += (_, e) =>
            {
                if (e.Property == SelectionPatternIdentifiers.SelectionProperty)
                {
                    SelectionChanges++;
                }
            };
        }

        public int ChildrenChanged { get; private set; }

        public int SelectionChanges { get; private set; }
    }
}
