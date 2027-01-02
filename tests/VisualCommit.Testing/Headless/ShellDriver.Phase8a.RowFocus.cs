using System.Globalization;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using VisualCommit.App.Controls;

namespace VisualCommit.Testing.Headless;

/// <summary>
/// Where the keyboard focus is against D474 (1)'s shape (docs/phase-8a-design.md 15.1.2's R1,
/// 15.1.6), read through the graph's public members alone.
/// </summary>
public enum GraphFocus
{
    /// <summary>Neither the graph nor one of its cursors has the focus.</summary>
    Elsewhere,

    /// <summary>The graph itself, while it has no row: the list, empty (D481).</summary>
    Graph,

    /// <summary>The graph's active cursor while it exposes a row, a selected row or the entry row.</summary>
    Row,

    /// <summary>The graph or one of its cursors in any other way: the graph itself with a row exposed, a cursor with no row, the cursor that is not the active one.</summary>
    WrongShape,
}

/// <summary>
/// The tests' helpers for "the focus is in the graph" in D474 (1)'s shape, and the recorders of what
/// a client is told (docs/phase-8a-design.md 15.1.6): the focus events
/// (<see cref="FocusEventRecorder"/>) and the announcements of what takes no focus
/// (<see cref="RecordingSpeech"/>).
/// </summary>
public sealed partial class ShellDriver
{
    /// <summary>
    /// Where the keyboard focus is, against R1, for the active tab's graph (<see cref="GraphControl"/>):
    /// <see cref="GraphFocus.Row"/>, the graph's <see cref="CommitGraphControl.ActiveRowCursor"/>
    /// while <see cref="CommitGraphControl.ExposesRow"/>, a selected row or the entry row (a check that
    /// must tell them apart reads <see cref="CommitGraphControl.ExposedRowIsSelected"/> beside it);
    /// <see cref="GraphFocus.Graph"/>, the graph itself while the graph has no row (D481);
    /// <see cref="GraphFocus.WrongShape"/>, the graph or one of its cursors in any other way;
    /// <see cref="GraphFocus.Elsewhere"/> otherwise.
    /// </summary>
    public GraphFocus GraphFocusNow() => GraphFocusOf(GraphControl());

    /// <summary>
    /// <see cref="GraphFocusNow"/> for a graph without a driver (the Host tests), from the graph's own
    /// window; <see cref="GraphFocusNow"/> is <c>GraphFocusOf(GraphControl())</c>.
    /// </summary>
    public static GraphFocus GraphFocusOf(CommitGraphControl graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        return FocusedIn(graph) switch
        {
            CommitGraphControl focused when ReferenceEquals(focused, graph) => graph.ExposesRow ? GraphFocus.WrongShape : GraphFocus.Graph,
            GraphRowCursor cursor when ReferenceEquals(cursor.Graph, graph) =>
                graph.ExposesRow && ReferenceEquals(cursor, graph.ActiveRowCursor) ? GraphFocus.Row : GraphFocus.WrongShape,
            _ => GraphFocus.Elsewhere,
        };
    }

    /// <summary>"The focus is in the graph", in D474's shape: <see cref="GraphFocusNow"/> is <see cref="GraphFocus.Graph"/> or <see cref="GraphFocus.Row"/>.</summary>
    public bool GraphHoldsFocus() => GraphFocusNow() is GraphFocus.Graph or GraphFocus.Row;

    /// <summary>
    /// Waits until <see cref="GraphHoldsFocus"/>, the dispatcher settled at each look, at most
    /// <paramref name="timeout"/> (<see cref="DefaultWaitTimeout"/> when null); the failure says
    /// <see cref="DescribeGraphFocus()"/>.
    /// </summary>
    /// <exception cref="TimeoutException">The focus was still not in the graph in D474's shape when the time was up.</exception>
    public async Task WaitForGraphFocusAsync(string what, TimeSpan? timeout = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(what);
        try
        {
            await WaitForAsync(GraphHoldsFocus, what, timeout);
        }
        catch (TimeoutException timedOut)
        {
            throw new TimeoutException($"{timedOut.Message} {DescribeGraphFocus()}", timedOut);
        }
    }

    /// <summary>
    /// The focus as <see cref="GraphFocusNow"/> reads it, with the exposed row, whether it is selected
    /// (<see cref="CommitGraphControl.ExposedRowIsSelected"/>) and the focused element, for a failure's
    /// message.
    /// </summary>
    public string DescribeGraphFocus() => DescribeGraphFocus(GraphControl());

