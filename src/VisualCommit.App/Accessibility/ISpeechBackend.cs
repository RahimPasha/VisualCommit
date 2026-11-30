namespace VisualCommit.App.Accessibility;

/// <summary>
/// What says a window's requests (D474 (2), D475; docs/phase-8a-design.md 15.1.3): on Windows the
/// notifications of 15.1.4, in a test a recorder. <see cref="Speech"/> keeps one per top-level
/// window. Called on the UI thread alone; never throws.
/// </summary>
public interface ISpeechBackend : IDisposable
{
    /// <summary>Whether a client listens: on Windows <c>UiaClientsAreListening</c>; a recorder's is settable.</summary>
    bool ClientsAreListening { get; }

    /// <summary>
    /// The backend has latched (15.3.4): a raise was refused or failed, or the raiser threw. Never
    /// false again once true. <see cref="Speech"/> reads it after every call into the backend and at
    /// <see cref="Speech.IsAnnouncing"/>, <see cref="Speech.IsListening"/> and
    /// <see cref="Speech.LiveSettingFor"/>, and drops a broken backend there (15.1.3).
    /// </summary>
    bool IsBroken { get; }

    /// <summary>Says <paramref name="request"/>, or holds or drops it by the backend's rules, and answers what became of it.</summary>
    SpeechOutcome Announce(SpeechRequest request);

    /// <summary>
    /// The window was activated and has given the focus back: what was held for it is said. Called
    /// by <see cref="Speech"/> in a dispatcher job after the activation (15.1.3's rules), never inside
    /// <c>Activated</c>.
    /// </summary>
    void CameToFront();
}
