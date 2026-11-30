using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// The rules of the Windows backend over a raiser (D474 (2), D475; docs/phase-8a-design.md 15.1.4,
/// 15.1.8, 15.3.4), platform-neutral, so that <c>RuledSpeechBackendTests</c> holds them on every CI
/// job with a fake raiser: nothing raised while no client listens or while the window is not in
/// front; the first-run screen's requests held for the front, and nothing held while no client
/// listens; a refused or failed raise, or a raiser's answer that throws, latches the backend
/// (<see cref="IsBroken"/>); nothing it does throws.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Announce"/> applies 15.3.4's rules in their order: (1) after <see cref="Dispose"/>
/// <see cref="SpeechOutcome.NoBackend"/>, once latched the latch's outcome; (2) an empty or white text
/// <see cref="SpeechOutcome.Empty"/>; (3) a request that comes while a raise is under way (a dispatcher
/// job run in a nested message loop during the raise) is queued behind it, <see cref="SpeechOutcome.Held"/>,
/// and raised by the outer call after its own; (4) no listening client
/// <see cref="SpeechOutcome.NoClient"/>, nothing kept, and what is held dropped; (5) a request of
/// processing <see cref="SpeechProcessing.All"/> joins its activity's held requests, any other removes
/// them first, whether it is then held, said or dropped; (6) not in front: held when it waits for the
/// front (the newest <see cref="HeldLimit"/>), else <see cref="SpeechOutcome.NotInFront"/>; (7) in
/// front: what is held raised first, in order, then the request; a negative HRESULT latches
/// <see cref="SpeechOutcome.Refused"/>, an exception <see cref="SpeechOutcome.Failed"/>, each with
/// 15.1.8's Warning, once.
/// </para>
/// <para>
/// The only place where the backend can be called back is inside the raiser's
/// <see cref="ISpeechRaiser.Raise"/>. A call made there never raises: <see cref="Announce"/> queues
/// (rule 3), <see cref="CameToFront"/> is done by the outer call once its own raises and its queue are
/// done, and <see cref="Dispose"/> takes effect at once (nothing more is raised) while the raiser
/// itself is disposed when the raise under way has returned, so that the backend never destroys the
/// speech window beneath its own raise. Windows may still destroy it there: a nested job that closed
/// the window destroys the child with its parent, whose procedure cleans up, and the raiser's later
/// disposal finds no live window. A raise that fails after such a close was made moot by it and is no
/// failure of the route: it answers <see cref="SpeechOutcome.NoBackend"/>, with a Debug line, and
/// latches nothing. Before each raise the outer call reads its own state again.
/// </para>
/// <para>
/// No announced word reaches the log (15.1.8): its lines hold the activity, the text's length, the
/// processing and the HRESULT, and the exceptions they carry are the raiser's. The log is told when
/// the answer of <see cref="ClientsAreListening"/> changes, the first read included, not at each
/// request dropped for want of a client.
/// </para>
/// <para>
/// Nothing is held while no client listens (the lead's ruling of 2026-11-30, D484): every read of the
/// raiser's <c>ClientsAreListening</c> that answers false, in <see cref="Announce"/>, in
/// <see cref="CameToFront"/> or in <see cref="ClientsAreListening"/>, drops what is held. A reader that
/// starts later reads the window itself, and a held text may be of a state the screen has since left.
/// </para>
/// </remarks>
public sealed class RuledSpeechBackend : ISpeechBackend
{
    /// <summary>The most requests held for the front; the oldest goes first (15.3.4, rule 6).</summary>
    public const int HeldLimit = 8;

    /// <summary>The end of each Warning of a latch (15.1.8).</summary>
    private const string LiveRegionsSpeak = "; the window's live regions speak from now on.";

    private readonly ISpeechRaiser _raiser;

    private readonly IAppLog _log;

    /// <summary>The requests held for the front, oldest first (rule 6); dropped at every read that finds no client listening (D484).</summary>
    private readonly List<SpeechRequest> _held = [];

    /// <summary>The requests made while a raise was under way, in order (rule 3).</summary>
    private readonly List<SpeechRequest> _queued = [];

    /// <summary>The latch's outcome, <see cref="SpeechOutcome.Refused"/> or <see cref="SpeechOutcome.Failed"/>; null while the backend works.</summary>
    private SpeechOutcome? _latched;

