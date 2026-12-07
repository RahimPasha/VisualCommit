using System.Globalization;

namespace VisualCommit.App.Views;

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

    // The contract's part of the wait (design 15.14.7, item 2): its lines and its schedule. The wait
    // itself, its timer, its offers and its end, follows with the product's code.

    /// <summary>The wait's period until it is <see cref="FastFor"/> old: a read every 25 ms.</summary>
    public static TimeSpan FastPeriod { get; } = TimeSpan.FromMilliseconds(25);

    /// <summary>How long the wait reads every <see cref="FastPeriod"/>: two minutes.</summary>
    public static TimeSpan FastFor { get; } = TimeSpan.FromMinutes(2);

    /// <summary>The wait's period once it is <see cref="FastFor"/> old: a read every 100 ms.</summary>
    public static TimeSpan SlowPeriod { get; } = TimeSpan.FromMilliseconds(100);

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
}
