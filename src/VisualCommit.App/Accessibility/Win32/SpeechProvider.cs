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
/// Public, with its interface implemented explicitly, only for its tests: the app has no
/// <c>InternalsVisibleTo</c>. The speech package's tests-first commit: a stub answering options 0 and
/// VT_EMPTY everywhere; the provider is built in the package's next commit.
/// </remarks>
[GeneratedComClass]
public sealed partial class SpeechProvider : IRawElementProviderSimple
{
    /// <summary>A provider for the hidden child window <paramref name="window"/>; zero for none.</summary>
    public SpeechProvider(nint window)
    {
    }

    ProviderOptions IRawElementProviderSimple.GetProviderOptions() => default;

    nint IRawElementProviderSimple.GetPatternProvider(int patternId) => 0;

    RawVariant IRawElementProviderSimple.GetPropertyValue(int propertyId) => RawVariant.Empty;

    nint IRawElementProviderSimple.GetHostRawElementProvider() => 0;
}
