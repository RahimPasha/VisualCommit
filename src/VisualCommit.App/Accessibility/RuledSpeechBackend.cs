using System.Globalization;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// The rules of the Windows backend over a raiser (D474 (2), D475, D486, D488; docs/phase-8a-design.md
/// 15.1.4, 15.1.8, 15.3.4, 15.8.2, 15.10.2), platform-neutral, so that <c>RuledSpeechBackendTests</c>
/// holds them on every CI job with a fake raiser: nothing raised while the window is not in front; the
/// first-run screen's requests held for the front; a start text (<see cref="SpeechRequest.SaidUntilConsulted"/>)
/// whose raise UI Automation did not consult kept and raised again at each try, in order, until a raise
/// of it is consulted with a delivery's calls, or a partial consult of it is followed by a contact with
/// the sender, or the bound (<see cref="UndeliveredConsultLimit"/>) is met, or the wait has had
/// <see cref="ClientWaitLimit"/> of time in front; a refused or failed
/// raise, or a raiser's answer that throws, latches the backend (<see cref="IsBroken"/>); nothing it
/// does throws.
/// </summary>
/// <remarks>
/// <para>
/// One ordered list holds the requests the backend has not finished with: each entry unraised (held for
/// the front, or waiting behind a kept or awaiting entry), kept (a start text raised at least once, its
/// last raise not consulted, or a partial consult found not delivered), or awaiting (a start text whose
/// last raise was a partial consult that no look has decided yet). <see cref="Announce"/> applies
/// 15.8.3's rules in their order: (1) after <see cref="Dispose"/> <see cref="SpeechOutcome.NoBackend"/>,
/// once latched the latch's outcome; (2) an empty or white text <see cref="SpeechOutcome.Empty"/>; (3) a
/// request that comes while a raise is under way (a dispatcher job run in a nested message loop during
/// the raise) is queued behind it, <see cref="SpeechOutcome.Held"/>, and taken by the outer call after
/// its own raises; (4) a request not of processing <see cref="SpeechProcessing.All"/> removes its
/// activity's entries, unraised, kept or awaiting; (5) not in front: the list goes back to the hold,
/// then the request is held when it waits for the front (the newest <see cref="HeldLimit"/> of the list
/// kept), else <see cref="SpeechOutcome.NotInFront"/>; (6) in front: the request goes to the list's end
/// and the list is walked as an <c>Announce</c> walks it: an unraised entry is raised, a kept or
/// awaiting one is not raised and stops the walk. A try (<see cref="TryAgain"/>) and
/// <see cref="CameToFront"/> walk it raising every entry, kept ones again, and looking at an awaiting
/// one; at the try that finds the wait's budget spent, one last try, in which an awaiting text ends
/// with its consulted line, with no read, then the start texts still in the list are dropped and the
/// rest raised once. A <see cref="Withdraw"/> made between calls that removes something walks the list
/// as an <c>Announce</c> walks it, once all its activities are removed, whenever it leaves no wait, no
/// awaiting text and a list that is not empty, also when no wait was under way before it (the lead's
/// ruling A; 15.10.2's 2.8). A negative HRESULT latches <see cref="SpeechOutcome.Refused"/>, an
/// exception <see cref="SpeechOutcome.Failed"/>, each with 15.1.8's Warning, once.
/// </para>
/// <para>
/// A raise is consulted when its HRESULT is non-negative and its calls hold
/// <c>GetHostRawElementProvider</c> (<see cref="RaiseResult.Consulted"/>). A consulted raise ends its
/// entry, but for a start text's partial consult made outside the bound's mode, before the guard has
/// tripped and by a raise other than the last try's; so does a raise not consulted of an entry that is not
/// a start text, or of any entry once the guard has tripped; a start text's raise not consulted keeps
/// it and stops the walk, so that no later text is said before an earlier one, and begins the wait when
/// none is under way. The wait's budget is time in front: every read of the front during the wait adds
/// the time since the last read that found the window in front; a read that finds it not in front stops
/// the adding and puts the list back in the hold (held entries stay, the others are dropped). The
/// guard: while no raise has been consulted, at a try or a front during a wait, a value of the raiser's
/// <see cref="ISpeechRaiser.SenderContacts"/> above the one read before the wait's last raise not
/// consulted means a client reached the sender after a raise it was told was not consulted: one
/// Warning, the kept texts dropped, and from then on every text is raised once. With no wait under way
/// the guard reads nothing, and the value it compares with ends with its wait.
/// </para>
/// <para>
/// The delivery (D488, 15.10.2): a start text's consulted raise with <see cref="DeliveryCalls"/> calls or
/// more after the first <c>GetHostRawElementProvider</c> (a full consult, every heard raise's
/// <c>OOHOOO</c>) ends it at once; one with fewer (a partial consult, the <c>OOHO</c> of the race in
/// which a client has reached the process and does not yet take the event) awaits its look, with no
/// line. Before each start text's raise, while the guard has not tripped and the bound is not met,
/// <see cref="ISpeechRaiser.SenderContacts"/> is read once. A try's or a front's walk that reaches an
/// awaiting text looks at it, one read: a count above the one read before its raise is its delivery
/// seen, and the text ends with the line of that raise, its try and its time; a try's look
/// <see cref="DeliveryWait"/> or more after the raise that finds none writes the "not delivered" line,
/// begins the wait, dated at the end of that raise, when none is under way, and raises the text again in
/// the same walk. A front never concludes "not delivered", and an <c>Announce</c> or a withdrawal never
/// looks. At the <see cref="UndeliveredConsultLimit"/>-th look in the backend's life that found no
/// delivery, one Warning, the text ended with its consulted line, and from then on a partial consult
/// ends a start text at its raise, with no read before it.
/// </para>
/// <para>
/// The only place where the backend can be called back is inside the raiser's
/// <see cref="ISpeechRaiser.Raise"/>. A call made there never raises: <see cref="Announce"/> queues
/// (rule 3), <see cref="CameToFront"/> and <see cref="TryAgain"/> are done by the outer call once its own
/// raises and its queue are done, <see cref="Withdraw"/> removes at once, and <see cref="Dispose"/> takes
/// effect at once (nothing more is raised) while the raiser itself is disposed when the raise under way
/// has returned, so that the backend never destroys the speech window beneath its own raise. Windows may
/// still destroy it there: a nested job that closed the window destroys the child with its parent, whose
/// procedure cleans up, and the raiser's later disposal finds no live window. A raise that fails after
/// such a close was made moot by it and is no failure of the route: it answers
/// <see cref="SpeechOutcome.NoBackend"/>, with a Debug line, and latches nothing. A consulted raise
/// during which the backend was disposed, a partial consult among them, writes its consulted line: a
/// disposed backend never looks. The walk takes its entries by index from the live list and reads the
/// backend's state again after each raise and each look: after a <c>Dispose</c>, a latch or a
/// withdrawal made during the raise it raises nothing more, and an entry no longer in the list after its
/// raise is neither kept nor counted and begins no wait.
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

    /// <summary>The longest time in front a wait for a client's consultation lasts before its last try (docs/phase-8a-design.md 15.8.4).</summary>
    public static readonly TimeSpan ClientWaitLimit = TimeSpan.FromSeconds(10);

    /// <summary>The least time after a partial consult of a start text before a try may take no contact as no delivery (docs/phase-8a-design.md 15.10.2; D488).</summary>
    public static readonly TimeSpan DeliveryWait = TimeSpan.FromMilliseconds(100);

    /// <summary>
    /// Looks that found no delivery after a partial consult, in the backend's life, at which partial
    /// consults end a start text at their raise from then on (docs/phase-8a-design.md 15.10.2; D488,
    /// ruling 126: twenty, about 3 s of looks). The first real run of a start whose reader registered
    /// while the screen showed (2026-12-01) needed five undelivered looks over 792 ms before its title
    /// was heard, one short of the first bound, six. The bound is a net for a system no record shows,
    /// a partial consult delivered with no contact, so it stands clear of every measured start.
    /// </summary>
    public const int UndeliveredConsultLimit = 20;

    /// <summary>Calls after the first <c>GetHostRawElementProvider</c> from which a consulted raise has a delivery's calls (docs/phase-8a-design.md 15.10.2; D488).</summary>
    public const int DeliveryCalls = 3;

    /// <summary>The end of each Warning of a latch (15.1.8).</summary>
    private const string LiveRegionsSpeak = "; the window's live regions speak from now on.";

    private readonly ISpeechRaiser _raiser;

    private readonly IAppLog _log;

    /// <summary>The clock of the wait's budget and of its lines' times (15.8.2).</summary>
    private readonly TimeProvider _clock;

    /// <summary>The requests not finished with, in the order asked: unraised (held, or waiting behind a kept or awaiting entry), kept or awaiting (15.10.2, 2.2).</summary>
    private readonly List<Entry> _list = [];

    /// <summary>The requests made while a raise was under way, in order (rule 3).</summary>
    private readonly List<SpeechRequest> _queued = [];

    /// <summary>The latch's outcome, <see cref="SpeechOutcome.Refused"/> or <see cref="SpeechOutcome.Failed"/>; null while the backend works.</summary>
    private SpeechOutcome? _latched;

    /// <summary>A raise is under way: the raiser's <see cref="ISpeechRaiser.Raise"/> is on the stack.</summary>
    private bool _raising;

    /// <summary><see cref="CameToFront"/> came during a raise: the outer call does it after its own raises and its queue.</summary>
    private bool _frontPending;

    /// <summary><see cref="TryAgain"/> came during a raise: the outer call does it after its own raises, its queue and a pending front.</summary>
    private bool _triesPending;

    private bool _disposed;

    private bool _raiserDisposed;

    /// <summary>The walk under way stopped for a <c>Dispose</c>, a latch or a withdrawal made during its raise: the call raises nothing more.</summary>
    private bool _halted;

    /// <summary>The withdrawals that removed an entry, counted, so that a walk can tell one made during its raise.</summary>
    private int _withdrawals;

    /// <summary>When the wait began (the clock's timestamp); null while no wait is under way.</summary>
    private long? _waitBegan;

    /// <summary>The wait's budget used: its time in front so far.</summary>
    private TimeSpan _spent;

    /// <summary>During a wait, the timestamp of the last read that found the window in front; null when the last read did not.</summary>
    private long? _frontSince;

    /// <summary>A raise of this backend has been consulted: the guard is off.</summary>
    private bool _consultSeen;

    /// <summary>The guard has tripped: every text is raised once from now on.</summary>
    private bool _guardTripped;

    /// <summary>The raiser's <see cref="ISpeechRaiser.SenderContacts"/> read just before the raise under way.</summary>
    private int _contactsBefore;

    /// <summary>The raiser's <see cref="ISpeechRaiser.SenderContacts"/> read just before the last raise not consulted of the wait under way; null before one, and from the wait's end.</summary>
    private int? _guardBaseline;

    /// <summary>A handler of <see cref="FrontGained"/> threw: its Warning is written, and nothing is passed on from then on.</summary>
    private bool _frontHandlerFailed;

    /// <summary>The last read of the front found the window in front (15.10.2, 2.6); false before the first read.</summary>
    private bool _lastReadInFront;

    /// <summary>The looks that found no delivery after a partial consult, in the backend's life (15.10.2, 2.5).</summary>
    private int _undeliveredLooks;

    /// <summary>The bound is met (15.10.2, 2.5): a partial consult ends a start text at its raise, and no count is read before a raise.</summary>
    private bool _boundMet;

    /// <summary>
    /// A backend over <paramref name="raiser"/>, writing to <paramref name="log"/>; <paramref name="clock"/>
    /// times the wait's budget (<see cref="TimeProvider.System"/> when null). It follows the raiser's
    /// <see cref="ISpeechRaiser.FrontGained"/> from now until its <see cref="Dispose"/> (D487).
    /// </summary>
    public RuledSpeechBackend(ISpeechRaiser raiser, IAppLog log, TimeProvider? clock = null)
    {
        ArgumentNullException.ThrowIfNull(raiser);
        ArgumentNullException.ThrowIfNull(log);
        _raiser = raiser;
        _log = log;
        _clock = clock ?? TimeProvider.System;
        _raiser.FrontGained += OnRaiserFrontGained;
    }

    /// <summary>The backend has latched; never false again once true.</summary>
    public bool IsBroken => _latched is not null;

    /// <summary>
    /// A wait for a client's consultation is under way or a start text awaits the look at its delivery,
    /// and the last read found the window in front (15.8.2, 15.10.2's 2.6); false after
    /// <see cref="Dispose"/> or a latch.
    /// </summary>
    public bool IsWaitingForClient => !_disposed && _latched is null && _lastReadInFront && (_waitBegan is not null || AnyAwaiting());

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
    /// The window was activated and has given the focus back: with a list, the window read again; in
    /// front, the guard, then the cap's check, else the front's walk (kept texts raised again, an
    /// awaiting text looked at, ended when its delivery is seen and else stopping the walk, what is held
    /// raised, in order; 15.10.2), and a Debug line with the raises made; not in front, the list back in
    /// the hold. A raise that fails latches the backend and raises nothing more.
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
    /// One try (15.8.2, 15.10.2): nothing with neither a wait under way nor a start text awaiting its
    /// look; not in front, the list back in the hold; in front, the guard, the cap's check and the try's
    /// walk, which looks at an awaiting text, without <see cref="CameToFront"/>'s line.
    /// </summary>
    public void TryAgain()
    {
        if (_disposed || _latched is not null || (_waitBegan is null && !AnyAwaiting()))
        {
            return;
        }

        if (_raising)
        {
            _triesPending = true;
            return;
        }

        try
        {
            DoTry();
            FinishCall();
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// One withdrawal (15.8.2, "Withdrawn"; the lead's ruling A): every entry of each of
    /// <paramref name="activityIds"/>, unraised, kept or awaiting, and every request of it queued behind a
    /// raise under way, removed at once with a Debug line each, the activities in the order given; then the
    /// wait ended when no kept or awaiting entry is left. A withdrawal made between calls, not during a
    /// raise, that removed something and leaves no kept or awaiting entry (15.10.2's 2.8) and a list that
    /// is not empty then reads the window, in the same
    /// call frame as an <c>Announce</c>'s: in front the list is walked as an <c>Announce</c> walks it, so
    /// that what waited behind the withdrawn texts is raised once (no try would come to raise it); not in
    /// front it goes back to the hold, as at every read. A withdrawal made during a raise walks nothing:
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
        SettleWait();

        // During a raise the walk under way reads the list again after it; a kept entry left keeps the
        // wait, and an awaiting one its look (15.10.2, 2.8; the reviewer's F4), whose tries reach what
        // waits behind it; an empty list has nothing to raise.
        if (_raising || _waitBegan is not null || _list.Count == 0 || AnyAwaiting())
        {
            return;
        }

        try
        {
            if (ReadFront() == true)
            {
                Walk(WalkKind.Announce);
                SettleWait();
            }

            FinishCall();
        }
        finally
        {
            EndCall();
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
            LogWithdrawn(entry.Request, entry.Raises);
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
            LogWithdrawn(request, 0);
        }

        return removed;
    }

    /// <summary>
    /// Leaves the raiser's <see cref="ISpeechRaiser.FrontGained"/> (D487), drops the list, the queue and
    /// the wait, with nothing logged, and disposes the raiser once, after the raise under way if any (the
    /// backend never destroys the speech window beneath its own raise; Windows may, with a parent that a
    /// nested job closed); never throws.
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
        _triesPending = false;
        EndWait();
        if (!_raising)
        {
            DisposeRaiser();
        }
    }

    /// <summary>Rules 4 to 6 for one request, which rules 1 to 3 have let through.</summary>
    private SpeechOutcome Process(SpeechRequest request)
    {
        // Rule 4: a request not of processing All takes the place of its activity's entries, unraised or kept.
        if (request.Processing != SpeechProcessing.All
            && _list.RemoveAll(entry => string.Equals(entry.Request.ActivityId, request.ActivityId, StringComparison.Ordinal)) > 0)
        {
            SettleWait();
        }

        // Rule 5: the read puts the list back in the hold when the window is not in front.
        switch (ReadFront())
        {
            case null:
                return Stopped();
            case false when request.WaitsForFront:
                _list.Add(new Entry(request) { Held = true });
                if (_list.Count > HeldLimit)
                {
                    _list.RemoveRange(0, _list.Count - HeldLimit);
                    SettleWait();
                }

                _log.Debug($"speech: {request.ActivityId}: held until the window is in front, {request.Text.Length} characters.");
                return SpeechOutcome.Held;
            case false:
                _log.Debug($"speech: {request.ActivityId}: not raised, the window is not in front.");
                return SpeechOutcome.NotInFront;
        }

        // Rule 6: at the list's end, the list walked as an Announce walks it.
        var entry = new Entry(request);
        _list.Add(entry);
        Walk(WalkKind.Announce);
        SettleWait();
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

    /// <summary><see cref="CameToFront"/>'s work: with a list, the window read; in front, the try's walk and the line.</summary>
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

        var raises = TryInFront(WalkKind.Front);
        _log.Debug($"speech: the window is in front; {raises} held raised.");
    }

    /// <summary>
    /// <see cref="TryAgain"/>'s work, for a try made at once or one that came during a raise: with a
    /// wait under way or a start text awaiting its look, the window read; in front, the try's walk.
    /// </summary>
    private void DoTry()
    {
        if (_waitBegan is null && !AnyAwaiting())
        {
            return;
        }

        if (ReadFront() != true)
        {
            return;
        }

        TryInFront(WalkKind.Try);
    }

    /// <summary>
    /// A try or a front in front (15.8.2): the guard; then, with the wait's budget spent, one last try,
    /// the start texts still in the list dropped with a line each, the wait ended and the rest raised once;
    /// else the walk of <paramref name="kind"/>, a try's or a front's. Answers the raises made.
    /// </summary>
    private int TryInFront(WalkKind kind)
    {
        Guard();
        if (_disposed || _latched is not null)
        {
            return 0;
        }

        if (_waitBegan is not null && _spent >= ClientWaitLimit)
        {
            // The last try.
            var raises = Walk(WalkKind.LastTry);
            if (_halted)
            {
                SettleWait();
                return raises;
            }

            DropAtTheLimit();
            raises += Walk(WalkKind.LastTry);
            SettleWait();
            return raises;
        }

        var made = Walk(kind);
        SettleWait();
        return made;
    }

    /// <summary>
    /// The list walked from its start (15.8.2, 15.10.2), its entries taken by index from the live list
    /// and the backend's state read again after each raise and each look: an unraised entry is raised; a
    /// kept one is raised again by a try's or a front's walk and stops an <c>Announce</c>'s unraised; an
    /// awaiting one stops an <c>Announce</c>'s walk, and is looked at by the others
    /// (<see cref="LookAt"/>): ended, the walk goes on; found not delivered, it is raised again; else
    /// the walk stops. A raise that ends its entry goes on to the next one; a kept or awaiting entry, a
    /// <c>Dispose</c>, a latch or a withdrawal made during the raise stops the walk. Answers the raises
    /// whose HRESULT was non-negative.
    /// </summary>
    private int Walk(WalkKind kind)
    {
        _halted = false;
        var raises = 0;
        var index = 0;
        while (index < _list.Count)
        {
            if (_disposed || _latched is not null)
            {
                _halted = true;
                break;
            }

            var entry = _list[index];
            if (entry.Awaiting)
            {
                var look = LookAt(entry, kind);
                if (look == LookOutcome.Ended)
                {
                    // The entry left the list: the next one is at its index.
                    continue;
                }

                if (look == LookOutcome.Stop)
                {
                    break;
                }
            }
            else if (entry.Raises > 0 && kind == WalkKind.Announce)
            {
                break;
            }

            var (raised, stop) = RaiseEntry(entry, kind);
            if (raised)
            {
                raises++;
            }

            if (stop)
            {
                break;
            }

            // The entry ended and left the list: the next one is at its index in the live list.
            var at = _list.IndexOf(entry);
            if (at >= 0)
            {
                index = at + 1;
            }
        }

        return raises;
    }

    /// <summary>
    /// One entry's raise and what follows it (15.8.2, "At each raise"; 15.10.2, 2.3): whether a raise
    /// answered a non-negative HRESULT, and whether the walk stops here. Before a start text's raise,
    /// while the guard has not tripped and the bound is not met, the sender's contacts are read once:
    /// the count a look compares with, and the guard's. A start text's partial consult awaits its look,
    /// with no line, and stops the walk, but in the bound's mode, once the guard has tripped, and at the
    /// last try, where it ends the text at its raise as built.
    /// </summary>
    private (bool Raised, bool Stop) RaiseEntry(Entry entry, WalkKind kind)
    {
        var request = entry.Request;
        var guarded = request.SaidUntilConsulted && !_consultSeen && !_guardTripped;
        int? contactsBefore = null;
        if (request.SaidUntilConsulted && !_guardTripped && !_boundMet)
        {
            if (ReadContacts() is not { } contacts)
            {
                _halted = true;
                return (false, true);
            }

            _contactsBefore = contacts;
            contactsBefore = contacts;
        }

        // The wait as it was before the raise: a Dispose made during the raise ends it, and the line of a
        // raise that ended its text at a try of that wait still says so (the rules' reader's N1).
        var waitBegan = _waitBegan;
        var withdrawals = _withdrawals;
        entry.Awaiting = false;
        if (Raise(request) is not { } result)
        {
            _halted = true;
            return (false, true);
        }

        var raisedAt = _clock.GetTimestamp();
        if (result.Consulted)
        {
            _consultSeen = true;
        }

        // As built: a consulted raise ends its text, and so does any raise of a request without the mark
        // or once the guard has tripped. Amended (15.10.2, 2.1 and 2.3): a start text's partial consult
        // awaits its look instead, while the guard has not tripped and the bound is not met (the count
        // before the raise was read), but at the last try, after which no look comes.
        var endsAsBuilt = result.Consulted || !request.SaidUntilConsulted || _guardTripped;
        var awaits = request.SaidUntilConsulted
            && result.Consulted
            && !HasDeliveryCalls(result.Calls)
            && contactsBefore is not null
            && kind != WalkKind.LastTry;
        var ends = endsAsBuilt && !awaits;

        // Closed during the raise (a nested job that closed the window): the list is gone; a raise that
        // ended its text as built is said so, a partial consult among them (a disposed backend never
        // looks), and nothing more is raised.
        if (_disposed)
        {
            if (endsAsBuilt)
            {
                entry.Raises++;
                entry.EndedByItsRaise = true;
                LogEnded(entry, result, waitBegan);
            }

            _halted = true;
            return (true, true);
        }

        // Withdrawn during its raise: neither kept nor counted, no wait, and nothing more raised.
        if (!_list.Contains(entry))
        {
            _halted = true;
            return (true, true);
        }

        entry.Raises++;
        entry.Held = false;
        var withdrawnDuring = _withdrawals != withdrawals;
        if (ends)
        {
            _list.Remove(entry);
            entry.EndedByItsRaise = true;
            LogEnded(entry, result, waitBegan);
            _halted = withdrawnDuring;
            return (true, withdrawnDuring);
        }

        // Awaiting (15.10.2, 2.2 and 2.3): a partial consult keeps the count read before it, its end, its
        // result, and its time after the wait under way as it began, for the look; no line; the walk stops,
        // so that no later text is said before it.
        if (awaits)
        {
            entry.Awaiting = true;
            entry.ContactsBefore = contactsBefore.GetValueOrDefault();
            entry.RaisedAt = raisedAt;
            entry.Last = result;
            entry.AfterWaitMs = waitBegan is { } began ? WholeMilliseconds(_clock.GetElapsedTime(began, raisedAt)) : null;
            _halted = withdrawnDuring;
            return (true, true);
        }

        // Kept: a start text whose raise was not consulted stops the walk, so that no later text is
        // said before it; the wait begins when none is under way.
        if (guarded)
        {
            _guardBaseline = _contactsBefore;
        }

        if (entry.Raises == 1)
        {
            _log.Debug(string.Create(
                CultureInfo.InvariantCulture,
                $"speech: {request.ActivityId}: not consulted at try 1, {request.Text.Length} characters, {request.Processing}, hr=0x{result.HResult:X8} ({Letters(result.Calls)}); said again until a raise is consulted, for at most {ClientWaitLimit.TotalSeconds} s in front."));
        }

        if (_waitBegan is null)
        {
            BeginWait(_clock.GetTimestamp());
        }

        _halted = withdrawnDuring;
        return (true, true);
    }

    /// <summary>
    /// The look at an awaiting entry (15.10.2, 2.4), by the walk of <paramref name="kind"/>. An
    /// <c>Announce</c>'s walk never looks. At the last try the entry ends with its consulted line, with no
    /// read. Else, in front, the entry's stay in the hold ends and the sender's contacts are read once (a
    /// read that throws latches): above the count read before its raise, its delivery is seen and it
    /// ends with its raise's line; not above it, at a try's look <see cref="DeliveryWait"/> or more after
    /// the raise, the look is counted for the bound, which may end the entry; else the "not delivered"
    /// line, the wait begun, dated at the end of that raise, when none is under way, and the entry kept,
    /// to be raised again. Otherwise it still awaits.
    /// </summary>
    private LookOutcome LookAt(Entry entry, WalkKind kind)
    {
        if (kind == WalkKind.Announce)
        {
            return LookOutcome.Stop;
        }

        if (kind == WalkKind.LastTry)
        {
            EndAwaiting(entry);
            return LookOutcome.Ended;
        }

        entry.Held = false;
        if (ReadContacts() is not { } contacts)
        {
            _halted = true;
            return LookOutcome.Stop;
        }

        if (contacts > entry.ContactsBefore)
        {
            EndAwaiting(entry);
            return LookOutcome.Ended;
        }

        if (kind != WalkKind.Try || _clock.GetElapsedTime(entry.RaisedAt) < DeliveryWait)
        {
            return LookOutcome.Stop;
        }

        _undeliveredLooks++;
        if (_undeliveredLooks >= UndeliveredConsultLimit)
        {
            if (!_boundMet)
            {
                _boundMet = true;
                _log.Warning(string.Create(
                    CultureInfo.InvariantCulture,
                    $"speech: the speech window was not contacted after {UndeliveredConsultLimit} consulted raises; a start text ends at its consulted raise from now on."));
            }

            EndAwaiting(entry);
            return LookOutcome.Ended;
        }

        var request = entry.Request;
        _log.Debug(string.Create(
            CultureInfo.InvariantCulture,
            $"speech: {request.ActivityId}: not delivered at try {entry.Raises}, {request.Text.Length} characters, {request.Processing}, hr=0x{entry.Last.HResult:X8} ({Letters(entry.Last.Calls)}); said again."));
        entry.Awaiting = false;
        if (_waitBegan is null)
        {
            BeginWait(entry.RaisedAt);
        }

        return LookOutcome.RaiseAgain;
    }

    /// <summary>An awaiting entry ends (15.10.2, 2.4 to 2.6): out of the list, with the line of its stored raise, consulted.</summary>
    private void EndAwaiting(Entry entry)
    {
        _list.Remove(entry);
        entry.Awaiting = false;
        WriteEnded(entry.Request, entry.Last, entry.Raises, entry.AfterWaitMs);
    }

    /// <summary>
    /// The guard (15.8.2): while no raise has been consulted and a wait is under way, after a raise not
    /// consulted, the sender's contacts above the value read just before that raise trip it, once: one
    /// Warning, the kept entries dropped, and every text raised once from then on. With no wait under
    /// way it reads nothing (the lead's ruling on O1): a contact after a wait has ended trips nothing.
    /// </summary>
    private void Guard()
    {
        if (_waitBegan is null || _consultSeen || _guardTripped || _guardBaseline is not { } baseline)
        {
            return;
        }

        if (ReadContacts() is not { } contacts || contacts <= baseline)
        {
            return;
        }

        _guardTripped = true;
        var dropped = _list.RemoveAll(entry => entry.Raises > 0);
        _log.Warning(string.Create(
            CultureInfo.InvariantCulture,
            $"speech: the speech window was contacted after a raise that was not consulted; each text is raised once from now on, {dropped} kept dropped."));
        SettleWait();
    }

    /// <summary>At the cap, after the last try: every start text still in the list dropped, kept or waiting behind a kept one, a Debug line each, and the wait ended.</summary>
    private void DropAtTheLimit()
    {
        var inFront = WholeMilliseconds(_spent);
        for (var index = 0; index < _list.Count;)
        {
            var entry = _list[index];
            if (!entry.Request.SaidUntilConsulted)
            {
                index++;
                continue;
            }

            _list.RemoveAt(index);
            _log.Debug(string.Create(
                CultureInfo.InvariantCulture,
                $"speech: {entry.Request.ActivityId}: dropped, {entry.Request.Text.Length} characters: no raise consulted in {inFront} ms in front, {entry.Raises} tries."));
        }

        EndWait();
    }

    /// <summary>
    /// The list back in the hold (15.8.2, "The front lost"): each entry that waits for the front stays,
    /// a kept one with the "held" line once; each that does not is dropped, with the "not raised" line.
    /// </summary>
    private void BackToHold()
    {
        for (var index = 0; index < _list.Count;)
        {
            var entry = _list[index];
            if (!entry.Request.WaitsForFront)
            {
                _list.RemoveAt(index);
                _log.Debug($"speech: {entry.Request.ActivityId}: not raised, the window is not in front.");
                continue;
            }

            if (entry.Raises > 0 && !entry.Held)
            {
                entry.Held = true;
                _log.Debug($"speech: {entry.Request.ActivityId}: held until the window is in front, {entry.Request.Text.Length} characters.");
            }

            index++;
        }

        SettleWait();
    }

    /// <summary>
    /// After the outer call's own raises: the requests queued during them (rule 3), then a
    /// <see cref="CameToFront"/>, then a <see cref="TryAgain"/> that came during them, each read against the
    /// backend's state again; once it is disposed or latched, nothing more is raised and what is left is
    /// dropped.
    /// </summary>
    private void FinishCall()
    {
        while (true)
        {
            if (_disposed || _latched is not null)
            {
                _queued.Clear();
                _frontPending = false;
                _triesPending = false;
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

            if (_triesPending)
            {
                _triesPending = false;
                DoTry();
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

    /// <summary>The line of a raise that ended its entry (15.8.2's log): consulted, at a try of the wait under way as the raise began (<paramref name="waitBegan"/>) or with none, or not consulted.</summary>
    private void LogEnded(Entry entry, RaiseResult result, long? waitBegan) =>
        WriteEnded(
            entry.Request,
            result,
            entry.Raises,
            waitBegan is { } began ? WholeMilliseconds(_clock.GetElapsedTime(began)) : null);

    /// <summary>
    /// The line of a raise that ended its text (15.8.2's log), written at the raise or, for a partial
    /// consult, at the look that ends it, from the stored raise (15.10.2, 2.4): consulted, at try
    /// <paramref name="tries"/>, <paramref name="afterWaitMs"/> ms after the wait under way as the raise
    /// began, or with none; or not consulted.
    /// </summary>
    private void WriteEnded(SpeechRequest request, RaiseResult result, int tries, long? afterWaitMs)
    {
        var head = $"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x{result.HResult:X8}";
        if (!result.Consulted)
        {
            _log.Debug($"{head}, not consulted ({Letters(result.Calls)}).");
        }
        else if (afterWaitMs is { } milliseconds)
        {
            _log.Debug(string.Create(
                CultureInfo.InvariantCulture,
                $"{head}, consulted ({Letters(result.Calls)}) at try {tries}, {milliseconds} ms after the wait began."));
        }
        else
        {
            _log.Debug($"{head}, consulted ({Letters(result.Calls)}).");
        }
    }

    private void LogWithdrawn(SpeechRequest request, int tries) =>
        _log.Debug(string.Create(CultureInfo.InvariantCulture, $"speech: {request.ActivityId}: withdrawn, {request.Text.Length} characters, {tries} tries."));

    /// <summary>
    /// The raiser's <c>IsInFront</c>, the one read of the front (15.8.2): during a wait a read that finds
    /// the window in front adds the time since the last read that found it so to the budget; a read that
    /// finds it not in front stops the adding and puts the list back in the hold. Null when it threw and
    /// latched the backend.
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

        _lastReadInFront = inFront;
        if (inFront)
        {
            if (_waitBegan is not null)
            {
                var now = _clock.GetTimestamp();
                if (_frontSince is { } since)
                {
                    _spent += _clock.GetElapsedTime(since, now);
                }

                _frontSince = now;
            }
        }
        else
        {
            _frontSince = null;
            BackToHold();
        }

        return inFront;
    }

    /// <summary>The raiser's <see cref="ISpeechRaiser.SenderContacts"/>; null when it threw and latched the backend.</summary>
    private int? ReadContacts()
    {
        try
        {
            return _raiser.SenderContacts;
        }
        catch (Exception exception)
        {
            Latch(SpeechOutcome.Failed, $"speech: the raiser's SenderContacts failed ({exception.GetType().Name}){LiveRegionsSpeak}", exception);
            return null;
        }
    }

    /// <summary>
    /// The wait begins (15.8.2, 15.10.2's 2.6), in front, dated at <paramref name="dated"/>: at a start
    /// text's raise not consulted, its end; at a try's look that found no delivery, the end of the
    /// undelivered raise, so that "ms after the wait began" means the same in both. Its budget starts
    /// from naught and adds time in front from now, the read that found the window in front having just
    /// been made.
    /// </summary>
    private void BeginWait(long dated)
    {
        _waitBegan = dated;
        _frontSince = _clock.GetTimestamp();
        _spent = TimeSpan.Zero;
    }

    /// <summary>A start text awaits the look at its delivery (15.10.2, 2.2).</summary>
    private bool AnyAwaiting() => _list.Exists(entry => entry.Awaiting);

    /// <summary>
    /// A consulted raise has a delivery's calls (15.10.2, 2.1; ruling 125's 10.2 (a)):
    /// <see cref="DeliveryCalls"/> calls or more after the first <c>GetHostRawElementProvider</c>,
    /// "+{more}" counted as that many; fewer is a partial consult.
    /// </summary>
    private static bool HasDeliveryCalls(string calls) => CallsAfterFirstHost(calls) >= DeliveryCalls;

    /// <summary>The calls after the first H of <paramref name="calls"/>, the letters and "+{more}"; 0 with no H.</summary>
    private static long CallsAfterFirstHost(string calls)
    {
        var first = calls.IndexOf('H', StringComparison.Ordinal);
        if (first < 0)
        {
            return 0;
        }

        var after = calls.AsSpan(first + 1);
        var plus = after.IndexOf('+');
        if (plus < 0)
        {
            return after.Length;
        }

        return int.TryParse(after[(plus + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out var more)
            ? (long)plus + more
            : after.Length;
    }

    /// <summary>The wait ends when no kept or awaiting entry is left.</summary>
    private void SettleWait()
    {
        if (_waitBegan is not null && !_list.Exists(entry => entry.Raises > 0))
        {
            EndWait();
        }
    }

    /// <summary>The wait ends: its budget, and the guard's value read before its last raise not consulted, go with it (the lead's ruling on O1).</summary>
    private void EndWait()
    {
        _waitBegan = null;
        _frontSince = null;
        _spent = TimeSpan.Zero;
        _guardBaseline = null;
    }

    /// <summary>What a call answers when it stopped short of its request's raise: the latch's outcome, or <see cref="SpeechOutcome.NoBackend"/> once disposed.</summary>
    private SpeechOutcome Stopped() =>
        _latched ?? (_disposed ? SpeechOutcome.NoBackend : SpeechOutcome.Failed);

    /// <summary>Latches the backend once: nothing is raised from now on, the list, the queue and the wait are dropped, and one Warning is written.</summary>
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
        _triesPending = false;
        EndWait();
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

    private static long WholeMilliseconds(TimeSpan span) => (long)span.TotalMilliseconds;

    /// <summary>Which call walks the list (15.10.2, 2.8): what it does at a kept entry and at an awaiting one.</summary>
    private enum WalkKind
    {
        /// <summary>An <c>Announce</c>'s or a withdrawal's walk: a kept or awaiting entry stops it, and it never looks.</summary>
        Announce,

        /// <summary><see cref="CameToFront"/>'s: a kept entry raised again; at an awaiting one a look that may conclude "delivered" alone.</summary>
        Front,

        /// <summary>A try's: a kept entry raised again; at an awaiting one a look that may conclude "delivered" or, <see cref="DeliveryWait"/> after its raise, "not delivered".</summary>
        Try,

        /// <summary>The last try's, at the cap: an awaiting entry ended with its consulted line, with no read; a kept one raised once more, a partial consult ending it at its raise.</summary>
        LastTry,
    }

    /// <summary>What a look concluded (15.10.2, 2.4).</summary>
    private enum LookOutcome
    {
        /// <summary>The entry still awaits, or the read threw and latched the backend: the walk stops.</summary>
        Stop,

        /// <summary>The entry ended and left the list (its delivery seen, the bound met, the cap): the walk goes on.</summary>
        Ended,

        /// <summary>No delivery: the entry is kept, to be raised again in the same walk.</summary>
        RaiseAgain,
    }

    /// <summary>
    /// One request of the list (15.10.2, 2.2): unraised while <see cref="Raises"/> is 0; awaiting while
    /// its last raise was a partial consult whose look has not decided it; kept once raised otherwise and
    /// not ended.
    /// </summary>
    private sealed class Entry(SpeechRequest request)
    {
        public SpeechRequest Request { get; } = request;

        /// <summary>Its raises so far; a kept or awaiting entry's tries.</summary>
        public int Raises { get; set; }

        /// <summary>Its "held" line is written for its stay in the hold under way.</summary>
        public bool Held { get; set; }

        /// <summary>A raise of it ended it (consulted, or raised once).</summary>
        public bool EndedByItsRaise { get; set; }

        /// <summary>Its last raise was a partial consult, and no look has decided it yet (15.10.2, 2.2).</summary>
        public bool Awaiting { get; set; }

        /// <summary>The sender's contacts read just before its partial consult's raise: the count its look compares with.</summary>
        public int ContactsBefore { get; set; }

        /// <summary>The end of its partial consult's raise (the clock's timestamp).</summary>
        public long RaisedAt { get; set; }

        /// <summary>Its partial consult's result: its HRESULT and its letters, for its lines.</summary>
        public RaiseResult Last { get; set; }

        /// <summary>The clock's milliseconds from the wait's begin to its partial consult's end, when a wait was under way as that raise began; else null.</summary>
        public long? AfterWaitMs { get; set; }
    }
}
