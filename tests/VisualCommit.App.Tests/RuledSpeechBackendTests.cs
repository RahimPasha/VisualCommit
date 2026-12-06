using System.Globalization;
using System.Runtime.InteropServices;
using VisualCommit.App.Accessibility;
using VisualCommit.Core.Logging;
using VisualCommit.Testing;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The Windows backend's rules (D474 (2), D475, D487, D490; docs/phase-8a-design.md 15.1.4, 15.1.8,
/// 15.3.4, 15.8.2 as 15.13.2 leaves it; the facts of 15.3.6, numbered as there), held on any system
/// with no window over a fake raiser: nothing raised while the window is not in front; the first-run
/// screen's requests held for the front, the newest eight; a raise under way queues what comes during
/// it; each request raised once, whether or not UI Automation consulted the raise, its line saying
/// which with the calls' letters; a withdrawal removes its activities' held and queued requests and
/// walks what is left; the raiser's front signal passed on; a refused or failed raise, or a raiser's
/// answer that throws, latches the backend, which says so (<see cref="ISpeechBackend.IsBroken"/>) and
/// writes one Warning; nothing it does throws (15.1.9's "As built", (8): <see cref="Speech"/> catches
/// nothing a backend throws); no announced word reaches the log.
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

    private static readonly SpeechRequest Fetching = new("Fetching from origin…", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Fetched = new("Fetched from origin", SpeechActivities.OperationStatus, SpeechProcessing.MostRecent);

    private static readonly SpeechRequest Pull = new("Pull, Ctrl+Shift+L", SpeechActivities.Palette, SpeechProcessing.ImportantMostRecent);

    /// <summary>G1's title and body (15.1.4, 15.13.2): All each, held for the front.</summary>
    private static readonly SpeechRequest Title = new("VisualCommit needs Git", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    private static readonly SpeechRequest Body = new("Git was not found on this computer.", SpeechActivities.GitSetup, SpeechProcessing.All, WaitsForFront: true);

    /// <summary>G2: a later title of the same screen, MostRecent, held for the front.</summary>
    private static readonly SpeechRequest TooOld = new("Git 2.29.0 is too old", SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>G3: the error line, an activity of its own, MostRecent, held for the front.</summary>
    private static readonly SpeechRequest Checking = new("Checking…", SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true);

    /// <summary>A text of an activity of the test's own (the lead's ruling A), neither the first-run screen's nor its error line's: All, held for the front.</summary>
    private static readonly SpeechRequest OtherHeld = new("Another held text", "VisualCommit.TestHeld", SpeechProcessing.All, WaitsForFront: true);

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
    /// Fact 9 (15.3.6; 15.1.8, 15.8.2's log as 15.13.2 leaves it): no announced word reaches the log,
    /// through every outcome, a raise not consulted and a held text withdrawn among them; the lines are
    /// 15.1.8's and 15.8.2's, with the activity, the length, the processing, the HRESULT and the calls'
    /// letters.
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

        // A raise not consulted, said once with its line; a text held behind another window and
        // withdrawn at the screen's hide; each in a backend of its own on the same log.
        var unconsulted = new SpeechRequest($"{Marker} is too old", SpeechActivities.GitSetup, SpeechProcessing.MostRecent, WaitsForFront: true);
        var (notConsulting, notConsultingRaiser, _) = Make(log);
        notConsultingRaiser.Calls.Enqueue("OO");
        Assert.Equal(SpeechOutcome.Raised, notConsulting.Announce(unconsulted));

        var withdrawn = new SpeechRequest($"Choose {Marker}: it did not run.", SpeechActivities.GitSetupError, SpeechProcessing.MostRecent, WaitsForFront: true);
        var (withdrawing, withdrawingRaiser, _) = Make(log);
        withdrawingRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, withdrawing.Announce(withdrawn));
        withdrawing.Withdraw([SpeechActivities.GitSetup, SpeechActivities.GitSetupError]);
        Assert.Empty(withdrawingRaiser.Raised);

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
        AssertLine(log, LogLevel.Debug, NotConsultedLine(unconsulted, "OO"));
        AssertLine(log, LogLevel.Debug, HeldLine(withdrawn));
        AssertLine(log, LogLevel.Debug, WithdrawnLine(withdrawn));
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
    /// queue; a <c>Dispose</c> made during a raise never disposes the raiser beneath its own raise, and
    /// that raise's line is written; and a raise that fails after a <c>Dispose</c> made during it latches
    /// nothing and writes no Warning.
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

        // A Dispose made during a raise: nothing more raised, the raiser disposed once, after its raise;
        // the raise's own line is written, as for any raise that answered.
        raiser.DuringNextRaise = backend.Dispose;
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Pull));
        Assert.Equal(1, raiser.Disposes);
        Assert.Equal(0, raiser.DisposesDuringRaise);
        Assert.Equal(SpeechOutcome.NoBackend, backend.Announce(Fetching));
        Assert.False(backend.IsBroken);
        Assert.Equal([ConsultedLine(Pull)], LinesOf(log, SpeechActivities.Palette));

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
    /// 15.13.2's "What goes" (D490; it replaces 15.8.5's fact 5): every request is raised once, whether
    /// or not UI Automation consulted the raise: <see cref="SpeechOutcome.Raised"/> and one Debug line
    /// that says "consulted" or "not consulted" with the calls' letters ("no call" for none), and no word
    /// of a try or of saying it again. G1's title and G3's "Checking…", held, are raised once each at the
    /// front, not consulted, and not again at a later front or request.
    /// </summary>
    [Fact]
    public void A_request_is_raised_once_whether_or_not_its_raise_is_consulted()
    {
        var (backend, raiser, log) = Make();
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue("OO");

        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetching));
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Title));
        Assert.Equal([NotConsultedLine(Fetching, string.Empty)], LinesOf(log, SpeechActivities.OperationStatus));
        Assert.Equal([NotConsultedLine(Title, "OO")], LinesOf(log, SpeechActivities.GitSetup));
        backend.CameToFront();
        Assert.Equal([Fetching, Title], raiser.Raised);

        // Held behind another window, raised once each at the front, neither consulted.
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = true;
        raiser.Calls.Enqueue(string.Empty);
        raiser.Calls.Enqueue(string.Empty);
        backend.CameToFront();
        Assert.Equal([Fetching, Title, Body, Checking], raiser.Raised);
        Assert.Equal([FrontLine(2)], FrontLines(log));
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Body, string.Empty));
        AssertLine(log, LogLevel.Debug, NotConsultedLine(Checking, string.Empty));

        // Never again: a later front and a later request raise only the request.
        backend.CameToFront();
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Fetched));
        Assert.Equal([Fetching, Title, Body, Checking, Fetched], raiser.Raised);

        Assert.All(log.Entries, entry => Assert.Equal(LogLevel.Debug, entry.Level));
        Assert.DoesNotContain(log.Entries, entry => entry.Message.Contains(" try", StringComparison.Ordinal)
            || entry.Message.Contains("again", StringComparison.Ordinal)
            || entry.Message.Contains("dropped", StringComparison.Ordinal));
    }

    /// <summary>
    /// 15.8.2's "What consulted is" (the skeptic's F1), as 15.13.2 leaves it: a raise is consulted only
    /// with <c>GetHostRawElementProvider</c> among its calls and a non-negative HRESULT, which its one line
    /// says with its letters: "OO" not consulted, "OOHO" consulted; each raised once.
    /// </summary>
    [Fact]
    public void Consulted_needs_GetHostRawElementProvider_among_the_calls()
    {
        var (backend, raiser, log) = Make();
        raiser.Calls.Enqueue("OO");
        raiser.Calls.Enqueue("OOHO");
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Raised, backend.Announce(Body));
        Assert.Equal([Title, Body], raiser.Raised);
        Assert.Equal([NotConsultedLine(Title, "OO"), ConsultedLine(Body, "OOHO")], LinesOf(log, SpeechActivities.GitSetup));

        Assert.False(new RaiseResult(-1, "OOH").Consulted);
        Assert.False(new RaiseResult(0, "OOOO").Consulted);
        Assert.True(new RaiseResult(1, "H").Consulted);

        // A result with no calls given, the struct's default among them, is not consulted and throws
        // nothing (the Win32 reader's F3).
        Assert.False(default(RaiseResult).Consulted);
        Assert.False(new RaiseResult(0, null!).Consulted);

        // A raiser that answers no calls at all: a raise not consulted, "no call", nothing thrown (the
        // builder's D5).
        var (bare, bareRaiser, bareLog) = Make();
        bareRaiser.Calls.Enqueue(null!);
        Assert.Equal(SpeechOutcome.Raised, bare.Announce(Fetching));
        AssertLine(bareLog, LogLevel.Debug, NotConsultedLine(Fetching, string.Empty));
        Assert.False(bare.IsBroken);
    }

    /// <summary>
    /// 15.8.5's fact 13 as 15.13.2 leaves it (15.8.2, "Withdrawn"): <c>Withdraw</c> removes an activity's
    /// held texts, one "withdrawn" line each in the list's order, and leaves another activity's; with the
    /// window still behind, what is left stays held and is raised once at the front, the withdrawn texts
    /// never.
    /// </summary>
    [Fact]
    public void Withdraw_removes_an_activitys_held_texts_and_leaves_the_others()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(
            [HeldLine(Title), HeldLine(Body), WithdrawnLine(Title), WithdrawnLine(Body)],
            LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal([HeldLine(Checking)], LinesOf(log, SpeechActivities.GitSetupError));
        Assert.Empty(raiser.Raised);

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Checking], raiser.Raised);
        backend.CameToFront();
        Assert.Equal([Checking], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the builder's D2, the rules' reader's N2): a withdrawal made during a raise
    /// also removes the activity's requests queued behind that raise, each with its "withdrawn" line;
    /// such a request is never raised.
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
        Assert.Equal([WithdrawnLine(Body)], LinesOf(log, SpeechActivities.GitSetup));
        backend.CameToFront();
        Assert.Equal([Fetching], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 1, as 15.13.2 leaves it; 15.8.2, "Withdrawn"):
    /// a withdrawal made between calls that removes something and leaves a list reads the window and, in
    /// front, walks the list in its own call as an <c>Announce</c> walks it: with the window come to the
    /// front before its <c>CameToFront</c>, what is left held is raised once, in order, and that front
    /// raises nothing more. A withdrawal that leaves the list empty reads nothing.
    /// </summary>
    [Fact]
    public void A_withdrawal_that_removes_something_walks_what_is_left_in_its_call()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(OtherHeld));
        raiser.InFront = true;
        var reads = raiser.InFrontReads;

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(reads + 1, raiser.InFrontReads);
        Assert.Equal([Checking, OtherHeld], raiser.Raised);
        Assert.Equal([HeldLine(Title), WithdrawnLine(Title)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal([HeldLine(Checking), ConsultedLine(Checking)], LinesOf(log, SpeechActivities.GitSetupError));
        Assert.Empty(FrontLines(log));
        backend.CameToFront();
        Assert.Equal([Checking, OtherHeld], raiser.Raised);

        // All that is held withdrawn: nothing is left to walk, and the window is not read.
        var (emptied, emptiedRaiser, emptiedLog) = Make();
        emptiedRaiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, emptied.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, emptied.Announce(Body));
        emptiedRaiser.InFront = true;
        var emptiedReads = emptiedRaiser.InFrontReads;

        emptied.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(emptiedReads, emptiedRaiser.InFrontReads);
        Assert.Empty(emptiedRaiser.Raised);
        Assert.Equal([WithdrawnLine(Title), WithdrawnLine(Body)], WithdrawnLines(emptiedLog));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 2, as 15.13.2 leaves it; 15.8.2, "The front
    /// lost"): the same withdrawal with the window not in front raises nothing: the window is read once
    /// and the list goes back to the hold, where G3's line, which waits for the front, stays held, with
    /// no second "held" line, and is raised at the next front.
    /// </summary>
    [Fact]
    public void A_withdrawal_behind_another_window_puts_the_list_back_in_the_hold()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        var reads = raiser.InFrontReads;

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(reads + 1, raiser.InFrontReads);
        Assert.Empty(raiser.Raised);
        Assert.Equal([HeldLine(Checking)], LinesOf(log, SpeechActivities.GitSetupError));

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Checking], raiser.Raised);
        Assert.Equal([HeldLine(Checking), ConsultedLine(Checking)], LinesOf(log, SpeechActivities.GitSetupError));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 3, the order case, as 15.13.2 leaves it;
    /// 15.8.3's 3.8): the first-run screen's hide withdraws its two activities in one call, GitSetup then
    /// GitSetupError, and walks only once both are removed: G3's line held among G1's texts is never
    /// raised, and the other activity's held text is raised once. The withdrawn lines come in the
    /// activities' order given, and in the list's order within each.
    /// </summary>
    [Fact]
    public void A_hide_withdraws_its_activities_together_and_walks_only_after_both_are_removed()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(OtherHeld));
        raiser.InFront = true;

        backend.Withdraw([SpeechActivities.GitSetup, SpeechActivities.GitSetupError]);

        Assert.Equal([OtherHeld], raiser.Raised);
        Assert.Equal([WithdrawnLine(Title), WithdrawnLine(Body), WithdrawnLine(Checking)], WithdrawnLines(log));
        backend.CameToFront();
        Assert.Equal([OtherHeld], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 5, as 15.13.2 leaves it): a withdrawal made
    /// from inside a raise removes its activity's entries, the one being raised among them, and walks
    /// nothing itself: no raise is made inside the raise, the front is read once, by the call under way,
    /// and the walk under way stops after its raise, which writes no line of its own; what is left waits
    /// for the next call that walks (the nested case stays a recorded limit).
    /// </summary>
    [Fact]
    public void A_withdrawal_made_during_a_raise_walks_nothing_itself()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Body));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = true;
        raiser.DuringNextRaise = () => backend.Withdraw([SpeechActivities.GitSetup]);
        var frontReads = raiser.InFrontReads;

        backend.CameToFront();

        Assert.Equal(0, raiser.NestedRaises);
        Assert.Equal([Title], raiser.Raised);
        Assert.Equal(frontReads + 1, raiser.InFrontReads);
        Assert.Equal(
            [HeldLine(Title), HeldLine(Body), WithdrawnLine(Title), WithdrawnLine(Body)],
            LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal([HeldLine(Checking)], LinesOf(log, SpeechActivities.GitSetupError));
        Assert.Equal([FrontLine(1)], FrontLines(log));

        // The next call that walks raises what was left.
        backend.CameToFront();
        Assert.Equal([Title, Checking], raiser.Raised);
        Assert.Equal([FrontLine(1), FrontLine(1)], FrontLines(log));
    }

    /// <summary>
    /// Beyond 15.8.5's list (as 15.13.2 leaves it; 15.8.2, "Withdrawn"): a withdrawal made during the
    /// raise of another activity's entry removes its own activity's entries, and the entry raised ends
    /// with its line; the walk under way stops after that raise all the same, as after any withdrawal
    /// made during a raise, and what is left waits for the next call that walks.
    /// </summary>
    [Fact]
    public void A_withdrawal_during_the_raise_of_another_activitys_entry_stops_the_walk()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(OtherHeld));
        raiser.InFront = true;
        raiser.DuringNextRaise = () => backend.Withdraw([SpeechActivities.GitSetup]);

        backend.CameToFront();

        Assert.Equal(0, raiser.NestedRaises);
        Assert.Equal([Checking], raiser.Raised);
        Assert.Equal([HeldLine(Checking), ConsultedLine(Checking)], LinesOf(log, SpeechActivities.GitSetupError));
        Assert.Equal([HeldLine(Title), WithdrawnLine(Title)], LinesOf(log, SpeechActivities.GitSetup));
        Assert.Equal([FrontLine(1)], FrontLines(log));

        // The next call that walks raises what was left.
        backend.CameToFront();
        Assert.Equal([Checking, OtherHeld], raiser.Raised);
        Assert.Equal([FrontLine(1), FrontLine(1)], FrontLines(log));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the tests' reader's F4, as 15.13.2 leaves it; 15.8.2, "The front lost"): a
    /// request left unraised in the list behind a walk that a withdrawal made during a raise stopped is
    /// <see cref="SpeechOutcome.Held"/>; when a later read finds the window not in front, it is dropped
    /// with the "not raised" line, since it does not wait for the front, while one that waits stays held
    /// and is raised at the front's return.
    /// </summary>
    [Fact]
    public void The_front_lost_drops_what_waited_unraised_unless_it_waits_for_the_front()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        raiser.InFront = true;
        raiser.DuringNextRaise = () => backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(SpeechOutcome.Held, backend.Announce(Fetched));
        Assert.Equal([Title], raiser.Raised);
        Assert.Empty(LinesOf(log, SpeechActivities.OperationStatus));

        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal([$"speech: {SpeechActivities.OperationStatus}: not raised, the window is not in front."], LinesOf(log, SpeechActivities.OperationStatus));

        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Title, Checking], raiser.Raised);
        Assert.Single(LinesOf(log, SpeechActivities.OperationStatus));
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A, its fact 6, as 15.13.2 leaves it; 15.3.4's paths): a
    /// raise refused in a withdrawal's walk latches the backend with its one Warning, and nothing more is
    /// raised.
    /// </summary>
    [Fact]
    public void A_raise_refused_in_a_withdrawals_walk_latches_the_backend()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(OtherHeld));
        raiser.InFront = true;
        raiser.Answers.Enqueue(EFail);

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.True(backend.IsBroken);
        Assert.Equal([Checking], raiser.Raised);
        var warning = Assert.Single(Warnings(log));
        Assert.Equal($"speech: {SpeechActivities.GitSetupError}: refused, hr=0x80004005{LiveRegionsSpeak}", warning.Message);
        AssertAsksNothingMore(backend, raiser, SpeechOutcome.Refused);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A): a null list and an empty one do nothing, not even a
    /// read; a null id among the ids is passed over and the others are withdrawn; nothing throws.
    /// </summary>
    [Fact]
    public void A_null_or_empty_list_does_nothing_and_a_null_id_is_passed_over()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Title));
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        var reads = raiser.InFrontReads;
        var lines = log.Entries.Count;

        backend.Withdraw(null!);
        backend.Withdraw([]);
        Assert.Equal(reads, raiser.InFrontReads);
        Assert.Equal(lines, log.Entries.Count);

        backend.Withdraw([null!, SpeechActivities.GitSetup]);
        Assert.Equal([WithdrawnLine(Title)], WithdrawnLines(log));
        raiser.InFront = true;
        backend.CameToFront();
        Assert.Equal([Checking], raiser.Raised);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling A; the second round's check): a withdrawal that removes
    /// nothing reads nothing and raises nothing, also with a list that is not empty while the window has
    /// come to the front without a <c>CameToFront</c> yet: G3's line held behind another window stays
    /// held, and is raised at the front that comes.
    /// </summary>
    [Fact]
    public void A_withdrawal_that_removes_nothing_reads_nothing_and_raises_nothing()
    {
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        raiser.InFront = true;
        var reads = raiser.InFrontReads;
        var lines = log.Entries.Count;

        backend.Withdraw([SpeechActivities.GitSetup]);

        Assert.Equal(reads, raiser.InFrontReads);
        Assert.Empty(raiser.Raised);
        Assert.Equal(lines, log.Entries.Count);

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
        var (backend, raiser, log) = Make();
        raiser.InFront = false;
        Assert.Equal(SpeechOutcome.Held, backend.Announce(Checking));
        Assert.Equal(1, raiser.FrontGainedHandlers);
        var signals = 0;
        backend.FrontGained += () => signals++;
        var reads = raiser.InFrontReads;
        var lines = log.Entries.Count;

        raiser.RaiseFrontGained();
        Assert.Equal(1, signals);
        raiser.RaiseFrontGained();
        Assert.Equal(2, signals);

        Assert.Equal(reads, raiser.InFrontReads);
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
        var (disposed, disposedRaiser, _) = Make();
        var disposedSignals = 0;
        disposed.FrontGained += () => disposedSignals++;
        disposedRaiser.RaiseFrontGained();
        Assert.Equal(1, disposedSignals);

        disposed.Dispose();

        Assert.Equal(0, disposedRaiser.FrontGainedHandlers);
        disposedRaiser.RaiseFrontGained();
        Assert.Equal(1, disposedSignals);

        var (latched, latchedRaiser, _) = Make();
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
        var (backend, raiser, log) = Make();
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
        var (backend, raiser, log) = Make();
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

    private static (RuledSpeechBackend Backend, FakeSpeechRaiser Raiser, RecordingLog Log) Make(RecordingLog? log = null)
    {
        log ??= new RecordingLog();
        var raiser = new FakeSpeechRaiser();
        return (new RuledSpeechBackend(raiser, log), raiser, log);
    }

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

    /// <summary>15.8.2's line of a raise, consulted.</summary>
    private static string ConsultedLine(SpeechRequest request, string calls = Consulting) =>
        $"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x00000000, consulted ({calls}).";

    /// <summary>15.8.2's line of a raise, not consulted: one line, said once (15.13.2).</summary>
    private static string NotConsultedLine(SpeechRequest request, string calls) =>
        $"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x00000000, not consulted ({Letters(calls)}).";

    /// <summary>15.8.2's line of a text withdrawn, as 15.13.2 leaves it: its activity and its length.</summary>
    private static string WithdrawnLine(SpeechRequest request) =>
        $"speech: {request.ActivityId}: withdrawn, {request.Text.Length} characters.";

    /// <summary>
    /// Rule 1 (15.3.4) behind another window as in front: a latched or closed backend answers
    /// <paramref name="outcome"/>, also for a request that would wait for the front, keeps nothing for
    /// a later front, raises nothing, and asks its raiser nothing more.
    /// </summary>
    private static void AssertAsksNothingMore(RuledSpeechBackend backend, FakeSpeechRaiser raiser, SpeechOutcome outcome)
    {
        var raised = raiser.Raised.ToList();
        var reads = raiser.InFrontReads;

        raiser.InFront = false;
        Assert.Equal(outcome, backend.Announce(Title));
        Assert.Equal(outcome, backend.Announce(Fetching));
        raiser.InFront = true;
        backend.CameToFront();
        backend.Withdraw([SpeechActivities.GitSetup]);
        Assert.Equal(outcome, backend.Announce(Body));

        Assert.Equal(raised, raiser.Raised);
        Assert.Equal(reads, raiser.InFrontReads);
    }

    private static List<(LogLevel Level, string Message, Exception? Exception)> Warnings(RecordingLog log) =>
        log.Entries.Where(entry => entry.Level == LogLevel.Warning).ToList();

    private static void AssertLine(RecordingLog log, LogLevel level, string line) =>
        Assert.True(
            log.Entries.Any(entry => entry.Level == level && entry.Message == line),
            $"No {level} line \"{line}\" among:{Environment.NewLine}{string.Join(Environment.NewLine, log.Entries.Select(entry => $"[{entry.Level}] {entry.Message}"))}");

    /// <summary>
    /// A raiser of the test's: whether the window is in front, settable, and the answers of its next
    /// reads; the next HRESULTs (S_OK once none is queued) and the next raises' calls
    /// (<see cref="Consulting"/> once none is queued); a throw on request from <see cref="Raise"/>,
    /// <see cref="IsInFront"/>, <see cref="Dispose"/> or the removal of a <see cref="FrontGained"/>
    /// handler; a call back into the backend from inside the next raise; every raise recorded, with the
    /// raises made inside another and after the <see cref="Dispose"/> counted; its
    /// <see cref="FrontGained"/> raised by the test (<see cref="RaiseFrontGained"/>), its handlers
    /// counted.
    /// </summary>
    private sealed class FakeSpeechRaiser : ISpeechRaiser
    {
        private int _raising;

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
        /// Raises <paramref name="request"/>: records it; takes its letters and runs
        /// <see cref="DuringNextRaise"/>; throws if asked; takes its HRESULT after the nested call;
        /// answers.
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
