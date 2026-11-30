using Avalonia.Headless.XUnit;
using VisualCommit.App.ViewModels.Dialogs;
using VisualCommit.App.ViewModels.Operations;
using VisualCommit.Core.Git;
using VisualCommit.Core.Logging;
using VisualCommit.Core.Operations;
using Xunit;
using static VisualCommit.App.Tests.DashboardTestSupport;

namespace VisualCommit.App.Tests;

/// <summary>
/// The status bar's news as its two view models tell it (D474 (2); docs/phase-8a-design.md 15.1.4's
/// S1 to S5, 15.3.2, 15.3.3; the facts of 15.3.6, numbered as there): <see cref="IStatusBarOperation.AnnouncementRequested"/>
/// for the start, ssh's notice and the result of what the user started and for the wait behind
/// auto-fetch, never for git's progress, a background operation, a stage-panel operation's "Ready"
/// or the same text again; and <see cref="IStatusBarOperation.UntoldNews"/>. A repository's view
/// model in plain facts without a synchronization context, as <c>OperationStatusViewModelTests</c>
/// runs it; a dashboard's with a <see cref="BulkHost"/>, as <c>DashboardBulkViewModelTests</c> does.
/// </summary>
public sealed class StatusSpeechViewModelTests
{
    private const string Presence = "Confirm user presence for key ED25519-SK SHA256:skokdAxs76eWz";

    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(30);

    private static CancellationToken TestCancelled => TestContext.Current.CancellationToken;

    /// <summary>Fact 1 (15.3.6; S1, S4): a fetch that reports twenty percentages asks for its start and its result, nothing between.</summary>
    [Fact]
    public Task An_operation_the_user_started_asks_for_its_start_and_its_result_and_never_its_progress() => WithoutContext(async () =>
    {
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        const int Steps = 20;
        var next = Enumerable.Range(0, Steps + 1).Select(_ => new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously)).ToArray();
        var fetch = queue.RunAsync(new GitOperation("Fetch origin", "Fetching from origin…", OperationKind.Network, RefreshScope.None, async context =>
        {
            for (var step = 1; step <= Steps; step++)
            {
                await next[step - 1].Task;
                var percent = step * 100 / Steps;
                context.Progress.Report(new OperationProgress("Receiving objects", percent, $"Receiving objects: {percent}% ({step}/{Steps})"));
            }

            await next[Steps].Task;
            return OperationReport.Done("Fetched from origin");
        }));
        await WaitForAsync(() => status.IsRunning);
        for (var step = 1; step <= Steps; step++)
        {
            next[step - 1].SetResult();
            var percent = step * 100 / Steps;
            await WaitForAsync(() => status.Percent == percent);
        }

        next[Steps].SetResult();
        await fetch.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.Text == "Fetched from origin");

        Assert.Equal(["Fetching from origin…", "Fetched from origin"], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>Fact 2 (15.3.6; S4): a result without a message is "Ready", the only sign that the operation ended, and is asked for.</summary>
    [Fact]
    public Task A_result_without_a_message_asks_for_Ready() => WithoutContext(async () =>
    {
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var run = queue.RunAsync(new GitOperation("Fetch origin", "Fetching from origin…", OperationKind.Network, RefreshScope.None, async _ =>
        {
            await gate.Task;
            return OperationReport.Done(string.Empty);
        }));
        await WaitForAsync(() => status.IsRunning);
        Assert.Equal(["Fetching from origin…"], heard.Texts);

        gate.SetResult();
        await run.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.IsRunning && status.Text == OperationStatusViewModel.ReadyText);

        Assert.Equal(["Fetching from origin…", OperationStatusViewModel.ReadyText], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Fact 3 (15.3.6; S2, 15.3.2): staged as <c>StatusBarTests.Behind_an_auto_fetch_…</c> stages it,
    /// the wait behind auto-fetch is asked for, then the push's start and result; a failed auto-fetch
    /// on its own asks for nothing, nor does a background success.
    /// </summary>
    [Fact]
    public Task Behind_an_auto_fetch_the_wait_is_asked_for_and_the_auto_fetchs_own_texts_are_not() => WithoutContext(async () =>
    {
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        var held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.True(queue.TryStartInBackground(AutoFetch(async () =>
        {
            await held.Task;
            throw new GitException("git fetch --progress --no-auto-maintenance origin", 128, "fatal: unable to access 'http://127.0.0.1:1/x.git/': Failed to connect");
        })));
        Assert.Empty(heard.Texts);

        var pushing = queue.RunAsync(new GitOperation("Push main", "Pushing main to origin/main…", OperationKind.Network, RefreshScope.None, _ =>
            Task.FromResult(OperationReport.Done("Pushed main to origin/main"))));
        await WaitForAsync(() => status.Text == OperationStatusViewModel.WaitingForAutoFetchText);
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText], heard.Texts);

        held.SetResult();
        await pushing.WaitAsync(Patience, TestCancelled);
        await queue.WhenIdleAsync().WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.Text == "Pushed main to origin/main");
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText, "Pushing main to origin/main…", "Pushed main to origin/main"], heard.Texts);

