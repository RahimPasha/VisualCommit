using Avalonia.Automation.Peers;
using Avalonia.Headless.XUnit;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.VisualTests.Phase8a;

/// <summary>
/// The first-run screen's buttons in UI Automation's control view, no picture (D490;
/// docs/phase-8a-design.md 15.13.2 S4, 15.13.4): a screen reader says the focus's context, the first
/// of the focused element's ancestors in the control view that it does not pass over as layout, and
/// the cold listener judges that context on the desktop (<c>ColdHearing.StartFocusProblems</c> in
/// tests/VisualCommit.RealWindowTests, which passes over an unnamed Pane of the app's with no id,
/// <c>ColdHearing.IsPassedOver</c>). Windows' bridge gives a node the parent its peer gives and
/// answers its control element property from the peer, and UI Automation's control view walker skips
/// the nodes that are no control elements, so the peers tell the chain the desktop meets: from each
/// main button, the screen's own ScrollViewer, unnamed and with no id, then the screen
/// (<c>GitSetup</c>), itself a control element. The ScrollViewer's peer is of Avalonia's type
/// ScrollViewer, which Avalonia 12.1.3's Windows bridge gives UI Automation as a Pane (50033), as it
/// gives a Pane. The screen's type, name and help text are <see cref="GitSetupShellTests"/>' to hold.
/// </summary>
public sealed class GitSetupControlViewTests : Phase8aChecks
{
    /// <summary>
    /// Git missing on Windows with winget found, the cold listener's first-run start: each main button
    /// a client reaches walking down from the window has, as its ancestors in the control view up to
    /// the screen, the screen's ScrollViewer alone, unnamed, with no id and a Pane to UI Automation,
    /// and then the screen, a control element; the winget button, the screen's first, among them.
    /// </summary>
    [AvaloniaFact]
    public async Task Each_main_buttons_context_in_the_control_view_is_the_screen_past_its_scroll_viewer_alone()
    {
        using var data = new TempDirectory("phase8a gitsetup");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing);
        using var app = await StartEmptyAsync(data, gitProbe: probe);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);

        // As a client reaches them: a walk down from the window gives every peer on the way its parent.
        var reached = ClientWalk.Reach(app.Window);
        var buttons = F.ButtonOrder.Select(id => ClientWalk.Find(reached, id)).OfType<AutomationPeer>().ToList();
        Assert.Contains(F.WingetId, buttons.Select(button => button.GetAutomationId()));
        foreach (var button in buttons)
        {
            var chain = ControlViewAncestorsUpToTheScreen(button);
            Assert.True(
                chain.Count == 2
                && (chain[0].GetAutomationControlType() is AutomationControlType.ScrollViewer or AutomationControlType.Pane)
                && string.IsNullOrEmpty(chain[0].GetName())
                && string.IsNullOrEmpty(chain[0].GetAutomationId())
                && chain[1].GetAutomationId() == F.ScreenId,
                $"{button.GetAutomationId()}'s ancestors in the control view up to {F.ScreenId}: {string.Join("; ", chain.Select(Describe))}.");
        }
    }

    /// <summary>
    /// <paramref name="peer"/>'s ancestors in UI Automation's control view, nearest first, up to and
    /// including the screen (<c>GitSetup</c>), or up to the root when the screen is no control element
    /// above it: its parents in turn (<see cref="AutomationPeer.GetParent"/>), those that are no
    /// control elements skipped, as the control view walker skips their nodes.
    /// </summary>
    private static List<AutomationPeer> ControlViewAncestorsUpToTheScreen(AutomationPeer peer)
    {
        List<AutomationPeer> chain = [];
        for (var parent = peer.GetParent(); parent is not null; parent = parent.GetParent())
        {
            if (!parent.IsControlElement())
            {
                continue;
            }

            chain.Add(parent);
            if (parent.GetAutomationId() == F.ScreenId)
            {
                break;
            }
        }

        return chain;
    }

    /// <summary>A peer in the assertion's words: its id, control type and name.</summary>
    private static string Describe(AutomationPeer peer) =>
        $"{(string.IsNullOrEmpty(peer.GetAutomationId()) ? "(no id)" : peer.GetAutomationId())} ({peer.GetAutomationControlType()}) \"{peer.GetName()}\"";
}
