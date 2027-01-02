// The real window's "the focus is in the graph" (docs/phase-8a-design.md 15.1.6's last paragraph, 15.4.7; D474 (1),
// D481): where UI Automation says the keyboard focus is, against R1's shape, as the headless GraphFocus says it for the
// graph's own members. While the graph has a row, a selected row or with nothing selected the entry row, UI Automation's
// focused element is the list item GraphSelectedRow of class CommitGraphRow, the graph's one child (the active row
// cursor's peer); the list GraphRows itself has it only while the graph has no row at all, and then no child. Every
// look reads below the graph (the graph found by a search of the window, its children listed): warm reads, which the
// cold listener never makes (it reads the focus by FocusedId and FocusedInWords alone).
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;
using GraphFocus = VisualCommit.Testing.Headless.GraphFocus;

namespace VisualCommit.RealWindowTests;

public sealed partial class RealApp
{
    /// <summary>
    /// Where the keyboard focus is against R1's shape (D474 (1), D481), as UI Automation shows it:
    /// <list type="bullet">
    /// <item><see cref="GraphFocus.Row"/>: UI Automation's focused element is the app's <c>GraphSelectedRow</c>, of class
    /// <c>CommitGraphRow</c> and control type ListItem, and it is <c>GraphRows</c>' one child (compared by runtime id), a
    /// selected row or the entry row;</item>
    /// <item><see cref="GraphFocus.Graph"/>: it is <c>GraphRows</c>, the graph on screen, and <c>GraphRows</c> has no
    /// child, which since D481 means a graph with no row at all;</item>
    /// <item><see cref="GraphFocus.WrongShape"/>: it is <c>GraphRows</c> with a child, or a <c>GraphSelectedRow</c> that is
    /// not <c>GraphRows</c>' one child or not a ListItem of class <c>CommitGraphRow</c>, or either while not exactly one
    /// graph is on screen;</item>
    /// <item><see cref="GraphFocus.Elsewhere"/>: anything else, nothing focused, or a focused element of another process
    /// (whose id is then not read: another program is not asked more than its process).</item>
    /// </list>
    /// A read through UI Automation that fails leaves the look (a <see cref="System.Runtime.InteropServices.COMException"/>,
    /// which <see cref="Poll"/> takes as "not yet", D473); the focused element itself that cannot be read is none
    /// (<see cref="FocusedElement"/>), so <see cref="GraphFocus.Elsewhere"/>. Call it in a wait, as
    /// <see cref="WaitForGraphFocus"/> does; phases 5's and 6's waits for the focus in the graph go through it too, so
    /// that a time-out says the focus's shape (<see cref="DescribeGraphFocus"/>).
    /// </summary>
    public GraphFocus GraphFocusNow() => ShapeOf(LookAtGraphFocus(tolerant: false), _process.Id);

    /// <summary>
    /// Waits until <see cref="GraphFocusNow"/> is <paramref name="expected"/>, or, when it is null, <see cref="GraphFocus.Graph"/>
    /// or <see cref="GraphFocus.Row"/> ("the focus is in the graph" in D474 (1)'s shape), at most <paramref name="timeout"/>,
    /// by <see cref="WaitFor"/>'s rule (<see cref="Poll"/>: a look that fails in UI Automation is "not yet", D473). The
    /// time-out's message says what was awaited and ends with <see cref="DescribeGraphFocus"/>: the shape seen, the focused
    /// element, whether it is selected, and the graph's children.
    /// </summary>
    /// <exception cref="TimeoutException">The focus was not in that shape when the time was up.</exception>
    public void WaitForGraphFocus(string what, TimeSpan timeout, GraphFocus? expected = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(what);
        var wanted = expected is { } shape ? shape.ToString() : $"{GraphFocus.Graph} or {GraphFocus.Row}";
        WaitForTelling(
            () => GraphFocusNow() is var now && (expected is { } exact ? now == exact : now is GraphFocus.Graph or GraphFocus.Row),
            $"{what}: the keyboard focus in the graph in D474 (1)'s shape, {wanted}",
            timeout,
            DescribeGraphFocus);
    }

