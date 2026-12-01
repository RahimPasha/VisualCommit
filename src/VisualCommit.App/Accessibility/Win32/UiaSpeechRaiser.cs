using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The Windows raiser of one top-level window (D474 (2), D475, D486; docs/phase-8a-design.md 15.3.4,
/// 15.8.3): UI Automation's notifications, raised from the provider of a hidden child window of that
/// window, which is made with the raiser, when the window's backend is made, as the cold start's spike
/// measured it (15.8.3's 3.7). Each raise reports, with its HRESULT, the letters of UI Automation's
/// calls of the provider on the raising thread during it (<see cref="SpeechProvider.BeginCounting"/>),
/// from which the backend tells whether the raise was consulted. <see cref="RuledSpeechBackend"/>
/// applies the rules over it and catches what it throws. UI thread alone: the thread that made the
/// top-level window, which owns the child too.
/// </summary>
[SupportedOSPlatform("windows10.0.16299")]
internal sealed class UiaSpeechRaiser : ISpeechRaiser
{
    private readonly nint _topLevel;

    private readonly IAppLog _log;

    /// <summary>The sender's window, made with the raiser, or at the first raise when it could not be made then.</summary>
    private SpeechWindow? _window;

    private bool _disposed;

    /// <summary>
    /// A raiser for the top-level window <paramref name="topLevel"/>; it makes its speech window now,
    /// with 15.1.8's Debug line. A window that cannot be made now is made again at the first raise,
    /// whose HRESULT the backend latches.
    /// </summary>
    public UiaSpeechRaiser(nint topLevel, IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        _topLevel = topLevel;
        _log = log;
        MakeWindow(out _);
    }

    /// <summary>The foreground window's root (<c>GA_ROOT</c>) is the top-level window; false while no window is in the foreground.</summary>
    public bool IsInFront => UiaInterop.GetAncestor(UiaInterop.GetForegroundWindow(), UiaInterop.GaRoot) == _topLevel;

    /// <summary>
    /// The window may have come to the front (<see cref="ISpeechRaiser.FrontGained"/>, D487). The
    /// contract's stub: never raised yet.
    /// </summary>
    public event Action? FrontGained
    {
        add { }
        remove { }
    }

    /// <summary>
    /// The speech window's <c>WM_GETOBJECT</c> answers plus its provider's calls outside raises and
    /// outside the window's procedure (<see cref="SpeechProvider.Contacts"/>); 0 before the window is
    /// made (15.8.3's 3.2).
    /// </summary>
    public int SenderContacts => _window is { } window ? window.Answered + window.Provider.Contacts : 0;

    /// <summary>
    /// <c>UiaRaiseNotificationEvent(provider, NotificationKind_Other, processing, text, activityId)</c>,
    /// its HRESULT, and the calls of the provider on this thread during it, counted in a frame of the
    /// provider's (15.8.3's 3.7). A speech window not made with the raiser is made here; one that cannot
    /// be made gives <c>HRESULT_FROM_WIN32</c> of Windows' error and no calls, no exception. After
    /// <see cref="Dispose"/>, or once the window is gone with its parent, nothing is made or raised:
    /// <c>UIA_E_ELEMENTNOTAVAILABLE</c>, no calls.
    /// </summary>
    public RaiseResult Raise(SpeechRequest request)
    {
        if (_disposed)
        {
            return new RaiseResult(UiaInterop.UiaElementNotAvailable, string.Empty);
        }

        var window = _window;
        if (window is null)
        {
            window = MakeWindow(out var hr);
            if (window is null)
            {
                return new RaiseResult(hr, string.Empty);
            }
        }
        else if (!window.IsAlive)
        {
            return new RaiseResult(UiaInterop.UiaElementNotAvailable, string.Empty);
        }

        using var counting = window.Provider.BeginCounting();
        var raised = UiaInterop.UiaRaiseNotificationEvent(
            window.Provider,
            NotificationKind.Other,
            (NotificationProcessing)(int)request.Processing,
            request.Text,
            request.ActivityId);
        return new RaiseResult(raised, counting.End());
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

    /// <summary>
    /// Makes the speech window under the top-level window and keeps it, with 15.1.8's Debug line; null,
    /// with Windows' failure in <paramref name="hr"/>, when it cannot be made.
    /// </summary>
    private SpeechWindow? MakeWindow(out int hr)
    {
        var made = SpeechWindow.Create(_topLevel, _log, out hr);
        if (made is null)
        {
            return null;
        }

        _window = made;
        _log.Debug($"speech: the speech window 0x{made.Handle:X} under 0x{_topLevel:X} is made; host provider hr=0x{ProbeHost(made.Handle):X8}.");
        return made;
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
