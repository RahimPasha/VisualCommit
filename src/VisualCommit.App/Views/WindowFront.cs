namespace VisualCommit.App.Views;

/// <summary>Whether a window is in front, as the start focus reads it (D492, S2).</summary>
public interface IWindowFront
{
    /// <summary>
    /// Whether the window is in front now: on Windows, the root of Windows' foreground window is the
    /// window (docs/phase-8a-design.md 15.14.2). Read on the UI thread; a read may throw.
    /// </summary>
    bool IsInFront { get; }
}
