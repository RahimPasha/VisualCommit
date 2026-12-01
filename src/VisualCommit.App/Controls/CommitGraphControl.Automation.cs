using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using VisualCommit.App.ViewModels.Graph;
using VisualCommit.App.ViewModels.Hosting;

namespace VisualCommit.App.Controls;

/// <summary>
/// The graph in UI Automation (D474 (1), which replaces D435's live region as the route; D49): a list
/// whose one child is the active row cursor's list item (<see cref="GraphRowCursor"/>,
/// CommitGraphControl.RowFocus.cs) while the graph has a row: the working-changes row while it is
/// selected, else the selected commit (the focus row while several are selected), else, with nothing
/// selected, the entry row, the row the first Down selects, not selected (D481). There is no peer per
/// row, and with no automation client there is no peer at all: the control only asks whether its peer
/// exists.
/// </summary>
/// <remarks>
/// <para>
/// A move of the row with the focus in the graph is a move of the keyboard focus from one cursor to
/// the other, which the window's peer tells a client as a focus event; no name change goes with it.
/// The graph's peer renews its children before each such focus event and raises its selection's change
/// when what it selects changed. A move with the focus elsewhere is announced (R8,
/// CommitGraphControl.RowFocus.cs); a new hint for the same row (a search's mark, a count) raises the
/// row's help text change.
/// </para>
/// <para>
/// None of this takes part in drawing or layout: the peers read the control's state when asked.
/// </para>
/// </remarks>
public sealed partial class CommitGraphControl
{
    /// <summary>The automation id of the graph's one exposed row.</summary>
    public const string SelectedRowAutomationId = "GraphSelectedRow";

    /// <summary>The class name UI Automation gives the exposed row.</summary>
    public const string SelectedRowClassName = "CommitGraphRow";

    protected override AutomationPeer OnCreateAutomationPeer() => new CommitGraphAutomationPeer(this);

