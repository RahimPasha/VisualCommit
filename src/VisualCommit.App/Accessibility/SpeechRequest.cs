namespace VisualCommit.App.Accessibility;

/// <summary>
/// UI Automation's <c>NotificationProcessing</c>, with its own values (UIAutomationCore.h), for the
/// three kinds the app uses (D474 (2), D475; docs/phase-8a-design.md 15.1.3, 15.1.4). The Windows
/// backend casts it to UI Automation's enum: the values are the mapping.
/// </summary>
public enum SpeechProcessing
{
    /// <summary>Said at once; replaces what is being said of the same activity.</summary>
    ImportantMostRecent = 1,

    /// <summary>Said in its turn, every one of the activity.</summary>
    All = 2,

    /// <summary>Said in its turn; a newer one of the activity replaces it unsaid.</summary>
    MostRecent = 3,
}

/// <summary>
/// One text for a screen reader (docs/phase-8a-design.md 15.1.3): the element's own words, the
/// activity that groups it (<see cref="SpeechActivities"/>), how it treats the activity's earlier
/// texts, and whether it waits, held, for its window to come to the front (15.1.4's foreground rule)
/// instead of being dropped.
/// </summary>
/// <param name="Text">The words, as the element shows them or as its peer names it; never logged (15.1.8).</param>
/// <param name="ActivityId">UI Automation's <c>activityId</c>: one of <see cref="SpeechActivities"/>.</param>
/// <param name="Processing">How the text treats the activity's earlier ones.</param>
/// <param name="WaitsForFront">Held until the window is in front, instead of dropped (the first-run screen's G1 to G4).</param>
public readonly record struct SpeechRequest(
    string Text, string ActivityId, SpeechProcessing Processing, bool WaitsForFront = false);

/// <summary>
/// The activity ids (UI Automation's <c>activityId</c>), one per element that speaks
/// (docs/phase-8a-design.md 15.1.3, 15.1.4). The real-window pass's expectations write them out
/// again (<c>Phase8aExpectations.U.Activities</c>), and a test holds the two equal.
/// </summary>
public static class SpeechActivities
{
    /// <summary>The status bar's operation text (S1 to S5); measured on 2026-11-29.</summary>
    public const string OperationStatus = "VisualCommit.OperationStatus";

    /// <summary>The graph's selected row moved with the focus elsewhere (R8); measured on 2026-11-29.</summary>
    public const string GraphRow = "VisualCommit.GraphRow";

    /// <summary>The command palette's highlighted entry, or "No matches" (P1 to P4).</summary>
    public const string Palette = "VisualCommit.Palette";

    /// <summary>The first-run screen's title and body (G1, G2, G4).</summary>
    public const string GitSetup = "VisualCommit.GitSetup";

    /// <summary>The first-run screen's error line (G3).</summary>
    public const string GitSetupError = "VisualCommit.GitSetupError";

    /// <summary>The single-instance notice's status (N1).</summary>
    public const string InstanceNotice = "VisualCommit.InstanceNotice";
}

/// <summary>What became of a request (docs/phase-8a-design.md 15.1.3, 15.3.4, 15.8.3).</summary>
public enum SpeechOutcome
{
    /// <summary>Raised once, its HRESULT non-negative, and done with, whether or not UI Automation consulted the raise (15.13.2).</summary>
    Raised,

    /// <summary>The window has no backend, or the element is in no window: nothing was asked.</summary>
    NoBackend,

    /// <summary>An empty or white text: nothing to say.</summary>
    Empty,

    /// <summary>The window is not in front: dropped.</summary>
    NotInFront,

    /// <summary>
    /// Held: for the front, queued behind a raise under way, or left unraised behind a walk that a
    /// withdrawal made during a raise stopped (15.8.2).
    /// </summary>
    Held,

    /// <summary>The raise answered a failing HRESULT; the backend has latched.</summary>
    Refused,

    /// <summary>The raise, or a read the backend needed, threw; the backend has latched.</summary>
    Failed,
}
