using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using VisualCommit.App.Accessibility;
using VisualCommit.App.ViewModels.GitSetup;
using VisualCommit.App.Views.Shell;
using VisualCommit.Core.Git;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.VisualTests.Phase8a;

/// <summary>
/// The first-run screen where the window announces (D474 (2), D490; docs/phase-8a-design.md 15.1.4's
/// G1 to G3, 15.1.5, 15.3.2, 15.3.3, 15.13.2's G1 as amended; the facts of 15.3.6, numbered as there,
/// and fact 26 of 15.8.5): a showing told by one channel, decided once the view is in the window and
/// shown and the turn's focus has moved: nothing when the focus is inside the screen (at a start its
/// first button takes it), else its title and body, held for the front, once; its texts withdrawn
/// when the screen hides; a search that ends on another state, its title, and one that ends where it
/// began, the title again (D489; 15.12.2's G4); Choose's error line on an activity of its own; nothing
/// for a switch of tabs. Through <see cref="FakeGitSetupProbe"/>, as <c>GitSetupShellTests</c> starts
/// the screen, with the window's backend a <see cref="RecordingSpeech"/> from its start. No picture.
/// </summary>
public sealed class GitSetupSpeechTests : Phase8aChecks
{
    private static string TooOldTitle => string.Format(CultureInfo.InvariantCulture, F.TooOldTitleFormat, F.TooOldVersion);

    private static string TooOldBody => string.Format(CultureInfo.InvariantCulture, F.TooOldBodyFormat, GitVersion.Minimum, F.TooOldVersion);

