using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Services;
using VisualCommit.App.ViewModels;
using VisualCommit.App.Views;
using VisualCommit.App.Views.Shell;
using VisualCommit.Core.Git;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.VisualTests.Phase8a;

/// <summary>
/// The first-run screen's start focus (D490; docs/phase-8a-design.md 15.13.2's S1 to S3 and G1 as
/// amended, 15.13.4): when the screen first shows in a window in which nothing has had the keyboard
/// focus, its first button takes it, without the keyboard's frame, once, and the showing is told by
/// that focus alone, nothing announced; a focus placed before, the palette, a later showing and a
/// switch of tabs keep the focus where it is, and then the title and body are announced once; a
/// window that is not active gets the focus once it is active. The log says each start focus by the
/// button's id, or at Debug why none was given, never with a word of the screen. Through
/// <see cref="FakeGitSetupProbe"/>, with the window's backend a <see cref="RecordingSpeech"/> from its
/// start. No picture.
/// </summary>
public sealed class GitSetupStartFocusTests : Phase8aChecks
{
    /// <summary>The log's lines of the start focus: the level and the message, which is all a line holds after the time.</summary>
    private static readonly Regex StartFocusLine = new(@"\[(?<level>[A-Z]{3})\] (?<message>Start focus: .*)$", RegexOptions.CultureInvariant);

    /// <summary>Design 5.3's table: each screen state, as its set-up names it, and the first button it shows, which takes the focus at a start.</summary>
    public static TheoryData<string, string> FirstButtons => new()
    {
        { "missing on windows, winget", F.WingetId },
        { "missing on windows, no winget", F.DownloadId },
        { "chosen gone, another found", F.ChooseId },
        { "chosen gone, none found", F.WingetId },
        { "too old, found", F.WingetId },
        { "too old, chosen", F.DownloadId },
        { "not working", F.DownloadId },
        { "config fault", F.DownloadId },
        { "macos, tools missing", F.CltId },
        { "macos, missing", F.ChooseId },
        { "linux", F.ChooseId },
        { "helper missing", F.CheckAgainId },
    };