    /// <summary>The last answer of the raiser's <c>ClientsAreListening</c>; null before the first read.</summary>
    private bool? _listening;

    /// <summary>A raise is under way: the raiser's <see cref="ISpeechRaiser.Raise"/> is on the stack.</summary>
    private bool _raising;

    /// <summary><see cref="CameToFront"/> came during a raise: the outer call does it after its own raises.</summary>
    private bool _frontPending;

    private bool _disposed;

    private bool _raiserDisposed;

    public RuledSpeechBackend(ISpeechRaiser raiser, IAppLog log)
    {
        ArgumentNullException.ThrowIfNull(raiser);
        ArgumentNullException.ThrowIfNull(log);
        _raiser = raiser;
        _log = log;
    }

    /// <summary>
    /// The raiser's answer; false after <see cref="Dispose"/> or a latch, without asking it. A raiser
    /// whose answer throws latches the backend (<see cref="SpeechOutcome.Failed"/>, one Warning), and
    /// the answer is false. A raiser's answer of false drops what is held (D484).
    /// </summary>
    public bool ClientsAreListening => !_disposed && _latched is null && ReadListening() == true;

    /// <summary>The backend has latched; never false again once true.</summary>
    public bool IsBroken => _latched is not null;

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
    /// The window was activated and has given the focus back: what is held is raised, in order, when a
    /// client listens and the window is in front; dropped when no client listens; kept when the window
    /// is not in front after all. A raise that fails latches the backend and raises nothing more.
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
            ReleaseHeld();
            FinishCall();
        }
        finally
        {
            EndCall();
        }
    }

    /// <summary>
    /// Drops what is held and queued and disposes the raiser once, after the raise under way if any
    /// (the backend never destroys the speech window beneath its own raise; Windows may, with a
    /// parent that a nested job closed); never throws.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _held.Clear();
        _queued.Clear();
        _frontPending = false;
        if (!_raising)
        {
            DisposeRaiser();
        }
    }

    /// <summary>Rules 4 to 7 for one request, which rules 1 to 3 have let through.</summary>
    private SpeechOutcome Process(SpeechRequest request)
    {
        // Rule 4: before the hold, so that a request is not kept unheard; the read has dropped what
        // was held (D484).
        switch (ReadListening())
        {
            case null:
                return Stopped();
            case false:
                return SpeechOutcome.NoClient;
        }

        // Rule 5.
        if (request.Processing != SpeechProcessing.All)
        {
            _held.RemoveAll(held => string.Equals(held.ActivityId, request.ActivityId, StringComparison.Ordinal));
        }

        // Rule 6.
        switch (ReadInFront())
        {
            case null:
                return Stopped();
            case false when request.WaitsForFront:
                _held.Add(request);
                if (_held.Count > HeldLimit)
                {
                    _held.RemoveRange(0, _held.Count - HeldLimit);
                }

                _log.Debug($"speech: {request.ActivityId}: held until the window is in front, {request.Text.Length} characters.");
                return SpeechOutcome.Held;
            case false:
                _log.Debug($"speech: {request.ActivityId}: not raised, the window is not in front.");
                return SpeechOutcome.NotInFront;
        }

        // Rule 7: what is held first, in order, then the request.
        var held = _held.ToList();
        _held.Clear();
        foreach (var earlier in held)
        {
            if (Raise(earlier) is not SpeechOutcome.Raised)
            {
                return Stopped();
            }
        }

        return Raise(request) is SpeechOutcome.Raised ? SpeechOutcome.Raised : Stopped();
    }

    /// <summary><see cref="CameToFront"/>'s work: what is held raised when a client listens and the window is in front.</summary>
    private void ReleaseHeld()
    {
        if (_held.Count == 0)
        {
            return;
        }

        // No client: the read has dropped what was held (D484); a reader started later reads the
        // window itself.
        if (ReadListening() != true)
        {
            return;
        }

        if (ReadInFront() != true)
        {
            return;
        }

        var held = _held.ToList();
        _held.Clear();
        var raised = 0;
        foreach (var request in held)
        {
            if (Raise(request) is not SpeechOutcome.Raised)
            {
                break;
            }

            raised++;
        }

        _log.Debug($"speech: the window is in front; {raised} held raised.");
    }

    /// <summary>
    /// After the outer call's own raises: the requests queued during them (rule 3), then a
    /// <see cref="CameToFront"/> that came during them, each read against the backend's state again;
    /// once it is disposed or latched, nothing more is raised and what is left is dropped.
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
                ReleaseHeld();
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
    /// One raise (rule 7): <see cref="SpeechOutcome.Raised"/> for a non-negative HRESULT; else the
    /// latch, or <see cref="SpeechOutcome.NoBackend"/> once disposed, also when the backend was
    /// disposed during this raise and the raise then failed: the close made it moot, and nothing
    /// latches or warns for a window that has gone.
    /// </summary>
    private SpeechOutcome Raise(SpeechRequest request)
    {
        if (_disposed)
        {
            return SpeechOutcome.NoBackend;
        }

        if (_latched is { } latched)
        {
            return latched;
        }

        int hr;
        _raising = true;
        try
        {
            hr = _raiser.Raise(request);
        }
        catch (Exception exception) when (_disposed)
        {
            _log.Debug($"speech: {request.ActivityId}: the window closed during the raise ({exception.GetType().Name}).");
            return SpeechOutcome.NoBackend;
        }
        catch (Exception exception)
        {
            return Latch(
                SpeechOutcome.Failed,
                $"speech: {request.ActivityId}: failed ({exception.GetType().Name}){LiveRegionsSpeak}",
                exception);
        }
        finally
        {
            _raising = false;
        }

        if (hr < 0 && _disposed)
        {
            _log.Debug($"speech: {request.ActivityId}: the window closed during the raise, hr=0x{hr:X8}.");
            return SpeechOutcome.NoBackend;
        }

        if (hr < 0)
        {
            return Latch(SpeechOutcome.Refused, $"speech: {request.ActivityId}: refused, hr=0x{hr:X8}{LiveRegionsSpeak}", exception: null);
        }

        _log.Debug($"speech: {request.ActivityId}: raised, {request.Text.Length} characters, {request.Processing}, hr=0x{hr:X8}.");
        return SpeechOutcome.Raised;
    }

    /// <summary>
    /// The raiser's <c>ClientsAreListening</c>, its changes logged; when it is false, what is held is
    /// dropped (D484); null when it threw and latched the backend.
    /// </summary>
    private bool? ReadListening()
    {
        bool listening;
        try
        {
            listening = _raiser.ClientsAreListening;
        }
        catch (Exception exception)
        {
            Latch(SpeechOutcome.Failed, $"speech: the raiser's ClientsAreListening failed ({exception.GetType().Name}){LiveRegionsSpeak}", exception);
            return null;
        }

        if (_listening != listening)
        {
            _listening = listening;
            _log.Debug(listening ? "speech: a client listens." : "speech: no client listens; requests are dropped until one does.");
        }

        if (!listening)
        {
            // Nothing is held while no client listens (D484).
            _held.Clear();
        }

        return listening;
    }

    /// <summary>The raiser's <c>IsInFront</c>; null when it threw and latched the backend.</summary>
    private bool? ReadInFront()
    {
        try
        {
            return _raiser.IsInFront;
        }
        catch (Exception exception)
        {
            Latch(SpeechOutcome.Failed, $"speech: the raiser's IsInFront failed ({exception.GetType().Name}){LiveRegionsSpeak}", exception);
            return null;
        }
    }

    /// <summary>What a call answers when it stopped short of its request's raise: the latch's outcome, or <see cref="SpeechOutcome.NoBackend"/> once disposed.</summary>
    private SpeechOutcome Stopped() =>
        _latched ?? (_disposed ? SpeechOutcome.NoBackend : SpeechOutcome.Failed);

    /// <summary>Latches the backend once: nothing is raised from now on, what is held and queued is dropped, and one Warning is written.</summary>
    private SpeechOutcome Latch(SpeechOutcome outcome, string line, Exception? exception)
    {
        if (_latched is { } already)
        {
            return already;
        }

        _latched = outcome;
        _held.Clear();
        _queued.Clear();
        _frontPending = false;
        _log.Warning(line, exception);
        return outcome;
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
}