    /// <summary><see cref="DescribeGraphFocus()"/> for a graph without a driver, from the graph's own window.</summary>
    public static string DescribeGraphFocus(CommitGraphControl graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var shape = GraphFocusOf(graph);
        var row = !graph.ExposesRow ? "no row exposed"
            : $"a row exposed ({ExposedRowWords(graph)}), {(graph.ExposedRowIsSelected ? "selected" : "not selected")}";
        var cursor = graph.RowCursors.Count > 0 ? $"the active cursor is cursor {IndexOf(graph.RowCursors, graph.ActiveRowCursor) + 1} of {graph.RowCursors.Count}" : "no cursors";
        return string.Create(
            CultureInfo.InvariantCulture,
            $"The focus in the graph's terms: {shape}; {row}; {cursor}; the focused element: {DescribeElement(graph, FocusedIn(graph))}.");
    }

    /// <summary>Records the window's focus events as a client is told of them (<see cref="FocusEventRecorder.Of"/>).</summary>
    public FocusEventRecorder RecordFocusEvents() => FocusEventRecorder.Of(Window);

    /// <summary>Puts a recorder in as the window's backend (<see cref="RecordingSpeech.On"/>), in place of the one it had.</summary>
    public RecordingSpeech RecordSpeech() => RecordingSpeech.On(Window);

    /// <summary>The focused element of <paramref name="graph"/>'s window; null when the graph is in no window or nothing has the focus.</summary>
    private static IInputElement? FocusedIn(CommitGraphControl graph) =>
        TopLevel.GetTopLevel(graph)?.FocusManager?.GetFocusedElement();

    /// <summary>
    /// Which row the graph exposes, worked out from its public members as the graph's own focus row
    /// is (<c>CommitGraphControl.FocusRow</c>, <c>ExposedRow()</c>, read): the working-changes row
    /// while it is shown and selected; while several rows are selected, the focus commit's row; else
    /// the selected row; else, while the exposed row is not selected (the entry row, D481, which the
    /// rows package exposes), display row 0, the working-changes row while it is shown and commit
    /// row 0 otherwise. Reads only, so that a message built before it is needed changes nothing.
    /// </summary>
    private static string ExposedRowWords(CommitGraphControl graph)
    {
        var data = graph.Data;
        var selection = graph.Selection;
        if (graph.ShowsWorkingRow && graph.IsWorkingRowSelected)
        {
            return "the working-changes row";
        }

        if (selection.IsMultiple && selection.Focus is { } focus)
        {
            var focusRow = data?.IndexOf(focus) ?? -1;
            if (data is not null && focusRow >= 0)
            {
                return string.Create(CultureInfo.InvariantCulture, $"commit row {focusRow}, {Short(data.CommitAt(focusRow).Sha)}, the focus row of {selection.Count} selected rows");
            }
        }
        else if (data is not null && graph.SelectedIndex is var index && index >= 0 && index < data.Count)
        {
            return string.Create(CultureInfo.InvariantCulture, $"commit row {index}, {Short(data.CommitAt(index).Sha)}");
        }

        if (!graph.ExposedRowIsSelected)
        {
            return graph.ShowsWorkingRow ? "the entry row, the working-changes row"
                : data is { Count: > 0 } ? $"the entry row, commit row 0, {Short(data.CommitAt(0).Sha)}"
                : "the entry row";
        }

        return string.Create(CultureInfo.InvariantCulture, $"a row the helper cannot name: selected index {graph.SelectedIndex}, {selection.Count} in the selection, its focus {selection.Focus ?? "none"}");
    }

    private static string Short(string sha) => sha[..Math.Min(7, sha.Length)];

    private static string DescribeElement(CommitGraphControl graph, IInputElement? focused) => focused switch
    {
        null => "nothing",
        CommitGraphControl other when ReferenceEquals(other, graph) => "the graph itself (GraphRows)",
        GraphRowCursor cursor when ReferenceEquals(cursor.Graph, graph) =>
            string.Create(CultureInfo.InvariantCulture, $"the graph's cursor {IndexOf(graph.RowCursors, cursor) + 1}{(ReferenceEquals(cursor, graph.ActiveRowCursor) ? " (the active one)" : " (not the active one)")}"),
        Control control => $"{control.GetType().Name} {AutomationProperties.GetAutomationId(control) ?? control.Name ?? "(no id)"} \"{AutomationProperties.GetName(control)}\"",
        _ => focused.GetType().Name,
    };

    private static int IndexOf(IReadOnlyList<GraphRowCursor> cursors, GraphRowCursor cursor)
    {
        for (var i = 0; i < cursors.Count; i++)
        {
            if (ReferenceEquals(cursors[i], cursor))
            {
                return i;
            }
        }

        return -1;
    }
}
