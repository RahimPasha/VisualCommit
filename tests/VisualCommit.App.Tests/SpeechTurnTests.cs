using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// One element's requests, said once per dispatcher turn (D474 (2); docs/phase-8a-design.md 15.3.2,
/// 15.3.3; the facts of 15.3.6, numbered as there), on bare headless windows with the contract's
/// recorder: the newest request of each slot, in the order the slots were first asked, in one job at
/// Background after the turn's other jobs; nothing kept while the window has no backend; nothing said
/// from a source that has left its window or is hidden when the job runs.
/// </summary>
public sealed class SpeechTurnTests
{
    private const string TestStage = "the test";

    private static readonly SpeechRequest Fetching = new("Fetching from origin…", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Fetched = new("Fetched from origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Pushed = new("Pushed to origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Title = new("VisualCommit needs Git", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    private static readonly SpeechRequest Body = new("Git was not found on this computer.", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    private static readonly SpeechRequest Checking = new("Checking…", SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>Fact 1 (15.3.6; 15.3.3): the newest request of each slot, said once after the turn, in the order the slots were first asked; an ask from inside the job goes into the next turn.</summary>
    [AvaloniaFact]
    public void What_is_asked_in_one_turn_is_said_once_after_it_the_newest_of_each_slot_in_the_order_first_asked()
    {
        var source = new TextBlock { Text = "Ready" };
        var window = ShowWindow(source);
        try
        {
            var recorder = RecordingSpeech.On(window);
            var turn = new SpeechTurn(source);

            turn.Ask("status", Fetching);
            turn.Ask("title", Title);
            turn.Ask("status", Fetched);

            // Nothing is said inside the turn.
            Assert.Equal(0, recorder.Count);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Fetched, Title], recorder.Requests);

            // Said once: the next jobs say nothing more.
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, recorder.Count);

            // The next turn: the slots in the order first asked in it. An ask made inside its job,
            // here from a request's said, goes into the turn after it and takes no place in this one.
            turn.Ask("title", Body, said: () => turn.Ask("status", Fetching));
            turn.Ask("status", Pushed);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Body, Pushed, Fetching], recorder.Since(2));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Fact 2 (15.3.6; 15.3.3): <c>Drop</c> takes back a slot's request of the turn; <c>Holds</c> until the job or the drop; <c>said</c> once, after the request was passed on, and never for one dropped or replaced.</summary>
    [AvaloniaFact]
    public void Drop_takes_back_what_a_slot_asked_in_the_turn()
    {
        var source = new TextBlock { Text = "Ready" };
        var window = ShowWindow(source);
        try
        {
            var recorder = RecordingSpeech.On(window);
            var turn = new SpeechTurn(source);
            var said = new List<string>();
            var countAtSaid = new Dictionary<string, int>();
            Action Said(string name) => () =>
            {
                said.Add(name);
                countAtSaid[name] = recorder.Count;
            };

            turn.Ask("status", Fetching, Said("replaced"));
            turn.Ask("status", Fetched, Said("kept"));
            turn.Ask("title", Title, Said("dropped"));
            Assert.True(turn.Holds("status"));
            Assert.True(turn.Holds("title"));
            Assert.False(turn.Holds("error"));

            turn.Drop("title");
            Assert.False(turn.Holds("title"));
            Assert.True(turn.Holds("status"));

            // A slot that asked nothing: nothing to take back.
            turn.Drop("error");
            Assert.Empty(said);

            Dispatcher.UIThread.RunJobs();

            Assert.False(turn.Holds("status"));
            Assert.Equal([Fetched], recorder.Requests);
            Assert.Equal(["kept"], said);

            // Called once it had passed the request on: the recorder had it then.
            Assert.Equal(1, countAtSaid["kept"]);

            // Dropped and asked again in the same turn: the second ask is said.
            turn.Ask("error", Checking, Said("dropped first"));
            turn.Drop("error");
            turn.Ask("error", Checking with { Text = "Choose a git program to check" }, Said("asked again"));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Fetched, Checking with { Text = "Choose a git program to check" }], recorder.Requests);
            Assert.Equal(["kept", "asked again"], said);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Fact 3 (15.3.6; 15.3.2, 15.3.3; 15.8.5): with no backend an ask keeps nothing and calls its <c>said</c> at once; a source in no window keeps nothing either.</summary>
    [AvaloniaFact]
    public void Nothing_is_posted_without_a_backend()
    {
        var source = new TextBlock { Text = "Ready" };
        var window = ShowWindow([source], out var panel);
        try
        {
            var turn = new SpeechTurn(source);
            var said = 0;

            // No backend (the headless window has none): nothing kept, said at once.
            turn.Ask("status", Fetching, () => said++);
            Assert.Equal(1, said);
            Assert.False(turn.Holds("status"));

            // Nothing was kept for a backend that comes before the jobs run.
            var recorder = RecordingSpeech.On(window);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(0, recorder.Count);

            // With the backend: kept, and said at the job.
            turn.Ask("status", Pushed, () => said++);
            Assert.Equal(1, said);
            Assert.True(turn.Holds("status"));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Pushed], recorder.Requests);
            Assert.Equal(2, said);

            // A source asked before it is attached to a window keeps nothing; asked again once
            // attached, it is said.
            var late = new TextBlock { Text = "It still did not answer." };
            var lateTurn = new SpeechTurn(late);
            lateTurn.Ask("status", Title, () => said++);
            Assert.Equal(3, said);
            Assert.False(lateTurn.Holds("status"));
            panel.Children.Add(late);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Pushed], recorder.Requests);

