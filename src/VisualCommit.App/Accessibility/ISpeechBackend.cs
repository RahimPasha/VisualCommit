namespace VisualCommit.App.Accessibility;

/// <summary>
/// What says a window's requests (D474 (2), D475, D486; docs/phase-8a-design.md 15.1.3, 15.8.3): on
/// Windows the notifications of 15.1.4, in a test a recorder. <see cref="Speech"/> keeps one per
/// top-level window. Called on the UI thread alone; never throws.
/// </summary>
public interface ISpeechBackend : IDisposable
{
    /// <summary>
    /// The backend has latched (15.3.4): a raise was refused or failed, or the raiser threw. Never
    /// false again once true. <see cref="Speech"/> reads it after every call into the backend and at
    /// <see cref="Speech.IsAnnouncing"/> and <see cref="Speech.LiveSettingFor"/>, and drops a broken
    /// backend there (15.1.3).
    /// </summary>
    bool IsBroken { get; }

    /// <summary>
    /// The backend keeps texts until a raise is consulted (a wait is under way) or a start text awaits
    /// the look at its delivery (15.10.2), and the last read found the window in front:
    /// <see cref="Speech"/> then calls <see cref="TryAgain"/> once per <see cref="Speech.RetryPeriod"/>,
    /// in a job at Background (15.8.3). A recorder: false.
    /// </summary>
    bool IsWaitingForClient { get; }

    /// <summary>Says <paramref name="request"/>, or holds or drops it by the backend's rules, and answers what became of it.</summary>
    SpeechOutcome Announce(SpeechRequest request);

    /// <summary>
    /// The raiser's <see cref="ISpeechRaiser.FrontGained"/>, passed on while the backend is neither
    /// disposed nor latched (docs/phase-8a-design.md 15.9; D487): <see cref="Speech"/> posts the window's
    /// <see cref="CameToFront"/> job for it as for the window's <c>Activated</c>. Raised on the UI thread;
    /// a recorder never raises it by itself.
    /// </summary>
    event Action? FrontGained;

    /// <summary>
    /// The window was activated and has given the focus back, or it may have come to the front
    /// (<see cref="FrontGained"/>): what was held for it is said when it is in front. Called by
    /// <see cref="Speech"/> in a dispatcher job after the activation or the signal (15.1.3's rules),
    /// never inside <c>Activated</c> or <see cref="FrontGained"/>.
    /// </summary>
    void CameToFront();

    /// <summary>
    /// One try (15.8.2, 15.10.2): the list raised by the try's walk, which looks at a start text awaiting
    /// its delivery; nothing with neither a wait under way nor a text awaiting. Called by
    /// <see cref="Speech"/>'s posted job alone, never inside a call of the backend; a recorder: nothing.
    /// </summary>
    void TryAgain();

    /// <summary>
    /// Every entry of each of the activities, held, kept or waiting, removed, the activities in the
    /// order given (15.8.2, "Withdrawn"): one withdrawal for a screen's hide, which takes its activities
    /// together; a null list, or a null id in it, is ignored. A recorder records the ids.
    /// </summary>
    void Withdraw(IReadOnlyList<string> activityIds);
}
