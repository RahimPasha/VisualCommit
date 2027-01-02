using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using VisualCommit.Core.Git;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.VisualTests.Phase8a;

/// <summary>
/// The first-run screen in the shell, no picture (docs/phase-8a-design.md 5.4, 15.13.2's S4; D490): in
/// each state, at 1100×700 and at 1000×560, no text is cut off; the screen is a group, not focusable,
/// whose automation name is its message as it shows (the title, the body, the path when it shows one)
/// and which has no help text, so that a screen reader speaks the message as the focus's context when
/// the focus comes onto its first button; "Check again" is still described by the title. One app start
/// per state, the fake probe's answer and guidance the state's.
/// </summary>
public sealed class GitSetupShellTests : Phase8aChecks
{
    public static TheoryData<string> States =>
    [
        "missing on windows", "missing on macos without the tools", "missing on ubuntu", "missing on alpine", "chosen gone", "chosen gone, no candidate",
        "too old on windows", "too old on macos", "config fault", "not started", "macos tools broken", "helper missing",
    ];

    [AvaloniaTheory]
    [MemberData(nameof(States))]
    public async Task Each_state_fits_at_both_sizes_and_the_screen_is_a_group_named_by_its_message(string state)
    {
        using var data = new TempDirectory("phase8a gitsetup");
        var (probe, helper, title, body, path, guidance) = Setup(state);
        if (state.StartsWith("chosen", StringComparison.Ordinal))
        {
            new VisualCommit.App.Services.JsonSettingsStore(Path.Combine(data.Path, "settings.json")).Update(settings => settings with { GitExecutable = F.Chosen });
        }

        using var app = await StartEmptyAsync(data, gitProbe: probe, askPassHelper: helper);
        await app.WaitForGitSetupAsync(guidance: guidance);

        var view = app.GitSetupView();
        Assert.Equal(title, app.GitSetupText(F.TitleId));
        Assert.Equal(body, app.GitSetupText(F.BodyId));
        Assert.Equal(path, app.GitSetupText(F.PathId));
        var message = GitSetupStartFocusTests.ScreenMessage(title, body, path);
        Assert.Equal(message, AutomationProperties.GetName(view));
        Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(view)), $"The screen has the help text \"{AutomationProperties.GetHelpText(view)}\".");
        Assert.False(view.Focusable);
        var screen = ClientWalk.Find(ClientWalk.Reach(app.Window), F.ScreenId)
            ?? throw new InvalidOperationException("A client walking down from the window does not reach the first-run screen.");
        Assert.Equal(
            (AutomationControlType.Group, "group", message, string.Empty, false),
            (screen.GetAutomationControlType(), screen.GetLocalizedControlType(), screen.GetName(), screen.GetHelpText(), screen.IsKeyboardFocusable()));
        Assert.Equal(title, ClientWalk.Find(ClientWalk.Reach(screen), F.CheckAgainId)?.GetHelpText());
        AssertNoClippedText(app);
        AssertInsideTheScreen(app);

        app.Window.Width = 1000;
        app.Window.Height = 560;
        app.Settle();
        app.MoveToNeutral();
        app.Settle();
        AssertNoClippedText(app);
        AssertInsideTheScreen(app);
    }

    /// <summary>
    /// A hovered link's text takes the accent made for a hovered background, and the accent again
    /// once the pointer has left (design 1.5: the accent is never text on a hover).
    /// </summary>
    [AvaloniaFact]
    public async Task A_hovered_links_text_takes_the_accent_made_for_the_hover_background()
    {
        using var data = new TempDirectory("phase8a gitsetup");
        var (probe, helper, _, _, _, guidance) = Setup("missing on macos without the tools");
        using var app = await StartEmptyAsync(data, gitProbe: probe, askPassHelper: helper);
        await app.WaitForGitSetupAsync(guidance: guidance);

        foreach (var id in new[] { F.MoreLinkId, F.GuideLinkId })
        {
            var link = (Button)app.GitSetupPart(id)!;
            var text = link.GetVisualDescendants().OfType<TextBlock>().First(block => block.IsEffectivelyVisible);
            Assert.Equal(F.AccentDark, ((ISolidColorBrush)text.Foreground!).Color);

            app.MoveMouse(link);
            app.Settle();
            Assert.True(link.IsPointerOver, $"{id} is not hovered.");
            Assert.Equal(F.AccentOnRowDark, ((ISolidColorBrush)text.Foreground!).Color);

            app.MoveToNeutral();
            app.Settle();
            Assert.Equal(F.AccentDark, ((ISolidColorBrush)text.Foreground!).Color);
        }
    }

    /// <summary>
    /// The title is a polite live region (D435; design 9.3.9, step 21) that a client which has read
    /// the screen hears: walking down from the window as a client does, it reaches the title, and a
    /// search that ends on another state raises one Name change there, to the new state's title,
    /// while one that ends on the same state raises none. The screen's live regions are the title and
    /// the error line, nothing else (the error line is hidden here, so the walk reaches the title
    /// alone): "Check again", whose text says "Checking…" while it searches, is none.
    /// </summary>
    [AvaloniaFact]
    public async Task The_title_is_a_polite_live_region_that_a_client_which_read_the_screen_hears_when_a_search_ends_on_another_state()
    {
        using var data = new TempDirectory("phase8a gitsetup");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing, FakeGitAnswer.TooOld(F.WindowsGit));
        using var app = await StartEmptyAsync(data, gitProbe: probe);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        var tooOld = string.Format(System.Globalization.CultureInfo.InvariantCulture, F.TooOldTitleFormat, F.TooOldVersion);
        var button = (Button)app.GitSetupPart(F.CheckAgainId)!;
        var reached = ScreenAsAClientReachesIt(app);
        Assert.Equal([F.TitleId], ClientWalk.LiveRegions(reached));
        var title = ClientWalk.Find(reached, F.TitleId)!;
        Assert.Equal(AutomationLiveSetting.Polite, title.GetLiveSetting());
        Assert.Equal(F.MissingTitle, title.GetName());
        using var titleNames = ShellDriver.RecordNameChanges(title);

        // A search that ends on another state: nothing while it runs, then the new title.
        var hold = probe.HoldNext();
        app.Click(button);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.Settle();
        Assert.Equal(F.Checking, app.GitSetupText(F.CheckAgainId));
        Assert.Equal(0, titleNames.Count);
        hold.Release();
        await CheckAgainEndedAsync(app, probe, 2, tooOld);

        Assert.Equal([((string?)F.MissingTitle, (string?)tooOld)], titleNames.Changes);

        // A search that ends on the same state: the title says nothing. (Held, as a real search
        // lasts: the fake's answer comes at once.)
        hold = probe.HoldNext();
        app.Click(button);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        hold.Release();
        await CheckAgainEndedAsync(app, probe, 3, tooOld);

        Assert.Equal(1, titleNames.Count);
        Assert.Equal([F.TitleId], ClientWalk.LiveRegions(ScreenAsAClientReachesIt(app)));
    }

    /// <summary>
    /// The error line is a polite live region (D435), hidden until Choose starts its check, and a
    /// client reaches only what is shown: a walk down from the window before Choose does not reach
    /// the line, whose "Checking…" comes as it shows, so that no client has the line when it says
    /// it. A client that walks while the line says "Checking…" reaches it there and hears the
    /// refusal: one Name change, from "Checking…" to why the file was refused. The screen's live
    /// regions are then the title and the error line.
    /// </summary>
    [AvaloniaFact]
    public async Task The_error_line_is_a_polite_live_region_that_a_client_which_reached_it_during_Chooses_check_hears_refuse_the_file()
    {
        using var data = new TempDirectory("phase8a gitsetup");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(wingetPath: null), FakeGitAnswer.Missing)
            .AnswerFor(F.Old, FakeGitAnswer.TooOld(F.Old, GitSource.Setting, F.TooOldVersion));
        using var app = await StartEmptyAsync(data, gitProbe: probe);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows, choose: F.ChooseGitExe);
        Assert.Null(ClientWalk.Find(ScreenAsAClientReachesIt(app), F.ErrorId));

        app.Folders.AnswerFile(F.Old);
        var hold = probe.HoldNext();
        app.Click(app.GitSetupPart(F.ChooseId)!);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.Settle();
        Assert.Equal(F.Checking, app.GitSetupText(F.ErrorId));
        var reached = ScreenAsAClientReachesIt(app);
        Assert.Equal([F.TitleId, F.ErrorId], ClientWalk.LiveRegions(reached));
        var error = ClientWalk.Find(reached, F.ErrorId)!;
        Assert.Equal(AutomationLiveSetting.Polite, error.GetLiveSetting());
        Assert.Equal(F.Checking, error.GetName());
        using var names = ShellDriver.RecordNameChanges(error);

        hold.Release();
        await app.WaitForAsync(() => app.GitSetupText(F.ErrorId) is { } text && text != F.Checking, "the refusal");
        app.Settle();

        var refusal = app.GitSetupText(F.ErrorId);
        Assert.Equal([((string?)F.Checking, refusal)], names.Changes);
        Assert.Equal(refusal, error.GetName());
    }

    /// <summary>The first-run screen's peers as a client reaches them now: walking down from the window to the screen, then below it.</summary>
    private static IReadOnlyList<AutomationPeer> ScreenAsAClientReachesIt(ShellDriver app) =>
        ClientWalk.Reach(ClientWalk.Find(ClientWalk.Reach(app.Window), "GitSetup")
            ?? throw new InvalidOperationException("A client walking down from the window does not reach the first-run screen."));

    /// <summary>Waits until the <paramref name="lookups"/>th search has ended on the state titled <paramref name="title"/>, "Check again" enabled again.</summary>
    private static async Task CheckAgainEndedAsync(ShellDriver app, FakeGitSetupProbe probe, int lookups, string title)
    {
        await app.WaitForAsync(
            () => probe.Lookups.Count == lookups && !app.Session.Shell.CheckGitAgainCommand.IsRunning
                && app.GitSetupText(F.TitleId) == title && app.GitSetupPart(F.CheckAgainId) is { IsEffectivelyEnabled: true },
            $"Check again to end on \"{title}\"");
        app.Settle();
    }

    /// <summary>Every part of the screen shown lies inside its width: nothing is pushed out of the graph area, where it would be cut off.</summary>
    private static void AssertInsideTheScreen(ShellDriver app)
    {
        var screen = app.BoundsOf(app.GitSetupView());
        foreach (var part in app.GitSetupView().GetVisualDescendants().OfType<StackPanel>().First().GetVisualDescendants().OfType<Control>().Where(control => control.IsEffectivelyVisible && control.Bounds.Width > 0))
        {
            var bounds = app.BoundsOf(part);
            Assert.True(bounds.Left >= screen.Left - 0.5 && bounds.Right <= screen.Right + 0.5, $"{part.GetType().Name} {part.Name} at {bounds} lies outside the screen at {screen}.");
        }
    }

    /// <summary>The state's probe and helper, and its title, body, path (null for none) and guidance as the screen shows them.</summary>
    private static (FakeGitSetupProbe Probe, string? Helper, string Title, string Body, string? Path, string Guidance) Setup(string state)
    {
        var windows = FakeGitSetupProbe.Windows();
        var tooOld = string.Format(System.Globalization.CultureInfo.InvariantCulture, F.TooOldTitleFormat, F.TooOldVersion);
        var tooOldBody = string.Format(System.Globalization.CultureInfo.InvariantCulture, F.TooOldBodyFormat, GitVersion.Minimum, F.TooOldVersion);
        return state switch
        {
            "missing on windows" => (new(windows, FakeGitAnswer.Missing), null, F.MissingTitle, F.MissingBodyWindows, null, F.MissingGuidanceWindows),
            "missing on macos without the tools" => (new(FakeGitSetupProbe.MacOS, FakeGitAnswer.CommandLineToolsMissing), null, F.MissingTitle, F.MissingBodyMacOS + F.MissingBodyMacOSToolsMissing, null, F.MissingGuidanceMacOSToolsMissing),
            "missing on ubuntu" => (new(FakeGitSetupProbe.Linux(FakeGitSetupProbe.Ubuntu), FakeGitAnswer.Missing), null, F.MissingTitle, F.MissingBodyLinux, null, string.Format(System.Globalization.CultureInfo.InvariantCulture, F.MissingGuidanceLinuxKnownFormat, F.UbuntuPrettyName)),
            "missing on alpine" => (new(FakeGitSetupProbe.Linux(FakeGitSetupProbe.Alpine), FakeGitAnswer.Missing), null, F.MissingTitle, F.MissingBodyLinux, null, F.MissingGuidanceLinuxUnknown),
            "chosen gone" => (new(windows, FakeGitAnswer.ChosenMissing(F.WindowsGit)), null, F.ChosenMissingTitle, F.ChosenMissingBody, F.Chosen, string.Format(System.Globalization.CultureInfo.InvariantCulture, F.ChosenMissingGuidanceFormat, F.WindowsGit)),
            "chosen gone, no candidate" => (new(windows, FakeGitAnswer.ChosenMissing(null)), null, F.ChosenMissingTitle, F.ChosenMissingBody, F.Chosen, F.ChosenMissingGuidanceNone),
            "too old on windows" => (new(windows, FakeGitAnswer.TooOld(F.WindowsGit)), null, tooOld, tooOldBody, F.WindowsGit, F.TooOldGuidanceWindows),
            "too old on macos" => (new(FakeGitSetupProbe.MacOS, FakeGitAnswer.TooOld(F.UnixGit)), null, tooOld, tooOldBody, F.UnixGit, F.TooOldGuidanceMacOS),
            "config fault" => (new(windows, FakeGitAnswer.ConfigFault(F.WindowsGit, F.DemoGitConfig, 1)), null, F.NotWorkingTitle, F.NotWorkingBody, F.WindowsGit, string.Format(System.Globalization.CultureInfo.InvariantCulture, F.ConfigFaultGuidanceFormat, 1, F.DemoGitConfig)),
            "not started" => (new(windows, FakeGitAnswer.NotStarted(F.WindowsGit)), null, F.NotWorkingTitle, string.Format(System.Globalization.CultureInfo.InvariantCulture, F.NotStartedBodyFormat, F.NotStartedMessage), F.WindowsGit, F.NotWorkingGuidanceWindows),
            "macos tools broken" => (new(FakeGitSetupProbe.MacOS, FakeGitAnswer.NotWorking(F.UnixGit, F.ToolsBrokenWords, 1)), null, F.NotWorkingTitle, F.NotWorkingBody, F.UnixGit, F.NotWorkingGuidanceMacOSToolsBroken),
            _ => (new(windows, FakeGitAnswer.RealAt(F.WindowsGit)), F.MissingHelper, F.HelperMissingTitle, F.HelperMissingBody, F.MissingHelper, F.HelperMissingGuidance),
        };
    }
}