    /// <summary>
    /// The focus as <see cref="GraphFocusNow"/> reads it, in words for a failure's message and run.txt, from a fresh look:
    /// the shape; UI Automation's focused element (its id, control type, class, name and runtime id, and whether it is
    /// selected, its SelectionItem pattern's <c>IsSelected</c>, a warm read); and <c>GraphRows</c> on screen with its
    /// children, each by id, control type, class, name and runtime id. Never throws for a read that fails: such a read is
    /// written as <see cref="NotReadable"/>, and the shape is then judged from what could be read.
    /// </summary>
    public string DescribeGraphFocus()
    {
        var look = LookAtGraphFocus(tolerant: true);
        var shape = ShapeOf(look, _process.Id);
        string focused;
        if (!look.HasFocused)
        {
            focused = "none, or it could not be read";
        }
        else if (look.FocusedProcess != _process.Id)
        {
            focused = $"an element of process {look.FocusedProcess?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? NotReadable}, not the app's";
        }
        else
        {
            focused = $"{ElementWords(look.FocusedId, look.FocusedType, look.FocusedClass, look.FocusedName, look.FocusedRuntimeId)}, selected {look.FocusedSelected ?? NotReadable}";
        }

        var graph = look.Graphs switch
        {
            < 0 => $"{U.GraphRowsId} could not be found: {NotReadable}",
            0 => $"no {U.GraphRowsId} on screen",
            > 1 => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{look.Graphs} {U.GraphRowsId} on screen, not one"),
            _ => look.Children is not { } children
                ? $"{U.GraphRowsId} of runtime id {look.GraphRuntimeId ?? NotReadable}, its children {NotReadable}"
                : string.Create(
                    System.Globalization.CultureInfo.InvariantCulture,
                    $"{U.GraphRowsId} of runtime id {look.GraphRuntimeId ?? NotReadable}, {children.Count} child{(children.Count == 1 ? string.Empty : "ren")}{(children.Count == 0 ? string.Empty : ": " + string.Join("; ", children.Select(child => ElementWords(child.Id, child.Type, child.Class, child.Name, child.RuntimeId))))}"),
        };

        return $"The focus in the graph's terms, as UI Automation gives it: {shape}; UI Automation's focused element: {focused}; {graph}.";
    }

    /// <summary>
    /// The shape of one look (<see cref="GraphFocusNow"/>'s rules), from what it read alone: pure, no UI Automation call.
    /// <paramref name="appProcess"/> is the app's process id.
    /// </summary>
    internal static GraphFocus ShapeOf(GraphFocusLook look, int appProcess)
    {
        if (!look.HasFocused || look.FocusedProcess != appProcess || look.FocusedId is not (U.GraphRowsId or U.SelectedRowId))
        {
            return GraphFocus.Elsewhere;
        }

        if (look.Graphs != 1 || look.Children is not { } children)
        {
            return GraphFocus.WrongShape;
        }

        if (look.FocusedId == U.GraphRowsId)
        {
            return IsKnown(look.FocusedRuntimeId) && look.FocusedRuntimeId == look.GraphRuntimeId && children.Count == 0
                ? GraphFocus.Graph
                : GraphFocus.WrongShape;
        }

        return look.FocusedClass == U.SelectedRowClass
            && look.FocusedType == nameof(ControlType.ListItem)
            && children is [var only]
            && IsKnown(look.FocusedRuntimeId)
            && only.RuntimeId == look.FocusedRuntimeId
                ? GraphFocus.Row
                : GraphFocus.WrongShape;

        static bool IsKnown(string? runtimeId) => !string.IsNullOrEmpty(runtimeId) && runtimeId != NotReadable;
    }