            lateTurn.Ask("status", Body, () => said++);
            Assert.Equal(3, said);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal([Pushed, Body], recorder.Requests);
            Assert.Equal(4, said);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Fact 4 (15.3.6; 15.3.3): at the job, a source that has left its window or is not effectively visible says nothing, beside one that stays shown, which is said.</summary>
    [AvaloniaFact]
    public void A_source_that_left_its_window_or_is_hidden_at_the_job_says_nothing()
    {
        var stays = new TextBlock { Text = "Ready" };
        var leaves = new TextBlock { Text = "Ready" };
        var hidden = new TextBlock { Text = "Ready" };
        var underHidden = new TextBlock { Text = "Ready" };
        var hiddenParent = new StackPanel { Children = { underHidden } };
        var window = ShowWindow([stays, leaves, hidden, hiddenParent], out var panel);
        try
        {
            var recorder = RecordingSpeech.On(window);
            var staysTurn = new SpeechTurn(stays);
            var leavesTurn = new SpeechTurn(leaves);
            var hiddenTurn = new SpeechTurn(hidden);
            var underHiddenTurn = new SpeechTurn(underHidden);
            var said = new List<string>();

            // All four shown in the window when they ask: each kept.
            staysTurn.Ask("status", Fetched, () => said.Add("stays"));
            leavesTurn.Ask("status", Fetching, () => said.Add("leaves"));
            hiddenTurn.Ask("title", Title, () => said.Add("hidden"));
            underHiddenTurn.Ask("error", Checking, () => said.Add("under hidden"));
            Assert.True(leavesTurn.Holds("status"));
            Assert.True(hiddenTurn.Holds("title"));
            Assert.True(underHiddenTurn.Holds("error"));

            // Before the job: one leaves the window, one is hidden, one's parent is hidden.
            panel.Children.Remove(leaves);
            hidden.IsVisible = false;
            hiddenParent.IsVisible = false;
            Assert.False(underHidden.IsEffectivelyVisible);

            Dispatcher.UIThread.RunJobs();

            Assert.Equal([Fetched], recorder.Requests);

            // A request the job does not pass on never calls its said (15.3.3: said once it has
            // passed the request to Speech.Announce): an element that marks its news told there, the
            // status bar, keeps a hidden bar's news untold.
            Assert.Equal(["stays"], said);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Beyond 15.3.6's list (15.3.3, "Ask from inside the job goes into the next one"; 15.1.4, G2; the
    /// readers' round 1, R-4): a turn's job that a nested message loop runs during a raise of the job
    /// before it (staged by a backend that runs the dispatcher's jobs inside its own call, as
    /// UiaRaiseNotificationEvent might) is said after that job's last slot, so that a turn's title and
    /// body are never said around the next turn's title.
    /// </summary>
    [AvaloniaFact]
    public void A_turn_asked_during_a_raise_of_the_turn_before_is_said_after_that_turn()
    {
        var source = new TextBlock { Text = "VisualCommit needs Git" };
        var window = ShowWindow(source);
        try
        {
            var turn = new SpeechTurn(source);
            var tooOld = new SpeechRequest("Git 2.29.0 is too old", SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true);
            var said = new List<string>();
            var backend = new NestingSpeech(() =>
            {
                // During the title's raise: a job asks the next state's title, and the nested loop
                // runs the dispatcher's jobs, Background among them.
                Dispatcher.UIThread.Post(() => turn.Ask("title", tooOld, () => said.Add("too old")), DispatcherPriority.Default);
                Dispatcher.UIThread.RunJobs();
            });
            Speech.UseBackend(window, backend);

            turn.Ask("title", Title, () => said.Add("title"));
            turn.Ask("body", Body, () => said.Add("body"));
            Dispatcher.UIThread.RunJobs();

            Assert.Equal([Title, Body, tooOld], backend.Requests);
            Assert.Equal(["title", "body", "too old"], said);
            Assert.False(turn.Holds("title"));

            // Said once: the next jobs say nothing more.
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(3, backend.Requests.Count);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Fact 5 (15.3.6; 15.3.2): the turn's job runs at Background, after the turn's jobs at Loaded and Default (and Input) posted after the ask.</summary>
    [AvaloniaFact]
    public void The_job_runs_after_the_turns_loaded_and_default_jobs()
    {
        var source = new TextBlock { Text = "Ready" };
        var window = ShowWindow(source);
        try
        {
            var stages = new Stages();
            var order = new List<string>();
            Speech.UseBackend(window, new OrderSpeech(order, stages));
            var turn = new SpeechTurn(source);

            turn.Ask("status", Fetched);
            Dispatcher.UIThread.Post(() => order.Add("a job at Loaded"), DispatcherPriority.Loaded);
            Dispatcher.UIThread.Post(() => order.Add("a job at Default"), DispatcherPriority.Default);
            Dispatcher.UIThread.Post(() => order.Add("a job at Input"), DispatcherPriority.Input);

            // Nothing in Avalonia 12.1.3 tells a job its own priority: the RunJobs stage in which the
            // request comes tells it came in a job at Background, not at Default or Input.
            RunJobs(stages, DispatcherPriority.Loaded);
            RunJobs(stages, DispatcherPriority.Input);
            RunJobs(stages, DispatcherPriority.Background);

            Assert.Equal(
                ["a job at Loaded", "a job at Default", "a job at Input", $"{Fetched.Text}, in RunJobs(Background)"],
                order);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window ShowWindow(Control child) => ShowWindow([child], out _);

    private static Window ShowWindow(Control[] children, out StackPanel panel)
    {
        panel = new StackPanel();
        panel.Children.AddRange(children);
        var window = new Window { Width = 400, Height = 300, Content = panel };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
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

    /// <summary>Where the test is: <see cref="TestStage"/>, or the <c>RunJobs</c> it is in.</summary>
    private sealed class Stages
    {
        public string Now { get; set; } = TestStage;
    }

    /// <summary>A backend that records each request as it comes and, inside its first call, runs <paramref name="nested"/> once: a nested message loop during a raise.</summary>
    private sealed class NestingSpeech(Action nested) : ISpeechBackend
    {
        private Action? _nested = nested;

        public List<SpeechRequest> Requests { get; } = [];

        public bool IsBroken => false;

        public bool IsWaitingForClient => false;

        /// <summary>Never raised: the fake has no raiser (D487).</summary>
        public event Action? FrontGained
        {
            add { }
            remove { }
        }

        public SpeechOutcome Announce(SpeechRequest request)
        {
            Requests.Add(request);
            var during = _nested;
            _nested = null;
            during?.Invoke();
            return SpeechOutcome.Raised;
        }

        public void CameToFront()
        {
        }

        public void TryAgain()
        {
        }

        public void Withdraw(IReadOnlyList<string> activityIds)
        {
        }

        public void Dispose()
        {
        }
    }

    /// <summary>A backend that writes each request's words, with the stage it came in, into the test's one list.</summary>
    private sealed class OrderSpeech(List<string> order, Stages stages) : ISpeechBackend
    {
        public bool IsBroken => false;

        public bool IsWaitingForClient => false;

        /// <summary>Never raised: the fake has no raiser (D487).</summary>
        public event Action? FrontGained
        {
            add { }
            remove { }
        }

        public SpeechOutcome Announce(SpeechRequest request)
        {
            order.Add($"{request.Text}, in {stages.Now}");
            return SpeechOutcome.Raised;
        }

        public void CameToFront()
        {
        }

        public void TryAgain()
        {
        }

        public void Withdraw(IReadOnlyList<string> activityIds)
        {
        }

        public void Dispose()
        {
        }
    }
}
