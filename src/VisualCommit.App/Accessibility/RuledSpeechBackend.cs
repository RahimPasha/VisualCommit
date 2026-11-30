using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// The rules of the Windows backend over a raiser (D474 (2), D475; docs/phase-8a-design.md 15.1.4,
/// 15.1.8, 15.3.4), platform-neutral, so that <c>RuledSpeechBackendTests</c> holds them on every CI
/// job with a fake raiser: nothing raised while no client listens or while the window is not in
/// front; the first-run screen's requests held for the front; a refused or failed raise, or a
/// raiser's answer that throws, latches the backend (<see cref="IsBroken"/>); nothing it does throws.
/// </summary>
/// <remarks>
/// The speech package's tests-first commit: a stub whose <see cref="Announce"/> gives
/// <see cref="SpeechOutcome.NoClient"/> and raises nothing. The rules are built in the package's next
/// commit.
/// </remarks>
public sealed class RuledSpeechBackend : ISpeechBackend
{
    /// <summary>The most requests held for the front; the oldest goes first (15.3.4, rule 6).</summary>
    public const int HeldLimit = 8;

    public RuledSpeechBackend(ISpeechRaiser raiser, IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(raiser);
        ArgumentNullException.ThrowIfNull(log);
    }

    public bool ClientsAreListening => false;

    public bool IsBroken => false;

    public SpeechOutcome Announce(SpeechRequest request) => SpeechOutcome.NoClient;

    public void CameToFront()
    {
    }

    public void Dispose()
    {
    }
}
