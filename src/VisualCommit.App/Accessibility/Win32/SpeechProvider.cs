using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The app's own UI Automation provider, the sender of its notifications (D474 (2), D475;
/// docs/phase-8a-design.md 15.3.4): a server-side provider without COM threading, AutomationId
/// <c>VisualCommitSpeech</c>, control type Text, no pattern, every other property left to its host,
/// the host provider of its hidden child window, asked at each call; none for a provider made with no
/// window or off Windows, so the tests can make and query it on any system.
/// </summary>
/// <remarks>
/// <para>
/// UI Automation calls the four members on its own threads (Avalonia's nodes marshal theirs to the UI
/// thread for that reason). These answer constants, or ask <c>UiaHostProviderFromHwnd</c> for the
/// window given at the making, read no Avalonia object and no field that changes, and the generated
/// object has no apartment, so any thread is safe. The generated stubs turn an exception into a
/// failing HRESULT, and the host's member catches its own besides: nothing leaves for UI Automation.
/// </para>
/// <para>
/// Public, with its interface implemented explicitly, only for its tests: the app has no
/// <c>InternalsVisibleTo</c>.
/// </para>
/// </remarks>
[GeneratedComClass]
public sealed partial class SpeechProvider : IRawElementProviderSimple
{
    /// <summary>The AutomationId the notifications' sender reports.</summary>
    internal const string AutomationId = "VisualCommitSpeech";

    /// <summary>The hidden child window whose host provider this provider names; zero for none.</summary>
    private readonly nint _window;

    /// <summary>A provider for the hidden child window <paramref name="window"/>; zero for none.</summary>
    public SpeechProvider(nint window)
    {
        _window = window;
    }

    /// <summary>
    /// Calls of this provider's members made outside a counting frame of it on their thread and outside
    /// <see cref="InWindowProcedure"/>, on any thread, since the provider was made (docs/phase-8a-design.md 15.8.3).
    /// </summary>
    public int Contacts => 0;

    /// <summary>
    /// While the scope lives, calls on the calling thread are neither counted nor contacts: the speech
    /// window's procedure holds it around <c>UiaReturnRawElementProvider</c> (<c>WM_GETOBJECT</c>) and
    /// around <c>WM_DESTROY</c>'s clean-up (15.8.3).
    /// </summary>
    public static ProcedureScope InWindowProcedure() => default;

    /// <summary>
    /// Pushes, on the calling thread, a counting frame for this provider (15.8.3): while it is the
    /// thread's top frame, each call of this provider's four members on this thread outside
    /// <see cref="InWindowProcedure"/> adds its letter.
    /// </summary>
    public Counting BeginCounting() => default;

    /// <summary><c>ProviderOptions_ServerSideProvider</c> alone, without <c>UseComThreading</c>, as Avalonia's own nodes.</summary>
    ProviderOptions IRawElementProviderSimple.GetProviderOptions() => ProviderOptions.ServerSideProvider;

    /// <summary>No pattern, whatever the id.</summary>
    nint IRawElementProviderSimple.GetPatternProvider(int patternId) => 0;

    /// <summary>
    /// The AutomationId as a BSTR and the control type Text as VT_I4; VT_EMPTY for every other
    /// property, which leaves it to the window's host provider (an empty name, as measured).
    /// </summary>
    RawVariant IRawElementProviderSimple.GetPropertyValue(int propertyId) => propertyId switch
    {
        UiaIds.AutomationIdProperty => RawVariant.String(AutomationId),
        UiaIds.ControlTypeProperty => RawVariant.Int32(UiaIds.TextControlType),
        _ => RawVariant.Empty,
    };

    /// <summary>
    /// <c>UiaHostProviderFromHwnd</c> of the window, asked at each call and handed on with the
    /// reference UI Automation gave, which its caller owns, so that no host pointer outlives its
    /// window; zero without a window, off Windows, or when the ask fails.
    /// </summary>
    nint IRawElementProviderSimple.GetHostRawElementProvider()
    {
        if (_window == 0 || !OperatingSystem.IsWindows())
        {
            return 0;
        }

        try
        {
            var hr = UiaInterop.UiaHostProviderFromHwnd(_window, out var host);
            if (hr >= 0)
            {
                return host;
            }

            if (host != 0)
            {
                Marshal.Release(host);
            }

            return 0;
        }
        catch (Exception)
        {
            // Called by UI Automation, on its own threads: nothing may leave.
            return 0;
        }
    }

    /// <summary>A counting frame of one provider on one thread (<see cref="BeginCounting"/>).</summary>
    public readonly struct Counting : IDisposable
    {
        /// <summary>
        /// Pops the frame and answers its letters; "" when it was popped already. The thread's frame
        /// below, if any, is its top frame again, with its letters as they were.
        /// </summary>
        public string End() => string.Empty;

        /// <summary><see cref="End"/>, its answer ignored.</summary>
        public void Dispose() => End();
    }

    /// <summary>The window procedure's scope on one thread (<see cref="InWindowProcedure"/>).</summary>
    public readonly struct ProcedureScope : IDisposable
    {
        public void Dispose()
        {
        }
    }
}
