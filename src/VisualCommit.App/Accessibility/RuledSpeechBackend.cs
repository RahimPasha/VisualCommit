using System.Globalization;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// The rules of the Windows backend over a raiser (D474 (2), D475, D487, D490; docs/phase-8a-design.md
/// 15.1.4, 15.1.8, 15.3.4, 15.8.2 and 15.13.2), platform-neutral, so that <c>RuledSpeechBackendTests</c>
/// holds them on every CI job with a fake raiser: nothing raised while the window is not in front; the
/// first-run screen's requests held for the front; each request raised once, whether or not UI
/// Automation consulted the raise, its line saying which; a refused or failed raise, or a raiser's
/// answer that throws, latches the backend (<see cref="IsBroken"/>); nothing it does throws.
/// </summary>
/// <remarks>
/// <para>
/// One ordered list holds the requests the backend has not raised yet: held for the front, or left
/// behind a walk that a withdrawal made during a raise stopped. <see cref="Announce"/> applies 15.8.3's
/// rules in their order: (1) after <see cref="Dispose"/> <see cref="SpeechOutcome.NoBackend"/>, once
/// latched the latch's outcome; (2) an empty or white text <see cref="SpeechOutcome.Empty"/>; (3) a
/// request that comes while a raise is under way (a dispatcher job run in a nested message loop during
/// the raise) is queued behind it, <see cref="SpeechOutcome.Held"/>, and taken by the outer call after
/// its own raises; (4) a request not of processing <see cref="SpeechProcessing.All"/> removes its
/// activity's entries; (5) not in front: the list goes back to the hold, then the request is held when
/// it waits for the front (the newest <see cref="HeldLimit"/> of the list kept), else
/// <see cref="SpeechOutcome.NotInFront"/>; (6) in front: the request goes to the list's end and the list
/// is walked, each entry raised in order. <see cref="CameToFront"/> walks the list so in front. A
/// <see cref="Withdraw"/> made between calls that removes something and leaves a list reads the window,
/// once all its activities are removed, and walks the list so in front (the lead's ruling A). A negative
/// HRESULT latches <see cref="SpeechOutcome.Refused"/>, an exception <see cref="SpeechOutcome.Failed"/>,
/// each with 15.1.8's Warning, once.
/// </para>
/// <para>
/// Every raise that answers a non-negative HRESULT ends its entry: a text is said once and never again
/// (15.13.2). Its one Debug line says whether UI Automation consulted the raise
/// (<see cref="RaiseResult.Consulted"/>, <c>GetHostRawElementProvider</c> among its calls), with the
/// calls' letters, by which a listen's log is read; no rule reads it.
/// </para>
/// <para>
/// The only place where the backend can be called back is inside the raiser's
/// <see cref="ISpeechRaiser.Raise"/>. A call made there never raises: <see cref="Announce"/> queues
/// (rule 3), <see cref="CameToFront"/> is done by the outer call once its own raises and its queue are
/// done, <see cref="Withdraw"/> removes at once, and <see cref="Dispose"/> takes effect at once (nothing
/// more is raised) while the raiser itself is disposed when the raise under way has returned, so that
/// the backend never destroys the speech window beneath its own raise. Windows may still destroy it
/// there: a nested job that closed the window destroys the child with its parent, whose procedure cleans
/// up, and the raiser's later disposal finds no live window. A raise that fails after such a close was
/// made moot by it and is no failure of the route: it answers <see cref="SpeechOutcome.NoBackend"/>,
/// with a Debug line, and latches nothing; a raise during which the backend was disposed and that
/// answered writes its line. The walk takes its entries from the live list and reads the backend's state
/// again after each raise: after a <c>Dispose</c>, a latch or a withdrawal made during the raise it
/// raises nothing more, and an entry no longer in the list after its raise writes no line.
/// </para>
/// <para>
/// The raiser's <see cref="ISpeechRaiser.FrontGained"/> (D487) is followed from the making to
/// <see cref="Dispose"/> and passed on as the backend's own <see cref="FrontGained"/> while the backend is
/// neither disposed nor latched; it reads and raises nothing there: <see cref="Speech"/> posts the
/// <see cref="CameToFront"/> job, which reads the front itself (with a list, and as any read: not in
/// front, the list back in the hold), so that a signal too many costs one read. A handler that throws is
/// caught, warned once and not called again.
/// </para>
/// <para>
/// No announced word reaches the log (15.1.8): its lines hold the activity, the text's length, the
/// processing, the HRESULT and the calls' letters, and the exceptions they carry are the raiser's.
/// </para>
/// </remarks>
public sealed class RuledSpeechBackend : ISpeechBackend
{
    /// <summary>The most entries held for the front, the whole list's newest; the oldest goes first (15.8.3, rule 5).</summary>
    public const int HeldLimit = 8;

