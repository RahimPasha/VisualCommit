using Avalonia;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// What one element asks a screen reader to be told (D474 (2), docs/phase-8a-design.md 15.1.4,
/// 15.3.3): the newest request of each slot, said once after the dispatcher's turn, at
/// DispatcherPriority.Background, in the order the slots were first asked in it. Nothing is kept or
/// posted while <see cref="Speech.IsListening"/> is false for the source: a text no reader can hear
/// then is no news to keep. At the job a source that is in no window or is not effectively visible
/// says nothing. UI thread alone.
/// </summary>
/// <remarks>
/// The speech package's tests-first commit: a stub whose <see cref="Ask"/> keeps nothing. The turn is
/// built in the package's next commit.
/// </remarks>
public sealed class SpeechTurn
{
    public SpeechTurn(Visual source)
    {
        ArgumentNullException.ThrowIfNull(source);
    }

    /// <summary>
    /// Keeps <paramref name="request"/> as the slot's newest, and posts the turn's job if none is
    /// posted; the job calls <paramref name="said"/>, if given, once it has passed the request to
    /// <see cref="Speech.Announce"/>, whatever the outcome. A request taken back or replaced in the slot
    /// never calls its <paramref name="said"/>. While <see cref="Speech.IsListening"/> is false, keeps
    /// nothing and calls <paramref name="said"/> at once, if given.
    /// </summary>
    public void Ask(string slot, SpeechRequest request, Action? said = null)
    {
    }

    /// <summary>Takes back what the slot asked in this turn.</summary>
    public void Drop(string slot)
    {
    }

    /// <summary>The slot holds a request of this turn that the job has not said yet.</summary>
    public bool Holds(string slot) => false;
}
