namespace VisualCommit.App.Controls;

/// <summary>
/// The row's keyboard focus (D474 (1); docs/phase-8a-design.md 15.1.2): while the graph has a row,
/// the keyboard focus in the graph rests on one of two <see cref="GraphRowCursor"/> children, the
/// active one, keyed to the exposed row; the graph itself holds it only while it has no row.
/// </summary>
/// <remarks>
/// The contract commit gives the five members the app's other callers and the tests' helpers read,
/// with today's meaning: the graph itself holds the focus, every exposed row is selected, and the two
/// cursors are made but are no children yet, so nothing of the app changes. The rows package gives
/// the rest (15.2): the cursors as children, the redirect (<c>OnGettingFocus</c>), another tab
/// (<c>OnDataContextChanged</c>), the entry row and the row update.
/// </remarks>
public sealed partial class CommitGraphControl
{
    /// <summary>The two cursors, in a fixed order; made at their first read (the rows package makes them in the constructor).</summary>
    private GraphRowCursor[]? _rowCursors;

    /// <summary>The keyboard focus is on the graph or one of its cursors (<c>IsKeyboardFocusWithin</c>).</summary>
    public bool HoldsFocus => IsKeyboardFocusWithin;

    /// <summary>
    /// A row is exposed: the working-changes row while it is selected, else the focus row (and, once
    /// the rows package has built D481's entry row, while nothing is selected, the row the first Down
    /// selects). False while no row is exposed.
    /// </summary>
    public bool ExposesRow => ExposedRow().Key.Exists;

    /// <summary>The exposed row is selected: today every exposed row is (the entry row, D481, is the rows package's).</summary>
    public bool ExposedRowIsSelected => ExposesRow;

    /// <summary>The cursor that has, or last had, the focus: the graph's one child in UI Automation while a row is exposed (the rows package's). Today the first.</summary>
    public GraphRowCursor ActiveRowCursor => Cursors[0];

    /// <summary>The two cursors, in a fixed order.</summary>
    public IReadOnlyList<GraphRowCursor> RowCursors => Cursors;

    private GraphRowCursor[] Cursors => _rowCursors ??= [new GraphRowCursor(this), new GraphRowCursor(this)];
}