    /// <summary>The end of each Warning of a latch (15.1.8).</summary>
    private const string LiveRegionsSpeak = "; the window's live regions speak from now on.";

    private readonly ISpeechRaiser _raiser;

    private readonly IAppLog _log;

    /// <summary>The requests not raised yet, in the order asked: held for the front, or left behind a stopped walk.</summary>
    private readonly List<Entry> _list = [];

    /// <summary>The requests made while a raise was under way, in order (rule 3).</summary>
    private readonly List<SpeechRequest> _queued = [];

    /// <summary>The latch's outcome, <see cref="SpeechOutcome.Refused"/> or <see cref="SpeechOutcome.Failed"/>; null while the backend works.</summary>
    private SpeechOutcome? _latched;

    /// <summary>A raise is under way: the raiser's <see cref="ISpeechRaiser.Raise"/> is on the stack.</summary>
    private bool _raising;

    /// <summary><see cref="CameToFront"/> came during a raise: the outer call does it after its own raises and its queue.</summary>
    private bool _frontPending;

    private bool _disposed;

    private bool _raiserDisposed;

    /// <summary>The withdrawals that removed an entry, counted, so that a walk can tell one made during its raise.</summary>
    private int _withdrawals;

    /// <summary>A handler of <see cref="FrontGained"/> threw: its Warning is written, and nothing is passed on from then on.</summary>
    private bool _frontHandlerFailed;

    /// <summary>
    /// A backend over <paramref name="raiser"/>, writing to <paramref name="log"/>. It follows the raiser's
    /// <see cref="ISpeechRaiser.FrontGained"/> from now until its <see cref="Dispose"/> (D487).
    /// </summary>
    public RuledSpeechBackend(ISpeechRaiser raiser, IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(raiser);
        ArgumentNullException.ThrowIfNull(log);
        _raiser = raiser;
        _log = log;
        _raiser.FrontGained += OnRaiserFrontGained;
    }

    /// <summary>The backend has latched; never false again once true.</summary>
    public bool IsBroken => _latched is not null;

    /// <summary>
    /// The raiser's <see cref="ISpeechRaiser.FrontGained"/>, passed on while the backend is neither
    /// disposed nor latched (D487), on the UI thread, from inside the window procedure on Windows. A
    /// handler that throws is not called again: one Warning, and nothing leaves for the raiser.
    /// </summary>
    public event Action? FrontGained;

    public SpeechOutcome Announce(SpeechRequest request)
    {
        // Rule 1.
        if (_disposed)
        {
            return SpeechOutcome.NoBackend;
        }

        if (_latched is { } latched)
        {
            return latched;
        }

        // Rule 2.
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return SpeechOutcome.Empty;
        }

        // Rule 3: asked from inside a raise under way.
        if (_raising)
        {
            _queued.Add(request);
            return SpeechOutcome.Held;
        }

