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
    /// (<c>OperatingSystem.IsWindowsVersionAtLeast(10, 0, 16299)</c>) when it is a
    /// <see cref="Window"/> whose platform handle is a non-zero "HWND"; null otherwise. A popup's root
    /// (a flyout's, a menu's, a tooltip's) gets none: it is never the foreground window's root, so its
    /// backend would answer every request "not in front" while its live elements were Off, and an
    /// element is never Off without a backend that speaks for it (15.1.3); its live elements stay
    /// polite. It makes the speech window, a hidden child of no size, with the raiser (D486;
    /// docs/phase-8a-design.md 15.8.3's 3.7), and calls no UI Automation function but the one ask of
    /// that window's host provider that the window's Debug line reports; the raiser also hooks
    /// <paramref name="topLevel"/>'s window procedure through Avalonia for the front's signal (D487).
    /// Never throws: a failure is logged, with its exception, and gives no backend.
    /// </summary>
    internal static ISpeechBackend? TryMake(TopLevel topLevel, IAppLog log)
    {
        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 16299)
                || topLevel is not Window
                || topLevel.TryGetPlatformHandle() is not { Handle: not 0 } handle
                || !string.Equals(handle.HandleDescriptor, HandleDescriptor, StringComparison.Ordinal))
            {
                return null;
            }

            log.Info($"speech: notifications for the window 0x{handle.Handle:X} ({topLevel.GetType().Name}).");
            return new RuledSpeechBackend(new UiaSpeechRaiser(topLevel, handle.Handle, log), log);
        }
        catch (Exception exception)
        {
            log.Warning($"speech: no notifications for the window: its backend could not be made ({exception.GetType().Name}).", exception);
            return null;
        }
    }
}
