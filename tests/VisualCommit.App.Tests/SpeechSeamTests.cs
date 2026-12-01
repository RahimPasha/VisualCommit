using System.Reflection;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;
using VisualCommit.Core;
using VisualCommit.Core.Logging;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The announcement seam's rules (D474 (2), D475; docs/phase-8a-design.md 15.1.3, 15.1.5, the
/// contract's list 15.1.9), on bare headless windows: one backend per top-level window, none on the
/// headless platform's stub handle; the live elements' setting Off where a window has a backend and
/// Polite where it has none, the window's list followed from each element's attach to its detach; a
/// broken backend dropped wherever <see cref="Speech"/> finds it so and disposed once, at Background;
/// the release after an activation posted, never called inside <c>Activated</c>; the backend disposed
/// at the window's close and when <see cref="Speech.UseBackend"/> replaces it; <see cref="Speech.Configure"/>'s
/// line; a recorder given to the session's start in place before the window shows.
/// <para>
/// Not held here: the zero-handle rule (a window whose handle is missing or zero is asked again and
/// never kept as none). The headless platform's handle is zero, so every headless window takes that
/// path and never reaches <c>WindowsSpeech.TryMake</c>, and a non-zero handle cannot be made here
/// (15.1.9). Nor is <c>App.ShowNotice</c>'s <see cref="Speech.Configure"/>, which runs only under the
/// desktop lifetime.
/// </para>
/// </summary>
public sealed class SpeechSeamTests
{
    private const string TestStage = "the test";

