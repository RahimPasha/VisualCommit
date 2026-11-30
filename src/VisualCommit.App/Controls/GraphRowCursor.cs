using Avalonia.Controls;

namespace VisualCommit.App.Controls;

/// <summary>
/// Where the keyboard focus rests on the graph's exposed row (D474 (1); docs/phase-8a-design.md
/// 15.1.1). The graph keeps two and moves the focus between them as a list box moves it from item to
/// item. Focusable, not hit-test visible, no tab stop unless the graph makes it the active one (R6);
/// draws nothing, handles no key (keys bubble to the graph); its focus frame is the graph's. It
/// carries no automation id or name of its own: the id <c>GraphSelectedRow</c> is its peer's alone.
/// </summary>
/// <remarks>
/// The contract commit gives the class, its constructor and <see cref="Graph"/>: the graph makes its
/// two cursors and does not add them as children yet, so nothing of the app changes. The rows
/// package gives the rest (15.2.1): the focus target, the keying at the focus and the peer
/// (<c>GraphRowCursorAutomationPeer</c>).
/// </remarks>
public sealed class GraphRowCursor : Control
{
    internal GraphRowCursor(CommitGraphControl graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        Graph = graph;
    }

    /// <summary>The graph the cursor belongs to: read by <c>FocusReturn</c> (R7) and the tests' helpers.</summary>
    public CommitGraphControl Graph { get; }
}
