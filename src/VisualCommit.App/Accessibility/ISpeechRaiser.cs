namespace VisualCommit.App.Accessibility;

/// <summary>
/// What raises one window's notifications for <see cref="RuledSpeechBackend"/>, which applies the
/// rules over it (D474 (2), D475; docs/phase-8a-design.md 15.3.4): on Windows 10 1709 and later UI
/// Automation's, from the app's own provider on a hidden child window of the top-level window; in a
/// test a fake. The raiser answers and raises; it holds, drops and logs nothing of a request. Called on
/// the UI thread alone.
/// </summary>
public interface ISpeechRaiser : IDisposable
{
    /// <summary>Whether a UI Automation client listens: on Windows <c>UiaClientsAreListening()</c>.</summary>
    bool ClientsAreListening { get; }

    /// <summary>Whether the window is the foreground window: on Windows, <c>GetAncestor(GetForegroundWindow(), GA_ROOT)</c> is the window's handle.</summary>
    bool IsInFront { get; }

    /// <summary>
    /// Raises <paramref name="request"/> and answers the HRESULT: non-negative raised, negative refused.
    /// It never throws by contract, but may; the backend latches then (15.3.4, rule 7).
    /// </summary>
    int Raise(SpeechRequest request);
}
