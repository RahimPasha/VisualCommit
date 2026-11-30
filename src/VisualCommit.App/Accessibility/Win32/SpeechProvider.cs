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
}
