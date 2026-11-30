using System.Runtime.InteropServices;
using VisualCommit.App.Accessibility;
using VisualCommit.Core.Logging;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The Windows backend's rules (D474 (2), D475; docs/phase-8a-design.md 15.1.4, 15.1.8, 15.3.4; the
/// facts of 15.3.6, numbered as there), held on any system with no window over a fake raiser:
/// nothing raised while no client listens or while the window is not in front; the first-run
/// screen's requests held for the front, the newest of their group; a raise under way queues what
/// comes during it; a refused or failed raise, or a raiser's answer that throws, latches the backend,
/// which says so (<see cref="ISpeechBackend.IsBroken"/>) and writes one Warning; nothing it does
/// throws (15.1.9's "As built", (8): <see cref="Speech"/> catches nothing a backend throws); no
/// announced word reaches the log.
/// </summary>
public sealed class RuledSpeechBackendTests
{
    private const int SOk = 0;

    private const int SFalse = 1;

    private const int EFail = unchecked((int)0x80004005);

    /// <summary>The end of each Warning of a latch (15.1.8).</summary>
    private const string LiveRegionsSpeak = "; the window's live regions speak from now on.";

    /// <summary>15.1.8's two lines for the answer of <c>ClientsAreListening</c>.</summary>
    private const string NoClientLine = "speech: no client listens; requests are dropped until one does.";

    private const string ClientLine = "speech: a client listens.";

    private static readonly SpeechRequest Fetching = new("Fetching from origin…", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Fetched = new("Fetched from origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Pull = new("Pull, Ctrl+Shift+L", SpeechActivities.Palette, SpeechProcessing.ImportantMostRecent);

    /// <summary>G1's title and body (15.1.4): All each, held for the front.</summary>
    private static readonly SpeechRequest Title = new("VisualCommit needs Git", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    private static readonly SpeechRequest Body = new("Git was not found on this computer.", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    /// <summary>G2: a later title of the same screen, MostRecent, held for the front.</summary>
    private static readonly SpeechRequest TooOld = new("Git 2.29.0 is too old", SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>G3: the error line, an activity of its own, MostRecent, held for the front.</summary>
    private static readonly SpeechRequest Checking = new("Checking…", SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>Fact 1 (15.3.6; 15.3.4, rule 4): no listening client, <see cref="SpeechOutcome.NoClient"/>; nothing kept or made.</summary>
    [Fact]
    public void Without_a_listening_client_a_request_is_dropped_and_nothing_is_raised()
    {
        var (backend, raiser, _) = Make();
        raiser.Listening = false;

        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(Fetching));

        // One that would wait for the front is not kept either: rule 4 comes before rule 6.
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(Title));
        Assert.False(backend.ClientsAreListening);
        Assert.Empty(raiser.Raised);

        // A client comes, and the window comes to the front: nothing was kept, nothing is raised.
        raiser.Listening = true;
        raiser.InFront = true;
        Assert.True(backend.ClientsAreListening);
        backend.CameToFront();
        Assert.Empty(raiser.Raised);

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([Fetched], raiser.Raised);
        Assert.False(backend.IsBroken);
    }

    /// <summary>Fact 2 (15.3.6; 15.3.4, rules 2 and 7): in front, each request raised once, as it came: its words, activity, processing and hold.</summary>
    [Fact]
    public void In_front_each_request_is_raised_once_with_its_words_activity_and_processing()
    {
        var (backend, raiser, _) = Make();
        SpeechRequest[] requests = [Pull, Title, Fetched];

        foreach (var request in requests)
        {
            Assert.Equal(SpeechOutcome.Raised, backend.Announce(request));
        }

        // A request that would wait for the front is raised at once in front.
        Assert.Equal(requests, raiser.Raised);

        // A non-negative HRESULT other than S_OK is a raise too (rule 7).
        raiser.Answers.Enqueue(SFalse);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Checking));
        Assert.False(backend.IsBroken);

        // A white text is Empty and reaches no raise (rule 2).
        Assert.Equal(SpeechOutcome.Empty, backend.Announce(Fetching with { Text = " \t\n" }));
        Assert.Equal([Pull, Title, Fetched, Checking], raiser.Raised);
        Assert.False(backend.IsBroken);
        Assert.True(backend.ClientsAreListening);
    }

    /// <summary>Fact 3 (15.3.6; 15.3.4, rule 6): behind another window, <see cref="SpeechOutcome.NotInFront"/>, and <see cref="SpeechOutcome.Held"/> for a request that waits for the front.</summary>
    [Fact]
    public void Behind_another_window_a_request_is_dropped_and_one_that_waits_for_the_front_is_held()
    {
        var (backend, raiser, _) = Make();
        raiser.InFront = false;

        Assert.Equal(SpeechOutcome.NotInFront, backend.Announce(Fetching));
        Assert.Equal(SpeechOutcome.NotInFront, backend.Announce(Pull));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));

        Assert.Empty(raiser.Raised);
        Assert.False(backend.IsBroken);
        Assert.True(backend.ClientsAreListening);
    }