    /// <summary>
    /// The graph itself took the focus (not a cursor: <c>GotFocus</c> bubbles from them too): the row
    /// update hands it to the row once a row is exposed (R1, R3).
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (ReferenceEquals(e.Source, this))
        {
            ScheduleRowUpdate();
        }
    }

    /// <summary>Whether a change of <paramref name="property"/> may change the exposed row, its words or its hint.</summary>
    private static bool AffectsExposedRow(AvaloniaProperty property) =>
        property == SelectedIndexProperty
        || property == SelectionProperty
        || property == IsWorkingRowSelectedProperty
        || property == ShowsWorkingRowProperty
        || property == DataProperty
        || property == WorkingRowTextProperty
        || property == DatesProperty
        || property == SearchProperty
        || property == PullRequestsProperty;

    /// <summary>
    /// The exposed row now: which it is, and its commit row (-1 for the working-changes row and for
    /// none). The working-changes row while it is shown and selected; else the focus row; else, while
    /// the graph has a row and nothing is selected (the key handler's own test, D481), the entry row,
    /// not selected: the working-changes row while it is shown, else commit row 0.
    /// </summary>
    internal (ExposedRowKey Key, int Index) ExposedRow()
    {
        if (ShowsWorkingRow && IsWorkingRowSelected)
        {
            return (ExposedRowKey.WorkingRow(selected: true), -1);
        }

        var data = Data;
        var index = FocusRow;
        if (index >= 0 && data is not null)
        {
            return (new ExposedRowKey(false, data.CommitAt(index).Sha, IsSelected: true), index);
        }

        if (ShowsWorkingRow)
        {
            return (ExposedRowKey.WorkingRow(selected: false), -1);
        }

        return data is { Count: > 0 } ? (new ExposedRowKey(false, data.CommitAt(0).Sha, IsSelected: false), 0) : (ExposedRowKey.None, -1);
    }

    /// <summary>The exposed row's name (the entry row's while nothing is selected), or null for none.</summary>
    internal string? ExposedRowName()
    {
        var (key, index) = ExposedRow();
        if (key.IsWorkingRow)
        {
            return GraphRowSpeech.WorkingRowName(WorkingRowText ?? DefaultWorkingRowText);
        }

        if (index < 0 || Data is not { } data)
        {
            return null;
        }

        var dates = Dates ?? FallbackDates.Value;
        return GraphRowSpeech.Name(data.CommitAt(index), data.LabelsAt(index), dates.Format, RequestWordsOf);
    }

    /// <summary>
    /// The exposed row's hint: empty for the working-changes row and for none; for the entry row its
    /// hint as it is without a selection, the count given as 1 whatever the selection holds (D481).
    /// </summary>
    internal string ExposedRowHint()
    {
        var (key, index) = ExposedRow();
        if (index < 0 || Data is not { } data)
        {
            return string.Empty;
        }

        var selection = CurrentSelection;
        var count = key.IsSelected && selection.IsMultiple ? selection.Count : 1;
        var matches = SearchStateOf(data, index, ActiveSearch) == GraphSearchRowState.Marked;
        return GraphRowSpeech.Hint(data.CommitAt(index), count, matches);
    }

    /// <summary>Where the exposed row is drawn, in the control's coordinates, clipped to the control; empty when none is in view.</summary>
    internal Rect ExposedRowBoundsInControl()
    {
        var (key, index) = ExposedRow();
        var row = key.IsWorkingRow ? WorkingRowBounds
            : index >= 0 ? RowBounds(index)
            : default;
        var clipped = row.Intersect(new Rect(Bounds.Size));
        return clipped.Width > 0 && clipped.Height > 0 ? clipped : default;
    }

    /// <summary>Scrolls the exposed row into view, as the keys do for the row they select.</summary>
    internal void BringExposedRowIntoView()
    {
        var (key, index) = ExposedRow();
        if (key.IsWorkingRow)
        {
            ScrollDisplayRowIntoView(0);
        }
        else if (index >= 0)
        {
            ScrollIntoView(index);
        }
    }

    /// <summary>Selects the exposed row alone, as a click on it does; the entry row as the first Down selects it.</summary>
    internal void SelectExposedRowAlone()
    {
        var (key, index) = ExposedRow();
        if (key.IsWorkingRow)
        {
            SelectDisplayRow(0);
        }
        else if (index >= 0)
        {
            SelectDisplayRow(index + RowOffset);
        }
    }

    /// <summary>
    /// A label's open request in words, as its tooltip line names it (<see cref="LabelTipLine"/>):
    /// <c>pull request #12: Add the login form</c>; null for a label without one.
    /// </summary>
    private string? RequestWordsOf(RefLabel label)
    {
        if (PullRequestOf(label) is not { } pull)
        {
            return null;
        }

        var provider = pull.BaseRepository.Provider;
        return GraphRowSpeech.Request(pull.IsDraft, HostingTexts.Request(provider), HostingTexts.Number(provider, pull.Number), pull.Title);
    }

    /// <summary>
    /// Which row is exposed: the working-changes row, a commit by its SHA, or none; and whether it is
    /// selected, false for the entry row (D481), so that a selection made from the entry row, which
    /// selects that same row, and a selection that goes away are each a change of the key.
    /// </summary>
    internal readonly record struct ExposedRowKey(bool IsWorkingRow, string? Sha, bool IsSelected)
    {
        public static ExposedRowKey None => default;

        public bool Exists => IsWorkingRow || Sha is not null;

        public static ExposedRowKey WorkingRow(bool selected) => new(true, null, selected);
    }

    /// <summary>What the graph's peer selects: the active cursor while the exposed row is selected, with that row and the generation.</summary>
    private readonly record struct SelectedRow(GraphRowCursor Cursor, ExposedRowKey Key, int Generation);

    /// <summary>What the graph's peer selects now (R5): null while no row is selected.</summary>
    private SelectedRow? SelectedRowNow()
    {
        var key = ExposedRow().Key;
        return key.IsSelected ? new SelectedRow(ActiveRowCursor, key, _generation) : null;
    }

    /// <summary>
    /// The graph's peer: a list that may select several rows and needs none, whose one child is the
    /// active row cursor's peer while the graph has a row, and whose selection is that peer while the
    /// exposed row is selected (R5, D481). It takes the state as it is when it is made, so that only a
    /// later change is news.
    /// </summary>
    private sealed class CommitGraphAutomationPeer : ControlAutomationPeer, ISelectionProvider
    {
        /// <summary>The pair (a row exposed, the active cursor) the children were last listed or renewed for.</summary>
        private (bool Exposed, GraphRowCursor Active) _childrenFor;

        /// <summary>What <see cref="GetSelection"/> stood for at the last update, or when the peer was made.</summary>
        private SelectedRow? _selected;

        public CommitGraphAutomationPeer(CommitGraphControl owner)
            : base(owner)
        {
            _childrenFor = (owner.ExposesRow, owner.ActiveRowCursor);
            _selected = owner.SelectedRowNow();
        }

        public bool CanSelectMultiple => true;

        public bool IsSelectionRequired => false;

        private new CommitGraphControl Owner => (CommitGraphControl)base.Owner;

        public IReadOnlyList<AutomationPeer> GetSelection() => Owner.ExposedRowIsSelected ? [CreatePeerForElement(Owner.ActiveRowCursor)] : [];

        /// <summary>
        /// The graph's parent, the route from the graph up to the window mended first, so that the row's
        /// events reach a client after the graph was hidden behind the resolver, the interactive list, a
        /// diff or a page. Avalonia 12.1.3's peer drops its parent when its parent's children are read
        /// again while its control is hidden (<c>ControlAutomationPeer.GetOrCreateChildrenCore</c>,
        /// <c>TrySetParent(null)</c>), and gets it back only when those children are read again; it looks
        /// for its parent itself only once (<c>EnsureConnected</c>). A client that searched the window
        /// while the graph's panel was hidden thus left the panel's peer with no parent once it shows: the
        /// row's route ends there, below the window, and the Windows bridge, which finds a focus event's
        /// fragment root by that route (<c>AutomationNode.GetRoot</c>), sends the row's focus event to no
        /// client (launch 13, 2026-11-30).
        /// </summary>
        protected override AutomationPeer? GetParentCore()
        {
            MendRouteToWindow();
            return base.GetParentCore();
        }

        /// <summary>
        /// The graph, and each control above it whose peer a client made, gets back a parent its peer
        /// has dropped: the peer of the control above it reads its children again, which gives every
        /// child it lists its parent. A control without a peer is passed over (this makes none; a peer's
        /// first look for its parent, Avalonia's own, may), and a route that is whole is only read.
        /// </summary>
        private void MendRouteToWindow()
        {
            AutomationPeer? below = this;
            for (var visual = Owner.GetVisualParent(); visual is not null; visual = visual.GetVisualParent())
            {
                if (visual is not Control control)
                {
                    continue;
                }

                var above = FromElement(control);
                if (below is not null && above is not null && ParentOf(below) is null)
                {
                    _ = above.GetChildren();
                }

                below = above;
            }
        }

        /// <summary>A peer's parent as it stands: the graph's own by the base's rule (this peer's <see cref="GetParentCore"/> mends first).</summary>
        private AutomationPeer? ParentOf(AutomationPeer peer) => ReferenceEquals(peer, this) ? base.GetParentCore() : peer.GetParent();

        /// <summary>
        /// Renews the children when the pair (a row exposed, the active cursor) differs from the one they
        /// were last listed or renewed for: once per change, before the focus event that goes with it.
        /// </summary>
        public void RenewChildren(bool exposed, GraphRowCursor active)
        {
            if (_childrenFor != (exposed, active))
            {
                _childrenFor = (exposed, active);
                InvalidateChildren();
            }
        }

        /// <summary>Raises the selection's change once in an update in which what it selects changed: its peer, or the selected row it stands for.</summary>
        public void RaiseSelectionIfChanged()
        {
            var now = Owner.SelectedRowNow();
            if (now != _selected)
            {
                _selected = now;
                RaisePropertyChangedEvent(SelectionPatternIdentifiers.SelectionProperty, null, null);
            }
        }

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.List;

        protected override bool IsContentElementCore() => true;

        protected override bool IsControlElementCore() => true;

        /// <summary>Overridden without the base, whose walk of the visual children would list both cursors.</summary>
        protected override IReadOnlyList<AutomationPeer>? GetChildrenCore()
        {
            var owner = Owner;
            var exposed = owner.ExposesRow;
            _childrenFor = (exposed, owner.ActiveRowCursor);
            return exposed ? [CreatePeerForElement(owner.ActiveRowCursor)] : null;
        }
    }
}
