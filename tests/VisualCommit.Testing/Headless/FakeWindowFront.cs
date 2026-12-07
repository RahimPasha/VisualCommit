using Avalonia.Threading;
using VisualCommit.App.Views;

namespace VisualCommit.Testing.Headless;

/// <summary>
/// Stands in for a window's reading of its front (D492; docs/phase-8a-design.md 15.14.3): a test
/// sets it as the window's <see cref="MainWindow.StartFront"/> before the first-run screen shows, so
/// that the headless window, which has no Win32 handle, runs the start focus's path of Windows, and
/// moves the window behind or in front by <see cref="InFront"/>. Behind at first. UI thread alone.
/// </summary>
public sealed class FakeWindowFront : IWindowFront
{
    /// <summary>Whether the window is in front: false at first, the window behind another.</summary>
    public bool InFront { get; set; }

    /// <summary>The exception each read throws while it is set; null, the reads answer.</summary>
    public Exception? Failure { get; set; }

    /// <summary>How many times the window has read it, a read that threw among them.</summary>
    public int Reads { get; private set; }

    /// <summary>On the UI thread: the read counted, then <see cref="Failure"/> thrown while it is set, else <see cref="InFront"/>.</summary>
    public bool IsInFront
    {
        get
        {
            Dispatcher.UIThread.VerifyAccess();
            Reads++;
            return Failure is { } failure ? throw failure : InFront;
        }
    }
}
