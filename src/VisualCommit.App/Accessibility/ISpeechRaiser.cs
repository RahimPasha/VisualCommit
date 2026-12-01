namespace VisualCommit.App.Accessibility;

/// <summary>
/// What one raise did (docs/phase-8a-design.md 15.8.2, 15.8.3): its HRESULT, and the letters of UI
/// Automation's calls of the sender's provider on the raising thread during it, outside the speech
/// window's procedure: O <c>GetProviderOptions</c>, P <c>GetPatternProvider</c>, V
/// <c>GetPropertyValue</c>, H <c>GetHostRawElementProvider</c>; "" for none; the first 16, then
/// "+{more}".
/// </summary>
/// <param name="HResult">The raise's HRESULT: non-negative raised, negative refused.</param>
/// <param name="Calls">The calls' letters, in order.</param>
public readonly record struct RaiseResult(int HResult, string Calls)
{
    /// <summary>
    /// A non-negative HRESULT and <c>GetHostRawElementProvider</c> among the calls (D486). Necessary,
    /// not sufficient, for a client to hear the raise: a start text ends at a consulted raise with a
    /// delivery's calls, or when a contact follows a partial one (docs/phase-8a-design.md 15.10.2;
    /// D488). A result with no calls given (the struct's default) is not consulted.
    /// </summary>
    public bool Consulted => HResult >= 0 && Calls is { } calls && calls.Contains('H', StringComparison.Ordinal);
}

/// <summary>
/// What raises one window's notifications for <see cref="RuledSpeechBackend"/>, which applies the
/// rules over it (D474 (2), D475, D486; docs/phase-8a-design.md 15.3.4, 15.8.3): on Windows 10 1709
/// and later UI Automation's, from the app's own provider on a hidden child window of the top-level
/// window; in a test a fake. The raiser answers and raises; it holds, drops and logs nothing of a
/// request. Called on the UI thread alone.
/// </summary>
public interface ISpeechRaiser : IDisposable
{
    /// <summary>Whether the window is the foreground window: on Windows, <c>GetAncestor(GetForegroundWindow(), GA_ROOT)</c> is the window's handle.</summary>
    bool IsInFront { get; }

    /// <summary>
    /// Raised on the UI thread when the window may have come to the front by a way Avalonia's
    /// <c>Activated</c> does not report (docs/phase-8a-design.md 15.8; D487): on Windows at the top-level
    /// window's <c>WM_NCACTIVATE</c> with a non-zero wParam, from inside its window procedure. A handler
    /// does nothing there but post.
    /// </summary>
    event Action? FrontGained;

    /// <summary>
    /// How often a client has contacted the sender outside raises: the speech window's
    /// <c>WM_GETOBJECT</c> answers for UI Automation's root object, plus the provider's member calls
    /// made on any thread outside a counted raise of it and outside the window's procedure; 0 before
    /// the window is made. Read for the guard and for the looks at a start text's partial consult
    /// (15.8.2, 15.10.2).
    /// </summary>
    int SenderContacts { get; }

    /// <summary>
    /// Raises <paramref name="request"/>: its HRESULT, non-negative raised, negative refused, and the
    /// calls of the sender's provider made during it. It never throws by contract, but may; the
    /// backend latches then (15.3.4, rule 7).
    /// </summary>
    RaiseResult Raise(SpeechRequest request);
}
