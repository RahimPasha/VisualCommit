using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// What one element asks a screen reader to be told (D474 (2), docs/phase-8a-design.md 15.1.4,
/// 15.3.3): the newest request of each slot, said once after the dispatcher's turn, at
/// DispatcherPriority.Background, in the order the slots were first asked in it. Nothing is kept or
/// posted while the source's window has no working backend (<see cref="Speech.IsAnnouncing"/> false):
/// a text no backend can say is no news to keep. At the job a source that is in no window or is not
/// effectively visible says nothing. UI thread alone.
/// </summary>
/// <remarks>
/// <para>
/// The job runs at <see cref="DispatcherPriority.Background"/>, below <c>Input</c>, so that it follows
/// the turn's focus moves (<c>Loaded</c>), its layout and the graph's row update (<c>Default</c>), and
/// waits while input is pending (15.3.2). It takes the turn's slots and clears them before it says
/// anything, so an ask made from inside it, from a request's <c>said</c> for instance, goes into the
/// next turn with a job of its own. That job is said after this one's last slot also when a nested
/// message loop runs it during one of this job's raises.
/// </para>
/// <para>
/// The source's window and visibility are read at the job, after the turn's layout: a command can show
/// the element after it asked. A request not said there, because its source has left its window or is
/// hidden, does not call its <c>said</c>: it was not passed to <see cref="Speech.Announce"/>, and an
/// element that marks its news told in <c>said</c> keeps it untold.
/// </para>
/// </remarks>
public sealed class SpeechTurn
{
    private readonly Visual _source;

    /// <summary>The turn's slots, in the order they were first asked in it, each with its newest request.</summary>
    private readonly List<Slot> _slots = [];

    /// <summary>The turn's job is posted and has not run yet.</summary>
    private bool _posted;

    /// <summary>A job is saying its turn's slots now.</summary>
    private bool _saying;

    /// <summary>The next turn's job ran inside the one saying (a nested message loop): it is posted again once that one has said all.</summary>
    private bool _owed;

    public SpeechTurn(Visual source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    /// <summary>
    /// Keeps <paramref name="request"/> as the slot's newest, and posts the turn's job if none is
    /// posted; the job calls <paramref name="said"/>, if given, once it has passed the request to
    /// <see cref="Speech.Announce"/>, whatever the outcome. A request taken back or replaced in the slot
    /// never calls its <paramref name="said"/>. While the source's window has no working backend
    /// (<see cref="Speech.IsAnnouncing"/> false), keeps nothing and calls <paramref name="said"/> at
    /// once, if given.
    /// </summary>
    public void Ask(string slot, SpeechRequest request, Action? said = null)
    {
        ArgumentNullException.ThrowIfNull(slot);
        if (!Speech.IsAnnouncing(_source))
        {
            said?.Invoke();
            return;
        }

        var index = _slots.FindIndex(kept => string.Equals(kept.Name, slot, StringComparison.Ordinal));
        if (index >= 0)
        {
            _slots[index] = new Slot(slot, request, said);
        }
        else
        {
            _slots.Add(new Slot(slot, request, said));
        }

        if (!_posted)
        {
            _posted = true;
            Dispatcher.UIThread.Post(Say, DispatcherPriority.Background);
        }
    }

    /// <summary>Takes back what the slot asked in this turn.</summary>
    public void Drop(string slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        Dispatcher.UIThread.VerifyAccess();
        _slots.RemoveAll(kept => string.Equals(kept.Name, slot, StringComparison.Ordinal));
    }

    /// <summary>The slot holds a request of this turn that the job has not said yet.</summary>
    public bool Holds(string slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        Dispatcher.UIThread.VerifyAccess();
        return _slots.Exists(kept => string.Equals(kept.Name, slot, StringComparison.Ordinal));
    }

    /// <summary>
    /// The turn's job: each slot's request, in order, when the source is in its window and shown. A
    /// job that runs while another is saying (a dispatcher job run in a nested message loop during a
    /// raise) says nothing then: it is posted again when that one has said its last slot, so that a
    /// turn's slots are never said around the next turn's (a title and a body of two states, 15.1.4's
    /// G2).
    /// </summary>
    private void Say()
    {
        if (_saying)
        {
            // _posted stays true: an ask made meanwhile joins the turn this owed job will say.
            _owed = true;
            return;
        }

        _posted = false;
        if (_slots.Count == 0)
        {
            return;
        }

        var slots = _slots.ToList();
        _slots.Clear();
        if (TopLevel.GetTopLevel(_source) is null || !_source.IsEffectivelyVisible)
        {
            return;
        }

        _saying = true;
        try
        {
            foreach (var slot in slots)
            {
                Speech.Announce(_source, slot.Request);
                slot.Said?.Invoke();
            }
        }
        finally
        {
            _saying = false;
            if (_owed)
            {
                _owed = false;
                Dispatcher.UIThread.Post(Say, DispatcherPriority.Background);
            }
        }
    }

    private readonly record struct Slot(string Name, SpeechRequest Request, Action? Said);
}
