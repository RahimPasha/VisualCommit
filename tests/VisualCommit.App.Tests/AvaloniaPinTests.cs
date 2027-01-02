using System.Reflection;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The pin of Avalonia's version (D474; docs/phase-8a-design.md 15.1.9): the screen reader's route
/// rests on Avalonia 12.1.3's own code, read at its tag, which the headless tests cannot hold, and so
/// do D485's repair of a focus event's route (15.11) and D487's hook of the window procedure (15.9). An
/// upgrade fails here first, on every CI job, and the message lists what to read again at the new
/// tag; the cold listener's head and the report's real-window text name this pin, so that a failure
/// of <c>Cold_rows</c>, <c>Cold_tab_switch</c> or <c>Fallback_live_regions</c> after an upgrade sends
/// the reader to the same list.
/// </summary>
public sealed class AvaloniaPinTests
{
    /// <summary>The version D474's route was read at.</summary>
    private const string PinnedVersion = "12.1.3";

    private const string Failure =
        "Avalonia is no longer 12.1.3. D474's route rests on its code: read again, at the new tag, " +
        "AutomationNode.GetOrCreate and RootAutomationNode.OnRootFocusChanged (Windows), RootAtSpiNode " +
        "and AtSpiNode's children (Linux), AvnAutomationPeer (macOS), ControlAutomationPeer's parent and " +
        "children, WindowBaseAutomationPeer.OnFocusChanged, KeyboardDevice.SetFocusedElement, " +
        "FocusManager.FocusCore's answer and its focus in a press's tunnel, TabNavigation's Once groups " +
        "and the dispatcher's pending-input rule (docs/phase-8a-design.md 15.1.2). D485's repair of a focus " +
        "event's route rests on it too: with AutomationRoute.MendAtEveryFocus's call in App's static constructor " +
        "and the graph peer's mend in GetParentCore turned off, ResolverFocusReturnTests' G1, G1b and H and " +
        "AutomationRouteTests' R1 tell whether Avalonia still takes a hidden control's peer its parent " +
        "(15.11.8, item 5); and D487's release at the front rests on Win32Properties.AddWndProcHookCallback " +
        "and the top-level window's WM_NCACTIVATE (15.9)";

    [Fact]
    public void Avalonia_is_the_version_the_screen_readers_route_was_read_at()
    {
        var version = typeof(Avalonia.Controls.Control).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        // 12.1.3 itself, or 12.1.3 with build metadata or a pre-release label; never 12.1.30.
        var pinned = version is not null
            && (version == PinnedVersion
                || version.StartsWith(PinnedVersion + "+", StringComparison.Ordinal)
                || version.StartsWith(PinnedVersion + "-", StringComparison.Ordinal));
        Assert.True(pinned, $"{Failure}. (Avalonia.Controls' informational version: {version ?? "none"}.)");
    }
}
