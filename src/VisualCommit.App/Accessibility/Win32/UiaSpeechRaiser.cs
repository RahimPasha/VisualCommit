using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The Windows raiser of one top-level window (D474 (2), D475; docs/phase-8a-design.md 15.3.4): UI
/// Automation's notifications, raised from the provider of a hidden child window of that window, which
/// is made at the first raise. <see cref="RuledSpeechBackend"/> applies the rules over it and catches
/// what it throws. UI thread alone: the thread that made the top-level window, which owns the
/// child too.
/// </summary>
[SupportedOSPlatform("windows10.0.16299")]
internal sealed class UiaSpeechRaiser : ISpeechRaiser
{
    private readonly nint _topLevel;

    private readonly IAppLog _log;

    /// <summary>The sender's window, made at the first raise.</summary>
    private SpeechWindow? _window;

    private bool _disposed;

    /// <summary>A raiser for the top-level window <paramref name="topLevel"/>; it makes nothing until its first raise.</summary>
    public UiaSpeechRaiser(nint topLevel, IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        _topLevel = topLevel;
        _log = log;
    }

    /// <summary>The foreground window's root (<c>GA_ROOT</c>) is the top-level window; false while no window is in the foreground.</summary>
    public bool IsInFront => UiaInterop.GetAncestor(UiaInterop.GetForegroundWindow(), UiaInterop.GaRoot) == _topLevel;

    /// <summary>How often a client has contacted the sender outside raises (docs/phase-8a-design.md 15.8.3).</summary>
    public int SenderContacts => 0;

    /// <summary>
    /// <c>UiaRaiseNotificationEvent(provider, NotificationKind_Other, processing, text, activityId)</c>,
    /// its HRESULT. The speech window is made at the first raise; one that cannot be made gives
    /// <c>HRESULT_FROM_WIN32</c> of Windows' error, no exception. After <see cref="Dispose"/>, or once
    /// the window is gone with its parent, nothing is made or raised:
    /// <c>UIA_E_ELEMENTNOTAVAILABLE</c>.
    /// </summary>
    public RaiseResult Raise(SpeechRequest request)
    {
        if (_disposed)
        {
            return new RaiseResult(UiaInterop.UiaElementNotAvailable, string.Empty);
        }

        if (_window is null)
        {
            var made = SpeechWindow.Create(_topLevel, _log, out var hr);
            if (made is null)
            {
                return new RaiseResult(hr, string.Empty);
            }

            _window = made;
            _log.Debug($"speech: the speech window 0x{made.Handle:X} under 0x{_topLevel:X} is made; host provider hr=0x{ProbeHost(made.Handle):X8}.");
        }
        else if (!_window.IsAlive)
        {
            return new RaiseResult(UiaInterop.UiaElementNotAvailable, string.Empty);
        }

        var raised = UiaInterop.UiaRaiseNotificationEvent(
            _window.Provider,
            NotificationKind.Other,
            (NotificationProcessing)(int)request.Processing,
            request.Text,
            request.ActivityId);
        return new RaiseResult(raised, "OOHOOO");
    }

    /// <summary>Destroys the speech window, if one was made and lives; once.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _window?.Dispose();
    }

    /// <summary>Asks once for the window's host provider, for the log, and lets it go: its HRESULT.</summary>
    private static int ProbeHost(nint window)
    {
        var hr = UiaInterop.UiaHostProviderFromHwnd(window, out var host);
        if (host != 0)
        {
            Marshal.Release(host);
        }

        return hr;
    }
}
