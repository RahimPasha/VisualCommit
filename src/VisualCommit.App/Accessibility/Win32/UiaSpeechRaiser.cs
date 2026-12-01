using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The Windows raiser of one top-level window (D474 (2), D475, D486, D487; docs/phase-8a-design.md
/// 15.3.4, 15.8.3): UI Automation's notifications, raised from the provider of a hidden child window of
/// that window, which is made with the raiser, when the window's backend is made, as the cold start's
/// spike measured it (15.8.3's 3.7). Each raise reports, with its HRESULT, the letters of UI Automation's
/// calls of the provider on the raising thread during it (<see cref="SpeechProvider.BeginCounting"/>),
/// from which the backend tells whether the raise was consulted. <see cref="RuledSpeechBackend"/>
/// applies the rules over it and catches what it throws. UI thread alone: the thread that made the
/// top-level window, which owns the child too.
/// </summary>
/// <remarks>
/// The front's signal (D487): the raiser hooks the top-level window's procedure through Avalonia's
/// <see cref="Win32Properties.AddWndProcHookCallback"/> when it is made, and raises
/// <see cref="FrontGained"/> at each <c>WM_NCACTIVATE</c> with a non-zero wParam, the one message the
/// window gets in every case when it really comes to the front: at a start in front, and at a click on
/// the title bar of a window that started behind another, where Avalonia raises no <c>Activated</c>
/// (the front's spike, 2026-12-01). The hook costs one comparison for any other message, never marks a
/// message handled, answers zero, and lets nothing it does leave for Avalonia's window procedure: a
/// failure is logged once per raiser. A hook that cannot be added, or a top-level window whose
/// platform is not Avalonia's Win32 one (where the add would do nothing), leaves Avalonia's
/// <c>Activated</c> alone to tell the front, with one Warning; everything else works as before.
/// <see cref="Dispose"/> removes it when the backend is disposed with the window open (a drop). At a
/// window's close Avalonia has already cleared the top-level window's platform
/// (<c>TopLevel.PlatformImpl</c> is null) when <see cref="Speech"/> disposes the backend at
/// <c>Closed</c>, so <see cref="Win32Properties.RemoveWndProcHookCallback"/> does nothing there and the
/// hook stays on the window's implementation until its handle goes; that is harmless, because
/// <see cref="Dispose"/> sets the raiser disposed first, and a disposed raiser's hook raises nothing.
/// Avalonia keeps every hook of a window as one combined delegate, which it calls once per message:
/// each hook sees the message and the same <c>handled</c>, and the window gets the last hook's answer.
/// So a later hook that handles a message must not share <c>WM_NCACTIVATE</c> with this one: where this
/// hook comes after it in the delegate, the window gets this hook's zero in place of that hook's
/// answer. The headless tests make no Win32 window, so no test reaches the hook.
/// </remarks>
[SupportedOSPlatform("windows10.0.16299")]
internal sealed class UiaSpeechRaiser : ISpeechRaiser
{
    private readonly nint _topLevel;

    private readonly IAppLog _log;

    /// <summary>The hook on the top-level window's procedure, kept so that the delegate lives as long as the raiser and can be removed.</summary>
    private readonly Win32Properties.CustomWndProcHookCallback _frontHook;

    /// <summary>The top-level window the hook is on; null when it was not added, or once it is removed.</summary>
    private TopLevel? _hooked;

    /// <summary>The sender's window, made with the raiser, or at the first raise when it could not be made then.</summary>
    private SpeechWindow? _window;

    private bool _disposed;

    /// <summary>The hook's failure was logged: once per raiser.</summary>
    private bool _hookFailureLogged;

    /// <summary>
    /// A raiser for the top-level window <paramref name="topLevel"/>, whose platform handle is
    /// <paramref name="handle"/>; it makes its speech window now, with 15.1.8's Debug line, and hooks the
    /// window's procedure for the front's signal (D487). A window that cannot be made now is made again
    /// at the first raise, whose HRESULT the backend latches; a hook that cannot be added is warned once.
    /// </summary>
    public UiaSpeechRaiser(TopLevel topLevel, nint handle, IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(topLevel);
        ArgumentNullException.ThrowIfNull(log);
        _topLevel = handle;
        _log = log;
        _frontHook = OnTopLevelMessage;
        MakeWindow(out _);
        AddFrontHook(topLevel);
    }

    /// <summary>The foreground window's root (<c>GA_ROOT</c>) is the top-level window; false while no window is in the foreground.</summary>
    public bool IsInFront => UiaInterop.GetAncestor(UiaInterop.GetForegroundWindow(), UiaInterop.GaRoot) == _topLevel;

    /// <summary>
    /// Raised at the top-level window's <c>WM_NCACTIVATE</c> with a non-zero wParam, from inside its
    /// window procedure, on the UI thread, until <see cref="Dispose"/> (<see cref="ISpeechRaiser.FrontGained"/>, D487).
    /// </summary>
    public event Action? FrontGained;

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

    /// <summary>Removes the front's hook, then destroys the speech window, if one was made and lives; once, on the UI thread.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        RemoveFrontHook();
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

    /// <summary>
    /// Adds the front's hook to <paramref name="topLevel"/>'s window procedure, as the front's spike
    /// added its own (D487); a failure, or a platform that is not Avalonia's Win32 one, where
    /// <see cref="Win32Properties.AddWndProcHookCallback"/> would add nothing and say nothing, leaves
    /// Avalonia's <c>Activated</c> alone to tell the front, with one Warning, and the raiser works as
    /// before. A log that cannot write is not thrown from here.
    /// </summary>
    private void AddFrontHook(TopLevel topLevel)
    {
        try
        {
            if (topLevel.PlatformImpl is not IWin32OptionsTopLevelImpl)
            {
                WarnQuietly("speech: the speech front's window hook could not be added (not a Win32 window); the window's Activated alone tells the front.", exception: null);
                return;
            }

            Win32Properties.AddWndProcHookCallback(topLevel, _frontHook);
            _hooked = topLevel;
        }
        catch (Exception exception)
        {
            WarnQuietly($"speech: the speech front's window hook could not be added ({exception.GetType().Name}); the window's Activated alone tells the front.", exception);
        }
    }

    /// <summary>
    /// Removes the front's hook, if it was added; a failure is logged, never thrown, and the hook raises
    /// nothing after <see cref="Dispose"/>. At a window's close the top-level window's platform is
    /// already cleared and the removal does nothing (the type's remarks).
    /// </summary>
    private void RemoveFrontHook()
    {
        if (_hooked is not { } topLevel)
        {
            return;
        }

        _hooked = null;
        try
        {
            Win32Properties.RemoveWndProcHookCallback(topLevel, _frontHook);
        }
        catch (Exception exception)
        {
            WarnQuietly($"speech: the speech front's window hook could not be removed ({exception.GetType().Name}).", exception);
        }
    }

    /// <summary>A Warning of the hook's add or removal, in a try of its own, as <see cref="HookFailed"/>'s: a log that cannot write never makes the constructor or <see cref="Dispose"/> throw.</summary>
    private void WarnQuietly(string line, Exception? exception)
    {
        try
        {
            _log.Warning(line, exception);
        }
        catch (Exception)
        {
            // Nothing may leave the raiser's making or its Dispose.
        }
    }

    /// <summary>
    /// The front's hook (D487), called by Avalonia on the UI thread before it handles each message of the
    /// top-level window: at <c>WM_NCACTIVATE</c> with a non-zero wParam, <see cref="FrontGained"/>; for
    /// every other message nothing but the comparison. It never sets <paramref name="handled"/> and
    /// answers zero, so that Avalonia's answer is the window's; nothing it does leaves it: a failure is
    /// logged once per raiser.
    /// </summary>
    private nint OnTopLevelMessage(nint hWnd, uint msg, nint wParam, nint lParam, ref bool handled)
    {
        try
        {
            if (msg != UiaInterop.WmNcActivate)
            {
                return 0;
            }

            if (wParam != 0 && !_disposed)
            {
                FrontGained?.Invoke();
            }
        }
        catch (Exception exception)
        {
            HookFailed(exception);
        }

        return 0;
    }

    /// <summary>The hook's failure, logged once per raiser at Warning; a log that cannot write is not written to again here.</summary>
    private void HookFailed(Exception exception)
    {
        if (_hookFailureLogged)
        {
            return;
        }

        _hookFailureLogged = true;
        try
        {
            _log.Warning($"speech: the speech front's window hook failed ({exception.GetType().Name}); logged once.", exception);
        }
        catch (Exception)
        {
            // Inside Avalonia's window procedure: nothing may leave.
        }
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