    /// <summary>
    /// At a start the state's first button has the keyboard focus, without the keyboard's frame (S1,
    /// S3): the one focus of the window up to the look, given by the start focus, which the log says
    /// at Info by the button's id; nothing of the screen is announced (G1 as amended).
    /// </summary>
    [AvaloniaTheory]
    [MemberData(nameof(FirstButtons))]
    public async Task At_a_start_the_first_button_of_each_state_takes_the_focus_without_the_frame_and_nothing_is_announced(string state, string first)
    {
        using var data = new TempDirectory("phase8a start focus");
        var (probe, helper, chosen) = Setup(state);
        if (chosen)
        {
            new JsonSettingsStore(Path.Combine(data.Path, "settings.json")).Update(settings => settings with { GitExecutable = F.Chosen });
        }

        var recorder = new RecordingSpeech();
        using var focus = GotFocusLog.Start();
        using var app = await StartEmptyAsync(data, gitProbe: probe, askPassHelper: helper, speech: recorder);
        await app.WaitForGitSetupAsync();

        Assert.Equal(first, app.GitSetupButtonIds()[0]);
        Assert.True(app.FocusedAutomationId() == first, $"At the start the focus is on {app.DescribeFocus()}, not {first}.");
        Assert.False(app.FocusVisible, $"{first} has the keyboard's frame at the start.");
        Assert.Equal([first], focus.IdsIn(app.Window));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));
        Assert.Equal([("INF", StartFocus(first))], StartFocusLines(app));
    }

    /// <summary>
    /// Two tabs restored while git is missing, the second active: both opens fail and show the screen,
    /// and the focus is given once, to the active tab's screen's first button; nothing is announced.
    /// </summary>
    [AvaloniaFact]
    public async Task Two_restored_tabs_give_the_focus_once_to_the_active_tabs_screen()
    {
        using var data = new TempDirectory("phase8a start focus");
        using var first = new TempDirectory("phase8a start focus restored");
        using var second = new TempDirectory("phase8a start focus restored");
        var recorder = new RecordingSpeech();
        using var focus = GotFocusLog.Start();
        using var app = ShellDriver.StartWithTabs(data.Path, [first.Path, second.Path], activeTab: 1, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing), speech: recorder);
        await app.WaitUntilReadyAsync();
        var shell = app.Session.Shell;
        await app.WaitForAsync(() => shell.Tabs.Count == 2 && shell.Tabs.All(tab => tab.FailedPath is not null && !tab.IsOpening), "both restored tabs to fail to open");
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);

        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.True(app.FocusedAutomationId() == F.WingetId, $"After the restores the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        Assert.True(app.FocusIsWithin(app.GitSetupView()), "The focused button is not the shown screen's.");
        Assert.False(app.FocusVisible);
        Assert.Equal([F.WingetId], focus.IdsIn(app.Window));
        Assert.Equal([("INF", StartFocus(F.WingetId))], StartFocusLines(app));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));
    }

    /// <summary>
    /// F6 pressed while the start's search is held places the focus before the screen shows: it stays
    /// there, no start focus is given and nothing of it is logged, and the showing is announced once,
    /// its title and then its body, each <c>GitSetup</c>, All, held for the front.
    /// </summary>
    [AvaloniaFact]
    public async Task A_focus_placed_before_the_screen_shows_stays_and_the_showing_is_announced_once()
    {
        using var data = new TempDirectory("phase8a start focus");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing);
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.PressF6();
        app.Settle();
        var placed = app.FocusedElement;
        Assert.True(placed is Visual and not TopLevel, $"F6 placed no focus: it is on {app.DescribeFocus()}.");

        hold.Release();
        await app.WaitUntilReadyAsync();
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);

        Assert.True(ReferenceEquals(app.FocusedElement, placed), $"The focus F6 placed moved to {app.DescribeFocus()}.");
        Assert.False(app.FocusIsWithin(app.GitSetupView()));
        Assert.Equal([Showing(F.MissingTitle), Showing(F.MissingBodyWindows)], recorder.Of(SpeechActivities.GitSetup));
        Assert.DoesNotContain(StartFocusLines(app), line => line.Level == "INF");
    }

    /// <summary>The palette opened while the start's search is held keeps its box focused as the screen shows; the showing is announced once.</summary>
    [AvaloniaFact]
    public async Task The_palette_open_as_the_screen_shows_keeps_its_focus_and_the_showing_is_announced_once()
    {
        using var data = new TempDirectory("phase8a start focus");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing);
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.PressPalette();
        await app.WaitForAsync(() => app.IsPaletteOpen && app.PaletteBox.IsFocused, "the palette with its box focused");

        hold.Release();
        await app.WaitUntilReadyAsync();
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);

        Assert.True(app.IsPaletteOpen && app.PaletteBox.IsFocused, $"With the screen shown the palette's box lost the focus to {app.DescribeFocus()}.");
        Assert.Equal([Showing(F.MissingTitle), Showing(F.MissingBodyWindows)], recorder.Of(SpeechActivities.GitSetup));
        Assert.DoesNotContain(StartFocusLines(app), line => line.Level == "INF");
    }

    /// <summary>
    /// The window made inactive (Alt+Tab: the platform's Deactivated, then LostFocus) while the start's
    /// search is held: the screen shows and nothing is focused or announced while it is inactive; once
    /// it is active again its first button has the focus, without the frame, and nothing is announced.
    /// </summary>
    [AvaloniaFact]
    public async Task A_window_that_is_not_active_gets_the_start_focus_once_it_is_active_and_nothing_is_announced()
    {
        using var data = new TempDirectory("phase8a start focus");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing);
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var focus = GotFocusLog.Start();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        PlatformCallback(app.Window, "Deactivated")();
        PlatformCallback(app.Window, "LostFocus")();
        Assert.False(app.Window.IsActive, "The window is still active after its platform reported it deactivated.");

        hold.Release();
        await app.WaitUntilReadyAsync();
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        Assert.True(app.FocusedElement is null, $"While the window is inactive the focus was given to {app.DescribeFocus()}.");
        Assert.Empty(focus.IdsIn(app.Window));
        Assert.Empty(StartFocusLines(app));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));

        PlatformCallback(app.Window, "Activated")();
        app.Settle();

        Assert.True(app.FocusedAutomationId() == F.WingetId, $"Once active the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        Assert.False(app.FocusVisible);
        Assert.Equal([F.WingetId], focus.IdsIn(app.Window));
        Assert.Equal([("INF", StartFocus(F.WingetId))], StartFocusLines(app));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));
    }

    /// <summary>
    /// The window made inactive between the start focus (at Loaded) and the showing's decision (at
    /// Background), as a click into another window just after the screen shows would make it: the
    /// platform's Deactivated and LostFocus, handled as input is, take the focus from the first button.
    /// The decision waits for the window's activation, as the focus moves do, and reads the focus that
    /// Avalonia gives back then: the first button's, so nothing is announced, neither while the window
    /// is inactive nor once it is active again, and the message is not told twice (docs/phase-8a-design.md
    /// 15.13.2's G1 as amended, 15.13.6's (d)).
    /// </summary>
    [AvaloniaFact]
    public async Task A_deactivation_between_the_start_focus_and_the_decision_announces_nothing()
    {
        using var data = new TempDirectory("phase8a start focus");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing);
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        var window = app.Window;
        var deactivations = 0;

        // At the start focus's GotFocus, inside its look: the deactivation posted at Input, which runs
        // after the look's Loaded job and before the decision's Background job. Only this test's window.
        using (InputElement.GotFocusEvent.AddClassHandler<Button>(
            (button, e) =>
            {
                if (deactivations == 0 && ReferenceEquals(e.Source, button) && ReferenceEquals(TopLevel.GetTopLevel(button), window)
                    && AutomationProperties.GetAutomationId(button) == F.WingetId)
                {
                    deactivations++;
                    Dispatcher.UIThread.Post(
                        () =>
                        {
                            PlatformCallback(window, "Deactivated")();
                            PlatformCallback(window, "LostFocus")();
                        },
                        DispatcherPriority.Input);
                }
            },
            RoutingStrategies.Bubble,
            handledEventsToo: true))
        {
            hold.Release();
            await app.WaitUntilReadyAsync();
            await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        }

        Assert.Equal(1, deactivations);
        Assert.False(window.IsActive, "The window is still active after its platform reported it deactivated.");
        Assert.True(app.FocusedElement is null, $"While the window is inactive the focus is on {app.DescribeFocus()}.");
        Assert.Equal([("INF", StartFocus(F.WingetId))], StartFocusLines(app));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));

        PlatformCallback(window, "Activated")();
        app.Settle();

        Assert.True(app.FocusedAutomationId() == F.WingetId, $"Once active the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        Assert.False(app.FocusVisible);
        Assert.Equal([("INF", StartFocus(F.WingetId))], StartFocusLines(app));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));
    }

    /// <summary>
    /// A later showing, "Details…" after "Continue without it", gives no start focus: the focus stays
    /// outside the screen, where the click left it, the log holds the start's one line, and the
    /// showing is announced once, its title then its body.
    /// </summary>
    [AvaloniaFact]
    public async Task Details_after_Continue_without_it_gives_no_start_focus_and_announces_the_showing_once()
    {
        using var data = new TempDirectory("phase8a start focus");
        var recorder = new RecordingSpeech();
        using var app = await StartEmptyAsync(data, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit)), askPassHelper: F.MissingHelper, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        Assert.Equal(F.CheckAgainId, app.FocusedAutomationId());
        Assert.Equal([("INF", StartFocus(F.CheckAgainId))], StartFocusLines(app));

        app.Click(app.GitSetupPart(F.ContinueId)!);
        await app.WaitForAsync(() => !app.ShowsGitSetupView(), "the screen to hide");
        app.Settle();
        var mark = recorder.Count;
        app.Click(app.FindByAutomationId(F.SetUpButtonId));
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);

        Assert.False(app.FocusIsWithin(app.GitSetupView()), $"After Details… the focus is on {app.DescribeFocus()}, inside the screen.");
        Assert.Equal([("INF", StartFocus(F.CheckAgainId))], StartFocusLines(app));
        Assert.Equal([Showing(F.HelperMissingTitle), Showing(F.HelperMissingBody)], recorder.Since(mark));
    }

    /// <summary>
    /// A search started by the settings screen while git does not work, ending on another state of the
    /// screen: the start's focus on the chosen too-old git's first button, Download; the settings
    /// screen drops the choice ("Use the Git on the PATH") and saves; its search ends on Missing, whose
    /// first button is winget. The focus is where the settings screen gave it back, on Download, and
    /// the log holds the start's one line.
    /// </summary>
    [AvaloniaFact]
    public async Task A_search_from_the_settings_that_ends_on_another_state_gives_no_start_focus()
    {
        using var data = new TempDirectory("phase8a start focus");
        new JsonSettingsStore(Path.Combine(data.Path, "settings.json")).Update(settings => settings with { GitExecutable = F.Chosen });
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing)
            .AnswerFor(F.Chosen, FakeGitAnswer.TooOld(F.Chosen, GitSource.Setting, F.TooOldVersion));
        var recorder = new RecordingSpeech();
        using var app = await StartEmptyAsync(data, gitProbe: probe, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.TooOldGuidanceWindows);
        Assert.Equal(F.DownloadId, app.FocusedAutomationId());

        var dialog = await app.OpenSettingsAsync(SettingsOpening.Key);
        app.ChooseSection(SettingsSection.Git);
        await app.WaitForSettingsReadsAsync(dialog);
        var usePath = app.FindByAutomationId(app.TopDialogView!, F.ProgramUsePathId);
        usePath.BringIntoView();
        app.Settle();
        app.Click(usePath);
        await app.WaitForAsync(() => dialog.GitProgram.Choice is null, "the choice to be dropped");
        app.Click(app.FindByAutomationId(app.TopDialogView!, "ConfirmButton"));
        await app.WaitForAsync(() => dialog.IsClosed && app.SettingsDialog is null, "the settings screen to close after Save");
        await app.WaitForAsync(
            () => probe.Lookups.Count == 2 && !app.Session.Shell.CheckGitAgainCommand.IsRunning && app.GitSetupText(F.TitleId) == F.MissingTitle,
            "the settings' search to end on Missing");
        app.Settle();

        Assert.Equal(F.WingetId, app.GitSetupButtonIds()[0]);
        Assert.True(app.FocusedAutomationId() == F.DownloadId, $"After the settings' search the focus is on {app.DescribeFocus()}, not {F.DownloadId}.");
        Assert.Equal([("INF", StartFocus(F.DownloadId))], StartFocusLines(app));
    }

    public static TheoryData<string> FocusesAtSwitch => ["nothing", "graph area", "outside the regions"];

    /// <summary>
    /// The screen's state set by a search while a repository tab is shown (its view not made yet), then
    /// Ctrl+Tab to the empty tab, which shows it: G1 is decided after the turn's focus moves. With
    /// nothing focused since the window opened, the start focus gives its first button the focus and
    /// nothing is announced; with the focus in the graph area, the switch gives the graph area's target,
    /// the same button, the focus (D462), no start focus is given and nothing is announced; with the
    /// focus outside the regions, it stays there and the title and body are announced once.
    /// </summary>
    [AvaloniaTheory]
    [MemberData(nameof(FocusesAtSwitch))]
    public async Task The_showing_at_a_switch_of_tabs_is_decided_after_the_turns_focus_moves(string focusAtSwitch)
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("phase8a start focus");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit), FakeGitAnswer.TooOld(F.WindowsGit));
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path, null], gitProbe: probe, speech: recorder);
        await app.WaitForRepositoryAsync();
        var shell = app.Session.Shell;
        await shell.CheckGitAgainCommand.ExecuteAsync(null);
        app.Settle();
        Assert.True(app.GitSetupScreen.IsShown, "The search did not end on the screen's state.");
        Assert.Empty(app.Window.GetVisualDescendants().OfType<GitSetupView>());
        Control? outside = null;
        switch (focusAtSwitch)
        {
            case "graph area":
                app.GraphControl().Focus(NavigationMethod.Tab);
                app.Settle();
                Assert.Equal(KeyRegionRole.GraphArea, app.FocusedRegion());
                break;
            case "outside the regions":
                outside = app.FindByAutomationId("SettingsButton");
                Assert.True(outside.Focus(NavigationMethod.Tab), "The settings button takes no focus.");
                app.Settle();
                Assert.Equal(KeyRegionRole.None, app.FocusedRegion());
                break;
            default:
                Assert.Null(app.FocusedElement);
                break;
        }

        var mark = recorder.Count;
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        var tooOld = string.Format(CultureInfo.InvariantCulture, F.TooOldTitleFormat, F.TooOldVersion);
        var tooOldBody = string.Format(CultureInfo.InvariantCulture, F.TooOldBodyFormat, GitVersion.Minimum, F.TooOldVersion);
        await app.WaitForGitSetupAsync(guidance: F.TooOldGuidanceWindows);

        if (outside is not null)
        {
            Assert.True(ReferenceEquals(app.FocusedElement, outside), $"After the switch the focus is on {app.DescribeFocus()}, not the settings button.");
            Assert.Equal([Showing(tooOld), Showing(tooOldBody)], recorder.Since(mark));
            Assert.Empty(StartFocusLines(app));
            return;
        }

        Assert.True(app.FocusedAutomationId() == F.WingetId, $"After the switch the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        Assert.Empty(recorder.Since(mark));
        Assert.Equal(focusAtSwitch == "nothing" ? [("INF", StartFocus(F.WingetId))] : [], StartFocusLines(app));
    }

    /// <summary>
    /// The look runs at Loaded (docs/phase-8a-design.md 15.13.2's S1, 15.13.9): a job at the
    /// dispatcher's default priority, where Avalonia's bridge answers a client's call, posted as the
    /// screen comes to show (the switch to the empty tab, nothing focused since the window opened)
    /// runs after the layout and the look, and finds the start focus given. (A look at Background would
    /// run after such a call, which would find no focus.)
    /// </summary>
    [AvaloniaFact]
    public async Task A_call_at_the_default_priority_as_the_screen_shows_finds_the_start_focus_given()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("phase8a start focus");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit), FakeGitAnswer.TooOld(F.WindowsGit));
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path, null], gitProbe: probe, speech: recorder);
        await app.WaitForRepositoryAsync();
        var shell = app.Session.Shell;
        await shell.CheckGitAgainCommand.ExecuteAsync(null);
        app.Settle();
        Assert.True(app.GitSetupScreen.IsShown, "The search did not end on the screen's state.");
        Assert.Null(app.FocusedElement);

        // The switch by the shell's command (a key press of the headless window runs every job).
        shell.ActivateTabCommand.Execute(shell.Tabs[1]);
        string? focusedAtTheCall = "(the call did not run)";
        Dispatcher.UIThread.Post(() => focusedAtTheCall = app.FocusedAutomationId(), DispatcherPriority.Default);
        Dispatcher.UIThread.RunJobs(DispatcherPriority.Default);

        Assert.True(app.ShowsGitSetupView(), "The screen is not shown after the switch.");
        Assert.Equal(F.WingetId, focusedAtTheCall);
        app.Settle();
        Assert.Equal([("INF", StartFocus(F.WingetId))], StartFocusLines(app));
        Assert.Empty(recorder.Of(SpeechActivities.GitSetup));
    }

    /// <summary>
    /// The decision runs at Background, after input (15.13.2's G1 as amended): the focus moved out of
    /// the screen, to the filter box, by a job at Input posted from the start focus's GotFocus (a key or
    /// a click handled after the look), is where the decision finds it, and the showing is announced
    /// once, its title then its body. (A decision at Loaded would run before that input and leave the
    /// showing told by no channel.)
    /// </summary>
    [AvaloniaFact]
    public async Task A_focus_moved_out_of_the_screen_after_the_start_focus_and_before_the_decision_has_the_showing_announced()
    {
        using var data = new TempDirectory("phase8a start focus");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing);
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        var window = app.Window;
        var moves = 0;
        using (InputElement.GotFocusEvent.AddClassHandler<Button>(
            (button, e) =>
            {
                if (moves == 0 && ReferenceEquals(e.Source, button) && ReferenceEquals(TopLevel.GetTopLevel(button), window)
                    && AutomationProperties.GetAutomationId(button) == F.WingetId)
                {
                    moves++;
                    Dispatcher.UIThread.Post(() => app.FindByAutomationId("FilterBox").Focus(NavigationMethod.Unspecified), DispatcherPriority.Input);
                }
            },
            RoutingStrategies.Bubble,
            handledEventsToo: true))
        {
            hold.Release();
            await app.WaitUntilReadyAsync();
            await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        }

        Assert.Equal(1, moves);
        Assert.Equal("FilterBox", app.FocusedAutomationId());
        Assert.Equal([("INF", StartFocus(F.WingetId))], StartFocusLines(app));
        Assert.Equal([Showing(F.MissingTitle), Showing(F.MissingBodyWindows)], recorder.Of(SpeechActivities.GitSetup));
    }

    /// <summary>
    /// The lines of a look that gives no start focus, at Debug, with the reason and no word of the
    /// screen, the window made inactive as the screen shows so that the look waits: an element focused
    /// meanwhile ("an element has had the focus"; the showing then announced once), or the screen
    /// hidden meanwhile by "Continue without it" ("no button to take it"; nothing announced).
    /// </summary>
    [AvaloniaTheory]
    [InlineData("an element has had the focus")]
    [InlineData("no button to take it")]
    public async Task A_look_that_gives_no_start_focus_says_why_at_Debug(string reason)
    {
        using var data = new TempDirectory("phase8a start focus");
        var helperMissing = reason == "no button to take it";
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), helperMissing ? FakeGitAnswer.RealAt(F.WindowsGit) : FakeGitAnswer.Missing);
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, askPassHelper: helperMissing ? F.MissingHelper : null, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        PlatformCallback(app.Window, "Deactivated")();
        PlatformCallback(app.Window, "LostFocus")();
        hold.Release();
        await app.WaitUntilReadyAsync();
        await app.WaitForGitSetupAsync(guidance: helperMissing ? F.HelperMissingGuidance : F.MissingGuidanceWindows);
        Assert.Empty(StartFocusLines(app));

        if (helperMissing)
        {
            app.GitSetupScreen.ContinueCommand.Execute(null);
            await app.WaitForAsync(() => !app.ShowsGitSetupView(), "the screen to hide");
        }
        else
        {
            Assert.True(app.FindByAutomationId("FilterBox").Focus(NavigationMethod.Unspecified), "The filter takes no focus.");
        }

        app.Settle();
        PlatformCallback(app.Window, "Activated")();
        app.Settle();

        Assert.Equal([("DBG", $"Start focus: none ({reason}).")], StartFocusLines(app));
        Assert.False(app.FocusIsWithin(app.GitSetupView()), $"The focus is on {app.DescribeFocus()}, inside the screen.");
        Assert.Equal(
            helperMissing ? [] : [Showing(F.MissingTitle), Showing(F.MissingBodyWindows)],
            recorder.Of(SpeechActivities.GitSetup));
    }

    /// <summary>
    /// A window has one look (docs/phase-8a-design.md 13.1's ruling 131): a look that gave no focus ends
    /// the rule as one that gave it does. The window inactive as the screen shows, the screen hidden by
    /// "Continue without it" before the look, which says "no button to take it"; then the screen shown
    /// again by the status bar's command, with nothing focused since the window opened: no second look
    /// and no focus, the log holds the one Debug line, and the showing is announced once.
    /// </summary>
    [AvaloniaFact]
    public async Task A_look_that_gave_no_focus_is_the_windows_only_look_and_a_later_showing_is_announced()
    {
        using var data = new TempDirectory("phase8a start focus");
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit));
        var hold = probe.HoldNext();
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.Start(data.Path, gitProbe: probe, askPassHelper: F.MissingHelper, speech: recorder);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        PlatformCallback(app.Window, "Deactivated")();
        PlatformCallback(app.Window, "LostFocus")();
        hold.Release();
        await app.WaitUntilReadyAsync();
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        app.GitSetupScreen.ContinueCommand.Execute(null);
        await app.WaitForAsync(() => !app.ShowsGitSetupView(), "the screen to hide");
        app.Settle();
        PlatformCallback(app.Window, "Activated")();
        app.Settle();
        Assert.Equal([("DBG", "Start focus: none (no button to take it).")], StartFocusLines(app));
        Assert.Null(app.FocusedElement);
        var mark = recorder.Count;

        // "Details…" by the shell's command: a click would give the button the focus.
        app.Session.Shell.ShowGitSetupCommand.Execute(null);
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        app.Settle();

        Assert.Equal([("DBG", "Start focus: none (no button to take it).")], StartFocusLines(app));
        Assert.True(app.FocusedElement is null, $"The later showing gave the focus to {app.DescribeFocus()}.");
        Assert.Equal([Showing(F.HelperMissingTitle), Showing(F.HelperMissingBody)], recorder.Since(mark));
    }

    /// <summary>
    /// The screen's message as its automation name has it (S4): the title; then a full stop, a space and
    /// the body; then a space and the path, when the screen shows one.
    /// </summary>
    internal static string ScreenMessage(string title, string body, string? path = null) =>
        title + (body.Length > 0 ? ". " + body : string.Empty) + (string.IsNullOrEmpty(path) ? string.Empty : " " + path);

    /// <summary>A showing's text (G1 as amended): <c>GitSetup</c>, All, held for the front, said once.</summary>
    private static SpeechRequest Showing(string text) => new(text, SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    /// <summary>The Info line of a start focus given to <paramref name="id"/>.</summary>
    private static string StartFocus(string id) => $"Start focus: {id}.";

    /// <summary>The log's start-focus lines so far, each its level's label and its message.</summary>
    private static List<(string Level, string Message)> StartFocusLines(ShellDriver app) =>
        [.. app.LogLines()
            .Select(line => StartFocusLine.Match(line))
            .Where(match => match.Success)
            .Select(match => (match.Groups["level"].Value, match.Groups["message"].Value))];

    private static (FakeGitSetupProbe Probe, string? Helper, bool Chosen) Setup(string state)
    {
        var windows = FakeGitSetupProbe.Windows();
        return state switch
        {
            "missing on windows, winget" => (new(windows, FakeGitAnswer.Missing), null, false),
            "missing on windows, no winget" => (new(FakeGitSetupProbe.Windows(wingetPath: null), FakeGitAnswer.Missing), null, false),
            "chosen gone, another found" => (new(windows, FakeGitAnswer.ChosenMissing(F.WindowsGit)), null, true),
            "chosen gone, none found" => (new(windows, FakeGitAnswer.ChosenMissing(null)), null, true),
            "too old, found" => (new(windows, FakeGitAnswer.TooOld(F.WindowsGit)), null, false),
            "too old, chosen" => (new FakeGitSetupProbe(windows, FakeGitAnswer.Missing).AnswerFor(F.Chosen, FakeGitAnswer.TooOld(F.Chosen, GitSource.Setting, F.TooOldVersion)), null, true),
            "not working" => (new(windows, FakeGitAnswer.NotWorking(F.WindowsGit, "fatal: unable to read C:/Users/demo/.gitconfig: Permission denied")), null, false),
            "config fault" => (new(windows, FakeGitAnswer.ConfigFault(F.WindowsGit, F.DemoGitConfig, 1)), null, false),
            "macos, tools missing" => (new(FakeGitSetupProbe.MacOS, FakeGitAnswer.CommandLineToolsMissing), null, false),
            "macos, missing" => (new(FakeGitSetupProbe.MacOS, FakeGitAnswer.Missing), null, false),
            "linux" => (new(FakeGitSetupProbe.Linux(FakeGitSetupProbe.Ubuntu), FakeGitAnswer.Missing), null, false),
            "helper missing" => (new(windows, FakeGitAnswer.RealAt(F.WindowsGit)), F.MissingHelper, false),
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, "No such state."),
        };
    }

    /// <summary>
    /// The headless window's platform callback <paramref name="name"/> (Activated, Deactivated,
    /// LostFocus), read by reflection as <c>KeyboardPassTests</c> reads it: Avalonia does not let code
    /// outside it reach the callbacks.
    /// </summary>
    private static Action PlatformCallback(Window window, string name) =>
        window.PlatformImpl is { } impl && impl.GetType().FullName == "Avalonia.Headless.HeadlessWindowImpl"
            && impl.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public)?.GetValue(impl) is Action callback
            ? callback
            : throw new InvalidOperationException($"The window has no public {name} callback: not a headless window, or Avalonia.Headless changed.");

    /// <summary>
    /// Every element that takes the keyboard focus from the moment it is made, before any window of
    /// the test exists, with its window at that moment: a class handler of <c>GotFocus</c>, which runs
    /// once per focus change for the element that took it. Other tests' windows on the same UI thread
    /// are left out by <see cref="IdsIn"/>. Dispose it to stop.
    /// </summary>
    private sealed class GotFocusLog : IDisposable
    {
        private readonly List<(TopLevel? Window, string Id)> _focused = [];
        private readonly IDisposable _handler;

        private GotFocusLog()
        {
            _handler = InputElement.GotFocusEvent.AddClassHandler<InputElement>(
                (element, e) =>
                {
                    if (ReferenceEquals(e.Source, element))
                    {
                        _focused.Add((TopLevel.GetTopLevel(element), element is Control control ? AutomationProperties.GetAutomationId(control) ?? control.GetType().Name : element.GetType().Name));
                    }
                },
                RoutingStrategies.Bubble,
                handledEventsToo: true);
        }

        public static GotFocusLog Start() => new();

        /// <summary>The ids of the elements of <paramref name="window"/> that took the focus, in order (an element without one by its type).</summary>
        public IReadOnlyList<string> IdsIn(TopLevel window) => [.. _focused.Where(each => ReferenceEquals(each.Window, window)).Select(each => each.Id)];

        public void Dispose() => _handler.Dispose();
    }
}
