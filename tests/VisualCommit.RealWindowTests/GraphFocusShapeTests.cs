using FlaUI.Core.Definitions;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;
using GraphFocus = VisualCommit.Testing.Headless.GraphFocus;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// The real window's "the focus is in the graph" in D474 (1)'s shape (<see cref="RealApp.ShapeOf"/>, the rule of
/// <see cref="RealApp.GraphFocusNow"/> and so of <see cref="RealApp.WaitForGraphFocus"/>, on which the graph-focus waits of
/// phases 5, 6 and 8a rest), from looks made by hand, with no app and no window. Each look is the right one with one thing
/// changed, so that each fact fails when the rule stops holding that one thing. As <see cref="WaitForRuleTests"/> and
/// <see cref="Phase8aOrderTests"/>, the class constructs no fixture of a pass, no <see cref="RealApp"/>, no automation and no
/// process, and touches nothing of the desktop; it runs in the whole pass and alone with
/// <c>--filter-class "*GraphFocusShapeTests"</c>.
/// </summary>
public class GraphFocusShapeTests
{
    /// <summary>The app's process id in these looks.</summary>
    private const int AppProcess = 4242;

    /// <summary>Another program's process id.</summary>
    private const int OtherProcess = 9172;

    /// <summary>The runtime id of <c>GraphRows</c> on screen, as <c>ColdHearing.Words</c> writes one.</summary>
    private const string GraphRuntimeId = "42.4329208.4.11";

    /// <summary>The runtime id of the row cursor's peer, <c>GraphRows</c>' one child.</summary>
    private const string RowRuntimeId = "42.4329208.4.17";

    /// <summary>The selected row's words (its name), which the shape does not judge.</summary>
    private const string RowWords = "Main work, Ada, 2 hours ago, abc1234";

    /// <summary><c>GraphRows</c>' one child: the row cursor's peer, a ListItem of class <c>CommitGraphRow</c>.</summary>
    private static readonly RealApp.GraphFocusChild RowChild =
        new(U.SelectedRowId, nameof(ControlType.ListItem), U.SelectedRowClass, RowWords, RowRuntimeId);

    /// <summary>Another child, as a second peer under the graph would be.</summary>
    private static readonly RealApp.GraphFocusChild OtherChild =
        new(U.SelectedRowId, nameof(ControlType.ListItem), U.SelectedRowClass, "Fix the build, Ada, 3 hours ago, def5678", "42.4329208.4.19");

    /// <summary>A look in the shape <see cref="GraphFocus.Row"/>: the app's <c>GraphSelectedRow</c>, class <c>CommitGraphRow</c>, a ListItem, the one graph's one child by runtime id.</summary>
    private static RealApp.GraphFocusLook RowLook => new()
    {
        HasFocused = true,
        FocusedProcess = AppProcess,
        FocusedId = U.SelectedRowId,
        FocusedType = nameof(ControlType.ListItem),
        FocusedClass = U.SelectedRowClass,
        FocusedName = RowWords,
        FocusedRuntimeId = RowRuntimeId,
        Graphs = 1,
        GraphRuntimeId = GraphRuntimeId,
        Children = [RowChild],
    };

    /// <summary>A look in the shape <see cref="GraphFocus.Graph"/>: the app's <c>GraphRows</c>, the graph on screen by runtime id, with no child.</summary>
    private static RealApp.GraphFocusLook GraphLook => new()
    {
        HasFocused = true,
        FocusedProcess = AppProcess,
        FocusedId = U.GraphRowsId,
        FocusedType = nameof(ControlType.List),
        FocusedClass = "CommitGraphControl",
        FocusedName = "Commit graph",
        FocusedRuntimeId = GraphRuntimeId,
        Graphs = 1,
        GraphRuntimeId = GraphRuntimeId,
        Children = [],
    };

    /// <summary>The app's <c>GraphSelectedRow</c>, of class <c>CommitGraphRow</c> and control type ListItem, the one graph's one child by runtime id: <see cref="GraphFocus.Row"/>.</summary>
    [Fact]
    public void The_apps_selected_row_that_is_the_graphs_one_child_is_Row() =>
        Assert.Equal(GraphFocus.Row, RealApp.ShapeOf(RowLook, AppProcess));

    /// <summary>The app's <c>GraphRows</c>, with no child and the runtime id of the one graph on screen: <see cref="GraphFocus.Graph"/>.</summary>
    [Fact]
    public void The_apps_graph_with_no_child_and_its_own_runtime_id_is_Graph() =>
        Assert.Equal(GraphFocus.Graph, RealApp.ShapeOf(GraphLook, AppProcess));

    /// <summary>
    /// <c>GraphRows</c> focused but not in <see cref="GraphFocus.Graph"/>'s shape: with a child (a graph with a row has the
    /// focus on its row), with another runtime id than the graph on screen, or with runtime ids that cannot be told apart
    /// (empty, unreadable or not read, on both sides, which equal each other but name no element): <see cref="GraphFocus.WrongShape"/>.
    /// </summary>
    [Theory]
    [InlineData("a child")]
    [InlineData("another runtime id than the graph on screen")]
    [InlineData("both runtime ids empty")]
    [InlineData("both runtime ids (not readable)")]
    [InlineData("both runtime ids not read")]
    public void The_apps_graph_focused_out_of_its_shape_is_WrongShape(string change)
    {
        var look = change switch
        {
            "a child" => GraphLook with { Children = [RowChild] },
            "another runtime id than the graph on screen" => GraphLook with { FocusedRuntimeId = "42.4329208.4.12" },
            "both runtime ids empty" => GraphLook with { FocusedRuntimeId = string.Empty, GraphRuntimeId = string.Empty },
            "both runtime ids (not readable)" => GraphLook with { FocusedRuntimeId = RealApp.NotReadable, GraphRuntimeId = RealApp.NotReadable },
            "both runtime ids not read" => GraphLook with { FocusedRuntimeId = null, GraphRuntimeId = null },
            _ => throw new ArgumentOutOfRangeException(nameof(change), change, "No such change."),
        };

        Assert.Equal(GraphFocus.WrongShape, RealApp.ShapeOf(look, AppProcess));
    }

