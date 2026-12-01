using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The sender's window (D474 (2), D475; docs/phase-8a-design.md 15.3.4): a hidden, disabled child of
/// the top-level window, of no size, of the class <c>VisualCommitSpeech</c>, that answers
/// <c>WM_GETOBJECT</c> for UI Automation's root object with its <see cref="SpeechProvider"/>. It is
/// never shown, takes no focus and no input, draws nothing, and is no top-level window. Made, used and
/// destroyed on the UI thread, which owns it; Windows destroys it with its parent too.
/// </summary>
/// <remarks>
/// <para>
/// The class is registered once per process, under a lock, an existing class taken as registered.
/// Its window procedure is a static <see cref="UnmanagedCallersOnlyAttribute"/> method given as a
/// function pointer: there is no delegate to be collected, and the method lives as long as the
/// process.
/// </para>
/// <para>
/// A table maps each live window's handle to its provider, the UI thread alone touching it (the window
/// procedure runs on the thread that owns the window): an entry is added once the window and its
/// provider are made and removed at the window's <c>WM_DESTROY</c>, so a <c>WM_GETOBJECT</c> during the
/// making, or after the destruction began, goes to <c>DefWindowProcW</c>. At <c>WM_DESTROY</c> the
/// procedure tells UI Automation that the window's providers can be forgotten
/// (<c>UiaReturnRawElementProvider(hwnd, 0, 0, null)</c>, as Avalonia's own window does) and then
/// disconnects the provider (<c>UiaDisconnectProvider</c>), after the entry is gone, so that no
/// re-entrant <c>WM_GETOBJECT</c> hands the provider out again during its disconnection.
/// </para>
/// <para>
/// Both branches run inside <see cref="SpeechProvider.InWindowProcedure"/> (D486;
/// docs/phase-8a-design.md 15.8.3's 3.7): the provider's calls made there, by UI Automation's answer to
/// <c>WM_GETOBJECT</c> or by the clean-up at <c>WM_DESTROY</c>, are no raise's and no contact (a raise
/// begun there counts its own, the lead's ruling B). The window counts its answers
/// (<see cref="Answered"/>, a contact of the guard's) and writes a Debug line for each of its first
/// <see cref="AnswersLogged"/>, after the answer is made and in a try of its own, so that a failing log
/// never loses an answer (the lead's ruling C), and so that the log shows when a client reached the
/// sender (15.8.2).
/// </para>
/// </remarks>
[SupportedOSPlatform("windows")]
internal sealed unsafe class SpeechWindow : IDisposable
{
    /// <summary>The window class, and the sender's AutomationId.</summary>
    public const string ClassName = SpeechProvider.AutomationId;

    /// <summary>The first answers to <c>WM_GETOBJECT</c> that the window writes a line for (15.8.2's log).</summary>
    public const int AnswersLogged = 8;

    /// <summary>The live windows by handle; the UI thread alone touches it.</summary>
    private static readonly Dictionary<nint, Entry> LiveWindows = [];

    private static readonly Lock ClassLock = new();

    private static bool _classRegistered;

    /// <summary>The log of the window made last, for a failure of the procedure, which may meet no window of the table.</summary>
    private static IAppLog _procedureLog = NullAppLog.Instance;

    /// <summary>The procedure's failure was logged: once per process.</summary>
    private static int _procedureFailureLogged;

    /// <summary>The window's entry of the table, kept here too, so that its count reads after <c>WM_DESTROY</c> has removed it.</summary>
    private readonly Entry _entry;

    private SpeechWindow(nint handle, Entry entry)
    {
        Handle = handle;
        Provider = entry.Provider;
        _entry = entry;
    }

    /// <summary>The window's handle.</summary>
    public nint Handle { get; }

    /// <summary>The window's provider, the notifications' sender.</summary>
    public SpeechProvider Provider { get; }

    /// <summary>How many times the window handed its provider out for UI Automation's root object (<c>WM_GETOBJECT</c>); the UI thread alone changes it.</summary>
    public int Answered => _entry.Answered;

    /// <summary>The window is still this one in the table: not destroyed, by <see cref="Dispose"/> or by Windows with its parent.</summary>
    public bool IsAlive => LiveWindows.TryGetValue(Handle, out var entry) && ReferenceEquals(entry.Provider, Provider);

    /// <summary>
    /// Makes the window under <paramref name="parent"/> on the calling thread, the UI thread; null, with
    /// the failure's HRESULT in <paramref name="hr"/>, when Windows refuses the class or the window.
    /// </summary>
    public static SpeechWindow? Create(nint parent, IAppLog log, out int hr)
    {
        _procedureLog = log;
        hr = RegisterClass();
        if (hr < 0)
        {
            return null;
        }

        var handle = UiaInterop.CreateWindowEx(
            UiaInterop.WsExNoParentNotify,
            ClassName,
            windowName: null,
            UiaInterop.WsChild | UiaInterop.WsDisabled,
            x: 0,
            y: 0,
            width: 0,
            height: 0,
            parent,
            menu: 0,
            UiaInterop.GetModuleHandle(null),
            param: 0);
        if (handle == 0)
        {
            hr = UiaInterop.HResultOfLastError();
            return null;
        }

        var entry = new Entry(new SpeechProvider(handle), log);
        LiveWindows[handle] = entry;
        hr = 0;
        return new SpeechWindow(handle, entry);
    }