        try
        {
            var outcome = Process(request);
            FinishCall();
            return outcome;
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// The window was activated and has given the focus back, or may have come to the front: with a
    /// list, the window read; in front, the list walked, what is held raised in order, and a Debug line
    /// with the raises made; not in front, the list back in the hold. A raise that fails latches the
    /// backend and raises nothing more.
    /// </summary>
    public void CameToFront()
    {
        if (_disposed || _latched is not null)
        {
            return;
        }

        if (_raising)
        {
            _frontPending = true;
            return;
        }

        try
        {
            DoCameToFront();
            FinishCall();
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// One withdrawal (15.8.2, "Withdrawn"; the lead's ruling A): every entry of each of
    /// <paramref name="activityIds"/> and every request of it queued behind a raise under way, removed at
    /// once with a Debug line each, the activities in the order given. A withdrawal made between calls,
    /// not during a raise, that removed something and leaves a list that is not empty then reads the
    /// window, in the same call frame as an <c>Announce</c>'s: in front the list is walked as an
    /// <c>Announce</c> walks it, so that what is left is raised once (no front may come to raise it); not
    /// in front it goes back to the hold, as at every read. A withdrawal made during a raise walks nothing:
    /// the walk under way reads the list again after its raise and stops. A null list, or a null id in
    /// it, is ignored, and an empty list does nothing. Nothing after <see cref="Dispose"/> or a latch.
    /// </summary>
    public void Withdraw(IReadOnlyList<string> activityIds)
    {
        if (_disposed || _latched is not null || activityIds is null)
        {
            return;
        }

        var removed = false;
        for (var index = 0; index < activityIds.Count; index++)
        {
            if (activityIds[index] is { } activityId && Remove(activityId))
            {
                removed = true;
            }
        }

        if (!removed)
        {
            return;
        }

        _withdrawals++;

        // During a raise the walk under way reads the list again after it; an empty list has nothing to raise.
        if (_raising || _list.Count == 0)
        {
            return;
        }

        try
        {
            if (ReadFront() == true)
            {
                Walk();
            }

            FinishCall();
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// Leaves the raiser's <see cref="ISpeechRaiser.FrontGained"/> (D487), drops the list and the queue,
    /// with nothing logged, and disposes the raiser once, after the raise under way if any (the backend
    /// never destroys the speech window beneath its own raise; Windows may, with a parent that a nested
    /// job closed); never throws.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        LeaveFront();
        _list.Clear();
        _queued.Clear();
        _frontPending = false;
        if (!_raising)
        {
            DisposeRaiser();
        }
    }

    /// <summary>Every entry and queued request of <paramref name="activityId"/> removed, with its line, in the list's order, then the queue's; whether one was.</summary>
    private bool Remove(string activityId)
    {
        var removed = false;
        for (var index = 0; index < _list.Count;)
        {
            var entry = _list[index];
            if (!string.Equals(entry.Request.ActivityId, activityId, StringComparison.Ordinal))
            {
                index++;
                continue;
            }

            _list.RemoveAt(index);
            removed = true;
            LogWithdrawn(entry.Request);
        }

        for (var index = 0; index < _queued.Count;)
        {
            var request = _queued[index];
            if (!string.Equals(request.ActivityId, activityId, StringComparison.Ordinal))
            {
                index++;
                continue;
            }

            _queued.RemoveAt(index);
            removed = true;
            LogWithdrawn(request);
        }

        return removed;
    }

    /// <summary>Rules 4 to 6 for one request, which rules 1 to 3 have let through.</summary>
    private SpeechOutcome Process(SpeechRequest request)
    {
        // Rule 4: a request not of processing All takes the place of its activity's entries.
        if (request.Processing != SpeechProcessing.All)
        {
            _list.RemoveAll(entry => string.Equals(entry.Request.ActivityId, request.ActivityId, StringComparison.Ordinal));
        }

        // Rule 5: the read puts the list back in the hold when the window is not in front.
        switch (ReadFront())
        {
            case null:
                return Stopped();
            case false when request.WaitsForFront:
                _list.Add(new Entry(request));
                if (_list.Count > HeldLimit)
                {
                    _list.RemoveRange(0, _list.Count - HeldLimit);
                }

                _log.Debug($"speech: {request.ActivityId}: held until the window is in front, {request.Text.Length} characters.");
                return SpeechOutcome.Held;
            case false:
                _log.Debug($"speech: {request.ActivityId}: not raised, the window is not in front.");
                return SpeechOutcome.NotInFront;
        }

        // Rule 6: at the list's end, the list walked.
        var entry = new Entry(request);
        _list.Add(entry);
        Walk();
        if (_latched is { } latched)
        {
            return latched;
        }

        if (entry.EndedByItsRaise)
        {
            return SpeechOutcome.Raised;
        }

        return _disposed ? SpeechOutcome.NoBackend : SpeechOutcome.Held;
    }

    /// <summary><see cref="CameToFront"/>'s work: with a list, the window read; in front, the walk and the line.</summary>
    private void DoCameToFront()
    {
        if (_list.Count == 0)
        {
            return;
        }

        if (ReadFront() != true)
        {
            return;
        }

        var raises = Walk();
        _log.Debug($"speech: the window is in front; {raises} held raised.");
    }

    /// <summary>
    /// The list walked from its start (15.8.2), each entry taken from the live list and raised in order,
    /// the backend's state read again after each raise: a raise that ended its entry goes on to the next
    /// one; a <c>Dispose</c>, a latch or a withdrawal made during the raise stops the walk. Answers the
    /// raises whose HRESULT was non-negative.
    /// </summary>
    private int Walk()
    {
        var raises = 0;
        while (_list.Count > 0 && !_disposed && _latched is null)
        {
            var (raised, stop) = RaiseEntry(_list[0]);
            if (raised)
            {
                raises++;
            }

            if (stop)
            {
                break;
            }
        }

        return raises;
    }

    /// <summary>
    /// The first entry's raise and what follows it (15.8.2, "At each raise", as 15.13.2 leaves it): whether
    /// the raise answered a non-negative HRESULT, and whether the walk stops here. A raise that answered
    /// ends its entry with its line, consulted or not; one during which the backend was disposed writes its
    /// line and stops the walk; an entry withdrawn during its own raise writes none, and the walk stops, as
    /// after any withdrawal made during the raise.
    /// </summary>
    private (bool Raised, bool Stop) RaiseEntry(Entry entry)
    {
        var withdrawals = _withdrawals;
        if (Raise(entry.Request) is not { } result)
        {
            return (false, true);
        }

        // Closed during the raise (a nested job that closed the window): the list is gone; the raise is
        // said so, and nothing more is raised.
        if (_disposed)
        {
            entry.EndedByItsRaise = true;
            LogRaised(entry.Request, result);
            return (true, true);
        }

        // Withdrawn during its raise: no line of its own, and nothing more raised.
        if (!_list.Contains(entry))
        {
            return (true, true);
        }

        _list.Remove(entry);
        entry.EndedByItsRaise = true;
        LogRaised(entry.Request, result);
        return (true, _withdrawals != withdrawals);
    }

    /// <summary>
    /// The list back in the hold (15.8.2, "The front lost"): each entry that waits for the front stays;
    /// each that does not is dropped, with the "not raised" line.
    /// </summary>
    private void BackToHold()
    {
        for (var index = 0; index < _list.Count;)
        {
            var entry = _list[index];
            if (entry.Request.WaitsForFront)
            {
                index++;
                continue;
            }

            _list.RemoveAt(index);
            _log.Debug($"speech: {entry.Request.ActivityId}: not raised, the window is not in front.");
        }
    }

    /// <summary>
    /// After the outer call's own raises: the requests queued during them (rule 3), then a
    /// <see cref="CameToFront"/> that came during them, each read against the backend's state again; once
    /// it is disposed or latched, nothing more is raised and what is left is dropped.
    /// </summary>
    private void FinishCall()
    {
        while (true)
        {
            if (_disposed || _latched is not null)
            {
                _queued.Clear();
                _frontPending = false;
                return;
            }

            if (_queued.Count > 0)
            {
                var next = _queued[0];
                _queued.RemoveAt(0);
                Process(next);
                continue;
            }

            if (_frontPending)
            {
                _frontPending = false;
                DoCameToFront();
                continue;
            }

            return;
        }
    }

    /// <summary>The end of an outer call: a <see cref="Dispose"/> made during it disposes the raiser now, its raise having returned.</summary>
    private void EndCall()
    {
        if (_disposed)
        {
            DisposeRaiser();
        }
    }

    /// <summary>
    /// One raise: its result for a non-negative HRESULT; else null, the backend latched, or, once
    /// disposed, also when the backend was disposed during this raise and the raise then failed: the
    /// close made it moot, and nothing latches or warns for a window that has gone.
    /// </summary>
    private RaiseResult? Raise(SpeechRequest request)
    {
        if (_disposed || _latched is not null)
        {
            return null;
        }

        RaiseResult result;
        _raising = true;
        try
        {
            result = _raiser.Raise(request);
        }
        catch (Exception exception) when (_disposed)
        {
            _log.Debug($"speech: {request.ActivityId}: the window closed during the raise ({exception.GetType().Name}).");
            return null;
        }
        catch (Exception exception)
        {
            Latch(
                SpeechOutcome.Failed,
                $"speech: {request.ActivityId}: failed ({exception.GetType().Name}){LiveRegionsSpeak}",
                exception);
            return null;
        }
        finally
        {
            _raising = false;
        }

        var hr = result.HResult;
        if (hr < 0 && _disposed)
        {
            _log.Debug($"speech: {request.ActivityId}: the window closed during the raise, hr=0x{hr:X8}.");
            return null;
        }

        if (hr < 0)
        {
            Latch(SpeechOutcome.Refused, $"speech: {request.ActivityId}: refused, hr=0x{hr:X8}{LiveRegionsSpeak}", exception: null);
            return null;
        }

        // A raiser's default answer carries no calls: none, not a failure.
        return result.Calls is null ? result with { Calls = string.Empty } : result;
    }

    /// <summary>The one line of a raise that ended its text (15.8.2's log, as 15.13.2 leaves it): consulted or not consulted, with the calls' letters.</summary>
    private void LogRaised(SpeechRequest request, RaiseResult result) =>
        _log.Debug($"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x{result.HResult:X8}, {(result.Consulted ? "consulted" : "not consulted")} ({Letters(result.Calls)}).");

    /// <summary>The line of a text withdrawn before its raise (15.8.2, "Withdrawn"): its activity and its length.</summary>
    private void LogWithdrawn(SpeechRequest request) =>
        _log.Debug(string.Create(CultureInfo.InvariantCulture, $"speech: {request.ActivityId}: withdrawn, {request.Text.Length} characters."));

    /// <summary>
    /// The raiser's <c>IsInFront</c>, the one read of the front (15.8.2): a read that finds the window not
    /// in front puts the list back in the hold. Null when it threw and latched the backend.
    /// </summary>
    private bool? ReadFront()
    {
        bool inFront;
        try
        {
            inFront = _raiser.IsInFront;
        }
        catch (Exception exception)
        {
            Latch(SpeechOutcome.Failed, $"speech: the raiser's IsInFront failed ({exception.GetType().Name}){LiveRegionsSpeak}", exception);
            return null;
        }

        if (!inFront)
        {
            BackToHold();
        }

        return inFront;
    }

    /// <summary>What a call answers when it stopped short of its request's raise: the latch's outcome, or <see cref="SpeechOutcome.NoBackend"/> once disposed.</summary>
    private SpeechOutcome Stopped() =>
        _latched ?? (_disposed ? SpeechOutcome.NoBackend : SpeechOutcome.Failed);

    /// <summary>Latches the backend once: nothing is raised from now on, the list and the queue are dropped, and one Warning is written.</summary>
    private SpeechOutcome Latch(SpeechOutcome outcome, string line, Exception? exception)
    {
        if (_latched is { } already)
        {
            return already;
        }

        _latched = outcome;
        _list.Clear();
        _queued.Clear();
        _frontPending = false;
        _log.Warning(line, exception);
        return outcome;
    }

    /// <summary>
    /// The raiser's <see cref="ISpeechRaiser.FrontGained"/> (D487), on the UI thread, from inside the
    /// window procedure on Windows: passed on while the backend is neither disposed nor latched. A
    /// handler that throws is caught here, so that nothing leaves for the raiser, and is not called
    /// again, with one Warning, a failure that holds no announced word; the backend does not latch for it.
    /// </summary>
    private void OnRaiserFrontGained()
    {
        if (_disposed || _latched is not null || _frontHandlerFailed)
        {
            return;
        }

        try
        {
            FrontGained?.Invoke();
        }
        catch (Exception exception)
        {
            _frontHandlerFailed = true;
            _log.Warning($"speech: the speech front's handler failed ({exception.GetType().Name}); it is not called again.", exception);
        }
    }

    /// <summary>The backend's handler taken off the raiser's <see cref="ISpeechRaiser.FrontGained"/>, at <see cref="Dispose"/>; a raiser that throws there is logged, never thrown.</summary>
    private void LeaveFront()
    {
        try
        {
            _raiser.FrontGained -= OnRaiserFrontGained;
        }
        catch (Exception exception)
        {
            _log.Warning($"speech: the raiser's FrontGained could not be left ({exception.GetType().Name}).", exception);
        }
    }

    private void DisposeRaiser()
    {
        if (_raiserDisposed)
        {
            return;
        }

        _raiserDisposed = true;
        try
        {
            _raiser.Dispose();
        }
        catch (Exception exception)
        {
            _log.Warning($"speech: the raiser's Dispose failed ({exception.GetType().Name}).", exception);
        }
    }

    /// <summary>A raise's calls for a line: its letters, or "no call".</summary>
    private static string Letters(string calls) => string.IsNullOrEmpty(calls) ? "no call" : calls;

    /// <summary>One request of the list, not raised yet (held for the front, or left behind a stopped walk).</summary>
    private sealed class Entry(SpeechRequest request)
    {
        public SpeechRequest Request { get; } = request;

        /// <summary>A raise of it answered and ended it.</summary>
        public bool EndedByItsRaise { get; set; }
    }
}
