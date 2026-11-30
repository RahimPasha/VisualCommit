using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Input;
using VisualCommit.App.Accessibility;

namespace VisualCommit.App.Controls;

/// <summary>
/// Where the keyboard focus rests on the graph's exposed row (D474 (1); docs/phase-8a-design.md
/// 15.1.1, 15.2.1). The graph keeps two and moves the focus between them as a list box moves it from
/// item to item. Focusable, not hit-test visible, no tab stop unless the graph makes it the active one
/// (R6); draws nothing, handles no key (keys bubble to the graph); its focus frame is the graph's. It
/// carries no automation id or name of its own: the id <c>GraphSelectedRow</c> is its peer's alone.
/// </summary>
/// <remarks>
/// The graph alone keys a cursor to a row (<see cref="Key"/>, <see cref="Generation"/>,
/// <see cref="Words"/>, <see cref="Hint"/>): each time the cursor takes the focus, when the row changes
/// while the focus is elsewhere, and to no row while the graph itself holds the focus with none
/// (CommitGraphControl.RowFocus.cs). No style, control theme or focus
/// adorner names the type, so that the frame Avalonia draws for it is the theme's default adorner,
/// round the graph (<see cref="GetTemplateFocusTarget"/>).
/// </remarks>
public sealed class GraphRowCursor : Control
{
    internal GraphRowCursor(CommitGraphControl graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        Graph = graph;
        Focusable = true;

        // Clicks, hover, the tooltip, drags and drops stay the graph's: hit tests skip the cursor.
        IsHitTestVisible = false;

        // The graph makes the active one its tab stop (R6, ListBox's arrangement).
        KeyboardNavigation.SetIsTabStop(this, false);
    }

    /// <summary>The graph the cursor belongs to: read by <c>FocusReturn</c> (R7) and the tests' helpers.</summary>
    public CommitGraphControl Graph { get; }

    /// <summary>The row the cursor stands for, with whether it was selected (D481), as the graph last keyed it.</summary>
    internal CommitGraphControl.ExposedRowKey Key { get; set; }

    /// <summary>The graph's data context generation the cursor was keyed in (R4, D478).</summary>
    internal int Generation { get; set; }

    /// <summary>The row's words when the cursor was keyed to it: null when the graph had no row.</summary>
    internal string? Words { get; set; }

    /// <summary>The row's hint when the cursor was keyed to it, or at its last help text change: what the next comparison starts from.</summary>
    internal string Hint { get; set; } = string.Empty;

    /// <summary><c>Control.OnGotFocus</c> adorns this target: the frame is drawn round the graph, as when the graph had the focus itself.</summary>
    protected override Control? GetTemplateFocusTarget() => Graph;

    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        // The frame, for Tab and Directional.
        base.OnGotFocus(e);

        // Keyed before KeyboardDevice raises FocusedElement, which the window's peer turns into the focus event.
        if (ReferenceEquals(e.Source, this))
        {
            Graph.OnCursorFocused(this);
        }
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new GraphRowCursorAutomationPeer(this);
}

/// <summary>
/// The row cursor's peer (docs/phase-8a-design.md 15.1.1, 15.2.6): a list item named and hinted by
/// <see cref="GraphRowSpeech"/>, at the drawn row's bounds, whose keyboard focus is the cursor's own.
/// The active cursor's peer reads the exposed row fresh; the other's answers as it was keyed, with no
/// hint, no bounds and not selected, and acts on nothing (a stale element a client kept).
/// </summary>
internal sealed class GraphRowCursorAutomationPeer : ControlAutomationPeer, ISelectionItemProvider
{
    public GraphRowCursorAutomationPeer(GraphRowCursor owner)
        : base(owner)
    {
    }

    private GraphRowCursor Cursor => (GraphRowCursor)Owner;

    private CommitGraphControl Graph => Cursor.Graph;

    /// <summary>The cursor is the graph's active one.</summary>
    private bool IsActive => ReferenceEquals(Cursor, Graph.ActiveRowCursor);

    /// <summary>
    /// The cursor is the one a client finds under the graph: the active one while a row is exposed. A
    /// peer not shown is a stale element a client kept, which acts on nothing: its Select,
    /// AddToSelection, RemoveFromSelection, BringIntoView and ShowContextMenu change nothing (the
    /// lead's ruling at the rows package's final check, 2026-11-30).
    /// </summary>
    private bool IsShown => IsActive && Graph.ExposesRow;