    /// <summary>
    /// One look at the focus and the graph. UI Automation's focused element (<see cref="FocusedElement"/>; none when there
    /// is none or it cannot be read), its process id first, and only for an element of the app's process its id, control
    /// type, class, name and runtime id; the graph on screen (<see cref="ShownElements"/> of <c>GraphRows</c>), its runtime
    /// id and its children (<c>FindAllChildren</c>), each child's id, control type, class, name and runtime id.
    /// <paramref name="tolerant"/> false (<see cref="GraphFocusNow"/>): a read that fails leaves the look, and the graph is
    /// read only when the focused element is the app's <c>GraphRows</c> or <c>GraphSelectedRow</c>. True
    /// (<see cref="DescribeGraphFocus"/>): every read through <see cref="ReadOr{T}"/>, the graph read in any case, and the
    /// focused element's SelectionItem <c>IsSelected</c> read too.
    /// </summary>
    private GraphFocusLook LookAtGraphFocus(bool tolerant)
    {
        T Read<T>(Func<T> read, T unreadable) => tolerant ? ReadOr(read, unreadable) : read();

        var look = new GraphFocusLook();
        if (FocusedElement() is { } focused)
        {
            look = look with { HasFocused = true, FocusedProcess = Read<int?>(() => focused.Properties.ProcessId.ValueOrDefault, null) };
            if (look.FocusedProcess == _process.Id)
            {
                look = look with
                {
                    FocusedId = Read(() => focused.Properties.AutomationId.ValueOrDefault, NotReadable),
                    FocusedType = Read(() => focused.Properties.ControlType.ValueOrDefault.ToString(), NotReadable),
                    FocusedClass = Read(() => focused.Properties.ClassName.ValueOrDefault, NotReadable),
                    FocusedName = Read(() => focused.Properties.Name.ValueOrDefault, NotReadable),
                    FocusedRuntimeId = Read(() => ColdHearing.Words(focused.Properties.RuntimeId.ValueOrDefault), NotReadable),
                    FocusedSelected = tolerant
                        ? ReadOr(() => focused.Patterns.SelectionItem.PatternOrDefault is { } item ? ColdHearing.Words(item.IsSelected.ValueOrDefault) : "no SelectionItem pattern", NotReadable)
                        : null,
                };
            }
        }

        if (!tolerant && (look.FocusedProcess != _process.Id || look.FocusedId is not (U.GraphRowsId or U.SelectedRowId)))
        {
            return look;
        }

        var graphs = Read<IReadOnlyList<AutomationElement>?>(() => ShownElements(U.GraphRowsId), null);
        look = look with { Graphs = graphs?.Count ?? -1 };
        if (graphs is not [var graph])
        {
            return look;
        }

        var children = Read<AutomationElement[]?>(() => graph.FindAllChildren(), null);
        return look with
        {
            GraphRuntimeId = Read(() => ColdHearing.Words(graph.Properties.RuntimeId.ValueOrDefault), NotReadable),
            Children = children is null
                ? null
                : [.. children.Select(child => new GraphFocusChild(
                    Read(() => child.Properties.AutomationId.ValueOrDefault, NotReadable),
                    Read(() => child.Properties.ControlType.ValueOrDefault.ToString(), NotReadable),
                    Read(() => child.Properties.ClassName.ValueOrDefault, NotReadable),
                    Read(() => child.Properties.Name.ValueOrDefault, NotReadable),
                    Read(() => ColdHearing.Words(child.Properties.RuntimeId.ValueOrDefault), NotReadable)))],
        };
    }

    /// <summary>An element in words for <see cref="DescribeGraphFocus"/>: its id, control type, class, name and runtime id.</summary>
    private static string ElementWords(string? id, string? type, string? className, string? name, string? runtimeId) =>
        $"{(string.IsNullOrEmpty(id) ? "(no id)" : id)} ({type ?? NotReadable}, class {className ?? "none"}) \"{name}\", runtime id {runtimeId ?? NotReadable}";

    /// <summary>
    /// What one look at the focus and the graph read (<see cref="LookAtGraphFocus"/>): whether UI Automation gave a focused
    /// element, its process, and for the app's its id, control type, class, name, runtime id and (described only) whether
    /// it is selected; how many graphs are on screen (-1 when the search failed; 0 also when a look of
    /// <see cref="GraphFocusNow"/> did not search, the focused element being none of the graph's); the graph's runtime id
    /// and its children, null where not read.
    /// </summary>
    internal sealed record GraphFocusLook
    {
        public bool HasFocused { get; init; }

        public int? FocusedProcess { get; init; }

        public string? FocusedId { get; init; }

        public string? FocusedType { get; init; }

        public string? FocusedClass { get; init; }

        public string? FocusedName { get; init; }

        public string? FocusedRuntimeId { get; init; }

        public string? FocusedSelected { get; init; }

        public int Graphs { get; init; }

        public string? GraphRuntimeId { get; init; }

        public IReadOnlyList<GraphFocusChild>? Children { get; init; }
    }

    /// <summary>One child of <c>GraphRows</c> as a look read it.</summary>
    internal sealed record GraphFocusChild(string? Id, string? Type, string? Class, string? Name, string? RuntimeId);
}
