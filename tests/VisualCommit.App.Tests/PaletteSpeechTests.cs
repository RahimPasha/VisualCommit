using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using VisualCommit.App.Accessibility;
using VisualCommit.App.ViewModels.Commands;
using VisualCommit.App.Views.Commands;
using VisualCommit.Testing;
using VisualCommit.Testing.Headless;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The command palette where the window announces (D474 (2), D482; docs/phase-8a-design.md 15.1.4's
/// P1 to P4, 15.3.2, 15.3.3; the facts of 15.3.6, numbered as there): its highlighted entry as it
/// opens, at each move by key at once, after the typing has paused, "No matches", and a disabled
/// entry's reason after its label and key; nothing for the pointer, the items built again or Enter.
/// Headless, on phase 3's "ops", as <c>CommandPaletteViewTests</c> drives it, with the window's
/// backend a <see cref="RecordingSpeech"/>. A wait for "the pause" waits real time, which the
/// palette's timer needs, until the timer has no tick to come. The timer is not held to the waits:
/// every settling runs the dispatcher's jobs (<see cref="ShellDriver.Settle"/> after each send, and the
/// headless input's own before the input it delivers), and a typing pause that has run out is promoted
/// to a job among them (Avalonia's <c>Dispatcher.ExecuteJob</c> promotes due timers after every job). So
/// a send whose handling, from the change of the box's text, takes the pause or longer lets the pause run
/// out inside it or before the next send, and the palette may then rightly say its entry. "Nothing yet"
/// after a send is therefore held by stamp and bound, as fact 10 holds its letters
/// (<see cref="AssertNoneBeforeThePause"/>), and "a key within the pause" by the typed text and the key
/// raised on the box in one turn, no job run between them (<see cref="RaiseTyped"/>). The turn keeps a
/// slot's newest request alone, so the key's request would hide one asked at the text's change: the
/// view's turn is read to hold nothing right after the text, and to hold the key's request right after
/// a key that asks (<see cref="TurnHoldsTheHighlight"/>).
/// </summary>
public sealed class PaletteSpeechTests
{
    // The words of phase 6's K10 list (Phase6Expectations.K.OpsCommands) and its reasons, as the
    // palette's rows show them: the label, then the key, then a disabled entry's reason.
    private const string FetchAll = "Fetch all remotes, Ctrl+Shift+F";
    private const string Pull = "Pull, Ctrl+Shift+L";
    private const string Push = "Push, Ctrl+Shift+K";
    private const string CreateBranch = "Create branch…, Ctrl+B";
    private const string StashChanges = "Stash changes…, Ctrl+Shift+S, There are no changes to stash";
    private const string PopStash = "Pop the newest stash, Ctrl+Shift+O";
    private const string Undo = "Undo, Ctrl+Z, Nothing to undo";
    private const string ShowBackups = "Show backups";
    private const string Refresh = "Refresh, F5";
    private const string PreviousTab = "Previous tab, Ctrl+Shift+Tab, There is only one tab";
    private const string OpenRepository = "Open repository…, Ctrl+O";
    private const string AboutVisualCommit = "About VisualCommit…";
    private const string OpenTheUserGuide = "Open the user guide, F1";
    private const string FetchOrigin = "Fetch origin";
    private const string DeleteMainOnOrigin = "Delete main on origin…";
    private const string DeleteMain = "Delete main…, You cannot delete the branch you are on";
    private const string NewWorkspace = "New workspace…";
    private const string NoMatches = "No matches";

    /// <summary>The point in "Main work"'s Message column (OPS0's row 3), as <c>CommandPaletteViewTests</c> clicks it first.</summary>
    private static readonly Point MainWorkRow = new(484, 207);

    /// <summary>
    /// How much earlier than the test's clock the dispatcher's may let a timer run: its clock counts
    /// whole milliseconds, and, were it the system's tick count, a tick of about 16 ms (from memory;
    /// Avalonia's headless dispatcher's clock is not among the sources read).
    /// </summary>
    private static readonly TimeSpan ClockLeeway = TimeSpan.FromMilliseconds(20);

    /// <summary>Why the view's turn may not hold a request right after a raised text (<see cref="TurnHoldsTheHighlight"/>).</summary>
    private const string AskedAtTheText =
        "The palette's turn holds a request right after the typed text, no job run since: the palette asked for its entry at the text's change, before its typing pause.";

    /// <summary>Why the view's turn must hold a request right after a raised key that asks (<see cref="TurnHoldsTheHighlight"/>).</summary>
    private const string NotAskedAtTheKey =
        "The palette's turn holds no request right after a Down that asks, no job run since: the Down asked nothing, or the test reads another turn or slot than the view asks in.";

    /// <summary>Fact 1 (15.3.6; P1): Down and Up announce the highlighted entry at once, ImportantMostRecent: its label and key, or its label alone; the wraps too.</summary>
    [AvaloniaFact]
    public async Task Down_and_Up_announce_the_highlighted_entrys_label_and_key_and_interrupt()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = await OpenOpsAsync(repo, data, recorder);
        app.PressPalette();
        var palette = app.Palette;
        Assert.Equal(35, palette.Shown.Count);
        Assert.Equal(["About VisualCommit…", "Open the user guide"], palette.Shown.TakeLast(2).Select(entry => entry.Label));
        var mark = recorder.Count;

        app.PressKey(Key.Down);
        Assert.Equal([Moved(Pull)], recorder.Since(mark));
        app.PressKey(Key.Up);
        Assert.Equal([Moved(Pull), Moved(FetchAll)], recorder.Since(mark));

        // From the first entry to the last, and on up: a key, then none.
        app.PressKey(Key.Up);
        app.PressKey(Key.Up);
        Assert.Equal([Moved(Pull), Moved(FetchAll), Moved(OpenTheUserGuide), Moved(AboutVisualCommit)], recorder.Since(mark));

        // From the last entry to the first.
        app.PressKey(Key.Down);
        app.PressKey(Key.Down);
        Assert.Equal(0, palette.HighlightedIndex);
        Assert.Equal(
            [Moved(Pull), Moved(FetchAll), Moved(OpenTheUserGuide), Moved(AboutVisualCommit), Moved(OpenTheUserGuide), Moved(FetchAll)],
            recorder.Since(mark));
    }

    /// <summary>
    /// Fact 2 (15.3.6; P1): each PageDown and PageUp that moves the highlight announces its entry, as
    /// Down and Up do; PageDown on the last entry and PageUp on the first, once that entry was said,
    /// ask nothing.
    /// </summary>
    [AvaloniaFact]
    public async Task PageDown_and_PageUp_announce_as_Down_and_Up_and_a_press_that_moves_nothing_from_the_entry_last_said_asks_nothing()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = await OpenOpsAsync(repo, data, recorder);
        app.PressPalette();
        var palette = app.Palette;
        Assert.Equal(
            ["Show backups", "Previous tab", "About VisualCommit…", "Open the user guide", "Open repository…", "Refresh", "Pull", "Fetch all remotes"],
            new[] { 11, 22, 33, 34, 23, 12, 1, 0 }.Select(index => palette.Shown[index].Label));
        var mark = recorder.Count;

        foreach (var _ in Enumerable.Range(0, 4))
        {
            app.PressKey(Key.PageDown);
        }

        Assert.Equal([Moved(ShowBackups), Moved(PreviousTab), Moved(AboutVisualCommit), Moved(OpenTheUserGuide)], recorder.Since(mark));
        app.PressKey(Key.PageDown);
        Assert.Equal(34, palette.HighlightedIndex);
        Assert.Equal(4, recorder.Since(mark).Count);

        foreach (var _ in Enumerable.Range(0, 4))
        {
            app.PressKey(Key.PageUp);
        }

        Assert.Equal(
            [Moved(ShowBackups), Moved(PreviousTab), Moved(AboutVisualCommit), Moved(OpenTheUserGuide), Moved(OpenRepository), Moved(Refresh), Moved(Pull), Moved(FetchAll)],
            recorder.Since(mark));
        app.PressKey(Key.PageUp);
        Assert.Equal(0, palette.HighlightedIndex);
        Assert.Equal(8, recorder.Since(mark).Count);
    }

    /// <summary>
    /// Fact 3 (15.3.6; P2, P1): typing announces the highlighted entry once, MostRecent, after the
    /// typing has paused, when it is not the entry last asked for; letters typed faster than the pause
    /// are one announcement; a letter that keeps the entry, none; a Down within the pause is heard at
    /// once and ends the pause, also with a text that lists one entry. "None yet" after a send is no
    /// request sooner than the pause after the send that typed the box's text
    /// (<see cref="AssertNoneBeforeThePause"/>); the text that lists one entry and its Down come in one
    /// turn (<see cref="RaiseTyped"/>), the view's turn holding nothing after the text and the Down's
    /// request after the Down (<see cref="TurnHoldsTheHighlight"/>).
    /// </summary>
    [AvaloniaFact]
    public async Task Typing_announces_the_new_highlighted_entry_once_after_the_typing_pauses()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var speech = new TypedTextStamps();
        var recorder = speech.Recorder;
        using var app = await OpenOpsAsync(repo, data, speech);
        speech.App = app;

        // A fresh opening, then "fet", which keeps highlighted the entry the opening said.
        var mark = recorder.Count;
        app.PressPalette();
        Assert.Equal([Opening(FetchAll)], recorder.Since(mark));
        mark = recorder.Count;
        app.Type("fet");
        Assert.Equal("Fetch all remotes", app.Palette.Highlighted?.Label);
        await AfterThePauseAsync(app);
        Assert.Empty(recorder.Since(mark));

        // A new opening and Down ("Pull" said), then "fet" in one turn: one request, after the pause.
        // The send's own settling may let the pause run out (a send that took the pause): then the
        // request comes in it, rightly, and is the same one.
        app.PressKey(Key.Escape);
        Assert.False(app.IsPaletteOpen);
        mark = recorder.Count;
        app.PressPalette();
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));
        mark = recorder.Count;
        var sends = new TextSends(app, speech.Clock);
        sends.Type("fet");
        Assert.Equal(["Fetch all remotes", "Fetch origin"], app.Palette.Shown.Select(entry => entry.Label));
        Assert.Null(app.Palette.Shown[1].KeyText);
        AssertNoneBeforeThePause(speech, mark, sends, "\"fet\" typed in one turn");
        await app.WaitForSpeechAsync(recorder, mark, request => request.ActivityId == SpeechActivities.Palette, "the typed text's entry after the pause");
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(FetchAll)], recorder.Since(mark));
        AssertNoneBeforeThePause(speech, mark, sends, "\"fet\" typed in one turn");

        // A new opening and Down again, then "fet" a turn apart between letters: one request after
        // the last letter's pause, none in between. A pause that ran out after "f" or "fe" says
        // "Fetch all remotes" then, which the later letters keep: the same one request.
        app.PressKey(Key.Escape);
        mark = recorder.Count;
        app.PressPalette();
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));
        mark = recorder.Count;
        sends = new TextSends(app, speech.Clock);
        foreach (var letter in new[] { "f", "e", "t" })
        {
            sends.Type(letter);
            AssertNoneBeforeThePause(speech, mark, sends, $"\"{letter}\" typed a turn after the letter before it");
        }

        await app.WaitForSpeechAsync(recorder, mark, request => request.ActivityId == SpeechActivities.Palette, "the last letter's entry after the pause");
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(FetchAll)], recorder.Since(mark));
        AssertNoneBeforeThePause(speech, mark, sends, "\"fet\" typed a turn apart");

        // A letter that keeps the entry: nothing after the pause.
        mark = recorder.Count;
        app.Type("c");
        Assert.Equal("Fetch all remotes", app.Palette.Highlighted?.Label);
        await AfterThePauseAsync(app);
        Assert.Empty(recorder.Since(mark));

        // Another such letter, and Down within its pause: the Down's request alone.
        app.Type("h");
        Assert.Equal("Fetch all remotes", app.Palette.Highlighted?.Label);
        app.PressKey(Key.Down);
        Assert.Equal("Fetch origin", app.Palette.Highlighted?.Label);
        Assert.Equal([Moved(FetchOrigin)], recorder.Since(mark));
        await AfterThePauseAsync(app);
        Assert.Equal([Moved(FetchOrigin)], recorder.Since(mark));

        // A palette opened again, a text that lists one entry, and Down within the pause: the Down's
        // request alone, though the Down moved nothing. The text and the Down in one turn, so that the
        // pause runs as the Down comes on any machine.
        app.PressKey(Key.Escape);
        mark = recorder.Count;
        app.PressPalette();
        Assert.Equal([Opening(FetchAll)], recorder.Since(mark));
        mark = recorder.Count;
        var box = app.PaletteBox;
        var view = app.PaletteView;
        var pause = TypingPauseOf(view);
        RaiseTyped(box, "fetch or");
        Assert.False(TurnHoldsTheHighlight(view), AskedAtTheText);
        Assert.Equal(["Fetch origin"], app.Palette.Shown.Select(entry => entry.Label));
        Assert.True(pause.IsEnabled, "The typing pause was not running after the typed text, before its key.");
        RaiseKeyDown(box, Key.Down);
        Assert.True(TurnHoldsTheHighlight(view), NotAskedAtTheKey);
        app.Settle();
        Assert.Equal(0, app.Palette.HighlightedIndex);
        Assert.Equal([Moved(FetchOrigin)], recorder.Since(mark));
        await AfterThePauseAsync(app);
        Assert.Equal([Moved(FetchOrigin)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 4 (15.3.6; P4): a typed text that leaves no entry announces "No matches" once after the
    /// pause, MostRecent, never between the letters and not at a Down with nothing highlighted; the
    /// next entry highlighted after it is announced. "Nothing yet" after a send is no request sooner
    /// than the pause after the send that typed the box's text (<see cref="AssertNoneBeforeThePause"/>).
    /// </summary>
    [AvaloniaFact]
    public async Task Typing_to_no_match_announces_No_matches_once_and_the_next_match_is_announced()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var speech = new TypedTextStamps();
        var recorder = speech.Recorder;
        using var app = await OpenOpsAsync(repo, data, speech);
        speech.App = app;
        var mark = recorder.Count;
        app.PressPalette();
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));
        mark = recorder.Count;
        app.Type("fet");
        await app.WaitForSpeechAsync(recorder, mark, request => request.ActivityId == SpeechActivities.Palette, "the typed text's entry after the pause");
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(FetchAll)], recorder.Since(mark));

        // "zz" a turn apart, then Down within the pause: nothing until the pause has ended. A pause that
        // ran out after the first "z" says "No matches" then, and the second's says nothing more: the
        // same one request.
        mark = recorder.Count;
        var sends = new TextSends(app, speech.Clock);
        sends.Type("z");
        AssertNoneBeforeThePause(speech, mark, sends, "the first \"z\"");
        sends.Type("z");
        Assert.Equal(("fetzz", true), (app.PaletteBox.Text, app.Palette.ShowsNothing));
        app.PressKey(Key.Down);
        AssertNoneBeforeThePause(speech, mark, sends, "the second \"z\" and Down");
        await app.WaitForSpeechAsync(recorder, mark, request => request.ActivityId == SpeechActivities.Palette, "\"No matches\" after the pause");
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(NoMatches)], recorder.Since(mark));
        AssertNoneBeforeThePause(speech, mark, sends, "\"zz\" typed and Down");

        // A third "z": nothing; Down after the pause: nothing.
        mark = recorder.Count;
        sends = new TextSends(app, speech.Clock);
        sends.Type("z");
        await AfterThePauseAsync(app);
        app.PressKey(Key.Down);
        Assert.Empty(recorder.Since(mark));

        // Back to "fet": its entry, after the pause. A pause that ran out after the first or second
        // Back says nothing ("No matches" was said, nothing is highlighted): the same one request.
        foreach (var _ in Enumerable.Range(0, 3))
        {
            sends.PressKey(Key.Back);
        }

        Assert.Equal("fet", app.PaletteBox.Text);
        AssertNoneBeforeThePause(speech, mark, sends, "the third Back");
        await app.WaitForSpeechAsync(recorder, mark, request => request.ActivityId == SpeechActivities.Palette, "the entry after \"No matches\"");
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(FetchAll)], recorder.Since(mark));
        AssertNoneBeforeThePause(speech, mark, sends, "the three Backs");
    }

    /// <summary>
    /// Fact 5 (15.3.6; P3, P1): the palette's opening announces its highlighted entry, MostRecent,
    /// while the box has the focus and after the focus event onto it; the first Down its entry; a
    /// second Mod+Shift+P, and the window deactivated and activated again, nothing; the palette
    /// opened at <c>workspace</c>, its highlighted entry.
    /// </summary>
    [AvaloniaFact]
    public async Task Opening_the_palette_announces_its_highlighted_entry_once_the_box_has_the_focus()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path]);
        await app.WaitForRepositoryAsync();
        app.Click(MainWorkRow);
        using var focusEvents = app.RecordFocusEvents();
        var speech = new FocusNotingSpeech(app.Window, focusEvents);
        Speech.UseBackend(app.Window, speech);
        var mark = speech.Count;
        var focusMark = focusEvents.Count;

        app.PressPalette();
        var opening = Assert.Single(speech.NotesSince(mark));
        Assert.Equal(Opening(FetchAll), opening.Request);
        Assert.Same(app.PaletteBox, opening.Focused);
        Assert.True(opening.FocusEvents > focusMark, "No focus event came before the opening's request.");
        Assert.Equal("CommandPaletteBox", focusEvents.Events[opening.FocusEvents - 1].AutomationId);

        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], speech.Since(mark));

        // Mod+Shift+P with the palette open selects the box's text (KD20): nothing.
        mark = speech.Count;
        app.PressPalette();
        Assert.True(app.IsPaletteOpen);
        Assert.Empty(speech.Since(mark));

        // The window deactivated and activated again: the box has the focus back, and nothing is said.
        CallPlatformCallback(app.Window, "Deactivated");
        app.Settle();
        CallPlatformCallback(app.Window, "Activated");
        app.Settle();
        Assert.Same(app.PaletteBox, app.FocusedElement);
        Assert.Empty(speech.Since(mark));

        // The focus given back to the box, as a D462 return gives it: it leaves the box and comes back,
        // a focus event onto the box (the headless activation above never moved it: the box kept it);
        // a later focus of the box asks nothing.
        var focusedBefore = focusEvents.Count;
        app.Window.FocusManager!.Focus(null);
        app.Settle();
        Assert.Null(app.FocusedElement);
        app.PaletteBox.Focus();
        app.Settle();
        Assert.Same(app.PaletteBox, app.FocusedElement);
        Assert.True(focusEvents.Count > focusedBefore, "No focus event came as the box got the focus back.");
        Assert.Equal("CommandPaletteBox", focusEvents.Last.AutomationId);
        Assert.Empty(speech.Since(mark));

        // Opened at "workspace", as the next dashboard's key opens it with no dashboard open.
        app.PressKey(Key.Escape);
        Assert.False(app.IsPaletteOpen);
        mark = speech.Count;
        _ = app.Session.Shell.OpenPaletteAsync("workspace");
        app.Settle();
        Assert.Equal("New workspace…", app.Palette.Highlighted?.Label);
        Assert.Equal([Opening(NewWorkspace)], speech.Since(mark));
    }

    /// <summary>
    /// Fact 6 (15.3.6; 15.3.2): the items built again after the worktrees' read (staged as
    /// <c>CommandPaletteViewTests.The_items_are_built_again_…</c>, its read held until the opening and
    /// a Down were said) and the pointer's highlight announce nothing; the next Down announces its
    /// entry.
    /// </summary>
    [AvaloniaFact]
    public async Task The_pointer_and_the_items_built_again_announce_nothing_and_the_next_Down_announces_its_entry()
    {
        using var repo = await Scenarios.OperationsAsync();
        await repo.GitAsync("branch", "-f", "feature/alpha", "feature/alpha~1");
        using var worktree = new TempDirectory("wt");
        await repo.GitAsync("worktree", "add", Path.Combine(worktree.Path, "alpha"), "feature/alpha");
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        var held = new HeldGitRunner();
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path], gitProbe: held.Probe, speech: recorder);
        await app.WaitForRepositoryAsync();
        await app.WaitForWatchersQuietAsync();
        var shell = app.Session.Shell;
        var mark = recorder.Count;

        held.HoldNext("worktree");
        _ = shell.OpenPaletteAsync();
        var palette = app.Palette;
        var replaced = 0;
        palette.Shown.CollectionChanged += (_, _) => replaced++;
        app.Settle();
        Assert.Equal(["Fetch all remotes", "Pull", "Push", "Create branch…"], palette.Shown.Take(4).Select(entry => entry.Label));
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));

        // The read ends: the items are built again, the highlight kept on its entry; nothing is said.
        await app.WaitForAsync(() => held.Started.IsCompleted, "the worktrees' read to be held");
        held.Release();
        await shell.PaletteWorktreeRead;
        app.Settle();
        Assert.True(replaced > 0, "The read's items did not replace the rows.");
        Assert.Equal("Pull", palette.Highlighted?.Label);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));

        // The pointer highlights "Push": nothing.
        app.MoveMouse(Row(app, "Push"));
        app.Settle();
        Assert.Equal("Push", palette.Highlighted?.Label);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));

        // The next Down: its entry.
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull), Moved(CreateBranch)], recorder.Since(mark));
    }

    /// <summary>
    /// Fact 7 (15.3.6; 15.3.3): Enter runs the highlighted entry and closes the palette; what its typed
    /// text would have said after the pause is not said; nor is what the turn still holds when the
    /// entry runs in the turn of a move's request (the view having left its window at the job). Each
    /// rests on more than one guard, any one of which keeps it silent, so no single change of those
    /// guards makes this fact fail: the pause stopped at the detach, or no view model and no
    /// window then; the slot dropped as the palette's view model goes, the turn's job finding the view
    /// out of its window (<c>SpeechTurnTests</c>' fact 4 holds that alone), or <c>Speech.Announce</c>
    /// finding no window for it (the readers' round 1, T-6: both of the first two removed at once,
    /// this fact still passed). Each typed text and its key come in one turn (<see cref="RaiseTyped"/>),
    /// the pause seen running between them and the view's turn holding nothing after the text
    /// (<see cref="TurnHoldsTheHighlight"/>): nothing after Enter either, which asks nothing, and the
    /// Down's request after the Down.
    /// </summary>
    [AvaloniaFact]
    public async Task Enter_closes_the_palette_and_nothing_it_asked_is_said_after()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = await OpenOpsAsync(repo, data, recorder);
        var mark = recorder.Count;
        app.PressPalette();
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], recorder.Since(mark));

        // The text and Enter in one turn, so that the typed text's pause runs as Enter comes on any
        // machine (a send that took the pause would let it run out and rightly say the entry first).
        mark = recorder.Count;
        var box = app.PaletteBox;
        var view = app.PaletteView;
        var pause = TypingPauseOf(view);
        RaiseTyped(box, "show backups");
        Assert.False(TurnHoldsTheHighlight(view), AskedAtTheText);
        Assert.Equal("Show backups", app.Palette.Highlighted?.Label);
        Assert.True(pause.IsEnabled, "The typing pause was not running after the typed text, before its key.");
        RaiseKeyDown(box, Key.Enter);
        Assert.False(TurnHoldsTheHighlight(view), "The palette's turn holds a request right after Enter, no job run since the text: Enter asked for an entry.");
        app.Settle();
        Assert.False(app.IsPaletteOpen);
        await app.WaitForAsync(() => app.Session.Shell.ActiveTab.Repository!.Page is not null, "the backups page");
        await AfterThePauseAsync(app, pause);
        Assert.DoesNotContain(recorder.Since(mark), request => request.ActivityId == SpeechActivities.Palette);

        // Opened again: a Down's request held in the turn (the key delivered to the box, no dispatcher
        // turn after it), and the entry run in that same turn, before the turn's job: not said. The
        // text comes in that turn too, so that the pause runs as the Down comes and the Down's request
        // is asked (the pause it stops) on any machine.
        mark = recorder.Count;
        app.PressPalette();
        var opening = Assert.Single(PaletteRequests(recorder, mark));
        Assert.Equal(SpeechProcessing.MostRecent, opening.Processing);
        Assert.NotEqual(Refresh, opening.Text);
        var palette = app.Palette;
        box = app.PaletteBox;
        Assert.True(box.IsFocused && string.IsNullOrEmpty(box.Text), "The palette's box is not focused and empty as it opens.");
        view = app.PaletteView;
        pause = TypingPauseOf(view);
        mark = recorder.Count;
        RaiseTyped(box, "refresh");
        Assert.False(TurnHoldsTheHighlight(view), AskedAtTheText);
        Assert.Equal(["Refresh"], palette.Shown.Select(entry => entry.Label));
        Assert.True(pause.IsEnabled, "The typing pause was not running after the typed text, before its key.");
        RaiseKeyDown(box, Key.Down);
        Assert.False(pause.IsEnabled);
        Assert.True(TurnHoldsTheHighlight(view), NotAskedAtTheKey);
        palette.RunHighlighted();
        Assert.False(app.IsPaletteOpen);
        app.Settle();
        await AfterThePauseAsync(app, pause);
        Assert.Empty(PaletteRequests(recorder, mark));
    }

    /// <summary>The palette's requests since <paramref name="mark"/>, the status bar's left out.</summary>
    private static List<SpeechRequest> PaletteRequests(RecordingSpeech recorder, int mark) =>
        [.. recorder.Since(mark).Where(request => request.ActivityId == SpeechActivities.Palette)];

    /// <summary>
    /// Fact 8 (15.3.6; P1, P2, D482): a disabled entry is announced with its reason after its label
    /// and key, an item without a key with its reason after its label; Enter on it asks nothing; no
    /// request holds the word "disabled"; <see cref="CommandPaletteView.SpokenWords"/> of a disabled
    /// entry without a reason, or with an empty one, is its label and key alone.
    /// </summary>
    [AvaloniaFact]
    public async Task A_disabled_entry_is_announced_with_its_reason_after_its_label_and_key()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = await OpenOpsAsync(repo, data, recorder);
        var mark = recorder.Count;
        app.PressPalette();
        var palette = app.Palette;
        Assert.Equal(
            [("Stash changes…", false, "There are no changes to stash"), ("Undo", false, "Nothing to undo")],
            new[] { 4, 6 }.Select(index => (palette.Shown[index].Label, palette.Shown[index].IsEnabled, palette.Shown[index].DisabledReason)));
        Assert.Equal([Opening(FetchAll)], recorder.Since(mark));

        mark = recorder.Count;
        foreach (var _ in Enumerable.Range(0, 4))
        {
            app.PressKey(Key.Down);
        }

        Assert.Equal([Moved(Pull), Moved(Push), Moved(CreateBranch), Moved(StashChanges)], recorder.Since(mark));
        app.PressKey(Key.Down);
        app.PressKey(Key.Down);
        Assert.Equal([Moved(Pull), Moved(Push), Moved(CreateBranch), Moved(StashChanges), Moved(PopStash), Moved(Undo)], recorder.Since(mark));

        // "delete main": the enabled one after the pause, then the disabled item by Down.
        mark = recorder.Count;
        app.Type("delete main");
        Assert.Equal(["Delete main on origin…", "Delete main…"], palette.Shown.Select(entry => entry.Label));
        Assert.Equal(((string?)null, (string?)null), (palette.Shown[0].KeyText, palette.Shown[1].KeyText));
        await app.WaitForSpeechAsync(recorder, mark, request => request.ActivityId == SpeechActivities.Palette, "the typed text's entry after the pause");
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(DeleteMainOnOrigin)], recorder.Since(mark));
        app.PressKey(Key.Down);
        Assert.Equal([Typed(DeleteMainOnOrigin), Moved(DeleteMain)], recorder.Since(mark));

        // Enter on the disabled entry: the palette stays, nothing is asked.
        app.PressKey(Key.Enter);
        Assert.True(app.IsPaletteOpen);
        await AfterThePauseAsync(app);
        Assert.Equal([Typed(DeleteMainOnOrigin), Moved(DeleteMain)], recorder.Since(mark));
        Assert.DoesNotContain(recorder.Requests, request => request.Text.Contains("disabled", StringComparison.OrdinalIgnoreCase));

        // A disabled entry without a reason, or with an empty one: its label and key alone.
        var noReason = new PaletteEntry("Undo", null, "Ctrl+Z", false, null, false, PaletteEntryKind.Command, 6, () => { });
        Assert.Equal("Undo, Ctrl+Z", CommandPaletteView.SpokenWords(noReason));
        Assert.Equal("Undo, Ctrl+Z", CommandPaletteView.SpokenWords(noReason with { DisabledReason = string.Empty }));
    }

    /// <summary>
    /// Fact 9 (15.3.6; P1, the lead's ruling of 2026-11-30): after Down and Down ("Pull", "Push"
    /// said), "pu" typed highlights "Pull", and a Down within the pause moves the highlight onto
    /// "Push", the entry last asked for: it is heard at once, and nothing at the pause's end. The text
    /// and the Down come in one turn (<see cref="RaiseTyped"/>), so that the pause runs as the Down
    /// comes on any machine; the view's turn holds nothing after the text, so that a request asked at
    /// the text's change, which the Down's would replace in the turn, is seen, and the Down's request
    /// after the Down (<see cref="TurnHoldsTheHighlight"/>).
    /// </summary>
    [AvaloniaFact]
    public async Task A_move_by_key_onto_the_entry_last_said_is_announced_after_typing()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        var recorder = new RecordingSpeech();
        using var app = await OpenOpsAsync(repo, data, recorder);
        var mark = recorder.Count;
        app.PressPalette();
        app.PressKey(Key.Down);
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull), Moved(Push)], recorder.Since(mark));

        mark = recorder.Count;
        var box = app.PaletteBox;
        var view = app.PaletteView;
        var pause = TypingPauseOf(view);
        RaiseTyped(box, "pu");
        Assert.False(TurnHoldsTheHighlight(view), AskedAtTheText);
        Assert.Equal(["Pull", "Push"], app.Palette.Shown.Take(2).Select(entry => entry.Label));
        Assert.Equal("Pull", app.Palette.Highlighted?.Label);
        Assert.True(pause.IsEnabled, "The typing pause was not running after the typed text, before its key.");
        RaiseKeyDown(box, Key.Down);
        Assert.True(TurnHoldsTheHighlight(view), NotAskedAtTheKey);
        app.Settle();
        Assert.Equal("Push", app.Palette.Highlighted?.Label);
        Assert.Equal([Moved(Push)], recorder.Since(mark));
        await AfterThePauseAsync(app);
        Assert.Equal([Moved(Push)], recorder.Since(mark));
    }

    /// <summary>
    /// Beyond 15.3.6's list (P2, D476, D482; the readers' round 1, T-2): letters typed a tenth of a
    /// second apart, slower than a turn and faster than the pause, are announced once, and a whole
    /// <see cref="CommandPaletteView.TypingPause"/> after the last letter typed before the request:
    /// each letter starts the pause again, and the pause is the search box's own. A request may come
    /// between the letters only on a machine so slow that a tenth of a second overran the pause, and
    /// then a whole pause after the letter before it, which the bound holds too.
    /// </summary>
    [AvaloniaFact]
    public async Task Letters_typed_a_tenth_of_a_second_apart_are_announced_a_whole_pause_after_the_last()
    {
        using var repo = await Scenarios.OperationsAsync();
        using var data = new TempDirectory("data");
        using var app = ShellDriver.StartWithTabs(data.Path, [repo.Path]);
        await app.WaitForRepositoryAsync();
        app.Click(MainWorkRow);
        var clock = Stopwatch.StartNew();
        var speech = new StampingSpeech(clock);
        Speech.UseBackend(app.Window, speech);

        // A fresh opening and Down ("Pull" said), so that "fet" highlights another entry.
        app.PressPalette();
        app.PressKey(Key.Down);
        Assert.Equal([Opening(FetchAll), Moved(Pull)], speech.Since(0).Select(stamp => stamp.Request));
        var mark = speech.Count;
        var pause = TypingPauseOf(app.PaletteView);

        // Each letter's time is read before it is typed, so before the pause it starts.
        var letters = new List<TimeSpan>();
        foreach (var letter in new[] { "f", "e", "t" })
        {
            var gap = Stopwatch.StartNew();
            await app.WaitForAsync(() => gap.Elapsed >= TimeSpan.FromMilliseconds(100), "a tenth of a second between the letters");
            letters.Add(clock.Elapsed);
            app.Type(letter);
        }

        await AfterThePauseAsync(app, pause);
        var typed = speech.Since(mark);
        Assert.Equal([Typed(FetchAll)], typed.Select(stamp => stamp.Request));
        foreach (var (request, at) in typed)
        {
            var lastLetter = letters.Last(time => time <= at);
            Assert.True(
                at - lastLetter >= CommandPaletteView.TypingPause - ClockLeeway,
                $"\"{request.Text}\" came {(at - lastLetter).TotalMilliseconds:0} ms after the last letter typed before it; the pause is {CommandPaletteView.TypingPause.TotalMilliseconds:0} ms. Letters at [{string.Join(", ", letters.Select(time => time.TotalMilliseconds.ToString("0", System.Globalization.CultureInfo.InvariantCulture)))}] ms.");
        }
    }

    /// <summary>A move by key's request (P1): <c>Palette</c>, ImportantMostRecent, not held.</summary>
    private static SpeechRequest Moved(string words) => new(words, SpeechActivities.Palette, SpeechProcessing.ImportantMostRecent);

    /// <summary>A typed text's request after the pause (P2, P4): <c>Palette</c>, MostRecent, not held.</summary>
    private static SpeechRequest Typed(string words) => new(words, SpeechActivities.Palette, SpeechProcessing.MostRecent);

    /// <summary>The opening's request (P3): <c>Palette</c>, MostRecent, not held.</summary>
    private static SpeechRequest Opening(string words) => new(words, SpeechActivities.Palette, SpeechProcessing.MostRecent);

    /// <summary>"ops" in one tab with <paramref name="speech"/> as the window's backend from its start, "Main work" clicked, as <c>CommandPaletteViewTests</c> starts.</summary>
    private static async Task<ShellDriver> OpenOpsAsync(TempRepo repo, TempDirectory data, ISpeechBackend speech)
    {
        var app = ShellDriver.StartWithTabs(data.Path, [repo.Path], speech: speech);
        try
        {
            await app.WaitForRepositoryAsync();
            app.Click(MainWorkRow);
            return app;
        }
        catch
        {
            app.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Waits, the dispatcher running, until the palette's pause has no tick to come (its timer stopped:
    /// its tick stops it, as a move by key that asks and the view's leaving its window do), then lets
    /// the turn's job run: a check of "nothing at the pause's end" so holds only once the tick has run,
    /// however slowly the UI thread gets to it. <paramref name="pause"/> is the open palette's timer when
    /// not given; a palette closed since needs the one read while it was open.
    /// </summary>
    private static async Task AfterThePauseAsync(ShellDriver app, DispatcherTimer? pause = null)
    {
        pause ??= TypingPauseOf(app.PaletteView);
        await app.WaitForAsync(() => !pause.IsEnabled, "the typing pause's tick");
        app.Settle();
    }

    /// <summary>
    /// The stamp and bound of fact 10 for the requests since <paramref name="mark"/>: each of the palette's came no sooner
    /// than <see cref="CommandPaletteView.TypingPause"/> less <see cref="ClockLeeway"/> after the start of the last send that
    /// changed the box's text before it. That send is the one of <paramref name="sends"/> that left the text the box held at
    /// the request (<see cref="TypedTextStamps"/>), the last such one begun before it: a pause that ran out may be said inside
    /// the next send before that send's own change (its input's settling runs the dispatcher's jobs first), and the send
    /// begun last is then not the one whose change the pause ran from. The send's start comes before its change, which
    /// starts the pause, so a palette that waits its pause meets the bound however long a send took; one that asks at once
    /// fails it on any run whose send is shorter than the bound. A request while the box held a text that no send since the
    /// mark left fails too: no pause of these sends can have run out for it.
    /// </summary>
    private static void AssertNoneBeforeThePause(TypedTextStamps speech, int mark, TextSends sends, string what)
    {
        foreach (var (request, at, typed) in speech.Since(mark))
        {
            if (request.ActivityId != SpeechActivities.Palette)
            {
                continue;
            }

            var send = sends.LastBefore(at, typed);
            Assert.True(
                send is not null,
                string.Create(CultureInfo.InvariantCulture, $"After {what}, \"{request.Text}\" was asked {at.TotalMilliseconds:0} ms into the clock with the box holding \"{typed}\", a text no send since the mark had left before it: no typing pause of those sends can have run out. Sends: {sends.Describe()}."));
            var after = at - send!.Value.Start;
            Assert.True(
                after >= CommandPaletteView.TypingPause - ClockLeeway,
                string.Create(CultureInfo.InvariantCulture, $"After {what}, \"{request.Text}\" was asked {after.TotalMilliseconds:0} ms after the start of the send that left \"{typed}\" in the box, sooner than the palette's typing pause ({CommandPaletteView.TypingPause.TotalMilliseconds:0} ms) less the dispatcher's clock leeway ({ClockLeeway.TotalMilliseconds:0} ms): the typing had not paused. Sends: {sends.Describe()}."));
        }
    }

    /// <summary>Raises <paramref name="text"/> typed on the palette's <paramref name="box"/>, as its text input gets a typed text: the box's text and the query change, and no dispatcher job runs.</summary>
    private static void RaiseTyped(TextBox box, string text) =>
        box.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = text, Source = box });

    /// <summary>Raises <paramref name="key"/>'s press on the palette's <paramref name="box"/>, which the view takes on its tunnelling pass: no dispatcher job runs, and no turn comes between it and what was raised before.</summary>
    private static void RaiseKeyDown(TextBox box, Key key) =>
        box.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, Source = box });

    /// <summary>
    /// The view's typing pause (<c>CommandPaletteView._typingPause</c>), read by reflection: the app has
    /// no <c>InternalsVisibleTo</c>, and the view's public members are the design's two
    /// (docs/phase-8a-design.md 15.3.3).
    /// </summary>
    private static DispatcherTimer TypingPauseOf(CommandPaletteView view) =>
        typeof(CommandPaletteView).GetField("_typingPause", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(view) as DispatcherTimer
        ?? throw new InvalidOperationException("CommandPaletteView has no DispatcherTimer field _typingPause: the test needs another way to see the pause's tick.");

    /// <summary>
    /// Whether the view's turn holds a request of the palette's slot that its job has not said yet: the
    /// view's <c>_turn</c> asked <see cref="SpeechTurn.Holds"/> of the view's own <c>HighlightSlot</c>, both
    /// read by reflection, as <see cref="TypingPauseOf"/> reads the pause. The turn keeps a slot's newest
    /// request alone, so a request asked at a typed text's change is replaced by the key's in the same
    /// turn and never reaches the recorder. Right after a raised text, no job run since, a palette that
    /// waits its pause holds none; right after a raised move by key that asks, it holds the key's, which
    /// shows that this reads the turn and the slot the view asks in.
    /// </summary>
    private static bool TurnHoldsTheHighlight(CommandPaletteView view)
    {
        var turn = typeof(CommandPaletteView).GetField("_turn", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(view) as SpeechTurn
            ?? throw new InvalidOperationException("CommandPaletteView has no SpeechTurn field _turn: the test needs another way to see what the palette asked in a turn.");
        var slot = typeof(CommandPaletteView).GetField("HighlightSlot", BindingFlags.Static | BindingFlags.NonPublic) is { IsLiteral: true } field
            && field.GetRawConstantValue() is string name
                ? name
                : throw new InvalidOperationException("CommandPaletteView has no string constant HighlightSlot: the test needs another way to name the slot the palette asks in.");
        return turn.Holds(slot);
    }

    private static ListBoxItem Row(ShellDriver app, string label) =>
        ((ListBox)app.FindByAutomationId(app.PaletteView, "CommandPaletteList")).GetRealizedContainers().OfType<ListBoxItem>().First(item => (item.DataContext as PaletteEntry)?.Label == label);

    /// <summary>
    /// Calls the window's platform's <paramref name="name"/> callback (<c>Activated</c> or
    /// <c>Deactivated</c>), as a platform reports the window activated or another taking the
    /// foreground; read by reflection, as <c>MainWindowBringForwardTests.Deactivate</c> reads it:
    /// Avalonia does not let code outside it reach the callback.
    /// </summary>
    private static void CallPlatformCallback(Window window, string name)
    {
        var impl = window.PlatformImpl ?? throw new InvalidOperationException("The window has no platform implementation.");
        var callback = impl.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
        if (impl.GetType().FullName != "Avalonia.Headless.HeadlessWindowImpl" || callback?.GetValue(impl) is not Action call)
        {
            throw new InvalidOperationException(
                $"The window's {impl.GetType().FullName} has no public {name} callback: not a headless window, or Avalonia.Headless changed, and the test needs another way to call it.");
        }

        call();
    }

    /// <summary>A backend of the test's that records each request with the time it came, on the test's clock.</summary>
    private sealed class StampingSpeech(Stopwatch clock) : ISpeechBackend
    {
        private readonly List<(SpeechRequest Request, TimeSpan At)> _stamps = [];

        public int Count => _stamps.Count;

        public bool IsBroken => false;

        public bool IsWaitingForClient => false;

        /// <summary>Never raised: the fake has no raiser (D487).</summary>
        public event Action? FrontGained
        {
            add { }
            remove { }
        }

        public IReadOnlyList<(SpeechRequest Request, TimeSpan At)> Since(int mark) => [.. _stamps.Skip(mark)];

        public SpeechOutcome Announce(SpeechRequest request)
        {
            _stamps.Add((request, clock.Elapsed));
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
    }

    /// <summary>
    /// A backend of the test's that passes each request on to <see cref="Recorder"/> and keeps with it the time it came, on
    /// <see cref="Clock"/>, and the open palette's typed text at that moment (null with no palette open, or before
    /// <see cref="App"/> is set): which change of the box's text came last before the request
    /// (<see cref="AssertNoneBeforeThePause"/>). A request is passed on in the turn's job, after the tick that asked it and
    /// before the next input, so the text is the one the pause ran from.
    /// </summary>
    private sealed class TypedTextStamps : ISpeechBackend
    {
        private readonly List<(TimeSpan At, string? Typed)> _stamps = [];

        public RecordingSpeech Recorder { get; } = new();

        public Stopwatch Clock { get; } = Stopwatch.StartNew();

        public ShellDriver? App { get; set; }

        public bool IsBroken => Recorder.IsBroken;

        public bool IsWaitingForClient => Recorder.IsWaitingForClient;

        /// <summary>The recorder's own (D487).</summary>
        public event Action? FrontGained
        {
            add => Recorder.FrontGained += value;
            remove => Recorder.FrontGained -= value;
        }

        public IReadOnlyList<(SpeechRequest Request, TimeSpan At, string? Typed)> Since(int mark) =>
            [.. Recorder.Since(mark).Select((request, index) => (request, _stamps[mark + index].At, _stamps[mark + index].Typed))];

        public SpeechOutcome Announce(SpeechRequest request)
        {
            var stamp = (Clock.Elapsed, App?.Session.Shell.OpenPalette?.Query);
            var outcome = Recorder.Announce(request);
            _stamps.Add(stamp);
            return outcome;
        }

        public void CameToFront() => Recorder.CameToFront();

        public void TryAgain() => Recorder.TryAgain();

        public void Withdraw(IReadOnlyList<string> activityIds) => Recorder.Withdraw(activityIds);

        public void Dispose() => Recorder.Dispose();
    }

    /// <summary>
    /// The sends of a step that change the palette's typed text, each with the time on the stamps' clock read just before
    /// it and the text it left in the box (the open palette's query read just after it).
    /// </summary>
    private sealed class TextSends(ShellDriver app, Stopwatch clock)
    {
        private readonly List<(TimeSpan Start, string Typed)> _sends = [];

        /// <summary><see cref="ShellDriver.Type"/>, noted.</summary>
        public void Type(string text) => Send(() => app.Type(text));

        /// <summary><see cref="ShellDriver.PressKey"/> of a key that changes the text, such as Back, noted.</summary>
        public void PressKey(Key key) => Send(() => app.PressKey(key));

        /// <summary>The last send begun no later than <paramref name="at"/> that left <paramref name="typed"/> in the box, or null.</summary>
        public (TimeSpan Start, string Typed)? LastBefore(TimeSpan at, string? typed)
        {
            var index = _sends.FindLastIndex(send => send.Start <= at && string.Equals(send.Typed, typed, StringComparison.Ordinal));
            return index < 0 ? null : _sends[index];
        }

        public string Describe() =>
            _sends.Count == 0
                ? "none"
                : string.Join(", ", _sends.Select(send => string.Create(CultureInfo.InvariantCulture, $"\"{send.Typed}\" from {send.Start.TotalMilliseconds:0} ms")));

        private void Send(Action send)
        {
            var start = clock.Elapsed;
            send();
            _sends.Add((start, app.Palette.Query));
        }
    }

    /// <summary>A backend of the test's that records each request with the window's focused element and the count of focus events a client was told of at that moment.</summary>
    private sealed class FocusNotingSpeech(TopLevel window, FocusEventRecorder focusEvents) : ISpeechBackend
    {
        private readonly List<Note> _notes = [];

        public int Count => _notes.Count;

        public bool IsBroken => false;

        public bool IsWaitingForClient => false;

        /// <summary>Never raised: the fake has no raiser (D487).</summary>
        public event Action? FrontGained
        {
            add { }
            remove { }
        }

        public IReadOnlyList<SpeechRequest> Since(int mark) => [.. _notes.Skip(mark).Select(note => note.Request)];

        public IReadOnlyList<Note> NotesSince(int mark) => [.. _notes.Skip(mark)];

        public SpeechOutcome Announce(SpeechRequest request)
        {
            _notes.Add(new Note(request, window.FocusManager?.GetFocusedElement(), focusEvents.Count));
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

        public sealed record Note(SpeechRequest Request, IInputElement? Focused, int FocusEvents);
    }
}
