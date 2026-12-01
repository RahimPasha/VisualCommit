using System.Globalization;
using System.Runtime.InteropServices;
using VisualCommit.App.Accessibility;
using VisualCommit.Core.Logging;
using VisualCommit.Testing;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The Windows backend's rules (D474 (2), D475, D486, D488; docs/phase-8a-design.md 15.1.4, 15.1.8,
/// 15.3.4, 15.8.2, 15.10.2; the facts of 15.3.6, numbered as there, the facts of 15.8.5, "Fact N
/// (15.8.5; …)", and those of 15.10.5, "Fact N (15.10.5; …)"), held on any system with no window over a
/// fake raiser: nothing raised while the window is not in front; the first-run screen's requests held
/// for the front, the newest of their group; a raise under way queues what comes during it; a start
/// text whose raise was not consulted kept and raised again at each try, in order, until a raise of it
/// is consulted with a delivery's calls, or a partial consult of it is seen delivered, or the wait's
/// budget of time in front is spent; a partial consult's look and the bound; the guard; a refused or
/// failed raise, or a raiser's answer that throws, latches the backend, which
/// says so (<see cref="ISpeechBackend.IsBroken"/>) and writes one Warning; nothing it does throws
/// (15.1.9's "As built", (8): <see cref="Speech"/> catches nothing a backend throws); no announced word
/// reaches the log.
/// </summary>
public sealed class RuledSpeechBackendTests
{
    private const int SOk = 0;

    private const int SFalse = 1;

    private const int EFail = unchecked((int)0x80004005);

    /// <summary>The end of each Warning of a latch (15.1.8).</summary>
    private const string LiveRegionsSpeak = "; the window's live regions speak from now on.";

    /// <summary>The calls of a raise UI Automation consulted, as the spike's heard raises made them (15.8.1).</summary>
    private const string Consulting = "OOHOOO";

    /// <summary>The calls of a partial consult, as the two lost raises of 2026-12-01 made them (15.10.1): H, then fewer than a delivery's three calls.</summary>
    private const string PartialConsult = "OOHO";

    /// <summary>The guard's Warning (15.8.2), with the count of kept texts it dropped.</summary>
    private const string GuardLine = "speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, {0} kept dropped.";

    private static readonly SpeechRequest Fetching = new("Fetching from origin…", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Fetched = new("Fetched from origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Pull = new("Pull, Ctrl+Shift+L", SpeechActivities.Palette, SpeechProcessing.ImportantMostRecent);

    /// <summary>G1's title and body (15.1.4, 15.8.2): All each, held for the front, said until consulted.</summary>
    private static readonly SpeechRequest Title = new("VisualCommit needs Git", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true, SaidUntilConsulted: true);

    private static readonly SpeechRequest Body = new("Git was not found on this computer.", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true, SaidUntilConsulted: true);

    /// <summary>G2: a later title of the same screen, MostRecent, held for the front.</summary>
    private static readonly SpeechRequest TooOld = new("Git 2.29.0 is too old", SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>G3: the error line, an activity of its own, MostRecent, held for the front.</summary>
    private static readonly SpeechRequest Checking = new("Checking…", SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>A start text of an activity of the test's own (the lead's ruling A): All, held for the front, said until consulted.</summary>
    private static readonly SpeechRequest OtherStart = new("Another start text", "VisualCommit.TestStart", SpeechProcessing.All, WaitsForFront: true, SaidUntilConsulted: true);

    // Fact 1 (15.3.6, no listening client) is removed with the client gate (docs/phase-8a-design.md 15.8.5; D486).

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
    /// Fact 5 (15.3.6; 15.3.4, rule 5, 15.8.3's rule 4): one of processing All joins its activity's held
    /// requests; any other removes them first, whether it is then held, said or dropped.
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
    }

    /// <summary>Fact 6 (15.3.6; 15.3.4, rule 6, <c>CameToFront</c> and <c>Dispose</c>): the hold keeps the newest <see cref="RuledSpeechBackend.HeldLimit"/>, eight; it is dropped at the close.</summary>
    [Fact]
    public void The_hold_keeps_the_newest_eight_and_is_dropped_at_the_close()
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
    }

    /// <summary>
    /// Fact 7 (15.3.6; 15.3.4, rules 1 and 7; 15.1.8's Warnings): a refused raise, a raise that throws,
    /// and a raiser whose <c>IsInFront</c> throws latch the backend, one Warning each; nothing is raised
    /// after, and nothing throws.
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
        Assert.Equal(SpeechOutcome.Failed, failing.Announce(Fetched));
        Assert.Equal([Pull], failingRaiser.Raised);
        var failure = Assert.Single(Warnings(failingLog));
        Assert.Equal($"speech: {SpeechActivities.Palette}: failed (COMException){LiveRegionsSpeak}", failure.Message);
        Assert.Same(thrown, failure.Exception);
        AssertAsksNothingMore(failing, failingRaiser, SpeechOutcome.Failed);

        // A raiser whose IsInFront throws, met by Announce.
        var noFront = new InvalidOperationException("The raiser could not find the foreground.");
        var (blind, blindRaiser, blindLog) = Make();
        blindRaiser.ThrowOnInFront = noFront;
        Assert.Equal(SpeechOutcome.Failed, blind.Announce(Fetching));
        Assert.True(blind.IsBroken);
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

    /// <summary>
    /// Fact 9 (15.3.6; 15.1.8, 15.8.2's log): no announced word reaches the log, through every outcome,
    /// a start text kept, consulted at a later try, dropped at the limit and withdrawn among them; the
    /// lines are 15.1.8's and 15.8.2's, with the activity, the length, the processing, the HRESULT and
    /// the calls' letters.
    /// </summary>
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
        // after the close.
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

        // Said until consulted (15.8.2), each in a backend of its own on the same log: a start text
        // kept at its first raise and consulted at the next try; one never consulted, dropped at the
        // limit; one withdrawn while kept.
        var kept = new SpeechRequest($"{Marker} needs Git", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true, SaidUntilConsulted: true);
        var (keeping, keepingRaiser, _, keepingClock) = Timed(log);
        keepingRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, keeping.Announce(kept));
        keepingClock.Advance(Speech.RetryPeriod);
        keeping.TryAgain();
        Assert.Equal([kept, kept], keepingRaiser.Raised);
        Assert.False(keeping.IsWaitingForClient);

        var unconsulted = new SpeechRequest($"Git was not found; {Marker} needs it.", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true, SaidUntilConsulted: true);
        var (dropping, droppingRaiser, _, droppingClock) = Timed(log);
        NotConsulted(droppingRaiser, 100);
        Assert.Equal(SpeechOutcome.Held, dropping.Announce(unconsulted));
        var tries = TryEveryPeriodUntil(dropping, droppingClock, RuledSpeechBackend.ClientWaitLimit);
        Assert.Equal(1 + tries, droppingRaiser.Raised.Count);
        Assert.False(dropping.IsWaitingForClient);

        var withdrawn = new SpeechRequest($"{Marker} is too old", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true, SaidUntilConsulted: true);
        var (withdrawing, withdrawingRaiser, _, _) = Timed(log);
        withdrawingRaiser.Calls.Enqueue("OO");
        Assert.Equal(SpeechOutcome.Held, withdrawing.Announce(withdrawn));
        withdrawing.Withdraw([SpeechActivities.GitSetup]);
        Assert.False(withdrawing.IsWaitingForClient);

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

