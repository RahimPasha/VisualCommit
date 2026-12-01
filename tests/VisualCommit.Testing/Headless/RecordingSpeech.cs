using Avalonia.Controls;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;

namespace VisualCommit.Testing.Headless;

/// <summary>
/// Every request a window's controls make, in order (D474 (2); docs/phase-8a-design.md 15.1.6):
/// says nothing and applies none of the Windows backend's rules, which <c>RuledSpeechBackendTests</c>
/// holds. Put in by <c>AppSession.Start</c>'s <c>speech</c>, <see cref="ShellDriver.Start"/>'s
/// <c>speech</c>, <see cref="ShellDriver.RecordSpeech"/> or <see cref="On"/>. UI thread alone.
/// </summary>
public sealed class RecordingSpeech : ISpeechBackend
{
    private readonly List<SpeechRequest> _requests = [];

    private readonly List<string> _withdrawn = [];

    /// <summary><see cref="FrontGained"/>'s handlers.</summary>
    private Action? _frontGained;

    /// <summary>A recorder put in as <paramref name="window"/>'s backend (<see cref="Speech.UseBackend"/>), in place of the one it had.</summary>
    public static RecordingSpeech On(TopLevel window)
    {
        ArgumentNullException.ThrowIfNull(window);
        var recorder = new RecordingSpeech();
        Speech.UseBackend(window, recorder);
        return recorder;
    }

    /// <summary>Every request so far, the oldest first.</summary>
    public IReadOnlyList<SpeechRequest> Requests => _requests;

    /// <summary>How many requests have come: a mark for <see cref="Since"/>.</summary>
    public int Count => _requests.Count;

    /// <summary>The last request; throws when none has come.</summary>
    public SpeechRequest Last => _requests.Count > 0 ? _requests[^1] : throw new InvalidOperationException("No request has come.");

    /// <summary>The activities withdrawn (<see cref="Withdraw"/>), in order: each call's ids in the order given.</summary>
    public IReadOnlyList<string> Withdrawn => _withdrawn;

    /// <summary>How many times <see cref="Withdraw"/> was called: a screen's hide is one call (the lead's ruling A).</summary>
    public int WithdrawCalls { get; private set; }

    /// <summary>False, unless a test sets it: then <see cref="Speech"/> drops the recorder at its next read.</summary>
    public bool IsBroken { get; set; }

    /// <summary>False: the recorder keeps nothing until a client consults it, so <see cref="Speech"/> arms no tries for it.</summary>
    public bool IsWaitingForClient => false;

    /// <summary>Whether <see cref="Dispose"/> has run: the window closed, or the recorder was replaced or dropped.</summary>
    public bool IsDisposed { get; private set; }

    /// <summary>How many handlers <see cref="FrontGained"/> has now: <see cref="Speech"/>'s one while the recorder is a window's backend.</summary>
    public int FrontGainedHandlers => _frontGained?.GetInvocationList().Length ?? 0;

    /// <summary>Never raised by the recorder itself: a test raises it with <see cref="RaiseFrontGained"/>.</summary>
    public event Action? FrontGained
    {
        add => _frontGained += value;
        remove => _frontGained -= value;
    }

    /// <summary>Raises <see cref="FrontGained"/> on the calling thread, the UI thread, as a raiser's window procedure would (D487).</summary>
    public void RaiseFrontGained()
    {
        Dispatcher.UIThread.VerifyAccess();
        _frontGained?.Invoke();
    }

    /// <summary>The requests that came after <paramref name="mark"/> (a <see cref="Count"/> read before).</summary>
    public IReadOnlyList<SpeechRequest> Since(int mark)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mark);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(mark, _requests.Count);
        return _requests.Skip(mark).ToList();
    }

    /// <summary>The requests of one activity (<see cref="SpeechActivities"/>), in order.</summary>
    public IReadOnlyList<SpeechRequest> Of(string activityId) =>
        _requests.Where(request => request.ActivityId == activityId).ToList();

    /// <summary>Records <paramref name="request"/>; <see cref="SpeechOutcome.Raised"/>.</summary>
    public SpeechOutcome Announce(SpeechRequest request)
    {
        Dispatcher.UIThread.VerifyAccess();
        _requests.Add(request);
        return SpeechOutcome.Raised;
    }

    /// <summary>Nothing: the recorder holds nothing for the front.</summary>
    public void CameToFront()
    {
    }

    /// <summary>Nothing: the recorder keeps nothing to try again.</summary>
    public void TryAgain()
    {
    }

    /// <summary>
    /// Records <paramref name="activityIds"/> in <see cref="Withdrawn"/>, in the order given; a null list
    /// is ignored, neither recorded nor counted, as <see cref="ISpeechBackend.Withdraw"/> says.
    /// </summary>
    public void Withdraw(IReadOnlyList<string> activityIds)
    {
        Dispatcher.UIThread.VerifyAccess();
        if (activityIds is null)
        {
            return;
        }

        WithdrawCalls++;
        _withdrawn.AddRange(activityIds);
    }

    public void Dispose() => IsDisposed = true;
}