    /// <summary>
    /// Fact 1 (15.3.6; 15.13.2's S1 and G1 as amended): a start whose focus is given announces nothing:
    /// the screen's first button has the focus, and its group's name says the screen's message.
    /// </summary>
    [AvaloniaFact]
    public async Task A_start_whose_focus_is_given_announces_nothing()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        using var app = await StartEmptyAsync(data, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing), speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);

        Assert.True(app.FocusedAutomationId() == F.WingetId, $"At the start the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        Assert.Empty(recorder.Requests);
    }

    /// <summary>
    /// Fact 2 (15.3.6; G2, and 15.12.2's G4, D489): a search that ends on another state announces
    /// its title, MostRecent, held, once (G2 alone, no G4 beside it), and nothing while it runs; a
    /// search that ends on the state it began on announces the title again in the same shape, once
    /// for each search, where it announced nothing until the owner's second listen (Narrator says
    /// nothing at the focus given back to a button it is on).
    /// </summary>
    [AvaloniaFact]
    public async Task A_search_that_ends_on_another_state_announces_its_title_and_one_that_ends_on_the_same_state_the_title_again()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing, FakeGitAnswer.TooOld(F.WindowsGit));
        using var app = await StartEmptyAsync(data, gitProbe: probe, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        Assert.Empty(recorder.Requests);
        var button = (Button)app.GitSetupPart(F.CheckAgainId)!;
        var mark = recorder.Count;

        var hold = probe.HoldNext();
        app.Click(button);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.Settle();
        Assert.Equal(F.Checking, app.GitSetupText(F.CheckAgainId));
        Assert.Empty(recorder.Since(mark));
        hold.Release();
        await CheckAgainEndedAsync(app, probe, 2, TooOldTitle);
        Assert.Equal([TitleChange(TooOldTitle)], recorder.Since(mark));

        // The same state again: the title again (G4), once, and nothing while the search runs.
        mark = recorder.Count;
        hold = probe.HoldNext();
        app.Click(button);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.Settle();
        Assert.Empty(recorder.Since(mark));
        hold.Release();
        await CheckAgainEndedAsync(app, probe, 3, TooOldTitle);
        Assert.Equal([TitleChange(TooOldTitle)], recorder.Since(mark));

        // And once more for the next search: each press has its answer.
        mark = recorder.Count;
        hold = probe.HoldNext();
        app.Click(button);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        hold.Release();
        await CheckAgainEndedAsync(app, probe, 4, TooOldTitle);
        Assert.Equal([TitleChange(TooOldTitle)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 3 (15.3.6; G3): Choose's check announces "Checking…" in a turn of its own, then the
    /// refusal, each on the error line's activity, MostRecent, held.
    /// </summary>
    [AvaloniaFact]
    public async Task Choose_announces_Checking_and_then_the_refusal_on_the_error_lines_activity()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(wingetPath: null), FakeGitAnswer.Missing)
            .AnswerFor(F.Old, FakeGitAnswer.TooOld(F.Old, GitSource.Setting, F.TooOldVersion));
        using var app = await StartEmptyAsync(data, gitProbe: probe, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows, choose: F.ChooseGitExe);
        var mark = recorder.Count;

        app.Folders.AnswerFile(F.Old);
        var hold = probe.HoldNext();
        app.Click(app.GitSetupPart(F.ChooseId)!);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.Settle();
        Assert.Equal(F.Checking, app.GitSetupText(F.ErrorId));
        Assert.Equal([ErrorLine(F.Checking)], recorder.Since(mark));

        hold.Release();
        await app.WaitForAsync(() => app.GitSetupText(F.ErrorId) is { } text && text != F.Checking, "the refusal");
        app.Settle();
        var refusal = app.GitSetupText(F.ErrorId)!;
        Assert.StartsWith($"Git {F.TooOldVersion} at this path is too old", refusal, StringComparison.Ordinal);
        Assert.Equal([ErrorLine(F.Checking), ErrorLine(refusal)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 4 (15.3.6; 15.3.2): after a start that announced nothing (its focus given) and a refusal on
    /// the error line, a search that finds git hides the screen and announces nothing: neither the
    /// screen's going nor the error line the new state clears.
    /// </summary>
    [AvaloniaFact]
    public async Task When_git_is_found_the_screen_hides_and_announces_nothing_more()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(wingetPath: null), FakeGitAnswer.Missing, FakeGitAnswer.RealAt(F.WindowsGit))
            .AnswerFor(F.Old, FakeGitAnswer.TooOld(F.Old, GitSource.Setting, F.TooOldVersion));
        using var app = await StartEmptyAsync(data, gitProbe: probe, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows, choose: F.ChooseGitExe);
        Assert.Empty(recorder.Requests);

        app.Folders.AnswerFile(F.Old);
        app.Click(app.GitSetupPart(F.ChooseId)!);
        await app.WaitForAsync(() => app.GitSetupText(F.ErrorId) is { } text && text != F.Checking, "the refusal");
        app.Settle();
        var refusal = app.GitSetupText(F.ErrorId)!;
        Assert.Equal(ErrorLine(refusal), recorder.Last);
        var mark = recorder.Count;

        // The third lookup (Choose's probe the second) finds git.
        app.Click(app.GitSetupPart(F.CheckAgainId)!);
        await app.WaitForAsync(
            () => probe.Lookups.Count == 3 && !app.Session.Shell.CheckGitAgainCommand.IsRunning && !app.ShowsGitSetupView(),
            "the search to find git and the screen to hide");
        app.Settle();
        Assert.False(app.GitSetupScreen.IsShown);
        Assert.Null(app.GitSetupScreen.ErrorText);
        Assert.Empty(recorder.Since(mark));
    }

    /// <summary>Fact 5 (15.3.6; 15.3.2): with two empty tabs on the screen, a switch between them announces nothing, as the start, whose focus is given, did not.</summary>
    [AvaloniaFact]
    public async Task A_switch_to_another_tab_on_the_screen_announces_nothing()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        using var app = ShellDriver.StartWithTabs(data.Path, [null, null], gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing), speech: recorder);
        await app.WaitUntilReadyAsync();
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        var shell = app.Session.Shell;
        Assert.Empty(recorder.Requests);

        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.True(app.ShowsGitSetupView(), "The second empty tab does not show the screen.");
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        Assert.Empty(recorder.Requests);
    }

    /// <summary>
    /// Fact 6 (15.3.6; G1 as amended, 15.7.1 item 9): in the helper's state, whose start announces
    /// nothing ("Check again" takes the focus), "Continue without it" hides the screen and "Details…"
    /// shows it again with the focus on "Details…", outside the screen: its title and body, once.
    /// </summary>
    [AvaloniaFact]
    public async Task Details_after_Continue_without_it_announces_the_title_and_body_again()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        using var app = await StartEmptyAsync(data, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit)), askPassHelper: F.MissingHelper, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        Assert.Empty(recorder.Requests);
        var mark = recorder.Count;

        app.Click(app.GitSetupPart(F.ContinueId)!);
        await app.WaitForAsync(() => !app.ShowsGitSetupView(), "the screen to hide");
        app.Settle();
        Assert.Empty(recorder.Since(mark));

        app.Click(app.FindByAutomationId(F.SetUpButtonId));
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        Assert.Equal([Showing(F.HelperMissingTitle), Showing(F.HelperMissingBody)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 7 (15.3.6; 15.1.5): where the window announces, the title and the error line are no live
    /// regions, Off for a client that reached them, and their peers still raise each Name change, as
    /// <c>GitSetupShellTests</c> records them; without the backend both are polite again.
    /// </summary>
    [AvaloniaFact]
    public async Task Where_the_window_announces_the_title_and_error_line_are_no_live_regions_and_still_name_their_changes()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(wingetPath: null), FakeGitAnswer.Missing, FakeGitAnswer.TooOld(F.WindowsGit))
            .AnswerFor(F.Old, FakeGitAnswer.TooOld(F.Old, GitSource.Setting, F.TooOldVersion));
        using var app = await StartEmptyAsync(data, gitProbe: probe, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows, choose: F.ChooseGitExe);
        var titleBlock = (TextBlock)app.GitSetupPart(F.TitleId)!;
        var title = ClientWalk.Find(ScreenAsAClientReachesIt(app), F.TitleId)!;
        Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(titleBlock));
        Assert.Equal(AutomationLiveSetting.Off, title.GetLiveSetting());

        // The error line, reached while Choose checks: Off, and its refusal a Name change.
        app.Folders.AnswerFile(F.Old);
        var hold = probe.HoldNext();
        app.Click(app.GitSetupPart(F.ChooseId)!);
        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        app.Settle();
        var errorBlock = (TextBlock)app.GitSetupPart(F.ErrorId)!;
        var reached = ScreenAsAClientReachesIt(app);
        Assert.Empty(ClientWalk.LiveRegions(reached));
        var error = ClientWalk.Find(reached, F.ErrorId)!;
        Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(errorBlock));
        Assert.Equal(AutomationLiveSetting.Off, error.GetLiveSetting());
        using (var errorNames = ShellDriver.RecordNameChanges(error))
        {
            hold.Release();
            await app.WaitForAsync(() => app.GitSetupText(F.ErrorId) is { } text && text != F.Checking, "the refusal");
            app.Settle();
            Assert.Equal([((string?)F.Checking, app.GitSetupText(F.ErrorId))], errorNames.Changes);
        }

        // The title, a search ending on another state (the third lookup, Choose's probe the second):
        // one Name change.
        using (var titleNames = ShellDriver.RecordNameChanges(title))
        {
            app.Click(app.GitSetupPart(F.CheckAgainId)!);
            await CheckAgainEndedAsync(app, probe, 3, TooOldTitle);
            Assert.Equal([((string?)F.MissingTitle, (string?)TooOldTitle)], titleNames.Changes);
        }

        // Without the backend: polite again.
        Speech.UseBackend(app.Window, null);
        Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(titleBlock));
        Assert.Equal(AutomationLiveSetting.Polite, title.GetLiveSetting());
        Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(errorBlock));
        Assert.Equal(AutomationLiveSetting.Polite, error.GetLiveSetting());
    }

    /// <summary>
    /// Fact 8 (15.3.6; G1 as amended, 15.3.2): the screen's state set by a search while a repository
    /// tab is shown makes no view and announces nothing; the first switch to the empty tab, with the
    /// focus on the toolbar's settings button, outside the regions, where the switch leaves it,
    /// announces the title and the body, once; switching back and forth again, nothing. (With the
    /// focus in a region, or on nothing, the switch gives the screen's first button the focus and
    /// nothing is announced: <c>GitSetupStartFocusTests</c>.)
    /// </summary>
    [AvaloniaFact]
    public async Task A_screen_that_first_shows_while_a_repository_tab_is_active_is_announced_at_the_first_switch_to_an_empty_tab()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit), FakeGitAnswer.TooOld(F.WindowsGit));
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path, null], gitProbe: probe, speech: recorder);
        await app.WaitForRepositoryAsync();
        var shell = app.Session.Shell;
        var mark = recorder.Count;

        await shell.CheckGitAgainCommand.ExecuteAsync(null);
        app.Settle();
        Assert.True(app.GitSetupScreen.IsShown, "The search did not end on the screen's state.");
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        Assert.Empty(app.Window.GetVisualDescendants().OfType<GitSetupView>());
        Assert.Empty(recorder.Since(mark));
        var settings = app.FindByAutomationId("SettingsButton");
        Assert.True(settings.Focus(NavigationMethod.Tab), "The settings button takes no focus.");
        app.Settle();

        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        await app.WaitForGitSetupAsync(guidance: F.TooOldGuidanceWindows);
        Assert.True(ReferenceEquals(app.FocusedElement, settings), $"After the switch the focus is on {app.DescribeFocus()}, not the settings button.");
        Assert.Equal([Showing(TooOldTitle), Showing(TooOldBody)], recorder.Since(mark));

        app.PressCtrlTab();
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        app.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.Equal([Showing(TooOldTitle), Showing(TooOldBody)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 9 (15.3.6; 15.3.3, 15.13.3): when the screen's view is given its data context it is in no
    /// window yet (a handler of the test's reads its top level null there), and the start's showing is
    /// decided all the same, once the view is in the window and shown: its first button takes the
    /// start focus, which the log says, and nothing is announced. (Decided with no window, it would
    /// give no start focus and announce the title and body.)
    /// </summary>
    [AvaloniaFact]
    public async Task The_screens_showing_is_decided_once_its_view_is_in_the_window_not_when_its_data_context_comes()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var seen = new List<(GitSetupView View, TopLevel? TopLevel)>();
        ShellDriver app;
        using (StyledElement.DataContextProperty.Changed.AddClassHandler<GitSetupView>((view, change) =>
        {
            if (change.NewValue is GitSetupViewModel)
            {
                seen.Add((view, TopLevel.GetTopLevel(view)));
            }
        }))
        {
            app = await StartEmptyAsync(data, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing), speech: recorder);
        }

        using (app)
        {
            await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);

            // Other tests' views on the same UI thread are left out by their window.
            var mine = seen.Where(each => ReferenceEquals(TopLevel.GetTopLevel(each.View), app.Window)).ToList();
            Assert.NotEmpty(mine);
            Assert.All(mine, each => Assert.Null(each.TopLevel));
            Assert.True(app.FocusedAutomationId() == F.WingetId, $"At the start the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
            Assert.Contains(app.LogLines(), line => line.EndsWith($"[INF] Start focus: {F.WingetId}.", StringComparison.Ordinal));
            Assert.Empty(recorder.Requests);
        }
    }

    /// <summary>
    /// Fact 10 (15.3.6; G1 as amended, G2): two states applied to the screen while a showing's decision
    /// is pending, after the layout that showed it and before the dispatcher's Background job: the
    /// title and the body of the second state, All, in that order, and nothing of the first. The
    /// showing is the helper's state's, shown again by "Details…" (its command, with the focus left
    /// outside the screen by "Continue without it"); the two states come through the screen's own last
    /// step of a search (<see cref="GitSetupViewModel.ShowAsync"/>), which returns at once once the
    /// guidance is read.
    /// </summary>
    [AvaloniaFact]
    public async Task Two_states_in_one_turn_give_one_title_and_the_body_of_the_last()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        using var app = await StartEmptyAsync(data, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit)), askPassHelper: F.MissingHelper, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        Assert.Empty(recorder.Requests);
        app.Click(app.GitSetupPart(F.ContinueId)!);
        await app.WaitForAsync(() => !app.ShowsGitSetupView(), "the screen to hide");
        app.Settle();
        var mark = recorder.Count;

        // Details…: the screen shows again; the layout runs (the showing's decision posted), the decision not.
        app.Session.Shell.ShowGitSetupCommand.Execute(null);
        Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        Assert.True(app.ShowsGitSetupView(), "The screen is not shown after Details… and the layout.");
        Assert.Empty(recorder.Since(mark));

        // Two states, in this turn.
        GitVersion.TryParse(F.TooOldVersion, out var old);
        var tooOld = app.GitSetupScreen.ShowAsync(new GitDetection(GitAvailability.TooOld, F.WindowsGit, old, null) { Source = GitSource.Path }, null);
        var missing = app.GitSetupScreen.ShowAsync(new GitDetection(GitAvailability.NotFound, null, null, null), null);
        Assert.True(tooOld.IsCompletedSuccessfully && missing.IsCompletedSuccessfully, "The screen did not take the two states at once.");
        Assert.Equal(F.MissingTitle, app.GitSetupScreen.Title);
        Assert.Empty(recorder.Since(mark));

        app.Settle();
        Assert.Equal([Showing(F.MissingTitle), Showing(F.MissingBodyWindows)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 10 with the focus inside the screen as the showing's decision runs (15.13.2's G1 as amended:
    /// a title that changes while a showing's decision is pending waits for the decision): "Check
    /// again" focused after the layout that showed the screen, then the two states in that turn. The
    /// decision finds the focus inside, which tells the showing, and nothing is announced, neither the
    /// showing nor either state's title as a new title (G2), which would be a second channel.
    /// </summary>
    [AvaloniaFact]
    public async Task Two_states_while_a_decision_is_pending_with_the_focus_inside_announce_nothing()
    {
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        using var app = await StartEmptyAsync(data, gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit)), askPassHelper: F.MissingHelper, speech: recorder);
        await app.WaitForGitSetupAsync(guidance: F.HelperMissingGuidance);
        app.Click(app.GitSetupPart(F.ContinueId)!);
        await app.WaitForAsync(() => !app.ShowsGitSetupView(), "the screen to hide");
        app.Settle();
        var mark = recorder.Count;

        app.Session.Shell.ShowGitSetupCommand.Execute(null);
        Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        Assert.True(app.ShowsGitSetupView(), "The screen is not shown after Details… and the layout.");
        Assert.True(app.GitSetupPart(F.CheckAgainId)!.Focus(NavigationMethod.Unspecified), "Check again takes no focus.");

        GitVersion.TryParse(F.TooOldVersion, out var old);
        var tooOld = app.GitSetupScreen.ShowAsync(new GitDetection(GitAvailability.TooOld, F.WindowsGit, old, null) { Source = GitSource.Path }, null);
        var missing = app.GitSetupScreen.ShowAsync(new GitDetection(GitAvailability.NotFound, null, null, null), null);
        Assert.True(tooOld.IsCompletedSuccessfully && missing.IsCompletedSuccessfully, "The screen did not take the two states at once.");
        Assert.Equal(F.MissingTitle, app.GitSetupScreen.Title);

        app.Settle();
        Assert.True(app.FocusedAutomationId() == F.CheckAgainId, $"After the two states the focus is on {app.DescribeFocus()}, not {F.CheckAgainId}.");
        Assert.Empty(recorder.Since(mark));
    }

    /// <summary>
    /// A search that starts while a showing's decision is pending and ends after it on the same state
    /// (15.13.2's G1 as amended, 15.12.2's G4): the screen's state set by a search while a repository
    /// tab is shown, with nothing focused, then a switch to the empty tab, which shows it; after the
    /// layout and the start focus (at Loaded), a search is started in the same turn. The decision finds
    /// the focus on the first button, inside the screen, which tells the showing and counts as its title
    /// asked, so the search's end asks no title again (G4): nothing is announced.
    /// </summary>
    [AvaloniaFact]
    public async Task A_search_begun_while_a_decision_is_pending_whose_focus_tells_the_showing_asks_no_title_again()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("phase8a gitsetup speech");
        var recorder = new RecordingSpeech();
        var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit), FakeGitAnswer.TooOld(F.WindowsGit));
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path, null], gitProbe: probe, speech: recorder);
        await app.WaitForRepositoryAsync();
        var shell = app.Session.Shell;
        await shell.CheckGitAgainCommand.ExecuteAsync(null);
        app.Settle();
        Assert.True(app.GitSetupScreen.IsShown, "The search did not end on the screen's state.");
        Assert.Null(app.FocusedElement);
        var lookups = probe.Lookups.Count;
        var mark = recorder.Count;

        // The switch by the shell's command (a key press of the headless window runs every job), then
        // the layout and the Loaded jobs alone: the start focus given, the decision posted.
        shell.ActivateTabCommand.Execute(shell.Tabs[1]);
        Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        Assert.True(app.ShowsGitSetupView(), "The screen is not shown after the switch and the layout.");
        Assert.True(app.FocusedAutomationId() == F.WingetId, $"After the switch's Loaded jobs the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        var hold = probe.HoldNext();
        _ = shell.CheckGitAgainCommand.ExecuteAsync(null);
        Assert.True(shell.CheckGitAgainCommand.IsRunning, "The search did not start in the turn.");

        // The decision runs; the search is held.
        app.Settle();
        Assert.True(app.FocusedAutomationId() == F.WingetId, $"At the decision the focus is on {app.DescribeFocus()}, not {F.WingetId}.");
        Assert.Empty(recorder.Since(mark));

        await hold.Started.WaitAsync(ShellDriver.DefaultWaitTimeout, TestContext.Current.CancellationToken);
        hold.Release();
        await app.WaitForAsync(
            () => probe.Lookups.Count == lookups + 1 && !shell.CheckGitAgainCommand.IsRunning && app.GitSetupText(F.CheckAgainId) is { } text && text != F.Checking,
            "the search to end on the same state");
        app.Settle();
        Assert.Equal(TooOldTitle, app.GitSetupScreen.Title);
        Assert.Empty(recorder.Since(mark));
    }

    /// <summary>
    /// Fact 26 (15.8.5; 15.8.2, "Withdrawn"; 15.8.3's 3.8; the lead's ruling A, its fact 8): the screen
    /// withdraws its texts, the showing's and the error line's, in that order and in one call, when it
    /// hides, once git is found by Check again; a switch of tabs while it shows withdraws nothing, between
    /// two empty tabs and to a repository tab, where the view is hidden while the screen still shows (the
    /// tests' reader's F6).
    /// </summary>
    [AvaloniaFact]
    public async Task Hiding_the_screen_withdraws_its_texts_and_a_switch_of_tabs_does_not()
    {
        using (var data = new TempDirectory("phase8a gitsetup speech"))
        {
            var recorder = new RecordingSpeech();
            var probe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing, FakeGitAnswer.RealAt(F.WindowsGit));
            using var app = await StartEmptyAsync(data, gitProbe: probe, speech: recorder);
            await app.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
            Assert.Empty(recorder.Withdrawn);

            app.Click(app.GitSetupPart(F.CheckAgainId)!);
            await app.WaitForAsync(
                () => probe.Lookups.Count == 2 && !app.Session.Shell.CheckGitAgainCommand.IsRunning && !app.ShowsGitSetupView(),
                "the search to find git and the screen to hide");
            app.Settle();
            Assert.False(app.GitSetupScreen.IsShown);
            Assert.Equal([SpeechActivities.GitSetup, SpeechActivities.GitSetupError], recorder.Withdrawn);
            Assert.Equal(1, recorder.WithdrawCalls);
        }

        // Two empty tabs on the screen: switching between them withdraws nothing.
        using var tabsData = new TempDirectory("phase8a gitsetup speech");
        var tabsRecorder = new RecordingSpeech();
        using var tabs = ShellDriver.StartWithTabs(tabsData.Path, [null, null], gitProbe: new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.Missing), speech: tabsRecorder);
        await tabs.WaitUntilReadyAsync();
        await tabs.WaitForGitSetupAsync(guidance: F.MissingGuidanceWindows);
        var shell = tabs.Session.Shell;
        tabs.PressCtrlTab();
        Assert.Same(shell.Tabs[1], shell.ActiveTab);
        tabs.PressCtrlTab();
        Assert.Same(shell.Tabs[0], shell.ActiveTab);
        tabs.Settle();
        Assert.Empty(tabsRecorder.Withdrawn);
        Assert.Equal(0, tabsRecorder.WithdrawCalls);

        // A repository tab and an empty one (fact 8's set-up): the screen shown at the switch to the
        // empty tab, its view hidden at the switch back while the screen still shows, and shown again.
        using var repo = await Scenarios.OperationsAsync();
        using var mixedData = new TempDirectory("phase8a gitsetup speech");
        var mixedRecorder = new RecordingSpeech();
        var mixedProbe = new FakeGitSetupProbe(FakeGitSetupProbe.Windows(), FakeGitAnswer.RealAt(F.WindowsGit), FakeGitAnswer.TooOld(F.WindowsGit));
        using var mixed = ShellDriver.StartWithTabs(mixedData.Path, [repo.Path, null], gitProbe: mixedProbe, speech: mixedRecorder);
        await mixed.WaitForRepositoryAsync();
        var mixedShell = mixed.Session.Shell;
        await mixedShell.CheckGitAgainCommand.ExecuteAsync(null);
        mixed.Settle();
        Assert.True(mixed.GitSetupScreen.IsShown, "The search did not end on the screen's state.");

        mixed.PressCtrlTab();
        Assert.Same(mixedShell.Tabs[1], mixedShell.ActiveTab);
        await mixed.WaitForGitSetupAsync(guidance: F.TooOldGuidanceWindows);
        mixed.PressCtrlTab();
        Assert.Same(mixedShell.Tabs[0], mixedShell.ActiveTab);
        mixed.Settle();
        Assert.False(mixed.ShowsGitSetupView(), "The screen's view is shown on the repository tab.");
        Assert.True(mixed.GitSetupScreen.IsShown);
        mixed.PressCtrlTab();
        Assert.Same(mixedShell.Tabs[1], mixedShell.ActiveTab);
        mixed.Settle();
        Assert.Empty(mixedRecorder.Withdrawn);
        Assert.Equal(0, mixedRecorder.WithdrawCalls);
    }

    /// <summary>A showing's text (G1 as amended, 15.13.2): <c>GitSetup</c>, All, held for the front, said once.</summary>
    private static SpeechRequest Showing(string text) => new(text, SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    /// <summary>A new title while the screen shows (G2), or the title again after a search that ends where it began (G4, D489): <c>GitSetup</c>, MostRecent, held for the front.</summary>
    private static SpeechRequest TitleChange(string text) => new(text, SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>The error line's text (G3): <c>GitSetupError</c>, MostRecent, held for the front.</summary>
    private static SpeechRequest ErrorLine(string text) => new(text, SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>The first-run screen's peers as a client reaches them now: walking down from the window to the screen, then below it.</summary>
    private static IReadOnlyList<AutomationPeer> ScreenAsAClientReachesIt(ShellDriver app) =>
        ClientWalk.Reach(ClientWalk.Find(ClientWalk.Reach(app.Window), F.ScreenId)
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
}