    /// <summary>Fact 4 (15.3.6; 15.3.4, rule 7 and <c>CameToFront</c>): what is held is raised in order, once, at the front; kept while the window is not in front after all.</summary>
    [Fact]
    public void What_is_held_is_raised_in_order_when_the_window_comes_to_the_front_or_before_the_next_request_in_front()
    {
        var (backend, raiser, _) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));

        // Called while the window is not in front after all: kept.
        backend.CameToFront();
        Assert.Empty(raiser.Raised);

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Title, Body, Checking], raiser.Raised);

        // Raised once: nothing is held any more.
        backend.CameToFront();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([Title, Body, Checking, Fetched], raiser.Raised);

        // Before the next request in front, when no CameToFront came first.
        var (second, secondRaiser, _) = Make();
        secondRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, second.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, second.Announce(Body));
        secondRaiser.InFront = true;

        Assert.Equal(SpeechOutcome.Raised, second.Announce(Fetching));
        Assert.Equal([Title, Body, Fetching], secondRaiser.Raised);
        second.CameToFront();
        Assert.Equal(3, secondRaiser.Raised.Count);
    }

    /// <summary>
    /// Fact 5 (15.3.6; 15.3.4, rules 4 and 5): one of processing All joins its activity's held requests;
    /// any other removes them first, whether it is then held, said or dropped. A read that finds no
    /// client listening, which comes before rule 5, drops every held request, of every activity: the
    /// lead ruled so on 2026-11-30 (D484, nothing is held while no client listens), so that a state the
    /// screen has left is never raised to a reader that starts later.
    /// </summary>
    [Fact]
    public void A_newer_request_of_an_activity_takes_the_place_of_its_held_ones_and_one_of_processing_All_joins_them()
    {
        // G1's title and body, All each: both held, both raised.
        var (joined, joinedRaiser, _) = Make();
        joinedRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, joined.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, joined.Announce(Body));
        joinedRaiser.InFront = true;
        joined.CameToFront();
        Assert.Equal([Title, Body], joinedRaiser.Raised);

        // A later MostRecent of GitSetup, held: it alone of its activity is raised; the error line's
        // held request, of another activity, is untouched and keeps its place.
        var (replaced, replacedRaiser, _) = Make();
        replacedRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, replaced.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, replaced.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, replaced.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, replaced.Announce(TooOld));
        replacedRaiser.InFront = true;
        replaced.CameToFront();
        Assert.Equal([Checking, TooOld], replacedRaiser.Raised);

        // A MostRecent of GitSetup that is dropped (it does not wait for the front) removes its
        // activity's held ones all the same.
        var (dropped, droppedRaiser, _) = Make();
        droppedRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, dropped.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, dropped.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, dropped.Announce(Checking));
        Assert.Equal(SpeechOutcome.NotInFront, dropped.Announce(TooOld with { WaitsForFront = false }));
        droppedRaiser.InFront = true;
        dropped.CameToFront();
        Assert.Equal([Checking], droppedRaiser.Raised);

        // One that is said in front removes them too, before the held ones of other activities are
        // raised ahead of it.
        var (said, saidRaiser, _) = Make();
        saidRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, said.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, said.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, said.Announce(Body));
        saidRaiser.InFront = true;
        Assert.Equal(SpeechOutcome.Raised, said.Announce(TooOld));
        Assert.Equal([Checking, TooOld], saidRaiser.Raised);

        // G1's title and body and the error line held; the reader stops, and the screen moves to G2,
        // whose title is not kept (rule 4 comes first). A reader starts and the window comes to the
        // front: nothing is raised, for the read that found no client dropped every held request, of
        // either activity (D484); the reader reads the window itself. Found by Announce and by the
        // backend's own ClientsAreListening alike. A request asked after that is held and raised at the
        // front as usual.
        foreach (var read in new[] { "Announce", "ClientsAreListening" })
        {
            var (unheard, unheardRaiser, _) = Make();
            unheardRaiser.InFront = false;
            Assert.Equal(SpeechOutcome.Held, unheard.Announce(Title));
            Assert.Equal(SpeechOutcome.Held, unheard.Announce(Body));
            Assert.Equal(SpeechOutcome.Held, unheard.Announce(Checking));
            unheardRaiser.Listening = false;
            if (read == "Announce")
            {
                Assert.Equal(SpeechOutcome.NoClient, unheard.Announce(TooOld));
            }
            else
            {
                Assert.False(unheard.ClientsAreListening);
            }

            unheardRaiser.Listening = true;
            unheardRaiser.InFront = true;
            unheard.CameToFront();
            Assert.Empty(unheardRaiser.Raised);

            unheardRaiser.InFront = false;
            Assert.Equal(SpeechOutcome.Held, unheard.Announce(TooOld));
            unheardRaiser.InFront = true;
            unheard.CameToFront();
            Assert.Equal([TooOld], unheardRaiser.Raised);
            Assert.False(unheard.IsBroken);
        }
    }

    /// <summary>Fact 6 (15.3.6; 15.3.4, rule 6, <c>CameToFront</c> and <c>Dispose</c>): the hold keeps the newest <see cref="RuledSpeechBackend.HeldLimit"/>, eight; it is dropped at the close and at a front with no client listening.</summary>
    [Fact]
    public void The_hold_keeps_the_newest_eight_and_is_dropped_at_the_close_and_when_no_client_listens_at_the_front()
    {
        Assert.Equal(8, RuledSpeechBackend.HeldLimit);

        // Ten held, All each so that none takes another's place: the oldest two go.
        var (full, fullRaiser, _) = Make();
        fullRaiser.InFront = false;
        var lines = Enumerable.Range(1, 10)
            .Select(line => new SpeechRequest($"Line {line} of the screen", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true))
            .ToList();
        foreach (var line in lines)
        {
            Assert.Equal(SpeechOutcome.Held, full.Announce(line));
        }

        fullRaiser.InFront = true;
        full.CameToFront();
        Assert.Equal(lines.Skip(2), fullRaiser.Raised);

        // The close drops what is held.
        var (closed, closedRaiser, _) = Make();
        closedRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, closed.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, closed.Announce(Body));
        closed.Dispose();
        closedRaiser.InFront = true;
        closed.CameToFront();
        Assert.Empty(closedRaiser.Raised);
        Assert.Equal(1, closedRaiser.Disposes);

        // In front with no client listening: dropped, not kept for a later front or request.
        var (unheard, unheardRaiser, _) = Make();
        unheardRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, unheard.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, unheard.Announce(Body));
        unheardRaiser.Listening = false;
        unheardRaiser.InFront = true;
        unheard.CameToFront();
        Assert.Empty(unheardRaiser.Raised);

        unheardRaiser.Listening = true;
        unheard.CameToFront();
        Assert.Empty(unheardRaiser.Raised);
        Assert.Equal(SpeechOutcome.Raised, unheard.Announce(Fetched));
        Assert.Equal([Fetched], unheardRaiser.Raised);
    }

    /// <summary>
    /// Fact 7 (15.3.6; 15.3.4, rules 1 and 7; 15.1.8's Warnings): a refused raise, a raise that throws,
    /// and a raiser whose <c>ClientsAreListening</c> or <c>IsInFront</c> throws latch the backend, one
    /// Warning each; nothing is raised after, and nothing throws.
    /// </summary>
    [Fact]
    public void A_refused_raise_and_a_raise_that_throws_end_the_backend_and_nothing_throws()
    {
        // A refused raise: Refused, with the HRESULT in one Warning; then Refused, nothing raised.
        var (refusing, refusingRaiser, refusingLog) = Make();
        refusingRaiser.Answers.Enqueue(EFail);
        Assert.False(refusing.IsBroken);
        Assert.Equal(SpeechOutcome.Refused, refusing.Announce(Fetching));
        Assert.True(refusing.IsBroken);
        Assert.False(refusing.ClientsAreListening);
        Assert.Equal(SpeechOutcome.Refused, refusing.Announce(Fetched));
        Assert.Equal([Fetching], refusingRaiser.Raised);
        var refusal = Assert.Single(Warnings(refusingLog));
        Assert.Equal($"speech: {SpeechActivities.OperationStatus}: refused, hr=0x80004005{LiveRegionsSpeak}", refusal.Message);
        AssertAsksNothingMore(refusing, refusingRaiser, SpeechOutcome.Refused);

        // A raise that throws: Failed, its Warning carrying the exception; then Failed, nothing raised.
        var thrown = new COMException("The raiser's own message.", unchecked((int)0x80040201));
        var (failing, failingRaiser, failingLog) = Make();
        failingRaiser.ThrowOnRaise = thrown;
        Assert.False(failing.IsBroken);
        Assert.Equal(SpeechOutcome.Failed, failing.Announce(Pull));
        Assert.True(failing.IsBroken);
        Assert.False(failing.ClientsAreListening);
        Assert.Equal(SpeechOutcome.Failed, failing.Announce(Fetched));
        Assert.Equal([Pull], failingRaiser.Raised);
        var failure = Assert.Single(Warnings(failingLog));
        Assert.Equal($"speech: {SpeechActivities.Palette}: failed (COMException){LiveRegionsSpeak}", failure.Message);
        Assert.Same(thrown, failure.Exception);
        AssertAsksNothingMore(failing, failingRaiser, SpeechOutcome.Failed);

        // A raiser whose ClientsAreListening throws, met first by Announce and first by the backend's
        // own ClientsAreListening, which then answers false.
        foreach (var firstRead in new[] { "Announce", "ClientsAreListening" })
        {
            var unreadable = new InvalidOperationException("The raiser could not ask.");
            var (backend, raiser, log) = Make();
            raiser.ThrowOnListening = unreadable;
            Assert.False(backend.IsBroken);
            if (firstRead == "Announce")
            {
                Assert.Equal(SpeechOutcome.Failed, backend.Announce(Fetching));
                Assert.False(backend.ClientsAreListening);
            }
            else
            {
                Assert.False(backend.ClientsAreListening);
                Assert.Equal(SpeechOutcome.Failed, backend.Announce(Fetching));
            }

            Assert.True(backend.IsBroken);
            Assert.Empty(raiser.Raised);
            var warning = Assert.Single(Warnings(log));
            Assert.Equal($"speech: the raiser's ClientsAreListening failed (InvalidOperationException){LiveRegionsSpeak}", warning.Message);
            Assert.Same(unreadable, warning.Exception);
            AssertAsksNothingMore(backend, raiser, SpeechOutcome.Failed);
            backend.Dispose();
        }

        // A raiser whose IsInFront throws, met by Announce.
        var noFront = new InvalidOperationException("The raiser could not find the foreground.");
        var (blind, blindRaiser, blindLog) = Make();
        blindRaiser.ThrowOnInFront = noFront;
        Assert.Equal(SpeechOutcome.Failed, blind.Announce(Fetching));
        Assert.True(blind.IsBroken);
        Assert.False(blind.ClientsAreListening);
        Assert.Equal(SpeechOutcome.Failed, blind.Announce(Title));
        Assert.Empty(blindRaiser.Raised);
        var blindWarning = Assert.Single(Warnings(blindLog));
        Assert.Equal($"speech: the raiser's IsInFront failed (InvalidOperationException){LiveRegionsSpeak}", blindWarning.Message);
        Assert.Same(noFront, blindWarning.Exception);
        AssertAsksNothingMore(blind, blindRaiser, SpeechOutcome.Failed);

        // And met by CameToFront, with a request held: nothing thrown, nothing raised, latched.
        var (holding, holdingRaiser, holdingLog) = Make();
        holdingRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, holding.Announce(Title));
        holdingRaiser.ThrowOnInFront = noFront;
        holding.CameToFront();
        Assert.True(holding.IsBroken);
        Assert.Empty(holdingRaiser.Raised);
        Assert.Equal($"speech: the raiser's IsInFront failed (InvalidOperationException){LiveRegionsSpeak}", Assert.Single(Warnings(holdingLog)).Message);
        AssertAsksNothingMore(holding, holdingRaiser, SpeechOutcome.Failed);

        // Every latched backend closes without a throw, and writes no second Warning.
        foreach (var (backend, log) in new[] { (refusing, refusingLog), (failing, failingLog), (blind, blindLog), (holding, holdingLog) })
        {
            backend.CameToFront();
            backend.Dispose();
            Assert.Single(Warnings(log));
        }
    }

    /// <summary>Fact 8 (15.3.6; 15.3.4, rule 3): a request made during a raise is queued, <see cref="SpeechOutcome.Held"/>, and raised after it in order; a <c>Dispose</c> during the raise drops what is queued.</summary>
    [Fact]
    public void A_request_made_during_a_raise_is_raised_after_it_in_order()
    {
        // Asked from inside Raise (a dispatcher job in a nested message loop): no nested raise.
        var (backend, raiser, _) = Make();
        var inside = new List<SpeechOutcome>();
        raiser.DuringNextRaise = () =>
        {
            inside.Add(backend.Announce(Pull));
            inside.Add(backend.Announce(Fetched));
        };

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));
        Assert.Equal([SpeechOutcome.Held, SpeechOutcome.Held], inside);
        Assert.Equal([Fetching, Pull, Fetched], raiser.Raised);
        Assert.Equal(0, raiser.NestedRaises);
        Assert.False(backend.IsBroken);

        // The same behind a raise that CameToFront makes.
        var (fronting, frontingRaiser, _) = Make();
        frontingRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, fronting.Announce(Title));
        frontingRaiser.InFront = true;
        var behindFront = new List<SpeechOutcome>();
        frontingRaiser.DuringNextRaise = () => behindFront.Add(fronting.Announce(Fetching));
        fronting.CameToFront();
        Assert.Equal([SpeechOutcome.Held], behindFront);
        Assert.Equal([Title, Fetching], frontingRaiser.Raised);
        Assert.Equal(0, frontingRaiser.NestedRaises);

        // Two asked and the backend disposed from inside Raise (a nested job that closed the window):
        // nothing raised after the Dispose, the two queued dropped; the raiser disposed once and asked
        // to raise nothing after it. The outer call's outcome is its own raise's.
        var (closing, closingRaiser, _) = Make();
        var beforeClose = new List<SpeechOutcome>();
        closingRaiser.DuringNextRaise = () =>
        {
            beforeClose.Add(closing.Announce(Pull));
            beforeClose.Add(closing.Announce(Fetched));
            closing.Dispose();
        };

        Assert.Equal(SpeechOutcome.Raised, closing.Announce(Fetching));
        Assert.Equal([SpeechOutcome.Held, SpeechOutcome.Held], beforeClose);
        Assert.Equal([Fetching], closingRaiser.Raised);
        Assert.Equal(1, closingRaiser.Disposes);
        Assert.Equal(0, closingRaiser.RaisesAfterDispose);
        Assert.Equal(SpeechOutcome.NoBackend, closing.Announce(Fetched));
        closing.CameToFront();
        closing.Dispose();
        Assert.Equal([Fetching], closingRaiser.Raised);
        Assert.Equal(1, closingRaiser.Disposes);
    }

    /// <summary>Fact 9 (15.3.6; 15.1.8): no announced word reaches the log, through every outcome; the lines are 15.1.8's, with the activity, the length, the processing and the HRESULT.</summary>
    [Fact]
    public void No_announced_word_reaches_the_log()
    {
        const string Marker = "Quokkamarker Zephyrword";
        string[] markerWords = ["Quokkamarker", "Zephyrword"];
        var log = new RecordingLog();

        var raised = new SpeechRequest($"Fetched {Marker} from origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);
        var raisedFalse = new SpeechRequest($"{Marker}, Ctrl+Shift+L", SpeechActivities.Palette, SpeechProcessing.ImportantMostRecent);
        var dropped = new SpeechRequest($"Fetching {Marker}…", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);
        var title = new SpeechRequest($"{Marker} needs Git", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);
        var body = new SpeechRequest($"Git was not found; {Marker} needs it.", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);
        var queued = new SpeechRequest($"Pushed {Marker}", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);
        var unheard = new SpeechRequest($"Pulled {Marker}", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

        // Raised (S_OK and S_FALSE), not in front, held, raised at the front, queued behind a raise,
        // with no client, after the close.
        var (backend, raiser, _) = Make(log);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(raised));
        raiser.Answers.Enqueue(SFalse);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(raisedFalse));
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.NotInFront, backend.Announce(dropped));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(body));
        raiser.InFront = true;
        backend.CameToFront();
        var queuedOutcome = SpeechOutcome.Raised;
        raiser.DuringNextRaise = () => queuedOutcome = backend.Announce(queued);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(raised));
        Assert.Equal(SpeechOutcome.Held, queuedOutcome);
        raiser.Listening = false;
        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(unheard));
        raiser.Listening = true;
        backend.Dispose();
        Assert.Equal(SpeechOutcome.NoBackend, backend.Announce(unheard));
        Assert.Equal([raised, raisedFalse, title, body, raised, queued], raiser.Raised);

        // Refused, and Failed, each in a backend of its own on the same log; then latched.
        var (refusing, refusingRaiser, _) = Make(log);
        refusingRaiser.Answers.Enqueue(EFail);
        Assert.Equal(SpeechOutcome.Refused, refusing.Announce(raised));
        Assert.Equal(SpeechOutcome.Refused, refusing.Announce(queued));
        var (failing, failingRaiser, _) = Make(log);
        failingRaiser.ThrowOnRaise = new COMException("The raiser's own message.", EFail);
        Assert.Equal(SpeechOutcome.Failed, failing.Announce(raisedFalse));
        Assert.Equal(SpeechOutcome.Failed, failing.Announce(queued));

        // A raise refused in CameToFront.
        var (fronting, frontingRaiser, _) = Make(log);
        frontingRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, fronting.Announce(title));
        frontingRaiser.InFront = true;
        frontingRaiser.Answers.Enqueue(EFail);
        fronting.CameToFront();
        Assert.True(fronting.IsBroken);

        // No line, nor any exception it carries, holds the marker or any word of it.
        Assert.NotEmpty(log.Entries);
        foreach (var entry in log.Entries)
        {
            Assert.StartsWith("speech: ", entry.Message, StringComparison.Ordinal);
            foreach (var word in markerWords)
            {
                Assert.DoesNotContain(word, entry.Message, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain(word, entry.Exception?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
            }
        }

        // The lines of 15.1.8: the activity, the length, the processing and the HRESULT.
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.OperationStatus: raised, {raised.Text.Length} characters, MostRecent, hr=0x00000000.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.Palette: raised, {raisedFalse.Text.Length} characters, ImportantMostRecent, hr=0x00000001.");
        AssertLine(log, LogLevel.Debug, "speech: VisualCommit.OperationStatus: not raised, the window is not in front.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: held until the window is in front, {title.Text.Length} characters.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: held until the window is in front, {body.Text.Length} characters.");
        AssertLine(log, LogLevel.Debug, "speech: the window is in front; 2 held raised.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: raised, {title.Text.Length} characters, All, hr=0x00000000.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: raised, {body.Text.Length} characters, All, hr=0x00000000.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.OperationStatus: raised, {queued.Text.Length} characters, MostRecent, hr=0x00000000.");
        AssertLine(log, LogLevel.Warning, $"speech: VisualCommit.OperationStatus: refused, hr=0x80004005{LiveRegionsSpeak}");
        AssertLine(log, LogLevel.Warning, $"speech: VisualCommit.Palette: failed (COMException){LiveRegionsSpeak}");
        AssertLine(log, LogLevel.Warning, $"speech: VisualCommit.GitSetup: refused, hr=0x80004005{LiveRegionsSpeak}");
        Assert.Equal(3, Warnings(log).Count);
    }

    /// <summary>Fact 10 (15.3.6; 15.1.8; 15.7.1, item 6): a line when the answer of <c>ClientsAreListening</c> changes, not one per dropped request.</summary>
    [Fact]
    public void The_log_says_once_when_no_client_listens_and_once_when_one_listens_again()
    {
        var (backend, raiser, log) = Make();
        raiser.Listening = false;

        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(Fetching));
        Assert.False(backend.ClientsAreListening);
        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(Fetched));
        Assert.Equal([NoClientLine], ListeningLines(log));

        raiser.Listening = true;
        Assert.True(backend.ClientsAreListening);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([NoClientLine, ClientLine], ListeningLines(log));

        raiser.Listening = false;
        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(Pull));
        Assert.Equal(SpeechOutcome.NoClient, backend.Announce(Fetching));
        Assert.False(backend.ClientsAreListening);
        Assert.Equal([NoClientLine, ClientLine, NoClientLine], ListeningLines(log));

        // Debug lines, and none for each request dropped.
        Assert.All(log.Entries.Where(entry => entry.Message is NoClientLine or ClientLine), entry => Assert.Equal(LogLevel.Debug, entry.Level));
        Assert.Equal(3, log.Entries.Count(entry => entry.Message.Contains("client", StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>Fact 11 (15.3.6; 15.3.4, rule 1 and <c>Dispose</c>): after the close <see cref="SpeechOutcome.NoBackend"/>, nothing raised, the raiser disposed once; a disposal that throws throws nothing out.</summary>
    [Fact]
    public void After_the_close_nothing_is_raised_and_the_raiser_is_disposed_once()
    {
        var (backend, raiser, _) = Make();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));
        Assert.Equal(0, raiser.Disposes);

        backend.Dispose();
        Assert.Equal(1, raiser.Disposes);
        Assert.Equal(SpeechOutcome.NoBackend, backend.Announce(Fetched));
        Assert.Equal(SpeechOutcome.NoBackend, backend.Announce(Title));
        backend.CameToFront();
        Assert.False(backend.ClientsAreListening);
        AssertAsksNothingMore(backend, raiser, SpeechOutcome.NoBackend);
        backend.Dispose();

        Assert.Equal([Fetching], raiser.Raised);
        Assert.Equal(1, raiser.Disposes);
        Assert.Equal(0, raiser.RaisesAfterDispose);

        // A raiser whose disposal throws: the backend's Dispose throws nothing (15.1.9's "As built",
        // (8)) and writes the failure with its exception in one Warning (15.1.8).
        var broken = new InvalidOperationException("The speech window could not be destroyed.");
        var (closing, closingRaiser, log) = Make();
        Assert.Equal(SpeechOutcome.Raised, closing.Announce(Fetching));
        closingRaiser.ThrowOnDispose = broken;
        closing.Dispose();
        Assert.Equal(1, closingRaiser.Disposes);
        var warning = Assert.Single(Warnings(log));
        Assert.StartsWith("speech: ", warning.Message, StringComparison.Ordinal);
        Assert.Same(broken, warning.Exception);
        closing.Dispose();
        Assert.Equal(1, closingRaiser.Disposes);
    }

    /// <summary>Fact 12 (15.3.6; 15.3.4, "Every path on which a raise can fail", paths 2 and 3): a raise that fails in <c>CameToFront</c> or as a queued request latches the backend.</summary>
    [Fact]
    public void A_raise_that_fails_in_CameToFront_or_in_a_queued_raise_latches_the_backend()
    {
        // G1's title and body held behind another window; the first raise refused at the front: the
        // title raised (and refused), nothing more, latched after it, one Warning.
        var (fronting, frontingRaiser, frontingLog) = Make();
        frontingRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, fronting.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, fronting.Announce(Body));
        frontingRaiser.InFront = true;
        frontingRaiser.Answers.Enqueue(EFail);
        Assert.False(fronting.IsBroken);

        fronting.CameToFront();

        Assert.Equal([Title], frontingRaiser.Raised);
        Assert.True(fronting.IsBroken);
        Assert.Equal($"speech: {SpeechActivities.GitSetup}: refused, hr=0x80004005{LiveRegionsSpeak}", Assert.Single(Warnings(frontingLog)).Message);
        Assert.Equal(SpeechOutcome.Refused, fronting.Announce(Fetching));
        Assert.Equal([Title], frontingRaiser.Raised);

        // In a backend of its own: an outer raise that passes, two requests queued behind it, the first
        // of them refused: the outer Announce gives its own raise's outcome, the second queued request
        // is never raised, and the backend has latched after the call.
        var (queuing, queuingRaiser, queuingLog) = Make();
        var behind = new List<SpeechOutcome>();
        queuingRaiser.DuringNextRaise = () =>
        {
            behind.Add(queuing.Announce(Pull));
            behind.Add(queuing.Announce(Fetched));
        };
        queuingRaiser.Answers.Enqueue(SOk);
        queuingRaiser.Answers.Enqueue(EFail);

        Assert.Equal(SpeechOutcome.Raised, queuing.Announce(Fetching));

        Assert.Equal([SpeechOutcome.Held, SpeechOutcome.Held], behind);
        Assert.Equal([Fetching, Pull], queuingRaiser.Raised);
        Assert.True(queuing.IsBroken);
        Assert.Equal($"speech: {SpeechActivities.Palette}: refused, hr=0x80004005{LiveRegionsSpeak}", Assert.Single(Warnings(queuingLog)).Message);
        Assert.Equal(SpeechOutcome.Refused, queuing.Announce(Fetched));
        Assert.Equal([Fetching, Pull], queuingRaiser.Raised);
        Assert.Single(Warnings(queuingLog));
    }

    /// <summary>
    /// Beyond 15.3.6's list (15.3.4, rule 3 and "Threading and re-entrancy"; the backend's builder): a
    /// <c>CameToFront</c> that comes during a raise (a posted activation's job run in a nested message
    /// loop) raises nothing inside it; the outer call releases what is held after its own raise and its
    /// queue; a <c>Dispose</c> made during a raise never disposes the raiser beneath its own raise; and
    /// a raise that fails after a <c>Dispose</c> made during it latches nothing and writes no Warning.
    /// </summary>
    [Fact]
    public void A_front_or_a_close_that_comes_during_a_raise_is_done_after_it()
    {
        // During a raise in front: the window loses the front, the error line asks (queued), and the
        // window's activation job runs (the front comes back). Nothing is raised inside the raise; after
        // it the queued request meets the window not in front and is held, and the front, done then,
        // raises it.
        var (backend, raiser, log) = Make();
        var inside = new List<SpeechOutcome>();
        List<SpeechRequest>? raisedInside = null;
        raiser.DuringNextRaise = () =>
        {
            raiser.InFrontAnswers.Enqueue(false);
            inside.Add(backend.Announce(Checking));
            backend.CameToFront();

            // Kept, not asserted here: an assertion thrown inside the raise would be caught by the
            // backend as the raise's failure and latch it.
            raisedInside = raiser.Raised.ToList();
        };

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));

        Assert.Equal([Fetching], raisedInside);
        Assert.Equal([SpeechOutcome.Held], inside);
        Assert.Equal([Fetching, Checking], raiser.Raised);
        Assert.Equal(0, raiser.NestedRaises);
        Assert.Contains(log.Entries, entry => entry.Message == "speech: the window is in front; 1 held raised.");

        // The same with the window still not in front when the outer call does the front: kept, and
        // raised at the next front.
        raiser.DuringNextRaise = () =>
        {
            raiser.InFront = false;
            inside.Add(backend.Announce(Title));
            backend.CameToFront();
        };

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([SpeechOutcome.Held, SpeechOutcome.Held], inside);
        Assert.Equal([Fetching, Checking, Fetched], raiser.Raised);
        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Fetching, Checking, Fetched, Title], raiser.Raised);
        Assert.Equal(0, raiser.NestedRaises);

        // A Dispose made during a raise: nothing more raised, the raiser disposed once, after its raise.
        raiser.DuringNextRaise = backend.Dispose;
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Pull));
        Assert.Equal(1, raiser.Disposes);
        Assert.Equal(0, raiser.DisposesDuringRaise);
        Assert.Equal(SpeechOutcome.NoBackend, backend.Announce(Fetching));
        Assert.False(backend.IsBroken);

        // A Dispose made during a raise that is then refused, or that then throws (the window closed by
        // a nested job, its speech window destroyed with it by Windows): the raise was made moot by the
        // close, no failure of the route; nothing latches, no Warning is written, the call answers
        // NoBackend, and the raiser is disposed once, after its raise.
        foreach (var fails in new[] { "refused", "thrown" })
        {
            var (closed, closedRaiser, closedLog) = Make();
            closedRaiser.DuringNextRaise = closed.Dispose;
            if (fails == "refused")
            {
                closedRaiser.Answers.Enqueue(EFail);
            }
            else
            {
                closedRaiser.ThrowOnRaise = new COMException("The element is not available.", unchecked((int)0x80040201));
            }

            Assert.Equal(SpeechOutcome.NoBackend, closed.Announce(Pull));
            Assert.False(closed.IsBroken);
            Assert.Empty(Warnings(closedLog));
            Assert.Equal([Pull], closedRaiser.Raised);
            Assert.Equal((1, 0), (closedRaiser.Disposes, closedRaiser.DisposesDuringRaise));
            Assert.Equal(SpeechOutcome.NoBackend, closed.Announce(Fetching));
            Assert.Contains(closedLog.Entries, entry => entry.Level == LogLevel.Debug
                && entry.Message.StartsWith($"speech: {SpeechActivities.Palette}: the window closed during the raise", StringComparison.Ordinal));
        }
    }

    private static (RuledSpeechBackend Backend, FakeSpeechRaiser Raiser, RecordingLog Log) Make(RecordingLog? log = null)
    {
        log ??= new RecordingLog();
        var raiser = new FakeSpeechRaiser();
        return (new RuledSpeechBackend(raiser, log), raiser, log);
    }

    /// <summary>
    /// Rule 1 (15.3.4) behind another window as in front: a latched or closed backend answers
    /// <paramref name="outcome"/>, also for a request that would wait for the front, keeps nothing for
    /// a later front, raises nothing, and asks its raiser nothing more.
    /// </summary>
    private static void AssertAsksNothingMore(RuledSpeechBackend backend, FakeSpeechRaiser raiser, SpeechOutcome outcome)
    {
        var raised = raiser.Raised.ToList();
        var reads = raiser.Reads;

        raiser.InFront = false;
        Assert.Equal(outcome, backend.Announce(Title));
        Assert.Equal(outcome, backend.Announce(Fetching));
        Assert.False(backend.ClientsAreListening);
        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal(outcome, backend.Announce(Body));

        Assert.Equal(raised, raiser.Raised);
        Assert.Equal(reads, raiser.Reads);
    }

    private static List<(LogLevel Level, string Message, Exception? Exception)> Warnings(RecordingLog log) =>
        log.Entries.Where(entry => entry.Level == LogLevel.Warning).ToList();

    private static List<string> ListeningLines(RecordingLog log) =>
        log.Entries.Select(entry => entry.Message).Where(message => message is NoClientLine or ClientLine).ToList();

    private static void AssertLine(RecordingLog log, LogLevel level, string line) =>
        Assert.True(
            log.Entries.Any(entry => entry.Level == level && entry.Message == line),
            $"No {level} line \"{line}\" among:{Environment.NewLine}{string.Join(Environment.NewLine, log.Entries.Select(entry => $"[{entry.Level}] {entry.Message}"))}");

    /// <summary>
    /// A raiser of the test's: whether a client listens and whether the window is in front, settable;
    /// the next HRESULTs (S_OK once none is queued); a throw on request from <see cref="Raise"/>,
    /// <see cref="ClientsAreListening"/>, <see cref="IsInFront"/> or <see cref="Dispose"/>; a call back
    /// into the backend from inside the next raise; every raise recorded, with the raises made inside
    /// another and after the <see cref="Dispose"/> counted.
    /// </summary>
    private sealed class FakeSpeechRaiser : ISpeechRaiser
    {
        private int _raising;

        public bool Listening { get; set; } = true;

        public bool InFront { get; set; } = true;

        /// <summary>The answers of the next reads of <see cref="IsInFront"/>, in order; <see cref="InFront"/> once none is left.</summary>
        public Queue<bool> InFrontAnswers { get; } = new();

        /// <summary>The HRESULTs of the next raises, in order; S_OK once none is left.</summary>
        public Queue<int> Answers { get; } = new();

        /// <summary>Thrown by every raise from now on, after it is recorded.</summary>
        public Exception? ThrowOnRaise { get; set; }

        public Exception? ThrowOnListening { get; set; }

        public Exception? ThrowOnInFront { get; set; }

        public Exception? ThrowOnDispose { get; set; }

        /// <summary>Run inside the next raise, once, before it answers: a dispatcher job in a nested message loop.</summary>
        public Action? DuringNextRaise { get; set; }

        public List<SpeechRequest> Raised { get; } = [];

        public int NestedRaises { get; private set; }

        public int RaisesAfterDispose { get; private set; }

        public int Disposes { get; private set; }

        /// <summary>The <see cref="Dispose"/> calls made while a <see cref="Raise"/> was on the stack.</summary>
        public int DisposesDuringRaise { get; private set; }

        /// <summary>How many times <see cref="ClientsAreListening"/> was read, a read that threw included.</summary>
        public int ListeningReads { get; private set; }

        /// <summary>How many times <see cref="IsInFront"/> was read, a read that threw included.</summary>
        public int InFrontReads { get; private set; }

        /// <summary>Both counts of reads, to compare before and after the calls that must ask the raiser nothing.</summary>
        public (int Listening, int InFront) Reads => (ListeningReads, InFrontReads);

        public bool ClientsAreListening
        {
            get
            {
                ListeningReads++;
                return ThrowOnListening is { } exception ? throw exception : Listening;
            }
        }

        public bool IsInFront
        {
            get
            {
                InFrontReads++;
                return ThrowOnInFront is { } exception
                    ? throw exception
                    : InFrontAnswers.Count > 0 ? InFrontAnswers.Dequeue() : InFront;
            }
        }

        public int Raise(SpeechRequest request)
        {
            if (_raising > 0)
            {
                NestedRaises++;
            }

            if (Disposes > 0)
            {
                RaisesAfterDispose++;
            }

            Raised.Add(request);
            _raising++;
            try
            {
                var during = DuringNextRaise;
                DuringNextRaise = null;
                during?.Invoke();
                if (ThrowOnRaise is { } exception)
                {
                    throw exception;
                }

                return Answers.Count > 0 ? Answers.Dequeue() : SOk;
            }
            finally
            {
                _raising--;
            }
        }

        public void Dispose()
        {
            Disposes++;
            if (_raising > 0)
            {
                DisposesDuringRaise++;
            }

            if (ThrowOnDispose is { } exception)
            {
                throw exception;
            }
        }
    }
}
