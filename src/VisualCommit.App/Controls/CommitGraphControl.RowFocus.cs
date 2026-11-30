using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Views;

namespace VisualCommit.App.Controls;

/// <summary>
/// The row's keyboard focus (D474 (1), D478, D479, D480, D481; docs/phase-8a-design.md 15.1.2 and
/// 15.2): while the graph has a row, the keyboard focus in the graph rests on one of two
/// <see cref="GraphRowCursor"/> children, the active one, keyed to the exposed row (the selected row,
/// or with nothing selected the entry row, not selected); each change of that row made while the
/// focus is in the graph moves the focus to the other cursor, keyed to the new row first, as a list
/// box moves the focus from item to item. The graph itself holds the focus only while it has no row.
/// </summary>
/// <remarks>
/// <para>
/// The rules (15.1.2): a focus given to the graph while it has a row is redirected to the active
/// cursor (R2, <see cref="OnGettingFocus"/>); one row update per dispatcher turn, at
/// <see cref="DispatcherPriority.Default"/>, whether or not an automation client exists, moves the focus
/// or re-keys the active cursor (R1, R3, <see cref="RunRowUpdate"/>); a new data context, another tab,
/// adds to a generation, so that the focus moves also when the new tab's row has the same key (R4); the
/// graph's peer lists the active cursor's peer alone (R5); the graph is a Tab group of one stop, the
/// active cursor while a row is exposed (R6); a selected row that changes with the focus elsewhere is
/// announced through <see cref="Speech"/>, or without its backend raised as the active cursor's name
/// change, a polite live region (R8).
/// </para>
/// <para>
/// A focus asked for here is never taken as "the focus did not move" by the answer of
/// <c>Focus()</c>: after a redirect or a cancel it answers false (R2).
/// </para>
/// </remarks>
public sealed partial class CommitGraphControl
{
    /// <summary>The pseudo-class of an element that shows the keyboard's frame.</summary>
    private const string FocusVisibleClass = ":focus-visible";

    /// <summary>The two cursors, in a fixed order, made in the constructor.</summary>
    private GraphRowCursor[] _rowCursors = [];

    /// <summary>The cursor that has, or last had, the focus.</summary>
    private GraphRowCursor? _activeRowCursor;

    /// <summary>A row update is posted for this dispatcher turn and has not run yet.</summary>
    private bool _rowUpdatePosted;

    /// <summary>A row update is running: a cursor that its move focuses needs no update of its own.</summary>
    private bool _rowUpdateRunning;

    /// <summary>Counts the changes of the data context (R4, D478): a cursor keyed in another generation stands for another tab's row.</summary>
    private int _generation;

    /// <summary>The graph's own press is giving itself the focus (<see cref="FocusForPress"/>): not the pointer focus of a press's tunnel (case A3).</summary>
    private bool _focusingForPress;

    /// <summary>The keyboard focus is on the graph or one of its cursors (<c>IsKeyboardFocusWithin</c>).</summary>
    public bool HoldsFocus => IsKeyboardFocusWithin;

    /// <summary>
    /// A row is exposed: the working-changes row while it is selected, else the focus row, else, while
    /// nothing is selected, the entry row, the row the first Down selects (D481). False only while the
    /// graph has no row.
    /// </summary>
    public bool ExposesRow => ExposedRow().Key.Exists;

    /// <summary>The exposed row is selected: false for the entry row and while no row is exposed (D481).</summary>
    public bool ExposedRowIsSelected => ExposedRow().Key.IsSelected;

    /// <summary>The cursor that has, or last had, the focus: the graph's one child in UI Automation while a row is exposed.</summary>
    public GraphRowCursor ActiveRowCursor => _activeRowCursor ?? throw new InvalidOperationException("The graph's row cursors are not made yet.");

    /// <summary>The two cursors, in a fixed order.</summary>
    public IReadOnlyList<GraphRowCursor> RowCursors => _rowCursors;

    /// <summary>The graph's peer, when an automation client made it.</summary>
    private CommitGraphAutomationPeer? GraphPeer => ControlAutomationPeer.FromElement(this) as CommitGraphAutomationPeer;

