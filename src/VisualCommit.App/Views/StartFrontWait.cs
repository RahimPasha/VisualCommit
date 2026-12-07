using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace VisualCommit.App.Views;

/// <summary>How a wait for the front ended (D492).</summary>
internal enum StartFrontEnd
{
    /// <summary>A read found the window in front.</summary>
    Front,

    /// <summary>A read threw: the look runs as if the window were in front.</summary>
    ReadFailed,

    /// <summary>The window closed while it waited: no look.</summary>
    Closed,
}

/// <summary>
/// The first-run screen's start focus waiting for its window's front (D492, S2): the offers made
/// while it is on, and a dispatcher timer at Background that reads the front every
/// <see cref="FastPeriod"/> until the wait is <see cref="FastFor"/> old and every
/// <see cref="SlowPeriod"/> after, until a read finds the window in front, a read throws, or the
/// window closes; then it stops and tells its owner, once. Its lines and its schedule are public for
/// the tests (docs/phase-8a-design.md 15.14.3), since the app has no <c>InternalsVisibleTo</c>.
/// </summary>
public sealed class StartFrontWait
{
    /// <summary>Debug, at the look's read that finds the window in front (15.14.2's log).</summary>
    public const string InFrontLine = "Start focus front: the window is in front.";

    /// <summary>Info, at a read before the look that finds the window not in front, as the wait begins.</summary>
    public const string NotInFrontLine =
        "Start focus front: the window is not in front; the start focus waits for its front.";

    /// <summary>Debug, at the window's close while the wait is on.</summary>
    public const string ClosedLine =
        "Start focus front: the window closed before it came to the front.";

    private readonly Window _window;
    private readonly IWindowFront _front;
    private readonly TimeProvider _clock;
    private readonly long _began;
    private readonly Action<StartFrontWait, StartFrontEnd, Exception?> _ended;
    private readonly List<(Func<InputElement?> Target, Action Then)> _offers = [];
    private readonly DispatcherTimer _timer;
    private bool _over;

    /// <summary>
    /// A wait of <paramref name="window"/> on <paramref name="front"/>, its age read from
    /// <paramref name="clock"/>, begun now: its timer runs from here, its first read a period on, and
    /// <paramref name="ended"/> is told once how it ended. UI thread alone.
    /// </summary>
    internal StartFrontWait(
        Window window,
        IWindowFront front,
        TimeProvider clock,
        Action<StartFrontWait, StartFrontEnd, Exception?> ended)
    {
        (_window, _front, _clock, _ended) = (window, front, clock, ended);
        _began = clock.GetTimestamp();

        // This constructor starts the timer (Avalonia.Base 12.1.3, read in its IL: it adds the handler
        // and calls Start); its first tick is a period on.
        _timer = new DispatcherTimer(FastPeriod, DispatcherPriority.Background, OnTick);
        window.Closed += OnClosed;
    }

    /// <summary>The wait's period until it is <see cref="FastFor"/> old: a read every 25 ms.</summary>
    public static TimeSpan FastPeriod { get; } = TimeSpan.FromMilliseconds(25);

    /// <summary>How long the wait reads every <see cref="FastPeriod"/>: two minutes.</summary>
    public static TimeSpan FastFor { get; } = TimeSpan.FromMinutes(2);

    /// <summary>The wait's period once it is <see cref="FastFor"/> old: a read every 100 ms.</summary>
    public static TimeSpan SlowPeriod { get; } = TimeSpan.FromMilliseconds(100);

    /// <summary>The timer's period now.</summary>
    internal TimeSpan Period => _timer.Interval;

    /// <summary>The wait's age, on its clock.</summary>
    internal TimeSpan Waited => _clock.GetElapsedTime(_began);

    /// <summary>The offers that joined the wait, in the order offered.</summary>
    internal IReadOnlyList<(Func<InputElement?> Target, Action Then)> Offers => _offers;

    /// <summary>The period of a wait that has waited <paramref name="waited"/>: <see cref="FastPeriod"/> before <see cref="FastFor"/>, else <see cref="SlowPeriod"/>.</summary>
    public static TimeSpan PeriodAfter(TimeSpan waited) =>
        waited < FastFor ? FastPeriod : SlowPeriod;

    /// <summary>Info, at the read that ends the wait: its age in whole <paramref name="milliseconds"/>, invariant digits, no separator.</summary>
    public static string InFrontAfterLine(long milliseconds) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Start focus front: the window is in front after {milliseconds} ms.");

    /// <summary>Warning, at a read that throws (the look's or a tick's), <paramref name="exceptionType"/> the exception's type's name: the look runs as if the window were in front.</summary>
    public static string ReadFailedLine(string exceptionType) =>
        $"Start focus front: the foreground could not be read ({exceptionType}); "
        + "the start focus looks as if the window were in front.";

    /// <summary>An offer joins the wait: its <paramref name="target"/> and its <paramref name="then"/> wait for the look at the front.</summary>
    internal void Join(Func<InputElement?> target, Action then) => _offers.Add((target, then));

    /// <summary>A tick: the front read; in front, or a read that threw, the end; else the period for the wait's age.</summary>
    private void OnTick(object? sender, EventArgs e)
    {
        if (_over)
        {
            return;
        }

        bool inFront;
        try
        {
            inFront = _front.IsInFront;
        }
        catch (Exception exception)
        {
            End(StartFrontEnd.ReadFailed, exception);
            return;
        }

        if (inFront)
        {
            End(StartFrontEnd.Front, failure: null);
            return;
        }

        // Avalonia.Base's documentation does not say what a new Interval does to a running timer (its
        // 12.1.3 IL sets the next tick a new period from now); the timer is stopped, given it and
        // started again, which says so in the code.
        var period = PeriodAfter(Waited);
        if (period != _timer.Interval)
        {
            _timer.Stop();
            _timer.Interval = period;
            _timer.Start();
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        if (!_over)
        {
            End(StartFrontEnd.Closed, failure: null);
        }
    }

    /// <summary>The wait over: the timer stopped, the close no longer followed, and its owner told, once.</summary>
    private void End(StartFrontEnd how, Exception? failure)
    {
        _over = true;
        _timer.Stop();
        _window.Closed -= OnClosed;
        _ended(this, how, failure);
    }
}
