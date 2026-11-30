using Avalonia.Controls;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The Windows backend's maker (D474 (2), D475; docs/phase-8a-design.md 15.1.3, 15.3.4).
/// <see cref="Speech"/> asks it only for a window whose platform handle is non-zero, and keeps its
/// answer: UI Automation notifications from the app's own provider on a hidden child window of the
/// top-level window, under <see cref="RuledSpeechBackend"/>'s rules.
/// </summary>
internal static class WindowsSpeech
{
    /// <summary>Avalonia's descriptor of a Win32 window's handle (<c>PlatformConstants.WindowHandleType</c>).</summary>
    private const string HandleDescriptor = "HWND";

    /// <summary>
    /// A backend for <paramref name="topLevel"/> on Windows 10 1709 and later
    /// (<c>OperatingSystem.IsWindowsVersionAtLeast(10, 0, 16299)</c>) when its platform handle is a
    /// non-zero "HWND"; null otherwise. It makes no window and calls no UI Automation function: the
    /// raiser makes its window at its first raise. Never throws: a failure is logged, with its
    /// exception, and gives no backend.
    /// </summary>
    internal static ISpeechBackend? TryMake(TopLevel topLevel, IAppLog log)
    {
        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 16299)
                || topLevel.TryGetPlatformHandle() is not { Handle: not 0 } handle
                || !string.Equals(handle.HandleDescriptor, HandleDescriptor, StringComparison.Ordinal))
            {
                return null;
            }

            log.Info($"speech: notifications for the window 0x{handle.Handle:X} ({topLevel.GetType().Name}).");
            return new RuledSpeechBackend(new UiaSpeechRaiser(handle.Handle, log), log);
        }
        catch (Exception exception)
        {
            log.Warning($"speech: no notifications for the window: its backend could not be made ({exception.GetType().Name}).", exception);
            return null;
        }
    }
}
