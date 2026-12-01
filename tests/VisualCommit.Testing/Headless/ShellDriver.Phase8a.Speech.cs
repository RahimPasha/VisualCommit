using VisualCommit.App.Accessibility;

namespace VisualCommit.Testing.Headless;

/// <summary>
/// The speech package's helper (D474 (2); docs/phase-8a-design.md 15.3.6): a wait for a request a
/// window's controls make, for the requests that come after a time of their own, such as the
/// palette's typed text after its pause. Nothing here computes words: a test writes them out.
/// </summary>
public sealed partial class ShellDriver
{
    /// <summary>
    /// Waits until <paramref name="recorder"/> has heard, after <paramref name="mark"/> (a
    /// <see cref="RecordingSpeech.Count"/> read before), a request that <paramref name="match"/>
    /// accepts, letting the UI thread run meanwhile (<see cref="WaitForAsync"/>), and returns the
    /// first such request. A wait that times out names the requests heard since the mark.
    /// </summary>
    /// <param name="recorder">The window's recorder.</param>
    /// <param name="mark">The count of requests before the act whose request is awaited.</param>
    /// <param name="match">Which request is awaited.</param>
    /// <param name="what">The awaited request, in words, for the message when it does not come.</param>
    /// <param name="timeout">How long to wait; <see cref="DefaultWaitTimeout"/> when null.</param>
    /// <exception cref="TimeoutException">No such request came in time.</exception>
    public async Task<SpeechRequest> WaitForSpeechAsync(RecordingSpeech recorder, int mark, Func<SpeechRequest, bool> match, string what, TimeSpan? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(recorder);
        ArgumentNullException.ThrowIfNull(match);
        ArgumentException.ThrowIfNullOrWhiteSpace(what);
        SpeechRequest? found = null;
        bool Heard()
        {
            foreach (var request in recorder.Since(mark))
            {
                if (match(request))
                {
                    found = request;
                    return true;
                }
            }

            return false;
        }

        try
        {
            await WaitForAsync(Heard, what, timeout).ConfigureAwait(true);
        }
        catch (TimeoutException timedOut)
        {
            var heard = recorder.Since(mark);
            var list = heard.Count == 0
                ? "nothing"
                : string.Join("; ", heard.Select(request => $"\"{request.Text}\" ({request.ActivityId}, {request.Processing}{(request.WaitsForFront ? ", held" : string.Empty)}{(request.SaidUntilConsulted ? ", said until consulted" : string.Empty)})"));
            throw new TimeoutException($"Timed out waiting for {what}. Heard since the mark: {list}.", timedOut);
        }

        return found!.Value;
    }
}
