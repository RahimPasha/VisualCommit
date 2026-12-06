using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Styling;
using VisualCommit.App.Accessibility;
using VisualCommit.App.ViewModels;
using VisualCommit.Core.Git;
using VisualCommit.Testing.Headless;
using Xunit;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

namespace VisualCommit.VisualTests.Phase8a;

/// <summary>
/// The single-instance notice where its window announces (D474 (2); docs/phase-8a-design.md 15.1.4's
/// N1, 15.1.5, 15.3.2, 15.3.3; the facts of 15.3.6, numbered as there; 15.12.2, D489): its status
/// after every unanswered try, once "Try again" has the focus back, and nothing for its opening. The
/// notice through <see cref="InstanceNoticeHost"/>, its backend put in before the window shows.
/// </summary>
public sealed class InstanceNoticeSpeechTests
{
    /// <summary>
    /// Fact 1 (15.3.6; N1, 15.3.2; 15.12.2, D489): the opening announces nothing; the first
    /// unanswered try, its status, <c>InstanceNotice</c>, MostRecent, once, asked after "Try again"
    /// had the focus back; the second, whose status does not change, the status again, in the same
    /// way (it announced nothing until the owner's second listen: a reader that is on "Try again"
    /// says nothing at the focus given back to it).
    /// </summary>
    [AvaloniaFact]
    public async Task The_notice_opening_announces_nothing_and_every_unanswered_try_its_status_once()
    {
        var speech = new FocusNotingSpeech();
        using var host = InstanceNoticeHost.Show(GuidancePlatform.Windows, I.WindowsFolder, ThemeVariant.Dark, speech: speech);
        speech.Window = host.Window;
        var tryAgain = host.Find<Button>(I.TryAgainId);
        var status = host.Find<TextBlock>(I.StatusId);
        await host.WaitForAsync(() => ReferenceEquals(host.Focused, tryAgain), "Try again to take the keyboard focus");
        Assert.Empty(speech.Notes);

        await UnansweredTryAsync(host, status, tryAgain);
        var told = Assert.Single(speech.Notes);
        Assert.Equal(new SpeechRequest(I.StillNoAnswer, SpeechActivities.InstanceNotice, SpeechProcessing.MostRecent), told.Request);
        Assert.Same(tryAgain, told.Focused);

        await UnansweredTryAsync(host, status, tryAgain);
        Assert.Equal(2, host.Try.Asked);
        Assert.Equal(2, speech.Notes.Count);
        var again = speech.Notes[1];
        Assert.Equal(new SpeechRequest(I.StillNoAnswer, SpeechActivities.InstanceNotice, SpeechProcessing.MostRecent), again.Request);
        Assert.Same(tryAgain, again.Focused);
    }

    /// <summary>
    /// Fact 2 (15.3.6; 15.1.5): where the notice announces, its status is no live region, Off on the
    /// element and for a client that reached it after an unanswered try; without the backend it is a
    /// polite live region again.
    /// </summary>
    [AvaloniaFact]
    public async Task Where_the_notice_announces_its_status_is_no_live_region()
    {
        var recorder = new RecordingSpeech();
        using var host = InstanceNoticeHost.Show(GuidancePlatform.Windows, I.WindowsFolder, ThemeVariant.Dark, speech: recorder);
        var tryAgain = host.Find<Button>(I.TryAgainId);
        var status = host.Find<TextBlock>(I.StatusId);
        Assert.Equal(AutomationLiveSetting.Off, AutomationProperties.GetLiveSetting(status));
        await host.WaitForAsync(() => ReferenceEquals(host.Focused, tryAgain), "Try again to take the keyboard focus");

        await UnansweredTryAsync(host, status, tryAgain);
        var reached = ClientWalk.Reach(host.Window);
        var peer = ClientWalk.Find(reached, I.StatusId)!;
        Assert.Equal(AutomationLiveSetting.Off, peer.GetLiveSetting());
        Assert.Empty(ClientWalk.LiveRegions(reached));

        Speech.UseBackend(host.Window, null);
        Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(status));
        Assert.Equal(AutomationLiveSetting.Polite, peer.GetLiveSetting());
        Assert.Equal([I.StatusId], ClientWalk.LiveRegions(ClientWalk.Reach(host.Window)));
    }

    /// <summary>Enter on Try again, its try held and answered "no answer"; then the status shows and Try again has the focus again (as <c>InstanceNoticeLiveRegionTests</c> does it).</summary>
    private static async Task UnansweredTryAsync(InstanceNoticeHost host, TextBlock status, Button tryAgain)
    {
        host.PressKey(Key.Enter);
        await host.WaitForAsync(() => host.Try.IsHeld, "the try to be held");
        host.Try.Answer(NoticeRetry.NoAnswer);
        await host.WaitForAsync(() => status.IsEffectivelyVisible && tryAgain.IsEffectivelyEnabled && ReferenceEquals(host.Focused, tryAgain), "the status to show and Try again to have the focus again");
        InstanceNoticeHost.Settle();
    }

    /// <summary>A backend of the test's that records each request with the notice's focused element at that moment.</summary>
    private sealed class FocusNotingSpeech : ISpeechBackend
    {
        private readonly List<Note> _notes = [];

        /// <summary>The notice's window, set once it is made; the focus is read from it at each request.</summary>
        public TopLevel? Window { get; set; }

        public IReadOnlyList<Note> Notes => _notes;

        public bool IsBroken => false;

        public bool IsWaitingForClient => false;

        /// <summary>Never raised: the fake has no raiser (D487).</summary>
        public event Action? FrontGained
        {
            add { }
            remove { }
        }

        public SpeechOutcome Announce(SpeechRequest request)
        {
            _notes.Add(new Note(request, Window?.FocusManager?.GetFocusedElement()));
            return SpeechOutcome.Raised;
        }

        public void CameToFront()
        {
        }

        public void TryAgain()
        {
        }

        public void Withdraw(IReadOnlyList<string> activityIds)
        {
        }

        public void Dispose()
        {
        }

        public sealed record Note(SpeechRequest Request, IInputElement? Focused);
    }
}
