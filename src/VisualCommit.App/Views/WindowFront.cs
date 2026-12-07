using System.Runtime.Versioning;
using Avalonia.Controls;
using VisualCommit.App.Accessibility.Win32;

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

/// <summary>
/// The window's own reading of its front (D492; docs/phase-8a-design.md 15.14.2's "What 'in front'
/// is", 15.14.3): on Windows, for a window whose platform handle is not zero and is described as
/// <c>HWND</c>, <see cref="UiaInterop.IsForegroundRoot"/>, the test by which the speech layer holds what
/// it says for the front; elsewhere (the headless platform, whose handle is the stub's, macOS, Linux)
/// none, and the start focus looks on Avalonia's <c>IsActive</c> alone, as D490 had it.
/// </summary>
internal static class WindowFront
{
    private const string HandleDescriptor = "HWND";

    /// <summary>On Windows, for a non-zero "HWND", its reader; else null (D490's rule).</summary>
    public static IWindowFront? Of(TopLevel window)
    {
        ArgumentNullException.ThrowIfNull(window);

        // The guard is the shape of WindowsSpeech.TryMake's, which the platform analyzer accepts.
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        return window.TryGetPlatformHandle() is { Handle: not 0 } handle
            && string.Equals(handle.HandleDescriptor, HandleDescriptor, StringComparison.Ordinal)
            ? new Win32Front(handle.Handle)
            : null;
    }

    /// <summary>The front of the window whose handle is <paramref name="handle"/>, read anew at each read.</summary>
    [SupportedOSPlatform("windows")]
    private sealed class Win32Front(nint handle) : IWindowFront
    {
        public bool IsInFront => UiaInterop.IsForegroundRoot(handle);
    }
}