    /// <summary>
    /// Makes the two cursors and adds them as visual and logical children (a logical child is styled
    /// and loaded; no style names the type), and makes the graph a Tab group of one stop, as a list
    /// box is (R6). Called once, by the constructor.
    /// </summary>
    private void AddRowCursors()
    {
        _rowCursors = [new GraphRowCursor(this), new GraphRowCursor(this)];
        _activeRowCursor = _rowCursors[0];
        foreach (var cursor in _rowCursors)
        {
            VisualChildren.Add(cursor);
            LogicalChildren.Add(cursor);
        }

        KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Once);
    }

    /// <summary>The cursors lie over the graph's whole rectangle; they draw nothing and take no size.</summary>
    private void ArrangeRowCursors(Size finalSize)
    {
        var whole = new Rect(finalSize);
        foreach (var cursor in _rowCursors)
        {
            cursor.Arrange(whole);
        }
    }

    /// <summary>
    /// Where a focus given to the graph or to one of its cursors lands (R2, 15.2.2's cases). A class
    /// handler of a bubbling event: it also runs for a <c>GettingFocus</c> raised on a cursor. It
    /// redirects or cancels alone, never calls <c>Focus()</c>, which inside the change would be
    /// overridden by the outer one; and it cancels where the redirect's target has the focus already,
    /// which a redirect to it would turn into a lost and a got focus on one element.
    /// </summary>
    protected override void OnGettingFocus(FocusChangingEventArgs e)
    {
        base.OnGettingFocus(e);
        var inside = ReferenceEquals(e.OldFocusedElement, this) || IsMine(e.OldFocusedElement);
        if (ReferenceEquals(e.NewFocusedElement, this))
        {
            if (e.NavigationMethod == NavigationMethod.Pointer && !inside && !_focusingForPress)
            {
                // A3: the pointer focus of a press's tunnel, before the press has selected; the press
                // gives the focus itself once it has (D479).
                e.TryCancel();
            }
            else if (ExposesRow)
            {
                // A2 (the active cursor has it already), A4 (onto the row, the entry row with nothing selected).
                RedirectOrCancel(e, ActiveRowCursor);
            }

            // A1: no row, the list itself.
        }
        else if (IsMine(e.NewFocusedElement) && !ExposesRow)
        {
            // B1: a cursor asked for with nothing to stand for: the list, empty.
            RedirectOrCancel(e, this);
        }

        // B2: a cursor asked for while a row is exposed takes it; OnCursorFocused keys it.
    }

    /// <summary>
    /// A cursor took the focus (its <c>GotFocus</c>, before <c>KeyboardDevice</c> raises the change a
    /// client is told of): keyed to the exposed row, it becomes the active one and the tab stop, and
    /// the graph's peer renews its children before the focus event goes out (15.2.3).
    /// </summary>
    /// <remarks>
    /// The cursor is keyed afresh at every focus, not only when its key or generation differs (15.2.3
    /// step 1's words): a cursor that takes the focus back onto the row it was last keyed to keeps the
    /// words and the hint it had then, and the update's step 4 would compare the row's hint now with
    /// that old one and raise a help text change right after the focus event, which gave the hint
    /// already (a move raises none, 15.2.6). A cursor taken from outside an update (a client's
    /// <c>SetFocus</c> on a peer it kept, B2) that becomes the active one posts the update, which
    /// raises the graph's Selection change, now that cursor's peer, after the focus event.
    /// </remarks>
    internal void OnCursorFocused(GraphRowCursor cursor)
    {
        var key = ExposedRow().Key;
        Rekey(cursor, key);
        var becameActive = !ReferenceEquals(_activeRowCursor, cursor);
        _activeRowCursor = cursor;
        SetTabStops(key.Exists);
        GraphPeer?.RenewChildren(key.Exists, cursor);
        if (becameActive && !_rowUpdateRunning)
        {
            ScheduleRowUpdate();
        }
    }

    /// <summary>The words of the row the cursor now stands for and its hint, its key and the generation (15.2.1).</summary>
    private void Rekey(GraphRowCursor cursor, ExposedRowKey key)
    {
        cursor.Key = key;
        cursor.Generation = _generation;
        cursor.Words = key.Exists ? ExposedRowName() : null;
        cursor.Hint = key.Exists ? ExposedRowHint() : string.Empty;
    }

    /// <summary>Another tab's view model (R4): a new generation, so that the update moves the focus or re-keys the cursor even for a row of the same key.</summary>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        _generation++;
        ScheduleRowUpdate();
    }

    /// <summary>
    /// Posts one row update for this dispatcher turn (R3), at <see cref="DispatcherPriority.Default"/>,
    /// whether or not an automation client exists: where the focus sits is behaviour. Default is the
    /// lowest priority Avalonia runs without waiting for the platform's pending input, so that each key
    /// that lands on another row is one focus change, before the next key; it runs after the layout,
    /// the render and the views' own placements at <see cref="DispatcherPriority.Loaded"/>.
    /// </summary>
    private void ScheduleRowUpdate()
    {
        if (_rowUpdatePosted)
        {
            return;
        }

        _rowUpdatePosted = true;
        Dispatcher.UIThread.Post(RunRowUpdate, DispatcherPriority.Default);
    }

    /// <summary>
    /// The row update (15.2.4): the tab stops and the graph's children for the row as it is now; with
    /// the focus in the graph, the focus onto the row (the other cursor for another row or another
    /// tab, the graph itself with no row), or the focused cursor re-keyed in place for an entry row
    /// that changed while nothing is selected; with the focus elsewhere, the active cursor re-keyed;
    /// then what the graph's peer raises, and last, for a selected row that changed with the focus
    /// elsewhere, the announcement or the name change (R8).
    /// </summary>
    private void RunRowUpdate()
    {
        _rowUpdatePosted = false;
        _rowUpdateRunning = true;
        try
        {
            UpdateRow();
        }
        finally
        {
            _rowUpdateRunning = false;
        }
    }

    /// <summary><see cref="RunRowUpdate"/>'s steps, while <see cref="_rowUpdateRunning"/> is set.</summary>
    private void UpdateRow()
    {
        var key = ExposedRow().Key;
        var exposed = key.Exists;

        // 1. The tab stops and the children, before any focus move.
        SetTabStops(exposed);
        GraphPeer?.RenewChildren(exposed, ActiveRowCursor);

        // 2. The focus in the graph.
        var focused = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
        (string? Old, string? Words, bool Switched)? elsewhere = null;
        if (HoldsFocus && (ReferenceEquals(focused, this) || IsMine(focused)))
        {
            // The frame follows the move as it was.
            var method = focused is StyledElement { Classes: var classes } && classes.Contains(FocusVisibleClass)
                ? NavigationMethod.Directional
                : NavigationMethod.Unspecified;
            if (focused is GraphRowCursor cursor)
            {
                if (!exposed)
                {
                    // No rows after some: the list (A1).
                    Focus(method);
                }
                else if (cursor.Key == key && cursor.Generation == _generation)
                {
                    // The same row: its words are read fresh.
                }
                else if (cursor.Generation == _generation && IsEntryRow(cursor.Key) && IsEntryRow(key))
                {
                    // The entry row changed while nothing is selected: re-keyed in place, no focus
                    // event, nothing heard; the next Down selects the new entry row and is heard (D481).
                    Rekey(cursor, key);
                }
                else
                {
                    // Another row, a selection made or gone, another tab: one focus event (B2).
                    Other(cursor).Focus(method);
                }
            }
            else if (exposed)
            {
                // Rows after none, or a focus that found the graph before a row came (B2).
                ActiveRowCursor.Focus(method);
            }

            if (!exposed)
            {
                // The graph itself holds the focus with no row (moved onto it above, or focused so
                // before, A1, B1): the active cursor now stands for no row, in this generation, as
                // step 3 keys it with the focus elsewhere. Rows that come once the focus has left are
                // then rows after none: told with no old words (R8, 15.2.6, 15.2.7), and no switch of
                // tabs made meanwhile is taken for theirs. Nothing is raised: the list's focus event
                // has spoken.
                var active = ActiveRowCursor;
                if (active.Key != key || active.Generation != _generation)
                {
                    Rekey(active, key);
                }
            }
        }
        else
        {
            // 3. The focus elsewhere, on nothing or in another window: the active cursor re-keyed.
            var active = ActiveRowCursor;
            if (active.Key != key || active.Generation != _generation)
            {
                var old = active.Words;
                var changed = active.Key != key;
                var switched = active.Generation != _generation;
                Rekey(active, key);
                if (key.IsSelected && changed)
                {
                    elsewhere = (old, active.Words, switched);
                }
            }
        }

        // 4. What the graph's peer and the active cursor's peer raise, after the focus move.
        GraphPeer?.RaiseSelectionIfChanged();
        RaiseHintIfChanged(key);

        if (elsewhere is { } spoken)
        {
            SpeakRowElsewhere(spoken.Old, spoken.Words, spoken.Switched);
        }
    }

    /// <summary>
    /// The same row with a new hint (a search's mark, a count): the active cursor's help text change,
    /// its old value the hint the cursor last had, which the change then renews (15.2.6). A re-key
    /// renews the hint itself and raises nothing.
    /// </summary>
    private void RaiseHintIfChanged(ExposedRowKey key)
    {
        var active = ActiveRowCursor;
        if (!key.Exists || active.Key != key || active.Generation != _generation)
        {
            return;
        }

        var hint = ExposedRowHint();
        if (hint == active.Hint)
        {
            return;
        }

        var old = active.Hint;
        active.Hint = hint;
        ControlAutomationPeer.FromElement(active)?.RaisePropertyChangedEvent(AutomationElementIdentifiers.HelpTextProperty, old, hint);
    }

    /// <summary>
    /// A selected row that came or changed while the focus is outside the graph (R8, 15.2.7). With the
    /// window's announcement backend: announced, but not at a switch of tabs (R4), not while the graph
    /// is hidden behind a page or a diff, whose own list speaks its row, and only while an element of
    /// the window outside the graph has the focus (on nothing, or in a menu opened from the graph,
    /// the next placement in the graph speaks the row by its focus event); no name change, one channel.
    /// Without the backend: the active cursor's name change, a polite live region (D435's rule), when a
    /// client made its peer.
    /// </summary>
    private void SpeakRowElsewhere(string? old, string? words, bool switched)
    {
        if (Speech.IsAnnouncing(this))
        {
            if (!switched && IsEffectivelyVisible && FocusIsInTheWindowOutsideTheGraph() && Speech.IsListening(this) && !string.IsNullOrEmpty(words))
            {
                Speech.Announce(this, new SpeechRequest(words, SpeechActivities.GraphRow, SpeechProcessing.MostRecent));
            }

            return;
        }

        ControlAutomationPeer.FromElement(ActiveRowCursor)?.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, old, words);
    }

    /// <summary>
    /// Whether the window's focused element, read past a menu opened from it as the window's menus give
    /// it back (<c>MenuLayer.FocusOutsideMenus</c>), is an element of the window outside the graph and
    /// its cursors: not nothing, not the window itself.
    /// </summary>
    private bool FocusIsInTheWindowOutsideTheGraph()
    {
        if (TopLevel.GetTopLevel(this) is not { } topLevel)
        {
            return false;
        }

        var focused = topLevel.FocusManager?.GetFocusedElement();
        if (topLevel is MainWindow { MenuLayer: { } menus })
        {
            focused = menus.FocusOutsideMenus(focused);
        }

        return focused is Visual visual
            && !ReferenceEquals(visual, topLevel)
            && !ReferenceEquals(visual, this)
            && !IsMine(visual)
            && WindowOf(visual) is { } window
            && ReferenceEquals(window, topLevel);
    }

    /// <summary>The top-level window <paramref name="visual"/> lies in, a popup's being the window it opened from.</summary>
    private static TopLevel? WindowOf(Visual visual)
    {
        var topLevel = TopLevel.GetTopLevel(visual);
        while (topLevel is PopupRoot { ParentTopLevel: { } parent } && !ReferenceEquals(parent, topLevel))
        {
            topLevel = parent;
        }

        return topLevel;
    }

    /// <summary>
    /// R6, ListBox's arrangement: the graph is a tab stop only while it has no row; while a row is
    /// exposed the active cursor is the only one and the Once group's active element. A Once group that
    /// stayed a tab stop would catch Shift+Tab from its cursor, which the redirect would send back: a
    /// trap. Each value is set only when it differs.
    /// </summary>
    private void SetTabStops(bool exposed)
    {
        var active = ActiveRowCursor;
        SetIsTabStop(this, !exposed);
        SetIsTabStop(active, exposed);
        SetIsTabStop(Other(active), false);
        IInputElement? once = exposed ? active : null;
        if (!ReferenceEquals(KeyboardNavigation.GetTabOnceActiveElement(this), once))
        {
            KeyboardNavigation.SetTabOnceActiveElement(this, once);
        }

        static void SetIsTabStop(InputElement element, bool value)
        {
            if (KeyboardNavigation.GetIsTabStop(element) != value)
            {
                KeyboardNavigation.SetIsTabStop(element, value);
            }
        }
    }

    /// <summary>
    /// The graph's own press gives itself the focus, once it has selected (D479): onto the row the press
    /// exposes (A4), or the graph with no row (A1); a press with the focus in the graph changes nothing
    /// here (A2), and the row update moves the focus if the row changed.
    /// </summary>
    private void FocusForPress()
    {
        _focusingForPress = true;
        try
        {
            Focus(NavigationMethod.Pointer);
        }
        finally
        {
            _focusingForPress = false;
        }
    }

    private static void RedirectOrCancel(FocusChangingEventArgs e, IInputElement to)
    {
        if (ReferenceEquals(to, e.OldFocusedElement))
        {
            e.TryCancel();
        }
        else
        {
            e.TrySetNewFocusedElement(to);
        }
    }

    /// <summary>Whether <paramref name="element"/> is one of this graph's cursors.</summary>
    private bool IsMine(object? element) => element is GraphRowCursor cursor && ReferenceEquals(cursor.Graph, this);

    private GraphRowCursor Other(GraphRowCursor cursor) => ReferenceEquals(cursor, _rowCursors[0]) ? _rowCursors[1] : _rowCursors[0];

    /// <summary>An entry row: a row exposed while nothing is selected (D481).</summary>
    private static bool IsEntryRow(ExposedRowKey key) => key.Exists && !key.IsSelected;
}