    private static readonly SpeechRequest Request = new("Fetched from origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    [AvaloniaFact]
    public void A_headless_window_has_no_backend_and_its_live_elements_are_polite()
    {
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            // The headless platform's handle is zero (the descriptor STUB): no backend is ever made.
            Assert.Equal((nint)0, window.TryGetPlatformHandle()?.Handle ?? 0);

            Assert.False(Speech.IsAnnouncing(window));
            Assert.False(Speech.IsAnnouncing(live));
            Assert.Equal(AutomationLiveSetting.Polite, Speech.LiveSettingFor(live));

            // Polite is Speech's: AutomationProperties.LiveSetting's own default is Off.
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
            Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(live, Request));

            // Asked again, still none. Whether the zero handle was kept as none or asked again cannot
            // be told here (the class's remarks): the handle stays zero.
            Assert.False(Speech.IsAnnouncing(live));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void With_a_recorder_put_in_announce_reaches_it_and_the_live_elements_are_Off_until_it_is_taken_out()
    {
        var before = LiveElement();
        var window = ShowWindow(before, out var panel);
        try
        {
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(before));

            var recorder = RecordingSpeech.On(window);

            // An element attached before the recorder: the window's list gets the rule again.
            Assert.True(Speech.IsAnnouncing(window));
            Assert.True(Speech.IsAnnouncing(before));
            Assert.Equal(AutomationLiveSetting.Off, Speech.LiveSettingFor(before));
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(before));

            // An element attached after it, and one made live after its attach.
            var after = LiveElement();
            panel.Children.Add(after);
            var late = new TextBlock { Text = "It still did not answer." };
            panel.Children.Add(late);
            Speech.SetLiveText(late, true);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(after));
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(late));
            Assert.True(Speech.GetLiveText(late));

            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(after, Request));
            Assert.Equal(Request, recorder.Last);
            Assert.Equal(1, recorder.Count);
            Assert.Equal([Request], recorder.Of(SpeechActivities.OperationStatus));

            Speech.UseBackend(window, null);

            Assert.True(recorder.IsDisposed);
            Assert.False(Speech.IsAnnouncing(window));
            Assert.Equal(AutomationLiveSetting.Polite, Speech.LiveSettingFor(before));
            Assert.All([before, after, late], element => Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(element)));
            Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(before, Request));
            Assert.Equal(1, recorder.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_live_element_moved_to_a_window_without_a_backend_is_polite_there_and_stays_so_when_the_first_gets_its_backend_again()
    {
        var moved = LiveElement();
        var stays = LiveElement();
        var first = ShowWindow([moved, stays], out var firstPanel);
        var second = ShowWindow([], out var secondPanel);
        try
        {
            RecordingSpeech.On(first);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(moved));

            firstPanel.Children.Remove(moved);
            secondPanel.Children.Add(moved);

            Assert.False(Speech.IsAnnouncing(second));
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(moved));

            // The first window's list no longer holds it; the one that stayed follows the new backend.
            Speech.UseBackend(first, null);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(stays));
            RecordingSpeech.On(first);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(stays));
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(moved));
        }
        finally
        {
            first.Close();
            second.Close();
        }
    }

    [AvaloniaFact]
    public void An_empty_or_white_text_is_Empty_and_reaches_no_backend()
    {
        var window = ShowWindow();
        try
        {
            var recorder = RecordingSpeech.On(window);

            Assert.Equal(SpeechOutcome.Empty, Speech.Announce(window, Request with { Text = string.Empty }));
            Assert.Equal(SpeechOutcome.Empty, Speech.Announce(window, Request with { Text = " \t\n" }));

            Assert.Equal(0, recorder.Count);
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(window, Request));
            Assert.Equal(1, recorder.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_backend_that_refuses_or_fails_is_dropped_at_that_outcome_and_disposed_once_in_a_job_at_Background()
    {
        foreach (var outcome in new[] { SpeechOutcome.Refused, SpeechOutcome.Failed })
        {
            // Each in a window of its own.
            var stages = new Stages();
            var live = LiveElement();
            var window = ShowWindow(live);
            try
            {
                var backend = new ScriptedSpeech(stages) { NextOutcome = outcome };
                Speech.UseBackend(window, backend);
                Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));

                Assert.Equal(outcome, Speech.Announce(live, Request));

                // Dropped at once: the element is Polite before any other read of Speech.
                Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
                Assert.False(Speech.IsAnnouncing(live));
                Assert.Equal(AutomationLiveSetting.Polite, Speech.LiveSettingFor(live));
                Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(live, Request));
                Assert.Equal([TestStage], backend.Announces);

                // Disposed once, in a job at Background after that call, never inside it.
                Assert.Empty(backend.Disposes);
                RunJobsByStages(stages);
                Assert.Equal(["RunJobs(Background)"], backend.Disposes);

                // The window counts as one without a backend from then on: its close disposes nothing more.
                window.Close();
                Dispatcher.UIThread.RunJobs();
                Assert.Single(backend.Disposes);
                Assert.Empty(backend.CameToFronts);
            }
            finally
            {
                CloseIfOpen(window);
            }
        }
    }

    [AvaloniaFact]
    public void A_backend_that_latches_inside_CameToFront_is_dropped_once_the_posted_job_has_called_it()
    {
        var stages = new Stages();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            // The latch, and a marker job of the test's posted at Background inside the call, before
            // Speech drops the backend: a dispose made in the posted job itself, or posted above
            // Background, comes before the marker; one posted at Background comes after it.
            const string AfterTheMarker = "a job at Background after the CameToFront job";
            var backend = new ScriptedSpeech(stages)
            {
                InCameToFront = scripted =>
                {
                    scripted.IsBroken = true;
                    Dispatcher.UIThread.Post(() => stages.Now = AfterTheMarker, DispatcherPriority.Background);
                },
            };
            Speech.UseBackend(window, backend);
            Dispatcher.UIThread.RunJobs();

            Activate(window);
            RunJobsByStages(stages);

            // Dropped by the job itself, not by a later read: the element is Polite and the backend
            // disposed, in a job of its own at Background, before Speech is asked anything.
            Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
            Assert.Equal([AfterTheMarker], backend.Disposes);
            Assert.False(Speech.IsAnnouncing(live));

            // The next activation calls no CameToFront: the dropped backend gets nothing more.
            Activate(window);
            Dispatcher.UIThread.RunJobs();
            Assert.Single(backend.CameToFronts);
            Assert.Single(backend.Disposes);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_backend_whose_raise_answers_Raised_and_is_broken_after_it_is_dropped_after_that_call()
    {
        // A queued raise that failed (15.3.4, rule 3): the outer call's own outcome is Raised.
        var stages = new Stages();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            var backend = new ScriptedSpeech(stages) { InAnnounce = scripted => scripted.IsBroken = true };
            Speech.UseBackend(window, backend);

            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(live, Request));

            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
            Assert.Empty(backend.Disposes);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.Disposes);
            Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(live, Request));
            Assert.Single(backend.Announces);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_backend_broken_between_calls_is_dropped_at_the_next_IsAnnouncing_or_LiveSettingFor()
    {
        foreach (var read in new[] { "IsAnnouncing", "LiveSettingFor" })
        {
            // Each in a window of its own; the answer is that of a window without a backend.
            var stages = new Stages();
            var live = LiveElement();
            var window = ShowWindow(live);
            try
            {
                var backend = new ScriptedSpeech(stages);
                Speech.UseBackend(window, backend);
                Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));
                backend.IsBroken = true;

                switch (read)
                {
                    case "IsAnnouncing":
                        Assert.False(Speech.IsAnnouncing(live));
                        break;
                    default:
                        Assert.Equal(AutomationLiveSetting.Polite, Speech.LiveSettingFor(live));
                        break;
                }

                Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
                Assert.Empty(backend.Disposes);
                RunJobsByStages(stages);
                Assert.Equal(["RunJobs(Background)"], backend.Disposes);
                Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(live, Request));
                Assert.Empty(backend.Announces);
                Assert.Empty(backend.TryAgains);
            }
            finally
            {
                window.Close();
            }
        }
    }

    [AvaloniaFact]
    public void A_backend_broken_already_when_UseBackend_puts_it_in_is_dropped_at_once_and_the_live_elements_are_never_Off()
    {
        // 15.1.5: Off only where IsAnnouncing; D475: never Off without a backend that works.
        var stages = new Stages();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            var settings = new List<AutomationLiveSetting>();
            live.PropertyChanged += (_, change) =>
            {
                if (change.Property == AutomationProperties.LiveSettingProperty)
                {
                    settings.Add(change.GetNewValue<AutomationLiveSetting>());
                }
            };
            var backend = new ScriptedSpeech(stages) { IsBroken = true };

            Speech.UseBackend(window, backend);

            // At once, with no other call of Speech: the element was never set Off and is Polite.
            Assert.DoesNotContain(AutomationLiveSetting.Off, settings);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
            Assert.Empty(backend.Disposes);

            // Its handlers detached: an activation posts nothing that reaches it. Disposed once, in a
            // job at Background after UseBackend, never inside it.
            Activate(window);
            RunJobsByStages(stages);
            Assert.Empty(backend.CameToFronts);
            Assert.Equal(["RunJobs(Background)"], backend.Disposes);

            Assert.False(Speech.IsAnnouncing(live));
            Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(live, Request));
            Assert.Empty(backend.Announces);
            Assert.Empty(backend.TryAgains);

            // The window counts as one without a backend: its close disposes nothing more.
            window.Close();
            Dispatcher.UIThread.RunJobs();
            Assert.Single(backend.Disposes);
        }
        finally
        {
            CloseIfOpen(window);
        }
    }

    [AvaloniaFact]
    public void UseBackend_alone_attaches_the_windows_Activated_handler()
    {
        var stages = new Stages();
        var window = ShowWindow();
        try
        {
            var backend = new ScriptedSpeech(stages);

            // No other call of Speech for this window, before or after.
            Speech.UseBackend(window, backend);
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(backend.CameToFronts);

            Activate(window);
            Dispatcher.UIThread.RunJobs();

            Assert.Single(backend.CameToFronts);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void An_activation_calls_CameToFront_once_after_the_rounds_at_Loaded_and_a_job_at_Background_never_during_the_callback()
    {
        var stages = new Stages();
        var window = ShowWindow();
        try
        {
            var backend = new ScriptedSpeech(stages);
            Speech.UseBackend(window, backend);
            Dispatcher.UIThread.RunJobs();

            stages.Now = "the Activated callback";
            Activate(window);
            stages.Now = TestStage;
            Assert.Empty(backend.CameToFronts);

            // Nothing in Avalonia 12.1.3 tells a job its own priority: the stage of each RunJobs is
            // what tells the call came after the Loaded rounds, in a job at Background, not at
            // Default or Input, which lie between the two.
            RunJobs(stages, DispatcherPriority.Loaded);
            Assert.Empty(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Input);
            Assert.Empty(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Background);
            Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);

            // A second activation, one more.
            Activate(window);
            Assert.Single(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Loaded);
            Assert.Single(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Input);
            Assert.Single(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Background);
            Assert.Equal(["RunJobs(Background)", "RunJobs(Background)"], backend.CameToFronts);
            Assert.Empty(backend.Announces);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void The_windows_close_disposes_its_backend_once_and_drops_an_activations_job_not_yet_run()
    {
        var stages = new Stages();
        var live = LiveElement();
        var window = ShowWindow(live);
        var backend = new ScriptedSpeech(stages);
        Speech.UseBackend(window, backend);
        Dispatcher.UIThread.RunJobs();

        Activate(window);
        stages.Now = "the close";
        window.Close();
        stages.Now = TestStage;

        Assert.Equal(["the close"], backend.Disposes);
        Dispatcher.UIThread.RunJobs();
        Assert.Single(backend.Disposes);
        Assert.Empty(backend.CameToFronts);
        Assert.False(Speech.IsAnnouncing(window));
        Assert.Equal(SpeechOutcome.NoBackend, Speech.Announce(window, Request));
        Assert.Empty(backend.Announces);
    }

    [AvaloniaFact]
    public void UseBackend_disposes_the_backend_it_replaces_unless_it_is_the_same()
    {
        var stages = new Stages();
        var window = ShowWindow();
        try
        {
            var first = new ScriptedSpeech(stages);
            var second = new ScriptedSpeech(stages);
            Speech.UseBackend(window, first);

            Speech.UseBackend(window, first);
            Assert.Empty(first.Disposes);

            Speech.UseBackend(window, second);
            Assert.Single(first.Disposes);
            Assert.Empty(second.Disposes);
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(window, Request));
            Assert.Empty(first.Announces);
            Assert.Single(second.Announces);

            // Three UseBackend calls attached the window's handlers once: one job per activation.
            Activate(window);
            Dispatcher.UIThread.RunJobs();
            Assert.Single(second.CameToFronts);
            Assert.Empty(first.CameToFronts);

            Speech.UseBackend(window, null);
            Assert.Single(second.Disposes);
            Dispatcher.UIThread.RunJobs();
            Assert.Single(first.Disposes);
            Assert.Single(second.Disposes);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void An_activations_job_calls_nothing_when_its_backend_is_dropped_or_replaced_before_it_runs()
    {
        foreach (var way in new[] { "Refused", "broken read", "replaced" })
        {
            // Each in a window of its own: the activation first, then, in the same turn, before any
            // of its jobs runs, the backend leaves the window.
            var stages = new Stages();
            var live = LiveElement();
            var window = ShowWindow(live);
            try
            {
                var backend = new ScriptedSpeech(stages) { NextOutcome = SpeechOutcome.Refused };
                var other = new ScriptedSpeech(stages);
                Speech.UseBackend(window, backend);
                Dispatcher.UIThread.RunJobs();

                Activate(window);
                switch (way)
                {
                    case "Refused":
                        Assert.Equal(SpeechOutcome.Refused, Speech.Announce(live, Request));
                        break;
                    case "broken read":
                        backend.IsBroken = true;
                        Assert.False(Speech.IsAnnouncing(live));
                        break;
                    default:
                        Speech.UseBackend(window, other);
                        Assert.Equal(["the test"], backend.Disposes);
                        break;
                }

                Dispatcher.UIThread.RunJobs();

                // The job found its backend gone: no call into a backend that has left (and is
                // disposed by now), and none into the one that took its place, which came after.
                Assert.Empty(backend.CameToFronts);
                Assert.Empty(other.CameToFronts);
                Assert.Single(backend.Disposes);

                // The next activation reaches the window's backend now, once, if it has one.
                Activate(window);
                Dispatcher.UIThread.RunJobs();
                Assert.Empty(backend.CameToFronts);
                Assert.Equal(way == "replaced" ? 1 : 0, other.CameToFronts.Count);
            }
            finally
            {
                window.Close();
            }
        }
    }

    [AvaloniaFact]
    public void A_live_element_no_longer_live_is_Polite_and_no_longer_follows_its_windows_backend()
    {
        // 15.1.3: an element is never Off without a backend that works; once Speech no longer
        // follows an element, no later drop would reach it.
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            RecordingSpeech.On(window);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));

            Speech.SetLiveText(live, false);
            Assert.False(Speech.GetLiveText(live));
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));

            // No longer in the window's list: neither a drop nor a new backend changes it.
            Speech.UseBackend(window, null);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
            RecordingSpeech.On(window);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));

            // Made live again, it follows the rule again.
            Speech.SetLiveText(live, true);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));
            Speech.UseBackend(window, null);
            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Configure_says_a_set_variable_in_its_log_and_writes_nothing_without_one()
    {
        var window = ShowWindow();
        var off = new RecordingLog();
        var on = new RecordingLog();
        var unset = new RecordingLog();
        try
        {
            Speech.Configure(off, " Off ");
            var line = Assert.Single(off.Entries);
            Assert.Equal(LogLevel.Info, line.Level);
            Assert.Equal("speech: VISUALCOMMIT_SPEECH= Off : no notifications; the polite live regions speak.", line.Message);

            // Configure's answer does not touch the tests' seam.
            var recorder = RecordingSpeech.On(window);
            Assert.True(Speech.IsAnnouncing(window));
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(window, Request));
            Assert.Equal(1, recorder.Count);

            Speech.Configure(on, "on");
            Assert.Equal("speech: VISUALCOMMIT_SPEECH=on: notifications where Windows has them.", Assert.Single(on.Entries).Message);
        }
        finally
        {
            // The answer as the test harness has it: the variable unset.
            Speech.Configure(unset, null);
            window.Close();
        }

        Assert.Empty(unset.Entries);
        Assert.Single(off.Entries);
        Assert.Single(on.Entries);
    }

    [AvaloniaFact]
    public void A_recorder_given_to_AppSession_Start_hears_from_the_windows_start()
    {
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using (var session = AppSession.Start(
            new AppPaths(data.Path),
            Application.Current!,
            new FakeFolderPicker(),
            new FakeFileLauncher(),
            new FakeClipboard(),
            gitEnvironment: GitIsolation.SessionGitEnvironment(data.Path),
            systemTheme: new FakeSystemTheme(true),
            tools: ToolCatalogues.Fixed,
            speech: recorder))
        {
            // In place before the window shows.
            Assert.False(session.MainWindow.IsVisible);
            Assert.True(Speech.IsAnnouncing(session.MainWindow));
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(session.MainWindow, Request));
            Assert.Equal([Request], recorder.Requests);

            session.MainWindow.Show();
            Dispatcher.UIThread.RunJobs();
            Assert.True(Speech.IsAnnouncing(session.MainWindow));
            Assert.False(recorder.IsDisposed);
        }

        // The session's window closed with it, and its backend with the window.
        Assert.True(recorder.IsDisposed);

        // ShellDriver passes it on, from Start and from StartWithTabs.
        using var shellData = new TempDirectory("data");
        var shellRecorder = new RecordingSpeech();
        using (var app = ShellDriver.StartWithTabs(shellData.Path, [null], speech: shellRecorder))
        {
            Assert.True(Speech.IsAnnouncing(app.Window));
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(app.Window, Request));
            Assert.Equal([Request], shellRecorder.Requests);
        }

        Assert.True(shellRecorder.IsDisposed);
    }

    [AvaloniaFact]
    public void The_start_tells_Speech_its_log_and_the_variable_through_its_reader()
    {
        using var data = new TempDirectory("data");
        try
        {
            Func<string, string?> reader = name => name == Speech.Variable ? "off" : null;
            AppSession.Start(
                new AppPaths(data.Path),
                Application.Current!,
                new FakeFolderPicker(),
                new FakeFileLauncher(),
                new FakeClipboard(),
                gitEnvironment: GitIsolation.SessionGitEnvironment(data.Path),
                systemTheme: new FakeSystemTheme(true),
                tools: ToolCatalogues.Fixed,
                readEnvironment: reader).Dispose();

            var line = Assert.Single(AppLogFile.ReadLines(data.Path), entry => entry.Contains("] speech: ", StringComparison.Ordinal));
            Assert.EndsWith("[INF] speech: VISUALCOMMIT_SPEECH=off: no notifications; the polite live regions speak.", line, StringComparison.Ordinal);
        }
        finally
        {
            Speech.Configure(NullAppLog.Instance, null);
        }

        // Without the variable, as every test process has it (GitIsolation), no line.
        using var unset = new TempDirectory("data");
        using (ShellDriver.Start(unset.Path))
        {
        }

        Assert.DoesNotContain(AppLogFile.ReadLines(unset.Path), entry => entry.Contains("] speech: ", StringComparison.Ordinal));
    }

    /// <summary>
    /// Fact 20 (15.8.5; 15.8.3's 3.4, "The period"): while the window's backend waits for a client, one
    /// try per <see cref="Speech.RetryPeriod"/>: a one-shot timer of the window's clock whose callback
    /// posts the try in a job at Background, armed again after each try; none once the backend no longer
    /// waits.
    /// </summary>
    [AvaloniaFact]
    public void A_backend_that_waits_for_a_client_is_tried_once_per_period_in_a_job_at_Background()
    {
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            var backend = new ScriptedSpeech(stages) { InAnnounce = scripted => scripted.IsWaitingForClient = true };
            Speech.UseBackend(window, backend, clock);
            Assert.Equal(0, clock.ArmedTimers);

            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(live, Request));
            Assert.Equal(1, clock.ArmedTimers);

            // 149 ms: no job.
            clock.Advance(Speech.RetryPeriod - TimeSpan.FromMilliseconds(1));
            RunJobsByStages(stages);
            Assert.Empty(backend.TryAgains);

            // 150 ms: the callback posts the try, which runs in a job at Background, and arms again.
            clock.Advance(TimeSpan.FromMilliseconds(1));
            Assert.Empty(backend.TryAgains);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.TryAgains);
            Assert.Equal(1, clock.ArmedTimers);

            // The second try finds the backend no longer waiting: no timer after it, and no third try.
            backend.InTryAgain = scripted => scripted.IsWaitingForClient = false;
            clock.Advance(Speech.RetryPeriod);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)", "RunJobs(Background)"], backend.TryAgains);
            Assert.Equal(0, clock.ArmedTimers);
            clock.Advance(Speech.RetryPeriod * 3);
            RunJobsByStages(stages);
            Assert.Equal(2, backend.TryAgains.Count);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Fact 21 (15.8.5; 15.8.3's 3.4): the window's close, a drop of its backend and a backend put in
    /// its place stop the tries: no timer is left armed, and a callback that had already posted its job
    /// posts one that calls nothing.
    /// </summary>
    [AvaloniaFact]
    public void The_tries_stop_at_the_close_at_a_drop_and_when_the_backend_is_replaced()
    {
        foreach (var way in new[] { "close", "drop", "replaced" })
        {
            foreach (var due in new[] { false, true })
            {
                // Each in a window of its own.
                var stages = new Stages();
                var clock = new ManualTimeProvider();
                var live = LiveElement();
                var window = ShowWindow(live);
                try
                {
                    var backend = new ScriptedSpeech(stages) { InAnnounce = scripted => scripted.IsWaitingForClient = true };
                    var other = new ScriptedSpeech(stages);
                    Speech.UseBackend(window, backend, clock);
                    Assert.Equal(SpeechOutcome.Raised, Speech.Announce(live, Request));
                    Assert.Equal(1, clock.ArmedTimers);
                    if (due)
                    {
                        // The callback has posted its try's job, which has not run.
                        clock.Advance(Speech.RetryPeriod);
                    }

                    switch (way)
                    {
                        case "close":
                            window.Close();
                            break;
                        case "drop":
                            backend.IsBroken = true;
                            Assert.False(Speech.IsAnnouncing(live));
                            break;
                        default:
                            Speech.UseBackend(window, other, clock);
                            break;
                    }

                    Assert.Equal(0, clock.ArmedTimers);
                    clock.Advance(Speech.RetryPeriod * 2);
                    Dispatcher.UIThread.RunJobs();
                    Assert.Empty(backend.TryAgains);
                    Assert.Empty(other.TryAgains);
                    Assert.Equal(0, clock.ArmedTimers);
                }
                finally
                {
                    CloseIfOpen(window);
                }
            }
        }
    }

    /// <summary>
    /// Fact 22 (15.8.5; 15.8.3's 3.4; the reviewer's R4): a try's job posted by a timer that has since
    /// been disposed and replaced (the backend stopped waiting and waited again before the job ran)
    /// calls nothing; the new timer stays armed and makes its own try.
    /// </summary>
    [AvaloniaFact]
    public void A_try_job_whose_timer_was_replaced_calls_nothing()
    {
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            var backend = new ScriptedSpeech(stages);
            Speech.UseBackend(window, backend, clock);
            backend.IsWaitingForClient = true;
            Speech.Announce(live, Request);
            clock.Advance(Speech.RetryPeriod);

            // Before the posted job runs: no longer waiting, then waiting again, by two Announces.
            backend.IsWaitingForClient = false;
            Speech.Announce(live, Request);
            Assert.Equal(0, clock.ArmedTimers);
            backend.IsWaitingForClient = true;
            Speech.Announce(live, Request);
            Assert.Equal(1, clock.ArmedTimers);

            RunJobsByStages(stages);
            Assert.Empty(backend.TryAgains);
            Assert.Equal(1, clock.ArmedTimers);

            clock.Advance(Speech.RetryPeriod);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.TryAgains);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Fact 23 (15.8.5; 15.8.3's 3.4; 15.3.4's sixth path): a backend that latches in a try is dropped by
    /// that job itself, its live elements Polite at once, and disposed once, in a job of its own at
    /// Background; no try follows.
    /// </summary>
    [AvaloniaFact]
    public void A_backend_that_latches_in_a_try_is_dropped_after_that_job()
    {
        const string AfterTheMarker = "a job at Background after the try's job";
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            AutomationLiveSetting? atTheMarker = null;
            var backend = new ScriptedSpeech(stages)
            {
                InAnnounce = scripted => scripted.IsWaitingForClient = true,
                InTryAgain = scripted =>
                {
                    scripted.IsBroken = true;
                    Dispatcher.UIThread.Post(
                        () =>
                        {
                            atTheMarker = AutomationProperties.GetLiveSetting(live);
                            stages.Now = AfterTheMarker;
                        },
                        DispatcherPriority.Background);
                },
            };
            Speech.UseBackend(window, backend, clock);
            Speech.Announce(live, Request);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));

            clock.Advance(Speech.RetryPeriod);
            RunJobsByStages(stages);

            Assert.Equal(["RunJobs(Background)"], backend.TryAgains);
            Assert.Equal(AutomationLiveSetting.Polite, atTheMarker);
            Assert.Equal([AfterTheMarker], backend.Disposes);
            Assert.Equal(0, clock.ArmedTimers);
            Assert.False(Speech.IsAnnouncing(live));

            clock.Advance(Speech.RetryPeriod * 2);
            Dispatcher.UIThread.RunJobs();
            Assert.Single(backend.TryAgains);
            Assert.Single(backend.Disposes);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Fact 24 (15.8.5; 15.8.3's 3.3), a guard: a recorder, which never waits for a client, arms no timer, at an announcement, a withdrawal or an activation.</summary>
    [AvaloniaFact]
    public void A_recorder_arms_no_timer()
    {
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            var recorder = new RecordingSpeech();
            Speech.UseBackend(window, recorder, clock);
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(live, Request));
            Speech.Withdraw(live, SpeechActivities.GitSetup);
            Activate(window);
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(0, clock.ArmedTimers);
            clock.Advance(Speech.RetryPeriod * 4);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Request], recorder.Requests);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Fact 25 (15.8.5; 15.8.3's 3.4; the lead's ruling A, its fact 7): <see cref="Speech.Withdraw"/>
    /// reaches the source's window's backend in one call carrying its activities in the order given, a
    /// null id among them passed on; the tries stop when the backend no longer waits after it; a null
    /// source or a null array throws; without a backend nothing is called.
    /// </summary>
    [AvaloniaFact]
    public void Withdraw_reaches_the_backend_and_the_tries_stop_when_nothing_waits()
    {
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        var bare = ShowWindow();
        try
        {
            var backend = new ScriptedSpeech(stages) { InAnnounce = scripted => scripted.IsWaitingForClient = true };
            Speech.UseBackend(window, backend, clock);
            Speech.Announce(live, Request);
            Assert.Equal(1, clock.ArmedTimers);

            // The backend stops waiting inside the withdrawal: Speech reads it after the call (T4).
            backend.InWithdraw = scripted => scripted.IsWaitingForClient = false;
            Assert.Equal(1, clock.ArmedTimers);
            Speech.Withdraw(live, SpeechActivities.GitSetup, SpeechActivities.GitSetupError);
            Assert.Equal([SpeechActivities.GitSetup, SpeechActivities.GitSetupError], Assert.Single(backend.WithdrawCalls));
            Assert.Equal([(TestStage, SpeechActivities.GitSetup), (TestStage, SpeechActivities.GitSetupError)], backend.Withdrawals);
            Assert.Equal(0, clock.ArmedTimers);

            // A null id is passed on, in its place, for the backend to pass over.
            Speech.Withdraw(live, null!, SpeechActivities.GitSetup);
            Assert.Equal(2, backend.WithdrawCalls.Count);
            Assert.Equal([null!, SpeechActivities.GitSetup], backend.WithdrawCalls[1]);

            Assert.Throws<ArgumentNullException>(() => Speech.Withdraw(null!, SpeechActivities.GitSetup));
            Assert.Throws<ArgumentNullException>(() => Speech.Withdraw(live, (string[])null!));
            Assert.Equal(2, backend.WithdrawCalls.Count);

            // Without a backend: nothing called, nothing thrown; the headless window has none.
            Speech.UseBackend(window, null);
            Speech.Withdraw(live, SpeechActivities.GitSetupError);
            Speech.Withdraw(bare, SpeechActivities.GitSetup);
            Assert.Equal(2, backend.WithdrawCalls.Count);
            Assert.Empty(backend.TryAgains);
        }
        finally
        {
            window.Close();
            bare.Close();
        }
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 7; 15.3.4's paths, as fact 23 holds for a
    /// try): a backend that latches inside <see cref="Speech.Withdraw"/> (a raise refused in the
    /// withdrawal's walk) is dropped by that call itself: its live elements Polite at once, its tries
    /// stopped, and disposed once, in a job of its own at Background.
    /// </summary>
    [AvaloniaFact]
    public void A_backend_that_latches_inside_Withdraw_is_dropped_after_that_call()
    {
        const string AfterTheMarker = "a job at Background after the withdrawal";
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            var backend = new ScriptedSpeech(stages)
            {
                InAnnounce = scripted => scripted.IsWaitingForClient = true,
                InWithdraw = scripted =>
                {
                    scripted.IsBroken = true;
                    Dispatcher.UIThread.Post(() => stages.Now = AfterTheMarker, DispatcherPriority.Background);
                },
            };
            Speech.UseBackend(window, backend, clock);
            Speech.Announce(live, Request);
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));
            Assert.Equal(1, clock.ArmedTimers);

            Speech.Withdraw(live, SpeechActivities.GitSetup, SpeechActivities.GitSetupError);

            Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(live));
            Assert.Equal(0, clock.ArmedTimers);
            Assert.Empty(backend.Disposes);
            RunJobsByStages(stages);
            Assert.Equal([AfterTheMarker], backend.Disposes);
            Assert.False(Speech.IsAnnouncing(live));

            clock.Advance(Speech.RetryPeriod * 2);
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(backend.TryAgains);
            Assert.Single(backend.WithdrawCalls);
            Assert.Single(backend.Disposes);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Beyond 15.8.5's list (the tests' reader's F1; 15.8.3's 3.4, its first bullet): the tries are
    /// armed after the activation's <c>CameToFront</c> job when the backend waits after it (a kept text
    /// raised again at the front's return), and at once when <see cref="Speech.UseBackend"/> puts in a
    /// backend that waits already; each makes its try one period later, in a job at Background.
    /// </summary>
    [AvaloniaFact]
    public void The_tries_resume_after_the_activations_job_and_for_a_backend_put_in_that_waits()
    {
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var window = ShowWindow();
        try
        {
            var backend = new ScriptedSpeech(stages) { InCameToFront = scripted => scripted.IsWaitingForClient = true };
            Speech.UseBackend(window, backend, clock);
            Assert.Equal(0, clock.ArmedTimers);

            Activate(window);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);
            Assert.Equal(1, clock.ArmedTimers);

            clock.Advance(Speech.RetryPeriod);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.TryAgains);
        }
        finally
        {
            window.Close();
        }

        var putInStages = new Stages();
        var putInClock = new ManualTimeProvider();
        var putIn = ShowWindow();
        try
        {
            var waiting = new ScriptedSpeech(putInStages) { IsWaitingForClient = true };
            Speech.UseBackend(putIn, waiting, putInClock);
            Assert.Equal(1, putInClock.ArmedTimers);

            putInClock.Advance(Speech.RetryPeriod);
            RunJobsByStages(putInStages);
            Assert.Equal(["RunJobs(Background)"], waiting.TryAgains);
        }
        finally
        {
            putIn.Close();
        }
    }

    /// <summary>
    /// The front's signal (D487; its fact (iv)): the backend's <see cref="ISpeechBackend.FrontGained"/>
    /// posts the backend's <c>CameToFront</c> as the window's activation does, once, after the rounds
    /// at Loaded and in a job at Background, never during the signal; a later signal, one more.
    /// </summary>
    [AvaloniaFact]
    public void A_FrontGained_signal_calls_CameToFront_once_in_a_job_at_Background_as_an_activation_does()
    {
        var stages = new Stages();
        var window = ShowWindow();
        try
        {
            var backend = new ScriptedSpeech(stages);
            Speech.UseBackend(window, backend);
            Dispatcher.UIThread.RunJobs();

            stages.Now = "the FrontGained signal";
            backend.RaiseFrontGained();
            stages.Now = TestStage;
            Assert.Empty(backend.CameToFronts);

            RunJobs(stages, DispatcherPriority.Loaded);
            Assert.Empty(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Input);
            Assert.Empty(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Background);
            Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);

            backend.RaiseFrontGained();
            Assert.Single(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Loaded);
            Assert.Single(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Input);
            Assert.Single(backend.CameToFronts);
            RunJobs(stages, DispatcherPriority.Background);
            Assert.Equal(["RunJobs(Background)", "RunJobs(Background)"], backend.CameToFronts);
            Assert.Empty(backend.Announces);
            Assert.Empty(backend.TryAgains);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// The front's signal (D487; its fact (v)): one front job per window at a time: an activation and a
    /// FrontGained in the same turn, in either order, and two signals in a row, give one
    /// <c>CameToFront</c>; once that job has run, a later signal or activation gives another.
    /// </summary>
    [AvaloniaFact]
    public void An_activation_and_a_FrontGained_in_one_turn_give_one_CameToFront_and_a_later_one_another()
    {
        foreach (var order in new[] { "activation first", "signal first", "two signals" })
        {
            // Each in a window of its own.
            var stages = new Stages();
            var window = ShowWindow();
            try
            {
                var backend = new ScriptedSpeech(stages);
                Speech.UseBackend(window, backend);
                Dispatcher.UIThread.RunJobs();

                switch (order)
                {
                    case "activation first":
                        Activate(window);
                        backend.RaiseFrontGained();
                        break;
                    case "signal first":
                        backend.RaiseFrontGained();
                        Activate(window);
                        break;
                    default:
                        backend.RaiseFrontGained();
                        backend.RaiseFrontGained();
                        break;
                }

                RunJobsByStages(stages);
                Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);

                backend.RaiseFrontGained();
                RunJobsByStages(stages);
                Assert.Equal(2, backend.CameToFronts.Count);

                Activate(window);
                RunJobsByStages(stages);
                Assert.Equal(["RunJobs(Background)", "RunJobs(Background)", "RunJobs(Background)"], backend.CameToFronts);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>
    /// The front's signal (D487; its fact (vi)): after the window's close, a drop of its backend, its
    /// taking out and its replacement by <see cref="Speech.UseBackend"/>, the old backend's signal calls
    /// nothing and <see cref="Speech"/> holds no handler on it; a job the old backend's signal posted
    /// before calls nothing; the backend put in its place has the window's handler, and its own signal
    /// is not held back by the old one's job.
    /// </summary>
    [AvaloniaFact]
    public void After_a_close_a_drop_or_a_replacement_the_old_backends_signal_calls_nothing_and_holds_no_handler()
    {
        foreach (var way in new[] { "close", "drop", "taken out", "replaced" })
        {
            foreach (var pending in new[] { false, true })
            {
                // Each in a window of its own.
                var stages = new Stages();
                var live = LiveElement();
                var window = ShowWindow(live);
                try
                {
                    var backend = new ScriptedSpeech(stages);
                    var other = new ScriptedSpeech(stages);
                    Speech.UseBackend(window, backend);
                    Dispatcher.UIThread.RunJobs();
                    Assert.Equal(1, backend.FrontGainedHandlers);
                    if (pending)
                    {
                        // Its job posted and not run.
                        backend.RaiseFrontGained();
                    }

                    switch (way)
                    {
                        case "close":
                            window.Close();
                            break;
                        case "drop":
                            backend.IsBroken = true;
                            Assert.False(Speech.IsAnnouncing(live));
                            break;
                        case "taken out":
                            Speech.UseBackend(window, null);
                            break;
                        default:
                            Speech.UseBackend(window, other);
                            break;
                    }

                    Assert.Equal(0, backend.FrontGainedHandlers);
                    backend.RaiseFrontGained();
                    if (way == "replaced")
                    {
                        // In the same turn, the old backend's job still pending when it was: the new
                        // backend's signal posts its own job.
                        Assert.Equal(1, other.FrontGainedHandlers);
                        other.RaiseFrontGained();
                    }

                    RunJobsByStages(stages);
                    Assert.Empty(backend.CameToFronts);
                    Assert.Equal(way == "replaced" ? ["RunJobs(Background)"] : [], other.CameToFronts);
                    Assert.Equal(way == "replaced" ? 1 : 0, other.FrontGainedHandlers);
                }
                finally
                {
                    CloseIfOpen(window);
                }
            }
        }
    }

    /// <summary>
    /// The front's signal (D487; its fact (vii)): when the backend waits for a client after the
    /// signal's <c>CameToFront</c> (a kept text raised again at the front), the tries' timer is armed,
    /// as after the activation's job, and its try comes one period later in a job at Background.
    /// </summary>
    [AvaloniaFact]
    public void The_tries_are_armed_after_the_signals_job_when_the_backend_waits()
    {
        var stages = new Stages();
        var clock = new ManualTimeProvider();
        var window = ShowWindow();
        try
        {
            var backend = new ScriptedSpeech(stages) { InCameToFront = scripted => scripted.IsWaitingForClient = true };
            Speech.UseBackend(window, backend, clock);
            Assert.Equal(0, clock.ArmedTimers);

            backend.RaiseFrontGained();
            Assert.Equal(0, clock.ArmedTimers);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);
            Assert.Equal(1, clock.ArmedTimers);

            clock.Advance(Speech.RetryPeriod);
            RunJobsByStages(stages);
            Assert.Equal(["RunJobs(Background)"], backend.TryAgains);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// The front's signal (D487; its fact (viii)): a backend that latches in the signal's
    /// <c>CameToFront</c> is dropped by that job itself, its live elements Polite at once, disposed once in
    /// a job of its own at Background, and its next signal calls nothing.
    /// </summary>
    [AvaloniaFact]
    public void A_backend_that_latches_in_the_signals_CameToFront_is_dropped_after_that_job()
    {
        const string AfterTheMarker = "a job at Background after the signal's CameToFront job";
        var stages = new Stages();
        var live = LiveElement();
        var window = ShowWindow(live);
        try
        {
            AutomationLiveSetting? atTheMarker = null;
            var backend = new ScriptedSpeech(stages)
            {
                InCameToFront = scripted =>
                {
                    scripted.IsBroken = true;
                    Dispatcher.UIThread.Post(
                        () =>
                        {
                            atTheMarker = AutomationProperties.GetLiveSetting(live);
                            stages.Now = AfterTheMarker;
                        },
                        DispatcherPriority.Background);
                },
            };
            Speech.UseBackend(window, backend);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(live));

            backend.RaiseFrontGained();
            RunJobsByStages(stages);

            Assert.Equal(["RunJobs(Background)"], backend.CameToFronts);
            Assert.Equal(AutomationLiveSetting.Polite, atTheMarker);
            Assert.Equal([AfterTheMarker], backend.Disposes);
            Assert.False(Speech.IsAnnouncing(live));
            Assert.Equal(0, backend.FrontGainedHandlers);

            backend.RaiseFrontGained();
            Dispatcher.UIThread.RunJobs();
            Assert.Single(backend.CameToFronts);
            Assert.Single(backend.Disposes);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// The front's signal (D487; its fact (ix)): a recorder put in has the window's handler on its
    /// <see cref="RecordingSpeech.FrontGained"/>; its signal's job runs without a failure and the recorder,
    /// which keeps no <c>CameToFront</c>, records nothing for it, arms no timer and stays the window's;
    /// at the close the handler is gone.
    /// </summary>
    [AvaloniaFact]
    public void A_recorder_put_in_follows_the_front_signal_and_records_nothing_for_it()
    {
        var clock = new ManualTimeProvider();
        var live = LiveElement();
        var window = ShowWindow(live);
        var recorder = new RecordingSpeech();
        try
        {
            Assert.Equal(0, recorder.FrontGainedHandlers);
            Speech.UseBackend(window, recorder, clock);
            Assert.Equal(1, recorder.FrontGainedHandlers);
            Assert.Equal(SpeechOutcome.Raised, Speech.Announce(live, Request));

            recorder.RaiseFrontGained();
            Dispatcher.UIThread.RunJobs();

            Assert.Equal([Request], recorder.Requests);
            Assert.Empty(recorder.Withdrawn);
            Assert.Equal(0, clock.ArmedTimers);
            Assert.True(Speech.IsAnnouncing(live));
            Assert.False(recorder.IsDisposed);
        }
        finally
        {
            window.Close();
        }

        Assert.True(recorder.IsDisposed);
        Assert.Equal(0, recorder.FrontGainedHandlers);
    }

    /// <summary>A text block marked <see cref="Speech.LiveTextProperty"/>, as the views mark the texts they announce.</summary>
    private static TextBlock LiveElement()
    {
        var block = new TextBlock { Text = "Ready" };
        Speech.SetLiveText(block, true);
        return block;
    }

    private static Window ShowWindow(params Control[] children) => ShowWindow(children, out _);

    private static Window ShowWindow(Control[] children, out StackPanel panel)
    {
        panel = new StackPanel();
        panel.Children.AddRange(children);
        var window = new Window { Width = 400, Height = 300, Content = panel };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static Window ShowWindow(Control child, out StackPanel panel) => ShowWindow([child], out panel);

    private static void CloseIfOpen(Window window)
    {
        if (window.PlatformImpl is not null)
        {
            window.Close();
        }
    }

    /// <summary>
    /// Runs the dispatcher's jobs in three stages, <c>RunJobs(Loaded)</c>, <c>RunJobs(Input)</c> and
    /// <c>RunJobs(Background)</c>: a job at Default or Input, which lie between Loaded and Background
    /// (Avalonia 12.1.3's <c>DispatcherPriority</c>: Loaded +1, Default 0, Input −1, Background −2),
    /// runs in the second, so that a call recorded in the third came in a job at Background.
    /// </summary>
    private static void RunJobsByStages(Stages stages)
    {
        RunJobs(stages, DispatcherPriority.Loaded);
        RunJobs(stages, DispatcherPriority.Input);
        RunJobs(stages, DispatcherPriority.Background);
    }

    /// <summary>Runs the dispatcher's jobs at <paramref name="priority"/> and above, with the stage named after it.</summary>
    private static void RunJobs(Stages stages, DispatcherPriority priority)
    {
        stages.Now = $"RunJobs({priority})";
        try
        {
            Dispatcher.UIThread.RunJobs(priority);
        }
        finally
        {
            stages.Now = TestStage;
        }
    }

    /// <summary>
    /// Calls <paramref name="window"/>'s platform's Activated callback, as a platform reports the
    /// window activated; read by reflection, as <c>MainWindowBringForwardTests.Deactivate</c> reads
    /// the Deactivated one: Avalonia does not let code outside it reach the callback.
    /// </summary>
    private static void Activate(Window window)
    {
        var impl = window.PlatformImpl ?? throw new InvalidOperationException("The window has no platform implementation.");
        var callback = impl.GetType().GetProperty("Activated", BindingFlags.Instance | BindingFlags.Public);
        if (impl.GetType().FullName != "Avalonia.Headless.HeadlessWindowImpl" || callback?.GetValue(impl) is not Action activated)
        {
            throw new InvalidOperationException(
                $"The window's {impl.GetType().FullName} has no public Activated callback: not a headless window, or Avalonia.Headless changed, and the test needs another way to activate it.");
        }

        activated();
    }

    /// <summary>Where the test is: <see cref="TestStage"/>, or the <c>RunJobs</c> it is in.</summary>
    private sealed class Stages
    {
        public string Now { get; set; } = TestStage;
    }

    /// <summary>
    /// A backend whose next outcome, whose <see cref="IsBroken"/> and whose <see cref="IsWaitingForClient"/>
    /// are settable, also from inside its <see cref="Announce"/>, <see cref="CameToFront"/>,
    /// <see cref="TryAgain"/> and <see cref="Withdraw"/>, and which keeps, for each of its <see cref="Announce"/>,
    /// <see cref="CameToFront"/>, <see cref="TryAgain"/>, <see cref="Withdraw"/> and
    /// <see cref="Dispose"/> calls, the stage it came in (a withdrawal with each of its activities, in
    /// the order given); its <see cref="FrontGained"/> is raised by the test (<see cref="RaiseFrontGained"/>),
    /// and its handlers counted.
    /// </summary>
    private sealed class ScriptedSpeech(Stages stages) : ISpeechBackend
    {
        /// <summary><see cref="FrontGained"/>'s handlers.</summary>
        private Action? _frontGained;

        public SpeechOutcome NextOutcome { get; set; } = SpeechOutcome.Raised;

        public bool IsBroken { get; set; }

        public bool IsWaitingForClient { get; set; }

        public Action<ScriptedSpeech>? InAnnounce { get; init; }

        public Action<ScriptedSpeech>? InCameToFront { get; init; }

        public Action<ScriptedSpeech>? InTryAgain { get; set; }

        /// <summary>Run inside <see cref="Withdraw"/>, after the call is recorded.</summary>
        public Action<ScriptedSpeech>? InWithdraw { get; set; }

        public List<string> TryAgains { get; } = [];

        public List<(string Stage, string ActivityId)> Withdrawals { get; } = [];

        /// <summary>Each <see cref="Withdraw"/> call's ids, as given, one entry per call.</summary>
        public List<IReadOnlyList<string>> WithdrawCalls { get; } = [];

        public List<string> Announces { get; } = [];

        public List<string> CameToFronts { get; } = [];

        public List<string> Disposes { get; } = [];

        /// <summary>How many handlers <see cref="FrontGained"/> has now: <see cref="Speech"/>'s one while the backend is a window's.</summary>
        public int FrontGainedHandlers => _frontGained?.GetInvocationList().Length ?? 0;

        /// <summary>Raised only by <see cref="RaiseFrontGained"/>, as a raiser's signal passed on (D487).</summary>
        public event Action? FrontGained
        {
            add => _frontGained += value;
            remove => _frontGained -= value;
        }

        /// <summary>Raises <see cref="FrontGained"/> on the calling thread, as the backend passes its raiser's signal on.</summary>
        public void RaiseFrontGained() => _frontGained?.Invoke();

        public SpeechOutcome Announce(SpeechRequest request)
        {
            Announces.Add(stages.Now);
            InAnnounce?.Invoke(this);
            return NextOutcome;
        }

        public void CameToFront()
        {
            CameToFronts.Add(stages.Now);
            InCameToFront?.Invoke(this);
        }

        public void TryAgain()
        {
            TryAgains.Add(stages.Now);
            InTryAgain?.Invoke(this);
        }

        public void Withdraw(IReadOnlyList<string> activityIds)
        {
            WithdrawCalls.Add([.. activityIds]);
            foreach (var activityId in activityIds)
            {
                Withdrawals.Add((stages.Now, activityId));
            }

            InWithdraw?.Invoke(this);
        }

        public void Dispose() => Disposes.Add(stages.Now);
    }
}