    /// <summary>Selected while it is shown and the exposed row is selected; false for the entry row (D481) and for the other cursor (D480).</summary>
    public bool IsSelected => IsShown && Graph.ExposedRowIsSelected;

    public ISelectionProvider SelectionContainer => (ISelectionProvider)CreatePeerForElement(Graph);

    /// <summary>Selects the exposed row alone, as a click on it does; for the entry row, as the first Down does; nothing on a cursor not shown.</summary>
    public void Select()
    {
        if (IsShown)
        {
            Graph.SelectExposedRowAlone();
        }
    }

    /// <summary>
    /// A row added to an empty selection is that row selected alone: on the cursor shown while it
    /// stands for the entry row, as <see cref="Select"/>; nothing otherwise (a selected row is selected
    /// already, another row joins by its own gestures, and a cursor not shown acts on nothing).
    /// </summary>
    public void AddToSelection()
    {
        if (IsShown && !Graph.ExposedRowIsSelected)
        {
            Graph.SelectExposedRowAlone();
        }
    }

    /// <summary>Nothing, on the cursor shown and on a cursor not shown alike.</summary>
    public void RemoveFromSelection()
    {
        // The exposed row leaves the selection only when another is selected.
    }

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.ListItem;

    /// <summary>The peer's alone: no control carries it, so that the attached id through the visual ancestors still reads GraphRows.</summary>
    protected override string GetAutomationIdCore() => CommitGraphControl.SelectedRowAutomationId;

    protected override string GetClassNameCore() => CommitGraphControl.SelectedRowClassName;

    /// <summary>The active cursor's words read fresh (the entry row's while nothing is selected, none with no row); the other's as it was keyed.</summary>
    protected override string? GetNameCore() => IsActive ? Graph.ExposedRowName() : Cursor.Words;

    /// <summary>The hint of the row shown, never the base's fallback to the graph's tooltip; empty for the other cursor.</summary>
    protected override string GetHelpTextCore() => IsShown ? Graph.ExposedRowHint() : string.Empty;

    /// <summary>Off where the window has the announcement backend, Polite otherwise (15.1.5).</summary>
    protected override AutomationLiveSetting GetLiveSettingCore() => Speech.LiveSettingFor(Graph);

    protected override AutomationPeer? GetLabeledByCore() => null;

    protected override string? GetAcceleratorKeyCore() => null;

    protected override string? GetAccessKeyCore() => null;

    protected override string? GetItemStatusCore() => null;

    protected override IReadOnlyList<AutomationPeer>? GetChildrenCore() => null;

    /// <summary>
    /// Always the graph's peer: <see cref="ControlAutomationPeer"/>'s own parent is cached only when the
    /// graph's children are read, so a cursor focused before that would be its own root.
    /// </summary>
    protected override AutomationPeer GetParentCore() => CreatePeerForElement(Graph);

    /// <summary>The row shown, as drawn, clipped to the graph, in the root's coordinates; empty for the other cursor and with no row.</summary>
    protected override Rect GetBoundingRectangleCore()
    {
        if (!IsShown)
        {
            return default;
        }

        var bounds = Graph.ExposedRowBoundsInControl();
        if (bounds == default || TopLevel.GetTopLevel(Graph) is not { } root || Graph.TransformToVisual(root) is not { } transform)
        {
            return default;
        }

        return bounds.TransformToAABB(transform);
    }

    protected override bool IsOffscreenCore() => base.IsOffscreenCore() || GetBoundingRectangleCore() == default;

    /// <summary>Scrolls the exposed row into view, as the keys do; nothing on a cursor not shown.</summary>
    protected override void BringIntoViewCore()
    {
        if (IsShown)
        {
            Graph.BringExposedRowIntoView();
        }
    }

    /// <summary>
    /// The graph's keyboard menu: the request raised on the cursor bubbles to the graph's keyboard
    /// branch, which reads the focus row as Shift+F10 does (with nothing selected, the empty area's menu).
    /// On a cursor not shown no request is raised, and the answer is false.
    /// </summary>
    protected override bool ShowContextMenuCore()
    {
        if (!IsShown)
        {
            return false;
        }

        var request = new ContextRequestedEventArgs();
        Cursor.RaiseEvent(request);
        return request.Handled;
    }
}