    /// <summary>
    /// Destroys the window while it is still this one in the table (a destroyed handle's number may be
    /// another window's by now); its procedure then cleans up. Throws when Windows refuses, for the
    /// backend to log.
    /// </summary>
    public void Dispose()
    {
        if (!IsAlive)
        {
            return;
        }

        if (!UiaInterop.DestroyWindow(Handle))
        {
            throw new Win32Exception(Marshal.GetLastPInvokeError());
        }
    }

    /// <summary>Registers the class once per process; 0, or the failure's HRESULT.</summary>
    private static int RegisterClass()
    {
        lock (ClassLock)
        {
            if (_classRegistered)
            {
                return 0;
            }

            fixed (char* name = ClassName)
            {
                var windowClass = new UiaInterop.WindowClass
                {
                    Size = (uint)sizeof(UiaInterop.WindowClass),
                    WindowProcedure = &WindowProcedure,
                    Instance = UiaInterop.GetModuleHandle(null),
                    ClassName = name,
                };
                if (UiaInterop.RegisterClassEx(in windowClass) == 0
                    && Marshal.GetLastPInvokeError() != UiaInterop.ErrorClassAlreadyExists)
                {
                    return UiaInterop.HResultOfLastError();
                }
            }

            _classRegistered = true;
            return 0;
        }
    }

    /// <summary>
    /// The window procedure: <c>WM_GETOBJECT</c> for UI Automation's root object answered with the
    /// window's provider, counted, and its first <see cref="AnswersLogged"/> answers logged after the
    /// answer is made, a failing line never losing it;
    /// <c>WM_DESTROY</c>'s clean-up; both inside <see cref="SpeechProvider.InWindowProcedure"/>;
    /// everything else <c>DefWindowProcW</c>. Nothing may leave a window procedure: a failure is logged
    /// once per process, and <c>DefWindowProcW</c> answers.
    /// </summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint WindowProcedure(nint hwnd, uint message, nint wParam, nint lParam)
    {
        try
        {
            // The object id is the low 32 bits of lParam, sign-extended or not on 64-bit Windows.
            if (message == UiaInterop.WmGetObject
                && unchecked((int)(long)lParam) == UiaInterop.UiaRootObjectId
                && LiveWindows.TryGetValue(hwnd, out var entry))
            {
                using (SpeechProvider.InWindowProcedure())
                {
                    entry.Answered++;

                    // This answer's own count, taken before the answer: the line carries it even if the
                    // procedure were entered again during the answer.
                    var answered = entry.Answered;

                    // The answer first, then its line (the lead's ruling C): a log that fails never loses an
                    // answer already made.
                    var answer = UiaInterop.UiaReturnRawElementProvider(hwnd, wParam, lParam, entry.Provider);
                    try
                    {
                        if (answered <= AnswersLogged)
                        {
                            entry.Log.Debug($"speech: the speech window 0x{hwnd:X} is asked for its provider ({answered}).");
                        }
                    }
                    catch (Exception)
                    {
                        // The answer stands; a log that cannot write is not written to again here.
                    }

                    return answer;
                }
            }

            if (message == UiaInterop.WmDestroy && LiveWindows.Remove(hwnd, out var gone))
            {
                using (SpeechProvider.InWindowProcedure())
                {
                    UiaInterop.UiaReturnRawElementProvider(hwnd, 0, 0, null);
                    var hr = UiaInterop.UiaDisconnectProvider(gone.Provider);
                    gone.Log.Debug($"speech: the speech window 0x{hwnd:X} is destroyed; {gone.Answered} WM_GETOBJECT answered; disconnect hr=0x{hr:X8}.");
                }
            }
        }
        catch (Exception exception)
        {
            if (Interlocked.Exchange(ref _procedureFailureLogged, 1) == 0)
            {
                _procedureLog.Warning($"speech: the speech window's procedure failed ({exception.GetType().Name}); logged once.", exception);
            }
        }

        try
        {
            return UiaInterop.DefWindowProc(hwnd, message, wParam, lParam);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    /// <summary>A live window's provider, the log of the raiser that made it, and how many times it handed the provider out.</summary>
    private sealed class Entry(SpeechProvider provider, IAppLog log)
    {
        public SpeechProvider Provider { get; } = provider;

        public IAppLog Log { get; } = log;

        public int Answered { get; set; }
    }
}