    /// <summary>
    /// <c>GraphSelectedRow</c> focused but not in <see cref="GraphFocus.Row"/>'s shape: not the graph's one child (the one
    /// child has another runtime id), one of two children, of another class or control type, or with a runtime id that names
    /// no element (empty, unreadable or not read, the child's alike, so that the two equal each other):
    /// <see cref="GraphFocus.WrongShape"/>.
    /// </summary>
    [Theory]
    [InlineData("the one child another element")]
    [InlineData("one of two children")]
    [InlineData("the second of two children")]
    [InlineData("another class")]
    [InlineData("another control type")]
    [InlineData("runtime id empty")]
    [InlineData("runtime id (not readable)")]
    [InlineData("runtime id not read")]
    public void The_apps_selected_row_out_of_its_shape_is_WrongShape(string change)
    {
        var look = change switch
        {
            "the one child another element" => RowLook with { Children = [OtherChild] },
            "one of two children" => RowLook with { Children = [RowChild, OtherChild] },
            "the second of two children" => RowLook with { Children = [OtherChild, RowChild] },
            "another class" => RowLook with { FocusedClass = "ListBoxItem" },
            "another control type" => RowLook with { FocusedType = nameof(ControlType.DataItem) },
            "runtime id empty" => RowLook with { FocusedRuntimeId = string.Empty, Children = [RowChild with { RuntimeId = string.Empty }] },
            "runtime id (not readable)" => RowLook with { FocusedRuntimeId = RealApp.NotReadable, Children = [RowChild with { RuntimeId = RealApp.NotReadable }] },
            "runtime id not read" => RowLook with { FocusedRuntimeId = null, Children = [RowChild with { RuntimeId = null }] },
            _ => throw new ArgumentOutOfRangeException(nameof(change), change, "No such change."),
        };

        Assert.Equal(GraphFocus.WrongShape, RealApp.ShapeOf(look, AppProcess));
    }

    /// <summary>
    /// A graph's element focused while not exactly one graph is on screen (none, two, or the search failed), or while the
    /// graph's children could not be read, everything else in the right shape: <see cref="GraphFocus.WrongShape"/>, for
    /// <c>GraphSelectedRow</c> and for <c>GraphRows</c> alike.
    /// </summary>
    [Theory]
    [InlineData(U.SelectedRowId, "no graph on screen")]
    [InlineData(U.SelectedRowId, "two graphs on screen")]
    [InlineData(U.SelectedRowId, "the graph's search failed")]
    [InlineData(U.SelectedRowId, "the children not read")]
    [InlineData(U.GraphRowsId, "no graph on screen")]
    [InlineData(U.GraphRowsId, "two graphs on screen")]
    [InlineData(U.GraphRowsId, "the graph's search failed")]
    [InlineData(U.GraphRowsId, "the children not read")]
    public void A_graphs_element_focused_without_exactly_one_graph_read_whole_is_WrongShape(string focused, string change)
    {
        var right = focused == U.SelectedRowId ? RowLook : GraphLook;
        var look = change switch
        {
            "no graph on screen" => right with { Graphs = 0 },
            "two graphs on screen" => right with { Graphs = 2 },
            "the graph's search failed" => right with { Graphs = -1 },
            "the children not read" => right with { Children = null },
            _ => throw new ArgumentOutOfRangeException(nameof(change), change, "No such change."),
        };

        Assert.Equal(GraphFocus.WrongShape, RealApp.ShapeOf(look, AppProcess));
    }

    /// <summary>No focused element, the rest of the look in the row's shape: <see cref="GraphFocus.Elsewhere"/>.</summary>
    [Fact]
    public void No_focused_element_is_Elsewhere() =>
        Assert.Equal(GraphFocus.Elsewhere, RealApp.ShapeOf(RowLook with { HasFocused = false }, AppProcess));

    /// <summary>
    /// A focused element of another process, whatever its id (the graph's two among them), or one whose process could not be
    /// read, the rest of the look in the row's or the graph's shape: <see cref="GraphFocus.Elsewhere"/>.
    /// </summary>
    [Theory]
    [InlineData(U.SelectedRowId, OtherProcess)]
    [InlineData(U.GraphRowsId, OtherProcess)]
    [InlineData("CommandPaletteBox", OtherProcess)]
    [InlineData(null, OtherProcess)]
    [InlineData(U.SelectedRowId, null)]
    [InlineData(U.GraphRowsId, null)]
    public void An_element_of_another_process_is_Elsewhere_whatever_its_id(string? id, int? process)
    {
        var look = (id == U.GraphRowsId ? GraphLook : RowLook) with { FocusedId = id, FocusedProcess = process };

        Assert.Equal(GraphFocus.Elsewhere, RealApp.ShapeOf(look, AppProcess));
    }

    /// <summary>
    /// A focused element of the app's whose id is neither of the graph's (another control's, none, empty, or unreadable),
    /// the rest of the look in the row's shape: <see cref="GraphFocus.Elsewhere"/>.
    /// </summary>
    [Theory]
    [InlineData("CommandPaletteBox")]
    [InlineData("RefItem")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData(RealApp.NotReadable)]
    public void Another_id_of_the_apps_is_Elsewhere(string? id) =>
        Assert.Equal(GraphFocus.Elsewhere, RealApp.ShapeOf(RowLook with { FocusedId = id }, AppProcess));
}
