using Avalonia.Controls;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The Windows backend's maker (D474 (2), D475; docs/phase-8a-design.md 15.1.3, 15.3.4).
/// <see cref="Speech"/> asks it only for a window whose platform handle is non-zero, and keeps its
/// answer. The contract's form gives no backend; the speech package gives it its body: UI Automation
/// notifications from the app's own provider on a hidden child window of the top-level window.
/// </summary>
internal static class WindowsSpeech
{
    /// <summary>
    /// A backend for <paramref name="topLevel"/> on Windows 10 1709 and later
    /// (<c>OperatingSystem.IsWindowsVersionAtLeast(10, 0, 16299)</c>) when its platform handle is a
    /// non-zero "HWND"; null otherwise. Never throws. For now (the contract commit): null, always.
    /// </summary>
    internal static ISpeechBackend? TryMake(TopLevel topLevel, IAppLog log) => null;
}