        // The lines of 15.1.8 and 15.8.2: the activity, the length, the processing, the HRESULT and the calls.
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.OperationStatus: raised, {raised.Text.Length} characters, MostRecent, hr=0x00000000, consulted (OOHOOO).");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.Palette: raised, {raisedFalse.Text.Length} characters, ImportantMostRecent, hr=0x00000001, consulted (OOHOOO).");
        AssertLine(log, LogLevel.Debug, "speech: VisualCommit.OperationStatus: not raised, the window is not in front.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: held until the window is in front, {title.Text.Length} characters.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: held until the window is in front, {body.Text.Length} characters.");
        AssertLine(log, LogLevel.Debug, "speech: the window is in front; 2 held raised.");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: raised, {title.Text.Length} characters, All, hr=0x00000000, consulted (OOHOOO).");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.GitSetup: raised, {body.Text.Length} characters, All, hr=0x00000000, consulted (OOHOOO).");
        AssertLine(log, LogLevel.Debug, $"speech: VisualCommit.OperationStatus: raised, {queued.Text.Length} characters, MostRecent, hr=0x00000000, consulted (OOHOOO).");
        AssertLine(log, LogLevel.Debug, KeptLine(kept, string.Empty));
        AssertLine(log, LogLevel.Debug, ConsultedAtTryLine(kept, 2, 150));
        AssertLine(log, LogLevel.Debug, KeptLine(unconsulted, string.Empty));
        AssertLine(log, LogLevel.Debug, DroppedLine(unconsulted, 10_000, 1 + tries));
        AssertLine(log, LogLevel.Debug, KeptLine(withdrawn, "OO"));
        AssertLine(log, LogLevel.Debug, WithdrawnLine(withdrawn, 1));
        AssertLine(log, LogLevel.Warning, $"speech: VisualCommit.OperationStatus: refused, hr=0x80004005{LiveRegionsSpeak}");
        AssertLine(log, LogLevel.Warning, $"speech: VisualCommit.Palette: failed (COMException){LiveRegionsSpeak}");
        AssertLine(log, LogLevel.Warning, $"speech: VisualCommit.GitSetup: refused, hr=0x80004005{LiveRegionsSpeak}");
        Assert.Equal(3, Warnings(log).Count);
    }

    /// <summary>
    /// Fact 10 (15.3.6, replaced by docs/phase-8a-design.md 15.8.5; D486): no rule reads whether a
    /// client listens, and no line says so, through every outcome: raised, held, raised at the front,
    /// not in front, queued, closed.
    /// </summary>
    [Fact]
    public void No_line_says_whether_a_client_listens()
    {
        var (backend, raiser, log) = Make();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.NotInFront, backend.Announce(Fetched));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = true;
        backend.CameToFront();
        raiser.DuringNextRaise = () => backend.Announce(Pull);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        backend.Dispose();
        Assert.Equal(SpeechOutcome.NoBackend, backend.Announce(Fetching));

        Assert.Equal([Fetching, Checking, Fetched, Pull], raiser.Raised);
        Assert.NotEmpty(log.Entries);
        Assert.DoesNotContain(log.Entries, entry => entry.Message.Contains("client", StringComparison.OrdinalIgnoreCase));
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

    /// <summary>
    /// Fact 1 (15.8.5; 15.8.2, "Which requests are said again" and "The first raise"): G1's title and
    /// body raised in front and consulted at their first raise are <see cref="SpeechOutcome.Raised"/>,
    /// raised once each and never again; no wait, and their lines say "consulted" with the calls, with
    /// no try.
    /// </summary>
    [Fact]
    public void A_start_text_consulted_at_its_first_raise_is_raised_once_and_never_again()
    {
        var (backend, raiser, log, clock) = Timed();

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Body));
        Assert.Equal([Title, Body], raiser.Raised);
        Assert.False(backend.IsWaitingForClient);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal([Title, Body], raiser.Raised);

        AssertLine(log, LogLevel.Debug, ConsultedLine(Title));
        AssertLine(log, LogLevel.Debug, ConsultedLine(Body));
        Assert.DoesNotContain(log.Entries, entry => entry.Message.Contains("at try", StringComparison.Ordinal));
    }

    /// <summary>
    /// Fact 2 (15.8.5; 15.8.2, "The list" and the log): a start text whose raise is not consulted is
    /// kept, <see cref="SpeechOutcome.Held"/>, and raised again at each try until a raise of it is
    /// consulted, then never again; one line at its first raise not consulted, none at the tries not
    /// consulted after it, and one at the consulted try with the try's number and the clock's time
    /// since the wait began.
    /// </summary>
    [Fact]
    public void A_start_text_not_consulted_is_raised_again_at_each_try_until_a_raise_is_consulted()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue(Consulting);

        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.True(backend.IsWaitingForClient);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.True(backend.IsWaitingForClient);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title, Title], raiser.Raised);
        Assert.False(backend.IsWaitingForClient);

        // Consulted: never raised again.
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal(3, raiser.Raised.Count);

        Assert.Equal(
            [KeptLine(Title, string.Empty), ConsultedAtTryLine(Title, 3, 300)],
            LinesOf(log, SpeechActivities.GitSetup));
        Assert.All(log.Entries, entry => Assert.Equal(LogLevel.Debug, entry.Level));
    }

    /// <summary>
    /// Fact 3 (15.8.5; 15.8.2, "The list" and "Order among several kept texts"; the reviewer's R1):
    /// the body asked while the title is kept is held and not raised, and an <c>Announce</c> never
    /// raises a kept text; at the try the title is raised again and, consulted, the body after it in the
    /// same call; a body not consulted while its title was is kept and raised again at the next try.
    /// </summary>
    [Fact]
    public void Kept_texts_are_raised_again_in_their_order_and_an_Announce_never_raises_a_kept_text()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);

        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal([Title], raiser.Raised);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title, Body], raiser.Raised);
        Assert.False(backend.IsWaitingForClient);
        Assert.Equal(
            [KeptLine(Title, string.Empty), ConsultedAtTryLine(Title, 2, 150), ConsultedAtTryLine(Body, 1, 150)],
            LinesOf(log, SpeechActivities.GitSetup));

        // The title consulted at its first raise, the body not: the body kept and raised again.
        var (second, secondRaiser, secondLog, secondClock) = Timed();
        secondRaiser.Calls.Enqueue(Consulting);
        secondRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Raised, second.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, second.Announce(Body));
        Assert.Equal([Title, Body], secondRaiser.Raised);
        Assert.True(second.IsWaitingForClient);

        secondClock.Advance(Speech.RetryPeriod);
        second.TryAgain();
        Assert.Equal([Title, Body, Body], secondRaiser.Raised);
        Assert.False(second.IsWaitingForClient);
        Assert.Equal(
            [ConsultedLine(Title), KeptLine(Body, string.Empty), ConsultedAtTryLine(Body, 2, 150)],
            LinesOf(secondLog, SpeechActivities.GitSetup));
    }

    /// <summary>
    /// Fact 4 (15.8.5; 15.8.2, "The cap"; 15.8.4): a wait never consulted makes its tries until
    /// <see cref="RuledSpeechBackend.ClientWaitLimit"/>, 10 s, of time in front; at the try that finds
    /// the budget spent, one last try, then the title and the body that waited behind it are dropped,
    /// one line each, and nothing more is tried. A last try that is consulted ends the title, and the
    /// body is raised in that call.
    /// </summary>
    [Fact]
    public void At_its_limit_the_wait_makes_one_last_try_and_drops_what_is_still_not_consulted()
    {
        Assert.Equal(TimeSpan.FromSeconds(10), RuledSpeechBackend.ClientWaitLimit);

        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 100);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));

        // Tries to 9,999 ms in front: each raises the title again, and nothing is dropped.
        TryEveryPeriodUntil(backend, clock, TimeSpan.FromMilliseconds(9_900));
        clock.Advance(TimeSpan.FromMilliseconds(99));
        var before = raiser.Raised.Count;
        backend.TryAgain();
        Assert.Equal(before + 1, raiser.Raised.Count);
        Assert.Equal(Title, raiser.Raised[^1]);
        Assert.True(backend.IsWaitingForClient);
        Assert.DoesNotContain(log.Entries, entry => entry.Message.Contains("dropped", StringComparison.Ordinal));

        // At 10,000 ms: the last try raises the title once more, then both are dropped.
        clock.Advance(TimeSpan.FromMilliseconds(1));
        backend.TryAgain();
        Assert.Equal(before + 2, raiser.Raised.Count);
        Assert.Equal(Title, raiser.Raised[^1]);
        Assert.DoesNotContain(Body, raiser.Raised);
        Assert.False(backend.IsWaitingForClient);
        var titleTries = raiser.Raised.Count;
        Assert.Equal(
            [DroppedLine(Title, 10_000, titleTries), DroppedLine(Body, 10_000, 0)],
            LinesOf(log, SpeechActivities.GitSetup).Where(line => line.Contains("dropped", StringComparison.Ordinal)));

        // Nothing more is tried.
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal(titleTries, raiser.Raised.Count);

        // A last try that is consulted: the title ends, the body is raised in that call.
        var (consulted, consultedRaiser, consultedLog, consultedClock) = Timed();
        NotConsulted(consultedRaiser, titleTries - 1);
        Assert.Equal(SpeechOutcome.Held, consulted.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, consulted.Announce(Body));
        TryEveryPeriodUntil(consulted, consultedClock, TimeSpan.FromMilliseconds(9_999));
        Assert.Equal(titleTries - 1, consultedRaiser.Raised.Count);
        TryEveryPeriodUntil(consulted, consultedClock, RuledSpeechBackend.ClientWaitLimit);
        Assert.Equal(titleTries + 1, consultedRaiser.Raised.Count);
        Assert.Equal([Title, Body], consultedRaiser.Raised.TakeLast(2));
        Assert.False(consulted.IsWaitingForClient);
        var lines = LinesOf(consultedLog, SpeechActivities.GitSetup);
        Assert.Contains(ConsultedAtTryLine(Title, titleTries, 10_000), lines);
        Assert.Contains(ConsultedAtTryLine(Body, 1, 10_000), lines);
        Assert.DoesNotContain(lines, line => line.Contains("dropped", StringComparison.Ordinal));
    }

    /// <summary>
    /// Fact 5 (15.8.5; 15.8.2, "Which requests are said again"): a request without the mark is raised
    /// once whether or not its raise is consulted, the raise not consulted noted at Debug; G3's
    /// "Checking…", held, at the front raised once, not consulted, and not again.
    /// </summary>
    [Fact]
    public void A_request_without_the_mark_is_raised_once_whether_or_not_it_is_consulted()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Fetching, string.Empty));
        Assert.False(backend.IsWaitingForClient);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Fetching], raiser.Raised);

        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = true;
        raiser.Calls.Enqueue(string.Empty);
        backend.CameToFront();
        Assert.Equal([Fetching, Checking], raiser.Raised);
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Checking, string.Empty));
        Assert.False(backend.IsWaitingForClient);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal([Fetching, Checking], raiser.Raised);
    }

    /// <summary>
    /// Fact 6 (15.8.5; 15.8.2, "A later request while texts wait"): a request of another activity asked
    /// while a start text is kept waits behind it, <see cref="SpeechOutcome.Held"/> and not raised, and is
    /// raised once at the try where the text is consulted; a request of the kept text's activity not of
    /// processing All takes its place; one of processing All joins behind it.
    /// </summary>
    [Fact]
    public void A_later_request_waits_behind_a_kept_text_and_one_of_its_activity_takes_its_place()
    {
        var (backend, raiser, _, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal([Title], raiser.Raised);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title, Fetched], raiser.Raised);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title, Fetched], raiser.Raised);

        // G2's title (GitSetup, MostRecent) takes the kept title's place: raised, and nothing waits.
        var (replaced, replacedRaiser, replacedLog, replacedClock) = Timed();
        replacedRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, replaced.Announce(Title));
        Assert.Equal(SpeechOutcome.Raised, replaced.Announce(TooOld));
        Assert.Equal([Title, TooOld], replacedRaiser.Raised);
        Assert.False(replaced.IsWaitingForClient);
        replacedClock.Advance(Speech.RetryPeriod);
        replaced.TryAgain();
        Assert.Equal([Title, TooOld], replacedRaiser.Raised);
        AssertLine(replacedLog, LogLevel.Debug, ConsultedLine(TooOld));

        // A second All of GitSetup joins behind the kept title.
        var (joined, joinedRaiser, _, joinedClock) = Timed();
        joinedRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, joined.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, joined.Announce(Body));
        Assert.Equal([Title], joinedRaiser.Raised);
        Assert.True(joined.IsWaitingForClient);
        joinedClock.Advance(Speech.RetryPeriod);
        joined.TryAgain();
        Assert.Equal([Title, Title, Body], joinedRaiser.Raised);
    }

    /// <summary>
    /// Fact 7 (15.8.5; 15.8.2, "At each raise"; 15.3.4's paths): a try whose raise is refused, or
    /// throws, latches the backend with its one Warning; nothing more is raised, the body behind is
    /// dropped, and the backend no longer waits.
    /// </summary>
    [Fact]
    public void A_failed_try_latches_and_drops_what_waits()
    {
        foreach (var fails in new[] { "refused", "thrown" })
        {
            var (backend, raiser, log, clock) = Timed();
            raiser.Calls.Enqueue(string.Empty);
            Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
            Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
            if (fails == "refused")
            {
                raiser.Answers.Enqueue(EFail);
            }
            else
            {
                raiser.ThrowOnRaise = new COMException("The raiser's own message.", EFail);
            }

            clock.Advance(Speech.RetryPeriod);
            backend.TryAgain();

            Assert.True(backend.IsBroken);
            Assert.False(backend.IsWaitingForClient);
            Assert.Equal([Title, Title], raiser.Raised);
            var warning = Assert.Single(Warnings(log));
            Assert.Equal(
                fails == "refused"
                    ? $"speech: {SpeechActivities.GitSetup}: refused, hr=0x80004005{LiveRegionsSpeak}"
                    : $"speech: {SpeechActivities.GitSetup}: failed (COMException){LiveRegionsSpeak}",
                warning.Message);

            clock.Advance(Speech.RetryPeriod);
            backend.TryAgain();
            backend.CameToFront();
            Assert.Equal([Title, Title], raiser.Raised);
            AssertAsksNothingMore(backend, raiser, fails == "refused" ? SpeechOutcome.Refused : SpeechOutcome.Failed);
        }
    }

    /// <summary>
    /// Fact 8 (15.8.5; 15.8.2, "The window's close, a drop, Dispose" and the walk; the reviewer's R3):
    /// a <c>Dispose</c> while texts wait drops them with nothing logged and nothing more is tried; a
    /// <c>Dispose</c> made from inside the kept title's try-raise, with the body waiting behind it,
    /// raises nothing more, throws nothing, and disposes the raiser once, after the raise.
    /// </summary>
    [Fact]
    public void Dispose_while_texts_wait_drops_them_and_nothing_more_is_tried()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        var lines = log.Entries.Count;

        backend.Dispose();
        Assert.Equal(1, raiser.Disposes);
        Assert.False(backend.IsWaitingForClient);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        backend.Withdraw([SpeechActivities.GitSetup]);
        Assert.Equal([Title], raiser.Raised);
        Assert.Equal(lines, log.Entries.Count);

        // From inside the kept title's try-raise, which is consulted: the body is not raised after it,
        // and the title's line is that of a raise at a try of the wait, which the close ended during
        // the raise (the rules' reader's N1).
        var (closing, closingRaiser, closingLog, closingClock) = Timed();
        closingRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, closing.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, closing.Announce(Body));
        closingRaiser.DuringNextRaise = closing.Dispose;
        closingClock.Advance(Speech.RetryPeriod);
        closing.TryAgain();
        Assert.Equal([Title, Title], closingRaiser.Raised);
        Assert.Equal((1, 0), (closingRaiser.Disposes, closingRaiser.DisposesDuringRaise));
        Assert.Equal(0, closingRaiser.RaisesAfterDispose);
        Assert.False(closing.IsWaitingForClient);
        Assert.False(closing.IsBroken);
        Assert.Equal(
            [KeptLine(Title, string.Empty), ConsultedAtTryLine(Title, 2, 150)],
            LinesOf(closingLog, SpeechActivities.GitSetup));
    }

    /// <summary>
    /// Fact 9 (15.8.5; 15.8.2, "The wait and its budget" and "The front lost"; the skeptic's F2): the
    /// budget is time in front, summed over the wait: a try that finds the window not in front raises
    /// nothing and puts the kept title back in the hold; twenty seconds behind another window add
    /// nothing; the front's return raises it again and does not reset the budget, so the last try
    /// comes once the time in front reaches 10 s in all.
    /// </summary>
    [Fact]
    public void The_budget_is_time_in_front_summed_over_the_wait_and_a_return_to_the_front_does_not_reset_it()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 100);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        var tries = TryEveryPeriodUntil(backend, clock, TimeSpan.FromSeconds(9));
        Assert.Equal(1 + tries, raiser.Raised.Count);

        // The front lost: the try raises nothing, the title is held again.
        raiser.InFront = false;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal(1 + tries, raiser.Raised.Count);
        Assert.False(backend.IsWaitingForClient);
        AssertLine(log, LogLevel.Debug, $"speech: {SpeechActivities.GitSetup}: held until the window is in front, {Title.Text.Length} characters.");

        // Twenty seconds behind another window; the front comes back: raised again, not consulted, kept.
        clock.Advance(TimeSpan.FromSeconds(20));
        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal(2 + tries, raiser.Raised.Count);
        Assert.True(backend.IsWaitingForClient);

        // Half a second later in front, 9.5 s in all: still raised.
        clock.Advance(TimeSpan.FromMilliseconds(500));
        backend.TryAgain();
        Assert.Equal(3 + tries, raiser.Raised.Count);
        Assert.True(backend.IsWaitingForClient);
        Assert.DoesNotContain(log.Entries, entry => entry.Message.Contains("dropped", StringComparison.Ordinal));

        // To 10 s in front in all: the last try, then the drop, its time in front at least 10,000 ms.
        var inFront = TimeSpan.FromMilliseconds(9_500);
        var more = 0;
        while (inFront < RuledSpeechBackend.ClientWaitLimit)
        {
            var step = Speech.RetryPeriod < RuledSpeechBackend.ClientWaitLimit - inFront ? Speech.RetryPeriod : RuledSpeechBackend.ClientWaitLimit - inFront;
            clock.Advance(step);
            inFront += step;
            backend.TryAgain();
            more++;
        }

        Assert.Equal(3 + tries + more, raiser.Raised.Count);
        Assert.False(backend.IsWaitingForClient);
        var dropped = Assert.Single(LinesOf(log, SpeechActivities.GitSetup), line => line.Contains("dropped", StringComparison.Ordinal));
        Assert.Equal(DroppedLine(Title, 10_000, raiser.Raised.Count), dropped);
        Assert.True(clock.Elapsed > TimeSpan.FromSeconds(30));
    }

    /// <summary>
    /// Fact 10 (15.8.5; 15.8.2, "The window's close, a drop, Dispose", its last sentence): a try that
    /// comes during a raise (a dispatcher job in a nested message loop) raises nothing inside it; it is
    /// made by the outer call after its own raise and its queue.
    /// </summary>
    [Fact]
    public void A_try_that_comes_during_a_raise_is_made_after_it()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));

        var inside = new List<SpeechOutcome>();
        List<SpeechRequest>? raisedInside = null;
        raiser.DuringNextRaise = () =>
        {
            inside.Add(backend.Announce(Pull));
            backend.TryAgain();

            // Kept, not asserted here: an assertion thrown inside the raise would latch the backend.
            raisedInside = raiser.Raised.ToList();
        };

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();

        // Inside: nothing raised. After the outer raise (not consulted): its queue, Pull, waits behind
        // the kept title; then the try made in the raise raises the title, consulted, and Pull.
        Assert.Equal([Title, Title], raisedInside);
        Assert.Equal([SpeechOutcome.Held], inside);
        Assert.Equal([Title, Title, Title, Pull], raiser.Raised);
        Assert.Equal(0, raiser.NestedRaises);
        Assert.False(backend.IsWaitingForClient);
        AssertLine(log, LogLevel.Debug, ConsultedAtTryLine(Title, 3, 150));
        AssertLine(log, LogLevel.Debug, ConsultedAtTryLine(Pull, 1, 150));
    }

    /// <summary>
    /// Fact 11 (15.8.5; 15.8.2, "The guard"; the skeptic's F7): contacts with the sender before the
    /// first raise do not trip it; a contact after a raise not consulted, made between two tries or
    /// during the raise itself, trips it at the next try: nothing raised there, one Warning with the
    /// count of kept texts dropped, and from then on a raise not consulted ends its text. A backend
    /// whose first raise was consulted never reads the contacts for the guard, and their rise changes
    /// nothing; it reads them only once before each start text's raise, for the look at a partial
    /// consult (15.10.2, 2.3; amended by D488).
    /// </summary>
    [Fact]
    public void A_contact_with_the_sender_after_a_raise_not_consulted_trips_the_guard()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.SenderContacts = 3;
        NotConsulted(raiser, 2);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.Empty(Warnings(log));

        raiser.SenderContacts = 4;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.Equal(string.Format(CultureInfo.InvariantCulture, GuardLine, 1), Assert.Single(Warnings(log)).Message);
        Assert.False(backend.IsWaitingForClient);
        Assert.False(backend.IsBroken);

        // From then on a raise not consulted ends its text.
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Body));
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Body, string.Empty));
        Assert.False(backend.IsWaitingForClient);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title, Body], raiser.Raised);
        Assert.Single(Warnings(log));

        // A contact made during the raise that is not consulted trips it at the next try.
        var (during, duringRaiser, duringLog, duringClock) = Timed();
        duringRaiser.Calls.Enqueue(string.Empty);
        duringRaiser.DuringNextRaise = () => duringRaiser.SenderContacts = 1;
        Assert.Equal(SpeechOutcome.Held, during.Announce(Title));
        duringClock.Advance(Speech.RetryPeriod);
        during.TryAgain();
        Assert.Equal([Title], duringRaiser.Raised);
        Assert.Equal(string.Format(CultureInfo.InvariantCulture, GuardLine, 1), Assert.Single(Warnings(duringLog)).Message);
        Assert.False(during.IsWaitingForClient);

        // A backend whose first raise was consulted: the guard is off.
        var (off, offRaiser, offLog, offClock) = Timed();
        Assert.Equal(SpeechOutcome.Raised, off.Announce(Fetched));
        offRaiser.Calls.Enqueue(string.Empty);
        offRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, off.Announce(Title));
        offRaiser.SenderContacts = 5;
        offClock.Advance(Speech.RetryPeriod);
        off.TryAgain();
        Assert.Equal([Fetched, Title, Title], offRaiser.Raised);
        Assert.True(off.IsWaitingForClient);
        Assert.Empty(Warnings(offLog));
        Assert.Equal(2, offRaiser.SenderContactsReads); // the baselines before the title's two raises (15.10.2), none for the guard

        // The same when the consulted raise is a start text's own (the tests' reader on T2): the body
        // kept behind it, the contacts read before each start text's raise (the title's, the body's at
        // its Announce, the body's at the try; 15.10.2) and never for the guard.
        var (marked, markedRaiser, markedLog, markedClock) = Timed();
        markedRaiser.Calls.Enqueue(Consulting);
        NotConsulted(markedRaiser, 2);
        Assert.Equal(SpeechOutcome.Raised, marked.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, marked.Announce(Body));
        markedRaiser.SenderContacts = 5;
        markedClock.Advance(Speech.RetryPeriod);
        marked.TryAgain();
        Assert.Equal([Title, Body, Body], markedRaiser.Raised);
        Assert.True(marked.IsWaitingForClient);
        Assert.Empty(Warnings(markedLog));
        Assert.Equal(3, markedRaiser.SenderContactsReads);
    }

    /// <summary>
    /// Fact 12 (15.8.5; 15.8.2, "What consulted is"; the skeptic's F1): a raise is consulted only with
    /// <c>GetHostRawElementProvider</c> among its calls and a non-negative HRESULT: "OO" keeps the title,
    /// "OOHO" makes the title await its look (amended by D488, 15.10.5), each line with its letters.
    /// </summary>
    [Fact]
    public void Consulted_needs_GetHostRawElementProvider_among_the_calls()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.Calls.Enqueue("OO");
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.True(backend.IsWaitingForClient);
        AssertLine(log, LogLevel.Debug, KeptLine(Title, "OO"));

        var (other, otherRaiser, otherLog, otherClock) = Timed();
        otherRaiser.Calls.Enqueue("OOHO");
        Assert.Equal(SpeechOutcome.Held, other.Announce(Title));
        Assert.True(other.IsWaitingForClient);
        Assert.Empty(LinesOf(otherLog, SpeechActivities.GitSetup));
        otherClock.Advance(Speech.RetryPeriod);
        other.TryAgain();
        AssertLine(otherLog, LogLevel.Debug, NotDeliveredLine(Title, 1, "OOHO"));

        Assert.False(new RaiseResult(-1, "OOH").Consulted);
        Assert.False(new RaiseResult(0, "OOOO").Consulted);
        Assert.True(new RaiseResult(1, "H").Consulted);

        // A result with no calls given, the struct's default among them, is not consulted and throws
        // nothing (the Win32 reader's F3).
        Assert.False(default(RaiseResult).Consulted);
        Assert.False(new RaiseResult(0, null!).Consulted);

        // A raiser that answers no calls at all: a raise not consulted, "no call", nothing thrown (the
        // builder's D5).
        var (bare, bareRaiser, bareLog, _) = Timed();
        bareRaiser.Calls.Enqueue(null!);
        Assert.Equal(SpeechOutcome.Raised, bare.Announce(Fetching));
        AssertLine(bareLog, LogLevel.Debug, NotConsultedLine(Fetching, string.Empty));
        Assert.False(bare.IsBroken);
    }

    /// <summary>
    /// Fact 13 (15.8.5; 15.8.2, "Withdrawn"): <c>Withdraw</c> removes an activity's kept and held texts,
    /// one line each with its tries, and ends the wait; another activity's entry stays; a
    /// <c>Withdraw</c> made from inside the kept title's try-raise leaves nothing kept, no wait, and
    /// nothing more raised.
    /// </summary>
    [Fact]
    public void Withdraw_removes_an_activitys_held_and_kept_texts_and_ends_the_wait()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));

        backend.Withdraw([SpeechActivities.GitSetup]);
        Assert.Equal([KeptLine(Title, string.Empty), WithdrawnLine(Title, 1), WithdrawnLine(Body, 0)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal([Title], raiser.Raised);

        // Held behind another window: the error line's text withdrawn, the title untouched.
        var (held, heldRaiser, heldLog, _) = Timed();
        heldRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, held.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, held.Announce(Title));
        held.Withdraw([SpeechActivities.GitSetupError]);
        AssertLine(heldLog, LogLevel.Debug, WithdrawnLine(Checking, 0));
        heldRaiser.InFront = true;
        held.CameToFront();
        Assert.Equal([Title], heldRaiser.Raised);

        // From inside the kept title's try-raise.
        var (inside, insideRaiser, insideLog, insideClock) = Timed();
        NotConsulted(insideRaiser, 2);
        Assert.Equal(SpeechOutcome.Held, inside.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, inside.Announce(Body));
        insideRaiser.DuringNextRaise = () => inside.Withdraw([SpeechActivities.GitSetup]);
        insideClock.Advance(Speech.RetryPeriod);
        inside.TryAgain();
        Assert.Equal([Title, Title], insideRaiser.Raised);
        Assert.False(inside.IsWaitingForClient);
        Assert.Equal([KeptLine(Title, string.Empty), WithdrawnLine(Title, 1), WithdrawnLine(Body, 0)], LinesOf(insideLog, SpeechActivities.GitSetup));
        insideClock.Advance(Speech.RetryPeriod);
        inside.TryAgain();
        inside.CameToFront();
        Assert.Equal([Title, Title], insideRaiser.Raised);
    }

    /// <summary>
    /// Fact 14 (15.8.5; 15.8.3's 3.5, its last sentence): a read of the raiser's
    /// <see cref="ISpeechRaiser.SenderContacts"/> that throws latches the backend,
    /// <see cref="SpeechOutcome.Failed"/>, with its Warning and the exception; nothing is raised, and the
    /// raiser is asked nothing more.
    /// </summary>
    [Fact]
    public void A_SenderContacts_read_that_throws_latches_the_backend()
    {
        var (backend, raiser, log, _) = Timed();
        var unreadable = new InvalidOperationException("The raiser could not count.");
        raiser.ThrowOnSenderContacts = unreadable;

        Assert.Equal(SpeechOutcome.Failed, backend.Announce(Title));

        Assert.True(backend.IsBroken);
        Assert.Empty(raiser.Raised);
        var warning = Assert.Single(Warnings(log));
        Assert.Equal($"speech: the raiser's SenderContacts failed (InvalidOperationException){LiveRegionsSpeak}", warning.Message);
        Assert.Same(unreadable, warning.Exception);
        AssertAsksNothingMore(backend, raiser, SpeechOutcome.Failed);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling on the builder's O1; 15.8.2, "The guard"): the guard is
    /// read only while a wait is under way, and the value it compares with goes when a wait ends. After
    /// a wait that ended with nothing consulted (at the cap, by a withdrawal, or taken over by a request
    /// of its activity), contacts that rise later trip nothing at the next front with a held text, and
    /// the sender's contacts are not even read; a later start text is kept and tried again as at the
    /// first wait, with a value of its own, and the guard still trips inside that wait.
    /// </summary>
    [Fact]
    public void The_guard_is_read_only_while_a_wait_is_under_way_and_a_wait_that_ended_leaves_no_baseline()
    {
        foreach (var ending in new[] { "cap", "withdrawn", "taken over" })
        {
            var (backend, raiser, log, clock) = Timed();
            NotConsulted(raiser, 200);
            Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
            switch (ending)
            {
                case "cap":
                    TryEveryPeriodUntil(backend, clock, RuledSpeechBackend.ClientWaitLimit);
                    break;
                case "withdrawn":
                    backend.Withdraw([SpeechActivities.GitSetup]);
                    break;
                default:
                    Assert.Equal(SpeechOutcome.Raised, backend.Announce(TooOld));
                    break;
            }

            Assert.False(backend.IsWaitingForClient, ending);
            Assert.Empty(Warnings(log));

            // A client contacts the sender after the wait; G3's line is held behind another window and
            // raised at the front: no Warning, and the contacts are not read.
            raiser.SenderContacts = 7;
            var reads = raiser.SenderContactsReads;
            raiser.InFront = false;
            Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
            raiser.InFront = true;
            backend.CameToFront();
            clock.Advance(Speech.RetryPeriod);
            backend.TryAgain();
            Assert.Equal(Checking, raiser.Raised[^1]);
            Assert.True(Warnings(log).Count == 0, $"{ending}: {string.Join(" | ", Warnings(log).Select(warning => warning.Message))}");
            Assert.Equal(reads, raiser.SenderContactsReads);
            AssertLine(log, LogLevel.Debug, NotConsultedLine(Checking, string.Empty));

            // A new showing: kept and tried again, its value read before its own raise (7 is not above 7).
            Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
            Assert.True(backend.IsWaitingForClient, ending);
            var raised = raiser.Raised.Count;
            clock.Advance(Speech.RetryPeriod);
            backend.TryAgain();
            Assert.Equal(raised + 1, raiser.Raised.Count);
            Assert.Equal(Title, raiser.Raised[^1]);
            Assert.Empty(Warnings(log));
            Assert.True(backend.IsWaitingForClient, ending);

            // And the guard still trips inside that wait.
            raiser.SenderContacts = 8;
            clock.Advance(Speech.RetryPeriod);
            backend.TryAgain();
            Assert.Equal(raised + 1, raiser.Raised.Count);
            Assert.Equal(string.Format(CultureInfo.InvariantCulture, GuardLine, 1), Assert.Single(Warnings(log)).Message);
            Assert.False(backend.IsWaitingForClient, ending);
        }
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling on the builder's O1; the tests' reader's F2): a wait is
    /// under way also while the window is not in front, so the guard is read at the front's return:
    /// a contact made behind another window trips it there, the kept title is dropped and the body that
    /// waited behind it is raised once.
    /// </summary>
    [Fact]
    public void The_guard_trips_at_the_return_to_the_front_while_the_wait_is_under_way()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 5);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));

        raiser.InFront = false;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.False(backend.IsWaitingForClient);

        raiser.SenderContacts = 1;
        raiser.InFront = true;
        backend.CameToFront();

        Assert.Equal(string.Format(CultureInfo.InvariantCulture, GuardLine, 1), Assert.Single(Warnings(log)).Message);
        Assert.Equal([Title, Body], raiser.Raised);
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Body, string.Empty));
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling on the builder's O1; the tests' reader's F2): once
    /// tripped, the guard stays tripped for the backend's life: every start text is raised once, and
    /// the sender's contacts are never read again.
    /// </summary>
    [Fact]
    public void Once_tripped_the_guard_stays_tripped_and_reads_nothing_more()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 1);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        raiser.SenderContacts = 1;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal(string.Format(CultureInfo.InvariantCulture, GuardLine, 1), Assert.Single(Warnings(log)).Message);
        var reads = raiser.SenderContactsReads;

        NotConsulted(raiser, 3);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Body));
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        raiser.InFront = true;
        raiser.SenderContacts = 9;
        backend.CameToFront();
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();

        Assert.Equal([Title, Body, Title], raiser.Raised);
        Assert.Single(Warnings(log));
        Assert.Equal(reads, raiser.SenderContactsReads);
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the tests' reader's F3; 15.8.2, "The wait and its budget"; 15.8.4, "One
    /// budget for the wait"): a body kept after its title was consulted shares the title's wait: it is
    /// dropped once the wait has had 10 s in front in all, not 10 s after its own first raise.
    /// </summary>
    [Fact]
    public void A_body_kept_after_its_title_was_consulted_shares_the_titles_budget()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 40);
        raiser.Calls.Enqueue(Consulting);
        NotConsulted(raiser, 100);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));

        // The title's first raise and its tries to 5,850 ms are not consulted; the try at 6,000 ms is,
        // and the body is raised in that call, not consulted, and kept.
        TryEveryPeriodUntil(backend, clock, TimeSpan.FromMilliseconds(6_000));
        Assert.Equal([Title, Body], raiser.Raised.TakeLast(2));
        Assert.True(backend.IsWaitingForClient);
        AssertLine(log, LogLevel.Debug, ConsultedAtTryLine(Title, 41, 6_000));
        AssertLine(log, LogLevel.Debug, KeptLine(Body, string.Empty));

        TryEveryPeriodUntil(backend, clock, RuledSpeechBackend.ClientWaitLimit);
        Assert.False(backend.IsWaitingForClient);
        AssertLine(log, LogLevel.Debug, DroppedLine(Body, 10_000, raiser.Raised.Count(request => request == Body)));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the tests' reader's F4; 15.8.2, "The front lost"): when a try finds the
    /// window not in front, a request that waited behind the kept title and does not wait for the front
    /// is dropped, with the "not raised" line, while the title goes back to the hold; at the front's
    /// return only the title is raised.
    /// </summary>
    [Fact]
    public void The_front_lost_drops_what_waited_behind_a_kept_text_unless_it_waits_for_the_front()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));

        raiser.InFront = false;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        AssertLine(log, LogLevel.Debug, $"speech: {SpeechActivities.OperationStatus}: not raised, the window is not in front.");
        AssertLine(log, LogLevel.Debug, $"speech: {SpeechActivities.GitSetup}: held until the window is in front, {Title.Text.Length} characters.");

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the tests' reader's F5; 15.8.2, "The cap"): after the last try and the drop
    /// of the start texts, the rest of the list is raised by the rule, each once: the status that
    /// waited behind the title is raised in that call, not consulted, and nothing more is tried.
    /// </summary>
    [Fact]
    public void At_the_cap_what_waited_behind_the_dropped_texts_is_raised_once()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 100);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));

        TryEveryPeriodUntil(backend, clock, RuledSpeechBackend.ClientWaitLimit);

        Assert.Equal([Title, Fetched], raiser.Raised.TakeLast(2));
        Assert.Single(raiser.Raised, request => request == Fetched);
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Fetched, string.Empty));
        AssertLine(log, LogLevel.Debug, DroppedLine(Title, 10_000, raiser.Raised.Count - 1));
        Assert.False(backend.IsWaitingForClient);

        var raised = raiser.Raised.Count;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal(raised, raiser.Raised.Count);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the tests' reader's F8; 15.8.2's log): the "ms after the wait began" of a
    /// raise consulted at a try is the clock's time since the wait began, not the budget's time in
    /// front: 21,050 ms after 900 ms in front and twenty seconds behind another window.
    /// </summary>
    [Fact]
    public void The_time_after_the_wait_began_is_the_clocks_not_the_budgets()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 7);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        TryEveryPeriodUntil(backend, clock, TimeSpan.FromMilliseconds(900));

        raiser.InFront = false;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        clock.Advance(TimeSpan.FromSeconds(20));
        raiser.InFront = true;
        backend.CameToFront();

        Assert.Equal(8, raiser.Raised.Count);
        Assert.False(backend.IsWaitingForClient);
        AssertLine(log, LogLevel.Debug, ConsultedAtTryLine(Title, 8, 21_050));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the builder's D2, the rules' reader's N2): a withdrawal made during a raise
    /// also removes the activity's requests queued behind that raise, each with its "withdrawn" line and
    /// no tries; such a request is never raised.
    /// </summary>
    [Fact]
    public void A_withdrawal_during_a_raise_removes_the_activitys_requests_queued_behind_it()
    {
        var (backend, raiser, log) = Make();
        var inside = SpeechOutcome.Raised;
        raiser.DuringNextRaise = () =>
        {
            inside = backend.Announce(Body);
            backend.Withdraw([SpeechActivities.GitSetup]);
        };

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));

        Assert.Equal(SpeechOutcome.Held, inside);
        Assert.Equal([Fetching], raiser.Raised);
        Assert.Equal([WithdrawnLine(Body, 0)], LinesOf(log, SpeechActivities.GitSetup));
        backend.CameToFront();
        Assert.Equal([Fetching], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A on the rules' reader's F1, its fact 1; 15.8.2,
    /// "Withdrawn" and "A later request while texts wait"): a withdrawal made between calls that ends the
    /// wait, the title kept and a status waiting behind it, walks the list in its own call as an
    /// <c>Announce</c> walks it: the status is raised once, its line with no try, and nothing waits after
    /// it, so a try raises nothing.
    /// </summary>
    [Fact]
    public void A_withdrawal_that_ends_the_wait_raises_what_waited_behind_the_kept_text_in_its_call()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal([Title], raiser.Raised);

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal([Title, Fetched], raiser.Raised);
        Assert.Equal([ConsultedLine(Fetched)], LinesOf(log, SpeechActivities.OperationStatus));
        Assert.Equal([KeptLine(Title, string.Empty), WithdrawnLine(Title, 1)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Fetched], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 2; 15.8.2, "The front lost"): the same
    /// withdrawal with the window not in front raises nothing: the list goes back to the hold at the
    /// withdrawal's read, the status that does not wait for the front is dropped with the existing line,
    /// and G3's line, which waits for it, stays held and is raised at the next front, the status not.
    /// </summary>
    [Fact]
    public void A_withdrawal_that_ends_the_wait_behind_another_window_puts_the_list_back_in_the_hold()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = false;

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal([Title], raiser.Raised);
        Assert.Equal([$"speech: {SpeechActivities.OperationStatus}: not raised, the window is not in front."], LinesOf(log, SpeechActivities.OperationStatus));
        Assert.False(backend.IsWaitingForClient);

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Title, Checking], raiser.Raised);
        Assert.Single(LinesOf(log, SpeechActivities.OperationStatus));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 3, the order case; 15.8.3's 3.8): the first-run
    /// screen's hide withdraws its two activities in one call, GitSetup then GitSetupError, and walks only
    /// once both are removed: G3's line that waited behind the kept title is never raised, and the status
    /// behind it is raised once. The withdrawn lines come in the list's order within each activity, the
    /// activities in the order given.
    /// </summary>
    [Fact]
    public void A_hide_withdraws_its_activities_together_and_walks_only_after_both_are_removed()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal([Title], raiser.Raised);

        backend.Withdraw([SpeechActivities.GitSetup, SpeechActivities.GitSetupError]);

        Assert.Equal([Title, Fetched], raiser.Raised);
        Assert.Equal([WithdrawnLine(Title, 1), WithdrawnLine(Body, 0), WithdrawnLine(Checking, 0)], WithdrawnLines(log));
        Assert.Equal([ConsultedLine(Fetched)], LinesOf(log, SpeechActivities.OperationStatus));
        Assert.False(backend.IsWaitingForClient);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal([Title, Fetched], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 4): a withdrawal that leaves a kept text of
    /// another activity in the list does not walk (it does not even read the front): the wait goes on,
    /// and its next try raises the kept text again and, that raise consulted, the status behind it.
    /// </summary>
    [Fact]
    public void A_withdrawal_that_leaves_another_activitys_kept_text_does_not_walk()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(OtherStart));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal([OtherStart], raiser.Raised);
        var reads = raiser.Reads;

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(reads, raiser.Reads);
        Assert.Equal([OtherStart], raiser.Raised);
        Assert.Equal([WithdrawnLine(Title, 0)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.True(backend.IsWaitingForClient);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([OtherStart, OtherStart, Fetched], raiser.Raised);
        AssertLine(log, LogLevel.Debug, ConsultedAtTryLine(OtherStart, 2, 150));
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 5; fact 13's nested part): a withdrawal made
    /// from inside the kept title's try-raise removes its activity's entries and walks nothing itself:
    /// no raise is made inside the raise, the front is read once, by the try, and the walk under way
    /// stops after its raise (the nested case stays a recorded limit: the status behind waits for the
    /// next call that walks).
    /// </summary>
    [Fact]
    public void A_withdrawal_made_during_a_raise_walks_nothing_itself()
    {
        var (backend, raiser, log, clock) = Timed();
        NotConsulted(raiser, 2);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        raiser.DuringNextRaise = () => backend.Withdraw([SpeechActivities.GitSetup]);
        var frontReads = raiser.InFrontReads;

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();

        Assert.Equal(0, raiser.NestedRaises);
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.Equal(frontReads + 1, raiser.InFrontReads);
        Assert.Equal([KeptLine(Title, string.Empty), WithdrawnLine(Title, 1), WithdrawnLine(Body, 0)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.Empty(LinesOf(log, SpeechActivities.OperationStatus));
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 6; 15.3.4's paths): a raise refused in a
    /// withdrawal's walk latches the backend with its one Warning, and nothing more is raised.
    /// </summary>
    [Fact]
    public void A_raise_refused_in_a_withdrawals_walk_latches_the_backend()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Pull));
        raiser.Answers.Enqueue(EFail);

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.True(backend.IsBroken);
        Assert.Equal([Title, Fetched], raiser.Raised);
        var warning = Assert.Single(Warnings(log));
        Assert.Equal($"speech: {SpeechActivities.OperationStatus}: refused, hr=0x80004005{LiveRegionsSpeak}", warning.Message);
        Assert.False(backend.IsWaitingForClient);
        AssertAsksNothingMore(backend, raiser, SpeechOutcome.Refused);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A): a null list and an empty one do nothing, not even a
    /// read; a null id among the ids is passed over and the others are withdrawn; nothing throws.
    /// </summary>
    [Fact]
    public void A_null_or_empty_list_does_nothing_and_a_null_id_is_passed_over()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        var reads = raiser.Reads;
        var lines = log.Entries.Count;

        backend.Withdraw(null!);
        backend.Withdraw([]);
        Assert.Equal(reads, raiser.Reads);
        Assert.Equal(lines, log.Entries.Count);
        Assert.True(backend.IsWaitingForClient);

        backend.Withdraw([null!, SpeechActivities.GitSetup]);
        Assert.Equal([Title, Fetched], raiser.Raised);
        Assert.Equal([WithdrawnLine(Title, 1)], WithdrawnLines(log));
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A; the second round's check): a withdrawal that removes
    /// nothing reads nothing and raises nothing, also with no wait under way and a list that is not empty
    /// while the window has come to the front without a <c>CameToFront</c> yet: G3's line held behind
    /// another window stays held, and is raised at the front that comes.
    /// </summary>
    [Fact]
    public void A_withdrawal_that_removes_nothing_reads_nothing_and_raises_nothing()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = true;
        var reads = raiser.Reads;
        var lines = log.Entries.Count;

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(reads, raiser.Reads);
        Assert.Empty(raiser.Raised);
        Assert.Equal(lines, log.Entries.Count);
        Assert.False(backend.IsWaitingForClient);

        backend.CameToFront();
        Assert.Equal([Checking], raiser.Raised);
    }

    /// <summary>
    /// The front's signal (D487; its fact (i)): the backend follows its raiser's
    /// <see cref="ISpeechRaiser.FrontGained"/> from its making and passes each signal on as its own
    /// <see cref="ISpeechBackend.FrontGained"/>, and does nothing else there: no read of the raiser, no
    /// raise, no line (<see cref="Speech"/> posts the <c>CameToFront</c> job).
    /// </summary>
    [Fact]
    public void The_raisers_FrontGained_is_passed_on()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(1, raiser.FrontGainedHandlers);
        var signals = 0;
        backend.FrontGained += () => signals++;
        var reads = raiser.Reads;
        var lines = log.Entries.Count;

        raiser.RaiseFrontGained();
        Assert.Equal(1, signals);
        raiser.RaiseFrontGained();
        Assert.Equal(2, signals);

        Assert.Equal(reads, raiser.Reads);
        Assert.Empty(raiser.Raised);
        Assert.Equal(lines, log.Entries.Count);
    }

    /// <summary>
    /// The front's signal (D487; its fact (ii)): nothing is passed on after <c>Dispose</c>, which leaves
    /// the raiser's event (no handler of the backend's is left on it), and nothing after a latch.
    /// </summary>
    [Fact]
    public void Nothing_is_passed_on_after_Dispose_or_after_a_latch()
    {
        var (disposed, disposedRaiser, _, _) = Timed();
        var disposedSignals = 0;
        disposed.FrontGained += () => disposedSignals++;
        disposedRaiser.RaiseFrontGained();
        Assert.Equal(1, disposedSignals);

        disposed.Dispose();

        Assert.Equal(0, disposedRaiser.FrontGainedHandlers);
        disposedRaiser.RaiseFrontGained();
        Assert.Equal(1, disposedSignals);

        var (latched, latchedRaiser, _, _) = Timed();
        var latchedSignals = 0;
        latched.FrontGained += () => latchedSignals++;
        latchedRaiser.RaiseFrontGained();
        Assert.Equal(1, latchedSignals);
        latchedRaiser.Answers.Enqueue(EFail);
        Assert.Equal(SpeechOutcome.Refused, latched.Announce(Fetched));
        Assert.True(latched.IsBroken);

        latchedRaiser.RaiseFrontGained();
        Assert.Equal(1, latchedSignals);
    }

    /// <summary>
    /// The front's signal (D487; its fact (iii)): a handler that throws does not break the raiser's
    /// raise of the signal (nothing leaves the backend), writes one Warning, a failure that holds no
    /// announced word and starts "speech: " as every line of the speech code (15.1.8), and is not
    /// called again at a second signal; the backend is not latched and goes on working.
    /// </summary>
    [Fact]
    public void A_front_handler_that_throws_is_caught_warned_once_and_not_called_again()
    {
        var (backend, raiser, log, _) = Timed();
        var calls = 0;
        var thrown = new InvalidOperationException("the handler's own failure");
        backend.FrontGained += () =>
        {
            calls++;
            throw thrown;
        };

        raiser.RaiseFrontGained();
        raiser.RaiseFrontGained();

        Assert.Equal(1, calls);
        var warning = Assert.Single(Warnings(log));
        Assert.Equal("speech: the speech front's handler failed (InvalidOperationException); it is not called again.", warning.Message);
        Assert.Same(thrown, warning.Exception);
        Assert.False(backend.IsBroken);
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([Fetched], raiser.Raised);
    }

    /// <summary>
    /// The front's signal (D487; the front's review, N5): a raiser whose <c>FrontGained</c> throws at the
    /// removal keeps the backend's handler after <c>Dispose</c>; the backend writes one Warning with the
    /// exception, throws nothing, disposes the raiser all the same, and passes nothing on: its own check
    /// of the close stops the signal that its handler, left on the raiser, still gets.
    /// </summary>
    [Fact]
    public void A_raiser_whose_FrontGained_cannot_be_left_passes_nothing_on_after_Dispose()
    {
        var (backend, raiser, log, _) = Timed();
        var signals = 0;
        backend.FrontGained += () => signals++;
        var refused = new InvalidOperationException("the raiser's own refusal");
        raiser.ThrowOnFrontGainedRemove = refused;

        backend.Dispose();

        Assert.Equal(1, raiser.FrontGainedHandlers);
        Assert.Equal(1, raiser.Disposes);
        var warning = Assert.Single(Warnings(log));
        Assert.Equal("speech: the raiser's FrontGained could not be left (InvalidOperationException).", warning.Message);
        Assert.Same(refused, warning.Exception);

        raiser.RaiseFrontGained();
        raiser.RaiseFrontGained();
        Assert.Equal(0, signals);
        Assert.Single(Warnings(log));
    }

    /// <summary>
    /// Fact 1 (15.10.5; 15.10.2, 2.3 and 2.4; D488): a start text whose raise is a partial consult
    /// (<c>OOHO</c>, the race of 2026-12-01) awaits its look: <see cref="SpeechOutcome.Held"/>, no line,
    /// and the body asked behind it waits unraised. The try one period on finds no contact: the "not
    /// delivered" line, the wait begun dated at the end of the undelivered raise, and the title raised
    /// again in the same walk, then the body. Nothing more after.
    /// </summary>
    [Fact]
    public void A_partial_consult_awaits_its_look_and_is_raised_again_when_no_contact_follows()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(PartialConsult);

        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal([Title], raiser.Raised);
        Assert.True(backend.IsWaitingForClient);
        Assert.Empty(LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal([Title], raiser.Raised);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title, Body], raiser.Raised);
        Assert.Equal(
            [NotDeliveredLine(Title, 1, PartialConsult), ConsultedAtTryLine(Title, 2, Period), ConsultedAtTryLine(Body, 1, Period)],
            LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal(3, raiser.Raised.Count);
        Assert.Equal(3, LinesOf(log, SpeechActivities.GitSetup).Count);
        Assert.Empty(Warnings(log));
    }

    /// <summary>
    /// Fact 2 (15.10.5; 15.10.2, 2.4): a partial consult whose delivery is seen (a contact above the
    /// count read before its raise) ends at the look with the line of its stored raise, and is never
    /// raised again, whatever follows; with a wait under way as that raise began, the line carries
    /// that raise's try and its time after the wait began, not the look's; and that raise's HRESULT.
    /// </summary>
    [Fact]
    public void A_partial_consult_whose_delivery_is_seen_ends_at_the_look_and_is_never_raised_again()
    {
        // (a) No wait under way: the contacts made by the title's delivery are seen at the try's look.
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(PartialConsult);
        raiser.Delivers.Enqueue(true);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal([Title], raiser.Raised);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Body], raiser.Raised);
        Assert.Equal([ConsultedLine(Title, PartialConsult), ConsultedLine(Body)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);

        // Contacts that rise later, two tries, a front and a later request: neither is raised again.
        raiser.SenderContacts = 10;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([Title, Body, Fetched], raiser.Raised);
        Assert.Equal(2, LinesOf(log, SpeechActivities.GitSetup).Count);

        // (b) A wait under way as the partial consult's raise began.
        var (waiting, waitingRaiser, waitingLog, waitingClock) = Timed();
        waitingRaiser.Calls.Enqueue(string.Empty);
        waitingRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, waiting.Announce(Title));
        waitingClock.Advance(Speech.RetryPeriod);
        waiting.TryAgain();
        Assert.Equal([Title, Title], waitingRaiser.Raised);
        Assert.True(waiting.IsWaitingForClient);
        Assert.Equal([KeptLine(Title, string.Empty)], LinesOf(waitingLog, SpeechActivities.GitSetup));

        waitingRaiser.SenderContacts = 1;
        waitingClock.Advance(Speech.RetryPeriod);
        waiting.TryAgain();
        Assert.Equal([Title, Title], waitingRaiser.Raised);
        Assert.Equal(
            [KeptLine(Title, string.Empty), ConsultedAtTryLine(Title, 2, Period, PartialConsult)],
            LinesOf(waitingLog, SpeechActivities.GitSetup));
        Assert.False(waiting.IsWaitingForClient);
        Assert.Empty(Warnings(waitingLog));

        // (c) Partial consults answered S_FALSE (the facts' reader's F4): the "not delivered" line and the
        // line written at the look that sees the delivery carry the stored raise's HRESULT.
        var (sFalse, sFalseRaiser, sFalseLog, sFalseClock) = Timed();
        sFalseRaiser.Calls.Enqueue(PartialConsult);
        sFalseRaiser.Calls.Enqueue(PartialConsult);
        sFalseRaiser.Answers.Enqueue(SFalse);
        sFalseRaiser.Answers.Enqueue(SFalse);
        sFalseRaiser.Delivers.Enqueue(false);
        sFalseRaiser.Delivers.Enqueue(true);
        Assert.Equal(SpeechOutcome.Held, sFalse.Announce(Title));
        sFalseClock.Advance(Speech.RetryPeriod);
        sFalse.TryAgain();
        sFalseClock.Advance(Speech.RetryPeriod);
        sFalse.TryAgain();
        Assert.Equal([Title, Title], sFalseRaiser.Raised);
        Assert.Equal(
            [NotDeliveredLine(Title, 1, PartialConsult, SFalse), ConsultedAtTryLine(Title, 2, Period, PartialConsult, SFalse)],
            LinesOf(sFalseLog, SpeechActivities.GitSetup));
        Assert.False(sFalse.IsWaitingForClient);
    }

    /// <summary>
    /// Fact 3 (15.10.5; 15.10.2, 2.3 and 2.4): the count a look compares with is read just before the
    /// partial consult's raise: contacts made before the raise, the sender's earlier ones, another
    /// text's own delivery or those made during a wait before that raise, are no delivery, and the try
    /// raises the title again.
    /// </summary>
    [Fact]
    public void A_contact_made_before_the_raise_is_no_delivery()
    {
        // (a) Contacts made before the title's first raise.
        var (before, beforeRaiser, beforeLog, beforeClock) = Timed();
        beforeRaiser.SenderContacts = 5;
        beforeRaiser.Calls.Enqueue(PartialConsult);
        beforeRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, before.Announce(Title));
        beforeClock.Advance(Speech.RetryPeriod);
        before.TryAgain();
        Assert.Equal([Title, Title], beforeRaiser.Raised);
        Assert.Equal([NotDeliveredLine(Title, 1, PartialConsult)], LinesOf(beforeLog, SpeechActivities.GitSetup));
        Assert.True(before.IsWaitingForClient);

        // (b) A status raised first and delivered (its own two contacts), then the title partially.
        var (earlier, earlierRaiser, earlierLog, earlierClock) = Timed();
        earlierRaiser.Calls.Enqueue(Consulting);
        earlierRaiser.Calls.Enqueue(PartialConsult);
        earlierRaiser.Calls.Enqueue(PartialConsult);
        earlierRaiser.Delivers.Enqueue(true);
        Assert.Equal(SpeechOutcome.Raised, earlier.Announce(Fetched));
        Assert.Equal(SpeechOutcome.Held, earlier.Announce(Title));
        earlierClock.Advance(Speech.RetryPeriod);
        earlier.TryAgain();
        Assert.Equal([Fetched, Title, Title], earlierRaiser.Raised);
        Assert.Equal([NotDeliveredLine(Title, 1, PartialConsult)], LinesOf(earlierLog, SpeechActivities.GitSetup));
        Assert.Equal(earlierRaiser.ContactsPerDelivery, earlierRaiser.SenderContacts);

        // (c) Contacts made during a wait, after its begin and before the partial consult's raise (the
        // facts' reader's F1): the count is the one read just before that raise, not at the wait's
        // begin. A status raised first turns the guard off, so that those contacts trip nothing.
        var (during, duringRaiser, duringLog, duringClock) = Timed();
        Assert.Equal(SpeechOutcome.Raised, during.Announce(Fetched));
        duringRaiser.Calls.Enqueue(string.Empty);
        duringRaiser.Calls.Enqueue(PartialConsult);
        duringRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, during.Announce(Title));
        duringRaiser.SenderContacts = 2;
        duringClock.Advance(Speech.RetryPeriod);
        during.TryAgain();
        duringClock.Advance(Speech.RetryPeriod);
        during.TryAgain();
        Assert.Equal([Fetched, Title, Title, Title], duringRaiser.Raised);
        Assert.Equal(
            [KeptLine(Title, string.Empty), NotDeliveredLine(Title, 2, PartialConsult)],
            LinesOf(duringLog, SpeechActivities.GitSetup));
        Assert.Empty(Warnings(duringLog));
        Assert.True(during.IsWaitingForClient);
    }

    /// <summary>
    /// Fact 4 (15.10.5; 15.10.2, 2.1 and 2.3): a raise with a delivery's calls (a full consult) ends a
    /// start text at once, as built, and is never looked at: no contact ever follows, and a second of
    /// tries and a front raise nothing more.
    /// </summary>
    [Fact]
    public void A_full_consult_ends_a_start_text_at_its_raise_whatever_follows()
    {
        var (backend, raiser, log, clock) = Timed();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Body));
        Assert.Equal([ConsultedLine(Title), ConsultedLine(Body)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);

        TryEveryPeriodUntil(backend, clock, TimeSpan.FromSeconds(1));
        backend.CameToFront();
        Assert.Equal([Title, Body], raiser.Raised);
        Assert.Equal(2, LinesOf(log, SpeechActivities.GitSetup).Count);
    }

    /// <summary>
    /// Fact 5 (15.10.5; 15.10.2, 2.1; ruling 125's 10.2 (a)): a delivery's calls are three calls or
    /// more after the first <c>GetHostRawElementProvider</c>, "+{more}" counted as that many; fewer is
    /// a partial consult, which awaits its look. Each in a backend of its own.
    /// </summary>
    [Fact]
    public void A_delivery_needs_three_calls_after_the_first_GetHostRawElementProvider()
    {
        Assert.Equal(3, RuledSpeechBackend.DeliveryCalls);
        string[] partial = ["H", "OOH", PartialConsult, "OOHOO", "OOOOOOOOOOOOOOOH+2"];
        string[] full = [Consulting, "OHOOHO", "OOHOOOO", "OOOOOOOOOOOOOOOH+3"];

        foreach (var calls in partial)
        {
            var (backend, raiser, log, _) = Timed();
            raiser.Calls.Enqueue(calls);
            Assert.Equal((calls, SpeechOutcome.Held), (calls, backend.Announce(Title)));
            Assert.Equal((calls, true), (calls, backend.IsWaitingForClient));
            Assert.Empty(LinesOf(log, SpeechActivities.GitSetup));
        }

        foreach (var calls in full)
        {
            var (backend, raiser, log, _) = Timed();
            raiser.Calls.Enqueue(calls);
            Assert.Equal((calls, SpeechOutcome.Raised), (calls, backend.Announce(Title)));
            Assert.Equal((calls, false), (calls, backend.IsWaitingForClient));
            Assert.Equal([ConsultedLine(Title, calls)], LinesOf(log, SpeechActivities.GitSetup));
        }
    }

    /// <summary>
    /// Fact 6 (15.10.5; 15.10.2, 2.4; ruling 125's 10.7): a try's look concludes "not delivered" only
    /// <see cref="RuledSpeechBackend.DeliveryWait"/> or more after the raise; before, it concludes
    /// nothing and raises nothing. <c>CameToFront</c> never concludes it, at any age: its job may have
    /// been posted before the raise.
    /// </summary>
    [Fact]
    public void No_look_concludes_no_delivery_within_the_delivery_wait_and_CameToFront_never_does()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(100), RuledSpeechBackend.DeliveryWait);

        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.True(backend.IsWaitingForClient);
        var lines = log.Entries.Count;

        // Within the delivery wait: the try's look concludes nothing.
        clock.Advance(RuledSpeechBackend.DeliveryWait / 2);
        backend.TryAgain();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.Equal(lines, log.Entries.Count);

        // Long past it: the front's look concludes nothing either.
        clock.Advance(RuledSpeechBackend.DeliveryWait * 5);
        backend.CameToFront();
        Assert.Equal([Title, Title], raiser.Raised);
        Assert.Equal(lines + 1, log.Entries.Count);
        Assert.Equal(FrontLine(0), log.Entries.Last().Message);
        Assert.True(backend.IsWaitingForClient);

        // The next try does: the raise's number and letters, and the title raised again.
        backend.TryAgain();
        Assert.Equal([Title, Title, Title], raiser.Raised);
        Assert.Equal(
            [KeptLine(Title, string.Empty), NotDeliveredLine(Title, 2, PartialConsult), ConsultedAtTryLine(Title, 3, (int)clock.Elapsed.TotalMilliseconds)],
            LinesOf(log, SpeechActivities.GitSetup));

        // At the edge: a millisecond short of the delivery wait nothing; at it, "not delivered". The wait
        // counts from the raise's end: a raise that takes half the delivery wait does not shorten it (the
        // facts' reader's F5), and the wait begun at the look is dated at that end.
        var (edge, edgeRaiser, edgeLog, edgeClock) = Timed();
        edgeRaiser.Calls.Enqueue(PartialConsult);
        edgeRaiser.DuringNextRaise = () => edgeClock.Advance(RuledSpeechBackend.DeliveryWait / 2);
        Assert.Equal(SpeechOutcome.Held, edge.Announce(Title));
        edgeClock.Advance(RuledSpeechBackend.DeliveryWait - TimeSpan.FromMilliseconds(1));
        edge.TryAgain();
        Assert.Equal([Title], edgeRaiser.Raised);
        Assert.Empty(LinesOf(edgeLog, SpeechActivities.GitSetup));
        edgeClock.Advance(TimeSpan.FromMilliseconds(1));
        edge.TryAgain();
        Assert.Equal([Title, Title], edgeRaiser.Raised);
        Assert.Equal(
            [NotDeliveredLine(Title, 1, PartialConsult), ConsultedAtTryLine(Title, 2, (int)RuledSpeechBackend.DeliveryWait.TotalMilliseconds)],
            LinesOf(edgeLog, SpeechActivities.GitSetup));
    }

    /// <summary>
    /// Fact 7 (15.10.5; 15.10.2, 2.8): at a release a title whose raise is a partial consult awaits,
    /// and the body held behind it is not raised; a front with no contact raises nothing; a front after
    /// the contact ends the title with its line and raises the body.
    /// </summary>
    [Fact]
    public void CameToFront_ends_a_delivered_awaiting_text_and_raises_what_waited_behind_it()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        raiser.InFront = true;
        raiser.Calls.Enqueue(PartialConsult);

        backend.CameToFront();
        Assert.Equal([Title], raiser.Raised);
        Assert.Equal([FrontLine(1)], FrontLines(log));
        Assert.True(backend.IsWaitingForClient);

        backend.CameToFront();
        Assert.Equal([Title], raiser.Raised);
        Assert.Equal([FrontLine(1), FrontLine(0)], FrontLines(log));

        raiser.SenderContacts = 1;
        backend.CameToFront();
        Assert.Equal([Title, Body], raiser.Raised);
        Assert.Equal([FrontLine(1), FrontLine(0), FrontLine(1)], FrontLines(log));
        Assert.Equal(
            [HeldLine(Title), HeldLine(Body), ConsultedLine(Title, PartialConsult), ConsultedLine(Body)],
            LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Fact 8 (15.10.5; 15.10.2, 2.5; ruling 126's 10.3, the bound twenty): the backend counts, for its
    /// life, the looks that found no delivery; one fewer than
    /// <see cref="RuledSpeechBackend.UndeliveredConsultLimit"/> writes no Warning; the look that meets
    /// it writes the Warning, ends the text with its last raise's consulted line, and from then on a
    /// partial consult ends a start text at its raise. Showings in one backend add up. Every sequence
    /// is laid out from the constant.
    /// </summary>
    [Fact]
    public void The_bound_is_met_at_the_twentieth_undelivered_look_in_the_backends_life()
    {
        const int Limit = RuledSpeechBackend.UndeliveredConsultLimit;
        Assert.Equal(20, Limit);

        // (a) One undelivered look fewer than the bound, then a full consult: no Warning.
        var (below, belowRaiser, belowLog, belowClock) = Timed();
        for (var raise = 1; raise < Limit; raise++)
        {
            belowRaiser.Calls.Enqueue(PartialConsult);
        }

        Assert.Equal(SpeechOutcome.Held, below.Announce(Title));
        for (var look = 1; look < Limit; look++)
        {
            belowClock.Advance(Speech.RetryPeriod);
            below.TryAgain();
        }

        Assert.Equal(
            Enumerable.Range(1, Limit - 1).Select(tries => NotDeliveredLine(Title, tries, PartialConsult))
                .Append(ConsultedAtTryLine(Title, Limit, (Limit - 1) * Period)),
            LinesOf(belowLog, SpeechActivities.GitSetup));
        Assert.Empty(Warnings(belowLog));
        Assert.Equal(Limit, belowRaiser.Raised.Count);
        Assert.False(below.IsWaitingForClient);

        // (b) Partial consults to the bound: the Warning at its look, the title ended with its last
        // raise's line, the body behind it raised and ended at its partial consult; a later showing's
        // partial consult ends its title at its raise.
        var (met, metRaiser, metLog, metClock) = Timed();
        for (var raise = 0; raise < Limit + 2; raise++)
        {
            metRaiser.Calls.Enqueue(PartialConsult);
        }

        Assert.Equal(SpeechOutcome.Held, met.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, met.Announce(Body));
        for (var look = 1; look < Limit; look++)
        {
            metClock.Advance(Speech.RetryPeriod);
            met.TryAgain();
        }

        Assert.Empty(Warnings(metLog));
        Assert.Equal(Enumerable.Repeat(Title, Limit), metRaiser.Raised);
        metClock.Advance(Speech.RetryPeriod);
        met.TryAgain();
        Assert.Equal(
            Enumerable.Range(1, Limit - 1).Select(tries => NotDeliveredLine(Title, tries, PartialConsult))
                .Append(BoundLine)
                .Append(ConsultedAtTryLine(Title, Limit, (Limit - 1) * Period, PartialConsult))
                .Append(ConsultedAtTryLine(Body, 1, Limit * Period, PartialConsult)),
            metLog.Entries
                .Where(entry => entry.Level == LogLevel.Warning || entry.Message.StartsWith($"speech: {SpeechActivities.GitSetup}: ", StringComparison.Ordinal))
                .Select(entry => entry.Message));
        Assert.Equal(BoundLine, Assert.Single(Warnings(metLog)).Message);
        Assert.Equal(Enumerable.Repeat(Title, Limit).Append(Body), metRaiser.Raised);
        Assert.False(met.IsWaitingForClient);

        Assert.Equal(SpeechOutcome.Raised, met.Announce(Title));
        Assert.Equal(ConsultedLine(Title, PartialConsult), LinesOf(metLog, SpeechActivities.GitSetup)[^1]);
        Assert.False(met.IsWaitingForClient);
        Assert.Single(Warnings(metLog));

        // (c) Showings in one backend, each with two undelivered looks and then its delivery seen: the
        // looks add up over the backend's life, and the Warning comes at the bound's look.
        var (life, lifeRaiser, lifeLog, lifeClock) = Timed();
        var looks = 0;
        var lookInShowing = 0;
        for (var showing = 1; showing <= Limit && looks < Limit; showing++)
        {
            for (var raise = 0; raise < 3; raise++)
            {
                lifeRaiser.Calls.Enqueue(PartialConsult);
            }

            lifeRaiser.Delivers.Enqueue(false);
            lifeRaiser.Delivers.Enqueue(false);
            lifeRaiser.Delivers.Enqueue(true);
            Assert.Equal(SpeechOutcome.Held, life.Announce(Title));
            for (lookInShowing = 1; lookInShowing <= 2 && looks < Limit; lookInShowing++)
            {
                lifeClock.Advance(Speech.RetryPeriod);
                life.TryAgain();
                looks++;
                Assert.Equal((looks, looks == Limit ? 1 : 0), (looks, Warnings(lifeLog).Count));
                if (looks == Limit)
                {
                    break;
                }
            }

            if (looks < Limit)
            {
                lifeClock.Advance(Speech.RetryPeriod);
                life.TryAgain();
                Assert.Equal(ConsultedAtTryLine(Title, 3, 2 * Period, PartialConsult), LinesOf(lifeLog, SpeechActivities.GitSetup)[^1]);
                Assert.False(life.IsWaitingForClient);
            }
        }

        Assert.Equal(Limit, looks);
        Assert.Equal(BoundLine, Assert.Single(Warnings(lifeLog)).Message);
        Assert.Equal(
            lookInShowing == 1 ? ConsultedLine(Title, PartialConsult) : ConsultedAtTryLine(Title, 2, Period, PartialConsult),
            LinesOf(lifeLog, SpeechActivities.GitSetup)[^1]);
        Assert.False(life.IsWaitingForClient);

        // (d) Only a try's look that concludes "not delivered" counts (2.4, 2.5; the facts' reader's F2):
        // before each counted look a try's look within the delivery wait and a front's look, which find
        // no contact either, add nothing; at one counted look fewer than the bound, no Warning, and a
        // contact then ends the title with its last raise's line.
        var (counted, countedRaiser, countedLog, countedClock) = Timed();
        for (var raise = 0; raise < Limit; raise++)
        {
            countedRaiser.Calls.Enqueue(PartialConsult);
        }

        Assert.Equal(SpeechOutcome.Held, counted.Announce(Title));
        for (var look = 1; look < Limit; look++)
        {
            countedClock.Advance(RuledSpeechBackend.DeliveryWait / 2);
            counted.TryAgain();
            counted.CameToFront();
            countedClock.Advance(Speech.RetryPeriod - (RuledSpeechBackend.DeliveryWait / 2));
            counted.TryAgain();
        }

        Assert.Empty(Warnings(countedLog));
        Assert.Equal(
            Enumerable.Range(1, Limit - 1).Select(tries => NotDeliveredLine(Title, tries, PartialConsult)),
            LinesOf(countedLog, SpeechActivities.GitSetup));
        Assert.Equal(Enumerable.Repeat(FrontLine(0), Limit - 1), FrontLines(countedLog));
        countedRaiser.SenderContacts = 1;
        countedClock.Advance(Speech.RetryPeriod);
        counted.TryAgain();
        Assert.Empty(Warnings(countedLog));
        Assert.Equal(ConsultedAtTryLine(Title, Limit, (Limit - 1) * Period, PartialConsult), LinesOf(countedLog, SpeechActivities.GitSetup)[^1]);
        Assert.Equal(Enumerable.Repeat(Title, Limit), countedRaiser.Raised);
        Assert.False(counted.IsWaitingForClient);
    }

    /// <summary>
    /// Fact 9 (15.10.5; 15.10.2, 2.6): <see cref="ISpeechBackend.IsWaitingForClient"/> holds while a
    /// text awaits its look and the last read found the window in front, also with no wait under way:
    /// true after a partial consult in an <c>Announce</c>; false after a read not in front; true after a
    /// front in front with the text still awaiting; false once it ends.
    /// </summary>
    [Fact]
    public void IsWaitingForClient_holds_while_a_text_awaits_its_look_in_front()
    {
        var (backend, raiser, _, clock) = Timed();
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.True(backend.IsWaitingForClient);

        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.NotInFront, backend.Announce(Fetching));
        Assert.False(backend.IsWaitingForClient);

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Title], raiser.Raised);
        Assert.True(backend.IsWaitingForClient);

        raiser.SenderContacts = 1;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title], raiser.Raised);
        Assert.False(backend.IsWaitingForClient);
    }

    /// <summary>
    /// Fact 10 (15.10.5; 15.10.2, 2.4 and 2.8): an awaiting text goes back to the hold as a kept one
    /// does, with the "held" line once per stay; at the front's return its look sees a contact made
    /// behind another window and ends it, not raised again. A look made in front with no contact ends
    /// the stay: the front lost again writes a second "held" line.
    /// </summary>
    [Fact]
    public void An_awaiting_text_back_in_the_hold_is_looked_at_when_the_front_returns()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        raiser.InFront = false;
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([HeldLine(Title)], LinesOf(log, SpeechActivities.GitSetup));

        raiser.SenderContacts = 1;
        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Title], raiser.Raised);
        Assert.Equal([HeldLine(Title), ConsultedLine(Title, PartialConsult)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal([FrontLine(0)], FrontLines(log));
        Assert.False(backend.IsWaitingForClient);

        var (again, againRaiser, againLog, againClock) = Timed();
        againRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, again.Announce(Title));
        againRaiser.InFront = false;
        againClock.Advance(Speech.RetryPeriod);
        again.TryAgain();
        againRaiser.InFront = true;
        again.CameToFront();
        Assert.Equal([Title], againRaiser.Raised);
        Assert.True(again.IsWaitingForClient);
        againRaiser.InFront = false;
        againClock.Advance(Speech.RetryPeriod);
        again.TryAgain();
        Assert.Equal([HeldLine(Title), HeldLine(Title)], LinesOf(againLog, SpeechActivities.GitSetup));
        Assert.Equal([Title], againRaiser.Raised);
    }

    /// <summary>
    /// Fact 11 (15.10.5; 15.10.2, 2.8; the reviewer's F4): a withdrawal of its activity removes an
    /// awaiting text with its raises counted and what waits behind it; a newer request of its activity
    /// not of processing All removes it with no line (rule 4); a withdrawal of another activity while it
    /// awaits removes that activity's text, reads nothing and raises nothing past it.
    /// </summary>
    [Fact]
    public void Withdrawals_and_a_newer_request_remove_an_awaiting_text_and_a_withdrawal_does_not_walk_past_it()
    {
        var (backend, raiser, log, _) = Timed();
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        backend.Withdraw([SpeechActivities.GitSetup]);
        Assert.Equal([WithdrawnLine(Title, 1), WithdrawnLine(Body, 0)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.False(backend.IsWaitingForClient);
        Assert.Equal([Title], raiser.Raised);

        var (replaced, replacedRaiser, replacedLog, _) = Timed();
        replacedRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, replaced.Announce(Title));
        Assert.Equal(SpeechOutcome.Raised, replaced.Announce(TooOld));
        Assert.Equal([Title, TooOld], replacedRaiser.Raised);
        Assert.Equal([ConsultedLine(TooOld)], LinesOf(replacedLog, SpeechActivities.GitSetup));
        Assert.False(replaced.IsWaitingForClient);

        var (other, otherRaiser, otherLog, _) = Timed();
        otherRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, other.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, other.Announce(Checking));
        var reads = otherRaiser.Reads;
        other.Withdraw([SpeechActivities.GitSetupError]);
        Assert.Equal(reads, otherRaiser.Reads);
        Assert.Equal([Title], otherRaiser.Raised);
        Assert.Equal([WithdrawnLine(Checking, 0)], LinesOf(otherLog, SpeechActivities.GitSetupError));
        Assert.True(other.IsWaitingForClient);
    }

    /// <summary>
    /// Fact 12 (15.10.5; 15.10.2, 2.8): a request of another activity asked while a start text awaits
    /// waits behind it, <see cref="SpeechOutcome.Held"/>, and is raised once by the walk that ends the
    /// text.
    /// </summary>
    [Fact]
    public void A_request_of_another_activity_waits_behind_an_awaiting_text_and_is_raised_once_after_it()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(PartialConsult);
        raiser.Delivers.Enqueue(true);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal([Title], raiser.Raised);

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal([Title, Fetched], raiser.Raised);
        Assert.Equal([ConsultedLine(Fetched)], LinesOf(log, SpeechActivities.OperationStatus));

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal([Title, Fetched], raiser.Raised);
    }

    /// <summary>
    /// Fact 13 (15.10.5; 15.10.2, 2.9's reads): <see cref="ISpeechRaiser.SenderContacts"/> is read once
    /// before each start text's raise, also with the guard off, and once per look; never for a request
    /// without the mark, never in the bound's mode, and not at the last try's end of an awaiting text.
    /// </summary>
    [Fact]
    public void Contacts_are_read_before_each_start_texts_raise_and_at_each_look()
    {
        var (backend, raiser, _, clock) = Timed();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal(0, raiser.SenderContactsReads);

        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(1, raiser.SenderContactsReads);

        // The try: the look, then the count before the raise again.
        raiser.Calls.Enqueue(PartialConsult);
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal(3, raiser.SenderContactsReads);

        // The next try's look, and the count before a full consult, which ends the title.
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        Assert.Equal(5, raiser.SenderContactsReads);
        Assert.False(backend.IsWaitingForClient);

        // A full consult in a backend whose guard is off: one read for its raise.
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Title));
        Assert.Equal(6, raiser.SenderContactsReads);

        // The bound's mode: no read before a start text's raise.
        var (bound, boundRaiser, boundLog, boundClock) = Timed();
        for (var raise = 0; raise < RuledSpeechBackend.UndeliveredConsultLimit; raise++)
        {
            boundRaiser.Calls.Enqueue(PartialConsult);
        }

        Assert.Equal(SpeechOutcome.Held, bound.Announce(Title));
        for (var look = 0; look < RuledSpeechBackend.UndeliveredConsultLimit; look++)
        {
            boundClock.Advance(Speech.RetryPeriod);
            bound.TryAgain();
        }

        Assert.Equal(BoundLine, Assert.Single(Warnings(boundLog)).Message);
        var boundReads = boundRaiser.SenderContactsReads;
        boundRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Raised, bound.Announce(Title));
        boundRaiser.Calls.Enqueue(string.Empty);
        Assert.Equal(SpeechOutcome.Held, bound.Announce(Body));
        boundClock.Advance(Speech.RetryPeriod);
        bound.TryAgain();
        Assert.Equal([Title, Body, Body], boundRaiser.Raised.TakeLast(3));
        Assert.False(bound.IsWaitingForClient);
        Assert.Equal(boundReads, boundRaiser.SenderContactsReads);

        // The last try with an awaiting text: no read.
        var (cap, capRaiser, _, capClock) = Timed();
        var beforeLast = TimeSpan.FromMilliseconds(9_900);
        NotConsulted(capRaiser, (int)(beforeLast / Speech.RetryPeriod));
        capRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, cap.Announce(Title));
        TryEveryPeriodUntil(cap, capClock, beforeLast);
        Assert.True(cap.IsWaitingForClient);
        var capReads = capRaiser.SenderContactsReads;
        TryEveryPeriodUntil(cap, capClock, RuledSpeechBackend.ClientWaitLimit);
        Assert.False(cap.IsWaitingForClient);
        Assert.Equal(capReads, capRaiser.SenderContactsReads);
    }

    /// <summary>
    /// Fact 14 (15.10.5; 15.10.2, 2.4): a look whose read of <see cref="ISpeechRaiser.SenderContacts"/>
    /// throws latches the backend, <see cref="SpeechOutcome.Failed"/>, with its Warning; nothing more is
    /// raised, and the raiser is asked nothing more.
    /// </summary>
    [Fact]
    public void A_look_whose_SenderContacts_read_throws_latches_the_backend()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        var unreadable = new InvalidOperationException("The raiser could not count.");
        raiser.ThrowOnSenderContacts = unreadable;

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();

        Assert.True(backend.IsBroken);
        Assert.Equal([Title], raiser.Raised);
        var warning = Assert.Single(Warnings(log));
        Assert.Equal($"speech: the raiser's SenderContacts failed (InvalidOperationException){LiveRegionsSpeak}", warning.Message);
        Assert.Same(unreadable, warning.Exception);
        Assert.False(backend.IsWaitingForClient);
        AssertAsksNothingMore(backend, raiser, SpeechOutcome.Failed);
    }

    /// <summary>
    /// Fact 15 (15.10.5; 15.10.2, 2.6; ruling 125's 10.6 (a)): at the cap an awaiting text ends with its
    /// consulted line, that raise's try and time, with no read and no "dropped" line; a text whose
    /// history holds a partial consult and whose last raise was not consulted is dropped, as built.
    /// </summary>
    [Fact]
    public void At_the_cap_an_awaiting_text_ends_with_its_consulted_line_and_a_kept_one_is_dropped()
    {
        var (backend, raiser, log, clock) = Timed();
        var beforeLast = TimeSpan.FromMilliseconds(9_900);
        var raisesBefore = (int)(beforeLast / Speech.RetryPeriod);
        NotConsulted(raiser, raisesBefore);
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        TryEveryPeriodUntil(backend, clock, beforeLast);
        Assert.Equal(raisesBefore + 1, raiser.Raised.Count);
        Assert.True(backend.IsWaitingForClient);
        var reads = raiser.SenderContactsReads;

        TryEveryPeriodUntil(backend, clock, RuledSpeechBackend.ClientWaitLimit);
        Assert.Equal(raisesBefore + 1, raiser.Raised.Count);
        Assert.Equal(reads, raiser.SenderContactsReads);
        Assert.False(backend.IsWaitingForClient);
        var lines = LinesOf(log, SpeechActivities.GitSetup);
        Assert.Equal(ConsultedAtTryLine(Title, raisesBefore + 1, (int)beforeLast.TotalMilliseconds, PartialConsult), lines[^1]);
        Assert.DoesNotContain(lines, line => line.Contains("dropped", StringComparison.Ordinal) || line.Contains("not delivered", StringComparison.Ordinal));
        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();
        backend.CameToFront();
        Assert.Equal(raisesBefore + 1, raiser.Raised.Count);

        // A partial consult not delivered, then raises not consulted to the cap: dropped, as built.
        var (kept, keptRaiser, keptLog, keptClock) = Timed();
        keptRaiser.Calls.Enqueue(PartialConsult);
        NotConsulted(keptRaiser, 200);
        Assert.Equal(SpeechOutcome.Held, kept.Announce(Title));
        var tries = 0;
        do
        {
            keptClock.Advance(Speech.RetryPeriod);
            kept.TryAgain();
            tries++;
        }
        while (kept.IsWaitingForClient && tries < 200);

        Assert.False(kept.IsWaitingForClient);
        var keptLines = LinesOf(keptLog, SpeechActivities.GitSetup);
        Assert.Equal(NotDeliveredLine(Title, 1, PartialConsult), keptLines[0]);
        Assert.DoesNotContain(keptLines, line => line.Contains("not consulted at try 1", StringComparison.Ordinal));
        var dropped = Assert.Single(keptLines, line => line.Contains(": dropped, ", StringComparison.Ordinal));
        Assert.Equal(dropped, keptLines[^1]);
        Assert.StartsWith($"speech: {SpeechActivities.GitSetup}: dropped, {Title.Text.Length} characters: no raise consulted in ", dropped, StringComparison.Ordinal);
        Assert.EndsWith($" ms in front, {keptRaiser.Raised.Count} tries.", dropped, StringComparison.Ordinal);

        // The builder's two readings of points 15.10.2 leaves open (reported to the lead). (c) A partial
        // consult made by the last try's own raise ends its text at that raise, as built, since no look
        // follows it: its consulted line, the body behind it raised in the same walk, nothing dropped.
        var (last, lastRaiser, lastLog, lastClock) = Timed();
        NotConsulted(lastRaiser, 1 + raisesBefore);
        lastRaiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, last.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, last.Announce(Body));
        TryEveryPeriodUntil(last, lastClock, beforeLast);
        Assert.True(last.IsWaitingForClient);
        TryEveryPeriodUntil(last, lastClock, RuledSpeechBackend.ClientWaitLimit);
        Assert.False(last.IsWaitingForClient);
        var lastTitleRaises = lastRaiser.Raised.Count(request => request == Title);
        Assert.Equal(2 + raisesBefore, lastTitleRaises);
        Assert.Equal(
            [ConsultedAtTryLine(Title, lastTitleRaises, (int)RuledSpeechBackend.ClientWaitLimit.TotalMilliseconds, PartialConsult),
                ConsultedAtTryLine(Body, 1, (int)RuledSpeechBackend.ClientWaitLimit.TotalMilliseconds)],
            LinesOf(lastLog, SpeechActivities.GitSetup).Skip(1));

        // (d) A wait begun at a look counts time in front from the look, as every read does: twenty
        // seconds behind another window before the look add nothing to its budget, though its lines
        // count their milliseconds from the end of the undelivered raise.
        var (behind, behindRaiser, behindLog, behindClock) = Timed();
        behindRaiser.Calls.Enqueue(PartialConsult);
        NotConsulted(behindRaiser, 200);
        Assert.Equal(SpeechOutcome.Held, behind.Announce(Title));
        behindRaiser.InFront = false;
        behindClock.Advance(Speech.RetryPeriod);
        behind.TryAgain();
        behindClock.Advance(TimeSpan.FromSeconds(20));
        behindRaiser.InFront = true;
        behind.CameToFront();
        behind.TryAgain();
        Assert.Equal([HeldLine(Title), NotDeliveredLine(Title, 1, PartialConsult)], LinesOf(behindLog, SpeechActivities.GitSetup));
        var lookedAt = behindClock.Elapsed;
        TryEveryPeriodUntil(behind, behindClock, lookedAt + RuledSpeechBackend.ClientWaitLimit - Speech.RetryPeriod);
        Assert.True(behind.IsWaitingForClient);
        Assert.DoesNotContain(LinesOf(behindLog, SpeechActivities.GitSetup), line => line.Contains(": dropped, ", StringComparison.Ordinal));
        TryEveryPeriodUntil(behind, behindClock, lookedAt + RuledSpeechBackend.ClientWaitLimit + Speech.RetryPeriod);
        Assert.False(behind.IsWaitingForClient);
        Assert.Contains(LinesOf(behindLog, SpeechActivities.GitSetup), line => line.Contains(": dropped, ", StringComparison.Ordinal));
    }

    /// <summary>
    /// Fact 16 (15.10.5; 15.10.2, 2.3): a <c>Dispose</c> made during a partial consult's raise writes
    /// that raise's consulted line, as built (a disposed backend never looks): nothing more is raised and
    /// nothing is read after the raise.
    /// </summary>
    [Fact]
    public void A_Dispose_during_a_partial_consults_raise_writes_its_consulted_line_and_nothing_more()
    {
        var (backend, raiser, log, clock) = Timed();
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue(PartialConsult);
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        (int, int)? readsAtDispose = null;
        raiser.DuringNextRaise = () =>
        {
            backend.Dispose();
            readsAtDispose = raiser.Reads;
        };

        clock.Advance(Speech.RetryPeriod);
        backend.TryAgain();

        Assert.Equal([Title, Title], raiser.Raised);
        Assert.Equal(
            [KeptLine(Title, string.Empty), ConsultedAtTryLine(Title, 2, Period, PartialConsult)],
            LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal(readsAtDispose, raiser.Reads);
        Assert.Equal((1, 0), (raiser.Disposes, raiser.DisposesDuringRaise));
        Assert.False(backend.IsWaitingForClient);
        Assert.Empty(Warnings(log));
    }

    private static (RuledSpeechBackend Backend, FakeSpeechRaiser Raiser, RecordingLog Log) Make(RecordingLog? log = null)
    {
        log ??= new RecordingLog();
        var raiser = new FakeSpeechRaiser();
        return (new RuledSpeechBackend(raiser, log), raiser, log);
    }

    /// <summary>A backend whose wait's budget is timed by a <see cref="ManualTimeProvider"/> of the test's.</summary>
    private static (RuledSpeechBackend Backend, FakeSpeechRaiser Raiser, RecordingLog Log, ManualTimeProvider Clock) Timed(RecordingLog? log = null)
    {
        log ??= new RecordingLog();
        var raiser = new FakeSpeechRaiser();
        var clock = new ManualTimeProvider();
        return (new RuledSpeechBackend(raiser, log, clock), raiser, log, clock);
    }

    /// <summary>The next <paramref name="raises"/> raises are not consulted: no call at all, as the spike's raises that were not heard (15.8.1).</summary>
    private static void NotConsulted(FakeSpeechRaiser raiser, int raises)
    {
        for (var raise = 0; raise < raises; raise++)
        {
            raiser.Calls.Enqueue(string.Empty);
        }
    }

    /// <summary>
    /// Tries as <c>Speech</c> makes them, one per <see cref="Speech.RetryPeriod"/>, the window in front,
    /// until the clock reaches <paramref name="until"/> (the last step shorter when the period does not
    /// divide it); answers how many tries were made.
    /// </summary>
    private static int TryEveryPeriodUntil(RuledSpeechBackend backend, ManualTimeProvider clock, TimeSpan until)
    {
        var tries = 0;
        while (clock.Elapsed < until)
        {
            var left = until - clock.Elapsed;
            clock.Advance(left < Speech.RetryPeriod ? left : Speech.RetryPeriod);
            backend.TryAgain();
            tries++;
        }

        return tries;
    }

    /// <summary><see cref="Speech.RetryPeriod"/> in whole milliseconds, for the lines' times.</summary>
    private static int Period => (int)Speech.RetryPeriod.TotalMilliseconds;

    /// <summary>The "the window is in front" lines, in order.</summary>
    private static List<string> FrontLines(RecordingLog log) =>
        log.Entries.Select(entry => entry.Message).Where(message => message.StartsWith("speech: the window is in front; ", StringComparison.Ordinal)).ToList();

    /// <summary>15.3.4's line at a front with a list in front: the raises made.</summary>
    private static string FrontLine(int raises) =>
        string.Create(CultureInfo.InvariantCulture, $"speech: the window is in front; {raises} held raised.");

    /// <summary>15.8.2's line of a text held for the front.</summary>
    private static string HeldLine(SpeechRequest request) =>
        $"speech: {request.ActivityId}: held until the window is in front, {request.Text.Length} characters.";

    /// <summary>The lines of one activity, in order.</summary>
    private static List<string> LinesOf(RecordingLog log, string activityId) =>
        log.Entries.Select(entry => entry.Message).Where(message => message.StartsWith($"speech: {activityId}: ", StringComparison.Ordinal)).ToList();

    /// <summary>The "withdrawn" lines of every activity, in the order written.</summary>
    private static List<string> WithdrawnLines(RecordingLog log) =>
        log.Entries.Select(entry => entry.Message).Where(message => message.Contains(": withdrawn, ", StringComparison.Ordinal)).ToList();

    private static string Letters(string calls) => calls.Length == 0 ? "no call" : calls;

    /// <summary>15.8.2's line of a raise that ends its text, consulted, with no wait under way.</summary>
    private static string ConsultedLine(SpeechRequest request, string calls = Consulting) =>
        $"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x00000000, consulted ({calls}).";

    /// <summary>15.8.2's line of a raise that ends its text, consulted, with a wait under way; its HRESULT S_OK unless given.</summary>
    private static string ConsultedAtTryLine(SpeechRequest request, int tries, int milliseconds, string calls = Consulting, int hr = SOk) =>
        string.Create(CultureInfo.InvariantCulture, $"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x{hr:X8}, consulted ({calls}) at try {tries}, {milliseconds} ms after the wait began.");

    /// <summary>15.8.2's line of a raise that ends its text, not consulted.</summary>
    private static string NotConsultedLine(SpeechRequest request, string calls) =>
        $"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x00000000, not consulted ({Letters(calls)}).";

    /// <summary>15.8.2's line of a start text's first raise, not consulted.</summary>
    private static string KeptLine(SpeechRequest request, string calls) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"speech: {request.ActivityId}: not consulted at try 1, {request.Text.Length} characters, {request.Processing}, hr=0x00000000 ({Letters(calls)}); said again until a raise is consulted, for at most {RuledSpeechBackend.ClientWaitLimit.TotalSeconds} s in front.");

    /// <summary>15.8.2's line of a start text dropped at the limit.</summary>
    private static string DroppedLine(SpeechRequest request, int milliseconds, int tries) =>
        string.Create(CultureInfo.InvariantCulture, $"speech: {request.ActivityId}: dropped, {request.Text.Length} characters: no raise consulted in {milliseconds} ms in front, {tries} tries.");

    /// <summary>15.8.2's line of a text withdrawn.</summary>
    private static string WithdrawnLine(SpeechRequest request, int tries) =>
        $"speech: {request.ActivityId}: withdrawn, {request.Text.Length} characters, {tries} tries.";

    /// <summary>15.10.3's line of a try's look that found no delivery after a partial consult: that raise's number, letters and HRESULT (S_OK unless given).</summary>
    private static string NotDeliveredLine(SpeechRequest request, int tries, string calls, int hr = SOk) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"speech: {request.ActivityId}: not delivered at try {tries}, {request.Text.Length} characters, {request.Processing}, hr=0x{hr:X8} ({Letters(calls)}); said again.");

    /// <summary>15.10.3's Warning at the bound, with the bound's number read from the backend.</summary>
    private static string BoundLine =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"speech: the speech window was not contacted after {RuledSpeechBackend.UndeliveredConsultLimit} consulted raises; a start text ends at its consulted raise from now on.");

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
        raiser.InFront = true;
        backend.CameToFront();
        backend.TryAgain();
        backend.Withdraw([SpeechActivities.GitSetup]);
        Assert.Equal(outcome, backend.Announce(Body));
        Assert.False(backend.IsWaitingForClient);

        Assert.Equal(raised, raiser.Raised);
        Assert.Equal(reads, raiser.Reads);
    }

    private static List<(LogLevel Level, string Message, Exception? Exception)> Warnings(RecordingLog log) =>
        log.Entries.Where(entry => entry.Level == LogLevel.Warning).ToList();

    private static void AssertLine(RecordingLog log, LogLevel level, string line) =>
        Assert.True(
            log.Entries.Any(entry => entry.Level == level && entry.Message == line),
            $"No {level} line \"{line}\" among:{Environment.NewLine}{string.Join(Environment.NewLine, log.Entries.Select(entry => $"[{entry.Level}] {entry.Message}"))}");

    /// <summary>
    /// A raiser of the test's: whether the window is in front and the sender's contacts, settable; the
    /// next HRESULTs (S_OK once none is queued), the next raises' calls (<see cref="Consulting"/> once
    /// none is queued) and whether each is delivered, adding contacts (none once none is queued); a throw on request from <see cref="Raise"/>, <see cref="IsInFront"/>,
    /// <see cref="SenderContacts"/>, <see cref="Dispose"/> or the removal of a <see cref="FrontGained"/>
    /// handler; a call back into the backend from inside the
    /// next raise; every raise recorded, with the raises made inside another and after the
    /// <see cref="Dispose"/> counted; its <see cref="FrontGained"/> raised by the test
    /// (<see cref="RaiseFrontGained"/>), its handlers counted.
    /// </summary>
    private sealed class FakeSpeechRaiser : ISpeechRaiser
    {
        private int _raising;

        private int _contacts;

        /// <summary><see cref="FrontGained"/>'s handlers.</summary>
        private Action? _frontGained;

        public event Action? FrontGained
        {
            add => _frontGained += value;
            remove
            {
                if (ThrowOnFrontGainedRemove is { } exception)
                {
                    throw exception;
                }

                _frontGained -= value;
            }
        }

        /// <summary>How many handlers <see cref="FrontGained"/> has now: the backend's one until its <c>Dispose</c>.</summary>
        public int FrontGainedHandlers => _frontGained?.GetInvocationList().Length ?? 0;

        /// <summary>Thrown by every removal of a <see cref="FrontGained"/> handler from now on, which then removes nothing.</summary>
        public Exception? ThrowOnFrontGainedRemove { get; set; }

        public bool InFront { get; set; } = true;

        /// <summary>The calls' letters of the next raises, in order; <see cref="Consulting"/> once none is left (consulted, as the spike's heard raises).</summary>
        public Queue<string> Calls { get; } = new();

        /// <summary>
        /// Whether each of the next raises is delivered, in order; false once none is left, so that no
        /// fact sees a contact it did not set (design 15.10.5). A delivered raise whose HRESULT is
        /// non-negative and whose letters hold H adds <see cref="ContactsPerDelivery"/> to the contacts.
        /// </summary>
        public Queue<bool> Delivers { get; } = new();

        /// <summary>The contacts a delivery adds: two, the speech window's two answers per heard raise (15.10.1).</summary>
        public int ContactsPerDelivery { get; set; } = 2;

        public Exception? ThrowOnSenderContacts { get; set; }

        /// <summary>How many times <see cref="SenderContacts"/> was read, a read that threw included; a set is no read.</summary>
        public int SenderContactsReads { get; private set; }

        /// <summary>The answers of the next reads of <see cref="IsInFront"/>, in order; <see cref="InFront"/> once none is left.</summary>
        public Queue<bool> InFrontAnswers { get; } = new();

        /// <summary>The HRESULTs of the next raises, in order; S_OK once none is left.</summary>
        public Queue<int> Answers { get; } = new();

        /// <summary>Thrown by every raise from now on, after it is recorded.</summary>
        public Exception? ThrowOnRaise { get; set; }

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

        /// <summary>How many times <see cref="IsInFront"/> was read, a read that threw included.</summary>
        public int InFrontReads { get; private set; }

        /// <summary>Both counts of reads, to compare before and after the calls that must ask the raiser nothing.</summary>
        public (int InFront, int SenderContacts) Reads => (InFrontReads, SenderContactsReads);

        /// <summary>The sender's contacts: a read is counted and may throw (<see cref="ThrowOnSenderContacts"/>); a test sets the value, also from inside a raise.</summary>
        public int SenderContacts
        {
            get
            {
                SenderContactsReads++;
                return ThrowOnSenderContacts is { } exception ? throw exception : _contacts;
            }

            set => _contacts = value;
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

        /// <summary>
        /// Raises <paramref name="request"/> (design 15.10.5's order): records it; takes its letters, its
        /// delivery and runs <see cref="DuringNextRaise"/>; throws if asked (then no contact is added);
        /// takes its HRESULT, as before the amendment after the nested call; adds
        /// <see cref="ContactsPerDelivery"/> to the contacts when the HRESULT is non-negative, the
        /// letters hold H and the raise delivers; answers.
        /// </summary>
        public RaiseResult Raise(SpeechRequest request)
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
            var calls = Calls.Count > 0 ? Calls.Dequeue() : Consulting;
            var delivers = Delivers.Count > 0 && Delivers.Dequeue();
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

                var hr = Answers.Count > 0 ? Answers.Dequeue() : SOk;
                if (hr >= 0 && delivers && calls is not null && calls.Contains('H', StringComparison.Ordinal))
                {
                    _contacts += ContactsPerDelivery;
                }

                // A null set by a test (null!) is answered as it was set (the builder's D5).
                return new RaiseResult(hr, calls!);
            }
            finally
            {
                _raising--;
            }
        }

        /// <summary>Raises <see cref="FrontGained"/>, as the window procedure's <c>WM_NCACTIVATE</c> would (D487).</summary>
        public void RaiseFrontGained() => _frontGained?.Invoke();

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