        // A failed auto-fetch on its own: its text shows, and nothing is asked.
        Assert.True(queue.TryStartInBackground(AutoFetch(() =>
            throw new GitException("git fetch --progress --no-auto-maintenance origin", 128, "fatal: unable to access 'http://127.0.0.1:1/x.git/': Failed to connect"))));
        await WaitForAsync(() => status.Text == OperationStatusViewModel.AutoFetchFailedText);
        await queue.WhenIdleAsync().WaitAsync(Patience, TestCancelled);

        // A background success: nothing either.
        Assert.True(queue.TryStartInBackground(AutoFetch(() => Task.FromResult(OperationReport.Done(string.Empty)))));
        await queue.WhenIdleAsync().WaitAsync(Patience, TestCancelled);
        Assert.Equal(OperationStatusViewModel.AutoFetchFailedText, status.Text);

        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText, "Pushing main to origin/main…", "Pushed main to origin/main"], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>Fact 4 (15.3.6; 15.3.2): a stage-panel operation clears the last result to "Ready" and asks for nothing; the next fetch's start is asked for.</summary>
    [Fact]
    public Task A_stage_panel_operation_asks_for_nothing_though_it_clears_the_last_result() => WithoutContext(async () =>
    {
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        await HeldRunAsync(queue, status, "Fetching from all remotes…", "Fetched from all remotes");
        Assert.Equal(["Fetching from all remotes…", "Fetched from all remotes"], heard.Texts);

        await queue.RunAsync(StagePanelOperation()).WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.IsRunning && status.Text == OperationStatusViewModel.ReadyText);
        Assert.Equal(["Fetching from all remotes…", "Fetched from all remotes"], heard.Texts);

        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var next = queue.RunAsync(Held("Fetching from origin…", "Fetched from origin", gate));
        await WaitForAsync(() => status.IsRunning);
        Assert.Equal(["Fetching from all remotes…", "Fetched from all remotes", "Fetching from origin…"], heard.Texts);
        gate.SetResult();
        await next.WaitAsync(Patience, TestCancelled);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Fact 5 (15.3.6; S3): ssh's notice is asked for as it shows, and the running text it covered
    /// again as it ends; on a tab without a queue, on a view model just made with a queue and after a
    /// stage-panel operation the notice is asked for once and its end, "Ready", is not.
    /// </summary>
    [Fact]
    public Task An_ssh_notice_is_asked_for_as_it_shows_and_the_running_text_again_as_it_ends() => WithoutContext(async () =>
    {
        var notices = new PromptNotices();
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue, notices);
        using var heard = new Heard(status);
        using var empty = new OperationStatusViewModel(null, notices);
        using var heardEmpty = new Heard(empty);
        using var freshQueue = NewQueue();
        using var fresh = new OperationStatusViewModel(freshQueue, notices);
        using var heardFresh = new Heard(fresh);
        using var stagedQueue = NewQueue();
        using var staged = new OperationStatusViewModel(stagedQueue, notices);
        using var heardStaged = new Heard(staged);
        await stagedQueue.RunAsync(StagePanelOperation()).WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !staged.IsRunning && staged.Text == OperationStatusViewModel.ReadyText);

        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetch = queue.RunAsync(Held("Fetching from origin…", "Fetched from origin", gate));
        await WaitForAsync(() => status.IsRunning);
        Assert.Equal(["Fetching from origin…"], heard.Texts);

        var shown = notices.Show(Presence);
        Assert.Equal(["Fetching from origin…", Presence], heard.Texts);
        Assert.Equal([Presence], heardEmpty.Texts);
        Assert.Equal([Presence], heardFresh.Texts);
        Assert.Equal([Presence], heardStaged.Texts);

        shown.Dispose();
        Assert.Equal(["Fetching from origin…", Presence, "Fetching from origin…"], heard.Texts);
        Assert.Equal([Presence], heardEmpty.Texts);
        Assert.Equal([Presence], heardFresh.Texts);
        Assert.Equal([Presence], heardStaged.Texts);

        gate.SetResult();
        await fetch.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.Text == "Fetched from origin");
        Assert.Equal(["Fetching from origin…", Presence, "Fetching from origin…", "Fetched from origin"], heard.Texts);
        foreach (var each in new[] { heard, heardEmpty, heardFresh, heardStaged })
        {
            each.AssertEachWasTheSpokenText();
        }
    });

    /// <summary>Fact 6 (15.3.6; 15.3.2): a new count of waiting operations and the end of Cancel's window leave the spoken text as it was and ask for nothing; the result is asked for.</summary>
    [Fact]
    public Task The_same_spoken_text_asks_for_nothing_again() => WithoutContext(async () =>
    {
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        var endWindow = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var windowEnded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetch = queue.RunAsync(new GitOperation("Fetch origin", "Fetching from origin…", OperationKind.Network, RefreshScope.None, async context =>
        {
            await endWindow.Task;
            context.EndCancelWindow();
            windowEnded.SetResult();
            await finish.Task;
            return OperationReport.Done("Fetched from origin");
        }));
        await WaitForAsync(() => status.IsRunning && status.CanCancel);
        Assert.Equal(["Fetching from origin…"], heard.Texts);

        // One waiting, then none: the count changes, the spoken text does not.
        var stage = new GitOperation("Stage", "Staging…", OperationKind.Local, RefreshScope.None, _ => Task.FromResult(OperationReport.Done("Staged")));
        var waiting = queue.RunAsync(stage);
        await WaitForAsync(() => status.Waiting == 1);
        Assert.Equal(["Fetching from origin…"], heard.Texts);
        queue.Cancel(stage);
        Assert.Equal(OperationOutcome.Cancelled, (await waiting.WaitAsync(Patience, TestCancelled)).Outcome);
        await WaitForAsync(() => status.Waiting == 0);
        Assert.Equal(("Fetching from origin…", true), (status.SpokenText, status.IsRunning));
        Assert.Equal(["Fetching from origin…"], heard.Texts);

        // Cancel's window ends: Cancel goes, the spoken text stays.
        endWindow.SetResult();
        await windowEnded.Task.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.CanCancel);
        Assert.Equal(["Fetching from origin…"], heard.Texts);

        finish.SetResult();
        await fetch.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.Text == "Fetched from origin");
        Assert.Equal(["Fetching from origin…", "Fetched from origin"], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Fact 7 (15.3.6; S3, 15.3.3): the end of a notice over a result already asked for asks for
    /// nothing, and the next fetch's start is asked for; a result that came behind a notice, not yet
    /// asked for, is asked for at the notice's end.
    /// </summary>
    [Fact]
    public Task A_notice_over_a_result_already_asked_for_asks_for_nothing_at_its_end() => WithoutContext(async () =>
    {
        var notices = new PromptNotices();
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue, notices);
        using var heard = new Heard(status);
        await HeldRunAsync(queue, status, "Fetching from origin…", "Fetched from origin");
        Assert.Equal(["Fetching from origin…", "Fetched from origin"], heard.Texts);

        using (notices.Show(Presence))
        {
            Assert.Equal(["Fetching from origin…", "Fetched from origin", Presence], heard.Texts);
        }

        Assert.Equal("Fetched from origin", status.SpokenText);
        Assert.Equal(["Fetching from origin…", "Fetched from origin", Presence], heard.Texts);

        // The next fetch's start; its result comes while a notice covers it.
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var next = queue.RunAsync(Held("Fetching from upstream…", "Fetched from upstream", gate));
        await WaitForAsync(() => status.IsRunning);
        Assert.Equal(["Fetching from origin…", "Fetched from origin", Presence, "Fetching from upstream…"], heard.Texts);

        var shown = notices.Show(Presence);
        gate.SetResult();
        await next.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.IsRunning && queue.Current is null);
        Assert.Equal(Presence, status.SpokenText);
        Assert.Equal(["Fetching from origin…", "Fetched from origin", Presence, "Fetching from upstream…", Presence], heard.Texts);

        shown.Dispose();
        Assert.Equal(["Fetching from origin…", "Fetched from origin", Presence, "Fetching from upstream…", Presence, "Fetched from upstream"], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Fact 8 (15.3.6; 15.3.3): <see cref="IStatusBarOperation.UntoldNews"/> is the last news until a
    /// status bar says it was told or the text is no longer it; null while ssh's notice shows, in
    /// every tab's view model, each of which raised the event for the notice.
    /// </summary>
    [Fact]
    public Task UntoldNews_is_the_last_news_until_it_is_told_or_the_text_is_no_news() => WithoutContext(async () =>
    {
        var notices = new PromptNotices();
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue, notices);
        using var heard = new Heard(status);
        using var otherQueue = NewQueue();
        using var other = new OperationStatusViewModel(otherQueue, notices);
        using var heardOther = new Heard(other);
        Assert.Null(status.UntoldNews);

        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetch = queue.RunAsync(Held("Fetching from origin…", "Fetched from origin", gate));
        await WaitForAsync(() => status.IsRunning);
        Assert.Equal("Fetching from origin…", status.UntoldNews);
        status.MarkTold();
        Assert.Null(status.UntoldNews);

        gate.SetResult();
        await fetch.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.Text == "Fetched from origin");
        Assert.Equal("Fetched from origin", status.UntoldNews);

        // A notice over the untold result: null while it shows, the result again, untold, after it.
        var shown = notices.Show(Presence);
        Assert.Null(status.UntoldNews);
        shown.Dispose();
        Assert.Equal("Fetched from origin", status.UntoldNews);
        status.MarkTold();
        Assert.Null(status.UntoldNews);

        // A notice over the told result: null still after it.
        using (notices.Show(Presence))
        {
            Assert.Null(status.UntoldNews);
        }

        Assert.Null(status.UntoldNews);

        // An untold result, then a stage-panel operation's "Ready": no news.
        await HeldRunAsync(queue, status, "Pulling origin/main into main…", "main is already up to date");
        Assert.Equal("main is already up to date", status.UntoldNews);
        await queue.RunAsync(StagePanelOperation()).WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.IsRunning && status.Text == OperationStatusViewModel.ReadyText);
        Assert.Null(status.UntoldNews);

        // Each view model raised the event for the notice; while it shows, neither has untold news.
        await HeldRunAsync(queue, status, "Fetching from origin…", "Fetched from origin");
        await HeldRunAsync(otherQueue, other, "Pushing main to origin/main…", "Pushed main to origin/main");
        Assert.Equal(("Fetched from origin", "Pushed main to origin/main"), (status.UntoldNews, other.UntoldNews));
        using (notices.Show("Enter the PIN for the key ED25519-SK SHA256:skokdAxs76eWz"))
        {
            Assert.Equal("Enter the PIN for the key ED25519-SK SHA256:skokdAxs76eWz", heard.Texts[^1]);
            Assert.Equal("Enter the PIN for the key ED25519-SK SHA256:skokdAxs76eWz", heardOther.Texts[^1]);
            Assert.Equal(((string?)null, (string?)null), (status.UntoldNews, other.UntoldNews));
        }

        heard.AssertEachWasTheSpokenText();
        heardOther.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Fact 9 (15.3.6; S5): staged as <c>DashboardBulkViewModelTests.A_screen_reader_is_told_of_…</c>
    /// stages it, a dashboard's run asks for its start, ssh's notice, Cancel all's text and its
    /// result; never its count of rows done, and nothing at the notice's end, the start already
    /// asked for.
    /// </summary>
    [AvaloniaFact]
    public async Task A_dashboards_run_asks_for_its_start_its_Cancel_all_and_its_result_and_never_its_rows_done()
    {
        using var provider = new BulkProvider();
        var gates = new Dictionary<string, TaskCompletionSource>();
        foreach (var name in new[] { "a", "b", "c", "d", "e", "f" })
        {
            provider.Add(name).FetchGate = gates[name] = new TaskCompletionSource();
        }

        using var host = await BulkHost.StartAsync(provider, ["a", "b", "c", "d", "e", "f"]);
        IStatusBarOperation status = host.Bulk;
        using var heard = new Heard(status);

        var run = host.Bulk.FetchAllAsync();
        await WaitUntilAsync(() => provider.FetchesNow == 4, "four fetches");
        Assert.Equal(["Fetching 6 repositories…"], heard.Texts);

        gates["a"].SetResult();
        await provider["e"].FetchWaiting.Task.WaitAsync(Patience);
        await SettleAsync();
        Assert.Equal(("Fetching 6 repositories… 1 done", "Fetching 6 repositories…"), (status.Text, status.SpokenText));
        Assert.Equal(["Fetching 6 repositories…"], heard.Texts);

        using (host.Services.DialogHost.Notices.Show("Confirm user presence for key ED25519-SK SHA256:abc"))
        {
            Assert.Equal(["Fetching 6 repositories…", "Confirm user presence for key ED25519-SK SHA256:abc"], heard.Texts);
        }

        Assert.Equal("Fetching 6 repositories…", status.SpokenText);
        Assert.Equal(["Fetching 6 repositories…", "Confirm user presence for key ED25519-SK SHA256:abc"], heard.Texts);

        status.CancelCommand.Execute(null);
        var cancelling = status.SpokenText;
        Assert.StartsWith("Cancelling: waiting for ", cancelling, StringComparison.Ordinal);
        await run.WaitAsync(Patience);
        await SettleAsync();

        Assert.Equal(
            ["Fetching 6 repositories…", "Confirm user presence for key ED25519-SK SHA256:abc", cancelling, "Fetched 1 repository; 5 cancelled"],
            heard.Texts);
        heard.AssertEachWasTheSpokenText();
    }

    /// <summary>
    /// Beyond 15.3.6's list (15.3.2, "the same text again"; the readers' round 1, G-3, on the
    /// triggers' builder's reading of 15.3.3's <c>_resultIsNews</c>): a result in the words the
    /// running text already said raises nothing, and is no news from then on, though no event carried
    /// it: the end of ssh's notice over it raises nothing either.
    /// </summary>
    [Fact]
    public Task A_result_in_the_words_already_spoken_is_no_news_at_the_end_of_a_notice_over_it() => WithoutContext(async () =>
    {
        var notices = new PromptNotices();
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue, notices);
        using var heard = new Heard(status);
        await HeldRunAsync(queue, status, "Fetched from origin", "Fetched from origin");
        Assert.Equal(["Fetched from origin"], heard.Texts);

        using (notices.Show(Presence))
        {
            Assert.Equal(["Fetched from origin", Presence], heard.Texts);
        }

        Assert.Equal("Fetched from origin", status.SpokenText);
        Assert.Equal(["Fetched from origin", Presence], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Beyond 15.3.6's list (15.3.3, <c>UntoldNews</c> "null once SpokenText has become another text
    /// (a stage-panel operation's Ready)"; the readers' round 1, G-3, on the triggers' builder's
    /// reading): an untold result without a message, "Ready", is no untold news once a stage-panel
    /// operation starts, though that operation's "Ready" is the same words; nothing is asked for.
    /// </summary>
    [Fact]
    public Task An_untold_Ready_is_no_news_once_a_stage_panel_operation_starts() => WithoutContext(async () =>
    {
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetch = queue.RunAsync(Held("Fetching from origin…", string.Empty, gate));
        await WaitForAsync(() => status.IsRunning);
        gate.SetResult();
        await fetch.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.IsRunning && status.Text == OperationStatusViewModel.ReadyText);
        Assert.Equal(OperationStatusViewModel.ReadyText, status.UntoldNews);

        var stageGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var staging = queue.RunAsync(new GitOperation("Stage", "Staging…", OperationKind.Local, RefreshScope.None, async _ =>
        {
            await stageGate.Task;
            return OperationReport.Done(string.Empty);
        })
        {
            Errors = ErrorDisplay.StagePanel,
        });
        await WaitForAsync(() => status.RunningTitle == "Stage");
        Assert.Equal(OperationStatusViewModel.ReadyText, status.SpokenText);
        Assert.Null(status.UntoldNews);

        stageGate.SetResult();
        await staging.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.RunningTitle is null);
        Assert.Null(status.UntoldNews);
        Assert.Equal(["Fetching from origin…", OperationStatusViewModel.ReadyText], heard.Texts);
        heard.AssertEachWasTheSpokenText();
    });

    /// <summary>
    /// Beyond 15.3.6's list (S2, 15.3.2, 15.3.3; the final check's F-2, the fixer's G-2): a wait that
    /// was announced is closed. The "Ready" that takes the place of an announced "Waiting for
    /// auto-fetch…" is news, once, so that a reader who heard the wait hears it end: the lead ruled so
    /// on 2026-11-30 (D483). (i) A stage-panel operation queued behind a running auto-fetch asks for the
    /// wait and then "Ready", the second as the wait ends; the "Ready" is untold news like any other,
    /// through the operation's end, until it is told. (ii) A stage-panel operation run with nothing
    /// before it asks for nothing. (iii) A fetch of the user's queued behind auto-fetch asks for the
    /// wait, its start and its result, and no "Ready" between.
    /// </summary>
    [Fact]
    public Task A_wait_behind_auto_fetch_that_was_announced_is_closed_by_the_stage_panel_operations_Ready() => WithoutContext(async () =>
    {
        // (i) A stage-panel operation queued behind a running auto-fetch.
        using var queue = NewQueue();
        using var status = new OperationStatusViewModel(queue);
        using var heard = new Heard(status);
        var held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.True(queue.TryStartInBackground(AutoFetch(async () =>
        {
            await held.Task;
            return OperationReport.Done(string.Empty);
        })));
        var stageGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var staging = queue.RunAsync(new GitOperation("Stage", "Staging…", OperationKind.Local, RefreshScope.None, async _ =>
        {
            await stageGate.Task;
            return OperationReport.Done(string.Empty);
        })
        {
            Errors = ErrorDisplay.StagePanel,
        });
        await WaitForAsync(() => status.Text == OperationStatusViewModel.WaitingForAutoFetchText);
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText], heard.Texts);

        held.SetResult();
        await WaitForAsync(() => status.RunningTitle == "Stage");
        Assert.Equal(OperationStatusViewModel.ReadyText, status.SpokenText);
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText, OperationStatusViewModel.ReadyText], heard.Texts);
        Assert.Equal(OperationStatusViewModel.ReadyText, status.UntoldNews);

        stageGate.SetResult();
        await staging.WaitAsync(Patience, TestCancelled);
        await queue.WhenIdleAsync().WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => status.RunningTitle is null);
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText, OperationStatusViewModel.ReadyText], heard.Texts);
        Assert.Equal(OperationStatusViewModel.ReadyText, status.UntoldNews);
        status.MarkTold();
        Assert.Null(status.UntoldNews);
        heard.AssertEachWasTheSpokenText();

        // (ii) A stage-panel operation run with nothing before it.
        using var quietQueue = NewQueue();
        using var quiet = new OperationStatusViewModel(quietQueue);
        using var heardQuiet = new Heard(quiet);
        await quietQueue.RunAsync(StagePanelOperation()).WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !quiet.IsRunning && quiet.RunningTitle is null && quiet.Text == OperationStatusViewModel.ReadyText);
        Assert.Empty(heardQuiet.Texts);
        Assert.Null(quiet.UntoldNews);

        // (iii) A fetch of the user's queued behind auto-fetch.
        using var fetchQueue = NewQueue();
        using var fetchStatus = new OperationStatusViewModel(fetchQueue);
        using var heardFetch = new Heard(fetchStatus);
        var fetchHeld = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.True(fetchQueue.TryStartInBackground(AutoFetch(async () =>
        {
            await fetchHeld.Task;
            return OperationReport.Done(string.Empty);
        })));
        var fetchGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetching = fetchQueue.RunAsync(Held("Fetching from origin…", "Fetched from origin", fetchGate));
        await WaitForAsync(() => fetchStatus.Text == OperationStatusViewModel.WaitingForAutoFetchText);
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText], heardFetch.Texts);

        fetchHeld.SetResult();
        await WaitForAsync(() => fetchStatus.IsRunning);
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText, "Fetching from origin…"], heardFetch.Texts);

        fetchGate.SetResult();
        await fetching.WaitAsync(Patience, TestCancelled);
        await fetchQueue.WhenIdleAsync().WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => fetchStatus.Text == "Fetched from origin");
        Assert.Equal([OperationStatusViewModel.WaitingForAutoFetchText, "Fetching from origin…", "Fetched from origin"], heardFetch.Texts);
        heardFetch.AssertEachWasTheSpokenText();
    });

    /// <summary>A background auto-fetch (<c>AutoFetchScheduler.Title</c>, ssh's prompts denied) running <paramref name="run"/>.</summary>
    private static GitOperation AutoFetch(Func<Task<OperationReport>> run) =>
        new("Auto-fetch", string.Empty, OperationKind.Network, RefreshScope.None, _ => run())
        {
            IsBackground = true,
            Prompts = PromptMode.Deny,
        };

    /// <summary>A stage-panel operation (phase 2's writes) that succeeds at once.</summary>
    private static GitOperation StagePanelOperation() =>
        new("Stage", "Staging…", OperationKind.Local, RefreshScope.None, _ => Task.FromResult(OperationReport.Done(string.Empty)))
        {
            Errors = ErrorDisplay.StagePanel,
        };

    /// <summary>A network operation of the user's that shows <paramref name="running"/> until <paramref name="gate"/> completes, then succeeds with <paramref name="result"/>.</summary>
    private static GitOperation Held(string running, string result, TaskCompletionSource gate) =>
        new("Fetch", running, OperationKind.Network, RefreshScope.None, async _ =>
        {
            await gate.Task;
            return OperationReport.Done(result);
        });

    /// <summary>Runs a held operation: waits for its running text, then lets it end with <paramref name="result"/> and waits for that.</summary>
    private static async Task HeldRunAsync(OperationQueue queue, OperationStatusViewModel status, string running, string result)
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var run = queue.RunAsync(Held(running, result, gate));
        await WaitForAsync(() => status.IsRunning && status.SpokenText == running);
        gate.SetResult();
        await run.WaitAsync(Patience, TestCancelled);
        await WaitForAsync(() => !status.IsRunning && status.Text == result);
    }

    /// <summary>Runs a test where no synchronization context is current, so the view model updates at once.</summary>
    private static Task WithoutContext(Func<Task> test) => Task.Run(test, TestCancelled);

    private static OperationQueue NewQueue() =>
        new("graph", Path.Combine(Path.GetTempPath(), "no-such-git-folder"), () => null, _ => Task.CompletedTask, null, null, NullAppLog.Instance);

    /// <summary>Waits until <paramref name="condition"/> holds; fails after 30 s, as <c>OperationStatusViewModelTests</c> does.</summary>
    private static async Task WaitForAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + Patience;
        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("Timed out after 30 s waiting for the status.");
            }

            await Task.Delay(10, TestCancelled);
        }
    }

    /// <summary>
    /// The texts a view model's <see cref="IStatusBarOperation.AnnouncementRequested"/> carried, in
    /// order, each with the <see cref="IStatusBarOperation.SpokenText"/> it had when it was raised
    /// (raised after it, 15.3.3). Locked: a repository's view model raises on the queue's threads here.
    /// </summary>
    private sealed class Heard : IDisposable
    {
        private readonly Lock _gate = new();
        private readonly IStatusBarOperation _status;
        private readonly List<(string Text, string Spoken, bool FromItself)> _heard = [];

        public Heard(IStatusBarOperation status)
        {
            _status = status;
            status.AnnouncementRequested += OnAsked;
        }

        public IReadOnlyList<string> Texts
        {
            get
            {
                lock (_gate)
                {
                    return [.. _heard.Select(each => each.Text)];
                }
            }
        }

        /// <summary>Each event came from the view model itself and carried the spoken text it had when it was raised.</summary>
        public void AssertEachWasTheSpokenText()
        {
            lock (_gate)
            {
                Assert.All(_heard, each => Assert.Equal((each.Spoken, true), (each.Text, each.FromItself)));
            }
        }

        public void Dispose() => _status.AnnouncementRequested -= OnAsked;

        // No assertion here: a failure thrown into the view model's raise would end the operation's
        // thread, not the fact.
        private void OnAsked(object? sender, string text)
        {
            lock (_gate)
            {
                _heard.Add((text, _status.SpokenText, ReferenceEquals(sender, _status)));
            }
        }
    }
}
