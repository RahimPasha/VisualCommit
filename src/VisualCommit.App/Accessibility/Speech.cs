using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using VisualCommit.App.Accessibility.Win32;
using VisualCommit.Core.Logging;

namespace VisualCommit.App.Accessibility;

/// <summary>
/// The one way the app's controls say a text without a peer (D474 (2), D475, D486;
/// docs/phase-8a-design.md 15.1.3, 15.8.3): one backend per top-level window, made by whichever member first
/// resolves that window (every member resolves it); none on the headless platform's stub handle, on
/// macOS and Linux, before Windows 10 1709 and with <c>VISUALCOMMIT_SPEECH=off</c>, so that the
/// controls then do what they did before. UI thread alone.
/// </summary>
/// <remarks>
/// <para>
/// A window's entry keeps a made backend or a definite none, and beside it, as weak references, the
/// window's <see cref="LiveTextProperty"/> elements, to which 15.1.5's rule (<see cref="LiveSettingFor"/>)
/// is applied again whenever the window's backend is made, replaced or dropped, with no walk of the
/// visual tree. A window whose platform handle is missing or zero (not there yet; the headless
/// platform's <c>STUB</c>) is asked again at the next use and never kept as none; a non-zero handle
/// is handed to <see cref="WindowsSpeech.TryMake"/>, whose answer is kept.
/// </para>
/// <para>
/// A backend that has latched (<see cref="ISpeechBackend.IsBroken"/>) is dropped as soon as this
/// class finds it so: when it comes into its window, after every call into it, and at
/// <see cref="IsAnnouncing"/> and <see cref="LiveSettingFor"/> before they answer. A dropped backend
/// leaves its window at once (a kept none from then on, <see cref="UseBackend"/> aside), the window's
/// live elements are Polite again, its handlers are detached, its tries stop, and it is disposed once
/// in a job posted at <see cref="DispatcherPriority.Background"/>, never inside a call of the backend.
/// The backend writes its own Warning; this class writes none, and no announced word reaches the log
/// (15.1.8).
/// </para>
/// <para>
/// While a window's backend waits for a client (<see cref="ISpeechBackend.IsWaitingForClient"/>,
/// 15.8.3's 3.4), the window's entry runs one try every <see cref="RetryPeriod"/>: a one-shot timer of
/// the entry's clock, armed again after each try, whose callback posts the try at
/// <see cref="DispatcherPriority.Background"/> on the UI thread, so that it runs when the UI thread is
/// free and after any input; the try calls <see cref="ISpeechBackend.TryAgain"/>. The timer is armed or
/// disposed after every call into the backend and after a backend is made or put in; the close, a drop
/// and <see cref="UseBackend"/> dispose it. Each arming and each disposal raises the entry's generation,
/// and a try's job whose generation is no longer the entry's calls nothing. So every raise is still made
/// inside a call of this class's, and a latch in a try drops the backend before the job ends.
/// </para>
/// <para>
/// The window's <c>Activated</c> does not call the backend: Avalonia raises it inside the window
/// procedure's <c>WM_ACTIVATE</c>, before it gives the remembered focus back. The backend's
/// <see cref="ISpeechBackend.CameToFront"/> is posted instead, after two rounds at
/// <see cref="DispatcherPriority.Loaded"/> (as <c>FocusReturn.WhenActive</c> waits for the remembered
/// focus) and then a job at <see cref="DispatcherPriority.Background"/>, dropped when the window has
/// closed or its backend has been dropped or replaced by then. The backend's
/// <see cref="ISpeechBackend.FrontGained"/> (D487: on Windows the window's <c>WM_NCACTIVATE</c> with a
/// non-zero wParam, which comes also where Avalonia raises no <c>Activated</c>, as at a click on the
/// title bar of a window that started behind another) posts the same job by the same path. The window
/// follows the signal of its backend alone, from the backend's coming in to its leaving (a drop, a
/// replacement, the close), and has one such job at a time: while the job posted for its backend has
/// not run, another activation or signal posts nothing.
/// </para>
/// </remarks>
public static class Speech
{
    /// <summary>The variable that turns the notifications off (15.1.7): <see cref="Off"/>, trimmed and in any case.</summary>
    public const string Variable = "VISUALCOMMIT_SPEECH";

    /// <summary>The value of <see cref="Variable"/> that makes no backend: the polite live regions speak, as on macOS.</summary>
    public const string Off = "off";

    /// <summary>The period of a window's tries while its backend waits for a client (docs/phase-8a-design.md 15.8.4).</summary>
    public static readonly TimeSpan RetryPeriod = TimeSpan.FromMilliseconds(150);

    /// <summary>
    /// On an element whose text the app announces (15.1.5): keeps its
    /// <see cref="AutomationProperties.LiveSettingProperty"/> equal to <see cref="LiveSettingFor"/>,
    /// set when the element is attached to a window's visual tree and again when that window's
    /// backend is made, replaced or dropped. It announces nothing itself. Set back to false, the
    /// element is no longer followed, and one whose live setting this class has set is made Polite,
    /// the answer without a backend: an element this class no longer follows is never left Off, since
    /// a later drop of the backend would not reach it (15.1.3: never Off without a backend that works).
    /// </summary>
    public static readonly AttachedProperty<bool> LiveTextProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("LiveText", typeof(Speech));

    /// <summary>Each top-level window's entry: its backend or none, and its live elements.</summary>
    private static readonly ConditionalWeakTable<TopLevel, WindowSpeech> TopLevels = new();

    /// <summary>Each live element's state: the window whose list holds it.</summary>
    private static readonly ConditionalWeakTable<Control, LiveText> LiveTexts = new();

    /// <summary>The log the backends made from now on write to (<see cref="Configure"/>).</summary>
    private static IAppLog _log = NullAppLog.Instance;

    /// <summary>The last <see cref="Configure"/> read <see cref="Off"/>: no backend is made from then on.</summary>
    private static bool _off;

    static Speech()
    {
        LiveTextProperty.Changed.AddClassHandler<Control>(OnLiveTextChanged);
    }

    public static bool GetLiveText(Control control)
    {
        ArgumentNullException.ThrowIfNull(control);
        return control.GetValue(LiveTextProperty);
    }

    public static void SetLiveText(Control control, bool value)
    {
        ArgumentNullException.ThrowIfNull(control);
        control.SetValue(LiveTextProperty, value);
    }

    /// <summary>
    /// Keeps <paramref name="log"/> for the backends made after this call, and reads
    /// <paramref name="variable"/>, the value of <see cref="Variable"/>: <see cref="Off"/>, trimmed and
    /// in any case, makes no backend from then on, and any other answer, null among them, lets the
    /// next window have one. Process-wide: <c>AppSession.Start</c> and <c>App.ShowNotice</c> call it,
    /// and a later call replaces the earlier one's log and answer; a backend made before keeps the
    /// log it was made with. With the variable set, writes 15.1.8's Info line to
    /// <paramref name="log"/>.
    /// </summary>
    public static void Configure(IAppLog log, string? variable)
    {
        ArgumentNullException.ThrowIfNull(log);
        _log = log;
        _off = string.Equals(variable?.Trim(), Off, StringComparison.OrdinalIgnoreCase);
        if (variable is not null)
        {
            log.Info(_off
                ? $"speech: {Variable}={variable}: no notifications; the polite live regions speak."
                : $"speech: {Variable}={variable}: notifications where Windows has them.");
        }
    }

    /// <summary>The element's window has a backend that is not broken (a broken one is dropped here first).</summary>
    public static bool IsAnnouncing(Visual element)
    {
        ArgumentNullException.ThrowIfNull(element);
        Dispatcher.UIThread.VerifyAccess();
        return EntryOf(element) is { } window && Working(window) is not null;
    }

    /// <summary>
    /// Says <paramref name="request"/> through <paramref name="source"/>'s window's backend:
    /// <see cref="SpeechOutcome.Empty"/> for an empty or white text, <see cref="SpeechOutcome.NoBackend"/>
    /// without a window or a backend, and otherwise the backend's outcome; a backend found broken
    /// after the call (its outcome <see cref="SpeechOutcome.Refused"/> or
    /// <see cref="SpeechOutcome.Failed"/>, or its <see cref="ISpeechBackend.IsBroken"/>) is dropped.
    /// </summary>
    public static SpeechOutcome Announce(Visual source, SpeechRequest request)
    {
        ArgumentNullException.ThrowIfNull(source);
        Dispatcher.UIThread.VerifyAccess();
        var window = EntryOf(source);
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return SpeechOutcome.Empty;
        }

        if (window?.Backend is not { } backend)
        {
            return SpeechOutcome.NoBackend;
        }

        var outcome = backend.Announce(request);
        AfterCall(window, backend, outcome);
        return outcome;
    }

    /// <summary>
    /// The source's window's backend withdraws the activities' entries, held, kept or waiting, in one
    /// call carrying the activities in the order given, a null id among them passed on for the backend
    /// to pass over (docs/phase-8a-design.md 15.8.2, "Withdrawn"; the lead's ruling A); nothing without a
    /// window or a backend. A raise the withdrawal's walk makes is made inside this call; after it the
    /// backend is dropped when it is broken, and its tries stop when it no longer waits.
    /// </summary>
    public static void Withdraw(Visual source, params string[] activityIds)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(activityIds);
        Dispatcher.UIThread.VerifyAccess();
        if (EntryOf(source) is not { Backend: { } backend } window)
        {
            return;
        }

        backend.Withdraw(activityIds);
        AfterCall(window, backend, outcome: null);
    }

    /// <summary>15.1.5's rule: <see cref="AutomationLiveSetting.Off"/> where <see cref="IsAnnouncing"/>, else <see cref="AutomationLiveSetting.Polite"/>; read at each read.</summary>
    public static AutomationLiveSetting LiveSettingFor(Visual element) =>
        IsAnnouncing(element) ? AutomationLiveSetting.Off : AutomationLiveSetting.Polite;

    /// <summary>
    /// For the tests: gives <paramref name="topLevel"/> <paramref name="backend"/>, or none for null,
    /// in place of what it had (disposing that, unless it is the same), drops it at once when it is
    /// broken already, and applies 15.1.5's rule again to the window's live elements.
    /// <see cref="Configure"/>'s answer does not touch it. A backend put in so is disposed when the
    /// window closes, like a made one. <paramref name="clock"/>, when given, is the window's clock for
    /// its tries' timer from now on (<see cref="TimeProvider.System"/> otherwise, and for every backend
    /// <see cref="WindowsSpeech.TryMake"/> makes).
    /// </summary>
    public static void UseBackend(TopLevel topLevel, ISpeechBackend? backend, TimeProvider? clock = null)
    {
        ArgumentNullException.ThrowIfNull(topLevel);
        Dispatcher.UIThread.VerifyAccess();
        var window = TopLevels.GetValue(topLevel, static key => new WindowSpeech(key));
        StopTries(window);
        window.Clock = clock ?? TimeProvider.System;
        var old = window.Backend;
        window.Kept = true;
        window.Backend = backend;
        if (old is not null && !ReferenceEquals(old, backend))
        {
            old.Dispose();
        }

        if (backend is null)
        {
            DetachHandlers(window);
        }
        else
        {
            AttachHandlers(window);
        }

        // A backend broken already leaves at once, before the rule is applied (15.1.5: Off only where IsAnnouncing).
        Working(window);
        Apply(window);
        if (window.Backend is { } kept)
        {
            ArmTries(window, kept);
        }
    }

    /// <summary>The entry of <paramref name="element"/>'s window, its backend resolved by the zero-handle rule; null for an element in no window.</summary>
    private static WindowSpeech? EntryOf(Visual element) =>
        TopLevel.GetTopLevel(element) is { } topLevel ? Resolve(topLevel) : null;

    /// <summary>
    /// The window's entry, made at its first use. A window with no backend kept yet is asked for one:
    /// no handle or a zero handle is asked again at the next use; a non-zero handle is handed to
    /// <see cref="WindowsSpeech.TryMake"/>, whose answer, a backend or null, is kept (a backend broken
    /// already is dropped at once, before the rule is applied). Nothing is made while
    /// <see cref="Configure"/> last read <see cref="Off"/>.
    /// </summary>
    private static WindowSpeech Resolve(TopLevel topLevel)
    {
        var window = TopLevels.GetValue(topLevel, static key => new WindowSpeech(key));
        if (window.Kept || _off)
        {
            return window;
        }

        if (topLevel.TryGetPlatformHandle() is not { Handle: not 0 })
        {
            return window;
        }

        window.Kept = true;
        if (WindowsSpeech.TryMake(topLevel, _log) is { } made)
        {
            window.Backend = made;
            AttachHandlers(window);
            Working(window);
            Apply(window);
            ArmTries(window, made);
        }

        return window;
    }

    /// <summary>The window's backend, dropped first when it is broken.</summary>
    private static ISpeechBackend? Working(WindowSpeech window)
    {
        if (window.Backend is { IsBroken: true })
        {
            Drop(window);
        }

        return window.Backend;
    }

    /// <summary>
    /// After a call into <paramref name="backend"/>: drops it when it is still the window's and the call
    /// found it broken; else arms or stops the window's tries by its <see cref="ISpeechBackend.IsWaitingForClient"/>.
    /// </summary>
    private static void AfterCall(WindowSpeech window, ISpeechBackend backend, SpeechOutcome? outcome)
    {
        if (ReferenceEquals(window.Backend, backend)
            && (outcome is SpeechOutcome.Refused or SpeechOutcome.Failed || backend.IsBroken))
        {
            Drop(window);
        }

        ArmTries(window, backend);
    }

    /// <summary>
    /// When <paramref name="backend"/> is still the window's (15.8.3's 3.4): while it waits for a client
    /// and no timer is armed, a one-shot timer of the window's clock, one <see cref="RetryPeriod"/> ahead,
    /// whose callback posts the try at Background; when it does not wait, the timer armed disposed. Each
    /// raises the window's generation.
    /// </summary>
    private static void ArmTries(WindowSpeech window, ISpeechBackend backend)
    {
        if (window.Closed || !ReferenceEquals(window.Backend, backend))
        {
            return;
        }

        if (!backend.IsWaitingForClient)
        {
            StopTries(window);
            return;
        }

        if (window.Tries is not null)
        {
            return;
        }

        var generation = ++window.TriesGeneration;
        window.Tries = window.Clock.CreateTimer(
            _ => Dispatcher.UIThread.Post(() => Try(window, backend, generation), DispatcherPriority.Background),
            null,
            RetryPeriod,
            Timeout.InfiniteTimeSpan);
    }

    /// <summary>The window's timer, if armed, disposed and cleared, and its generation raised, so that a try's job already posted calls nothing.</summary>
    private static void StopTries(WindowSpeech window)
    {
        if (window.Tries is not { } timer)
        {
            return;
        }

        window.Tries = null;
        window.TriesGeneration++;
        timer.Dispose();
    }

    /// <summary>
    /// A try's posted job (15.8.3's 3.4): nothing when the window has closed, its backend has been dropped
    /// or replaced, or its timer has been disposed or replaced since the callback posted it; else the
    /// timer cleared, the backend's <see cref="ISpeechBackend.TryAgain"/>, and the call's end as after
    /// every call, which arms the next try while the backend still waits.
    /// </summary>
    private static void Try(WindowSpeech window, ISpeechBackend backend, int generation)
    {
        if (window.Closed || !ReferenceEquals(window.Backend, backend) || window.TriesGeneration != generation)
        {
            return;
        }

        if (window.Tries is { } timer)
        {
            window.Tries = null;
            timer.Dispose();
        }

        backend.TryAgain();
        AfterCall(window, backend, outcome: null);
    }

    /// <summary>
    /// The window's backend leaves it at once: a kept none from then on, its live elements Polite,
    /// its handlers detached, its tries stopped; the backend is disposed once, in a job posted at Background.
    /// </summary>
    private static void Drop(WindowSpeech window)
    {
        if (window.Backend is not { } backend)
        {
            return;
        }

        window.Backend = null;
        window.Kept = true;
        StopTries(window);
        DetachHandlers(window);
        Apply(window);
        Dispatcher.UIThread.Post(backend.Dispose, DispatcherPriority.Background);
    }

    /// <summary>Applies 15.1.5's rule to every live element the window's list holds, and forgets the ones gone.</summary>
    private static void Apply(WindowSpeech window)
    {
        var setting = window.Backend is null ? AutomationLiveSetting.Polite : AutomationLiveSetting.Off;
        window.Elements.RemoveAll(reference => !reference.TryGetTarget(out _));
        foreach (var reference in window.Elements.ToList())
        {
            if (reference.TryGetTarget(out var element))
            {
                AutomationProperties.SetLiveSetting(element, setting);
            }
        }
    }

    /// <summary>
    /// The window's handlers on, for its backend: the front's on that backend's
    /// <see cref="ISpeechBackend.FrontGained"/> alone (D487), and, once, its <c>Activated</c> and
    /// <c>Closed</c>.
    /// </summary>
    private static void AttachHandlers(WindowSpeech window)
    {
        FollowFront(window, window.Backend);
        if (window.HandlersAttached)
        {
            return;
        }

        window.HandlersAttached = true;
        if (window.TopLevel is WindowBase activatable)
        {
            activatable.Activated += window.OnActivated;
        }

        window.TopLevel.Closed += window.OnClosed;
    }

    /// <summary>The window's handlers off: the front's on the backend it followed (D487), and its <c>Activated</c> and <c>Closed</c>.</summary>
    private static void DetachHandlers(WindowSpeech window)
    {
        FollowFront(window, null);
        if (!window.HandlersAttached)
        {
            return;
        }

        window.HandlersAttached = false;
        if (window.TopLevel is WindowBase activatable)
        {
            activatable.Activated -= window.OnActivated;
        }

        window.TopLevel.Closed -= window.OnClosed;
    }

    /// <summary>
    /// The window's front handler on <paramref name="backend"/>'s <see cref="ISpeechBackend.FrontGained"/>
    /// alone, taken off the backend it was on before; on none for null (D487).
    /// </summary>
    private static void FollowFront(WindowSpeech window, ISpeechBackend? backend)
    {
        if (ReferenceEquals(window.FrontSource, backend))
        {
            return;
        }

        if (window.FrontSource is { } followed)
        {
            followed.FrontGained -= window.OnFrontGained;
        }

        window.FrontSource = backend;
        if (backend is not null)
        {
            backend.FrontGained += window.OnFrontGained;
        }
    }

    /// <summary>
    /// The window was activated, or its backend's <see cref="ISpeechBackend.FrontGained"/> came (D487):
    /// the backend's <see cref="ISpeechBackend.CameToFront"/> is posted after two rounds at Loaded and
    /// then a job at Background, never called here. One such job per window at a time: while the job
    /// posted for the window's backend has not run, another activation or signal posts nothing.
    /// </summary>
    private static void PostFront(WindowSpeech window)
    {
        if (window.Backend is not { } backend || ReferenceEquals(window.FrontPending, backend))
        {
            return;
        }

        window.FrontPending = backend;
        Dispatcher.UIThread.Post(
            () => Dispatcher.UIThread.Post(
                () => Dispatcher.UIThread.Post(() => CameToFront(window, backend), DispatcherPriority.Background),
                DispatcherPriority.Loaded),
            DispatcherPriority.Loaded);
    }

    /// <summary>
    /// The posted job of an activation or a front signal: the window's front job no longer pending; dropped
    /// when the window has closed or the backend is no longer its own.
    /// </summary>
    private static void CameToFront(WindowSpeech window, ISpeechBackend backend)
    {
        if (ReferenceEquals(window.FrontPending, backend))
        {
            window.FrontPending = null;
        }

        if (window.Closed || !ReferenceEquals(window.Backend, backend))
        {
            return;
        }

        backend.CameToFront();
        AfterCall(window, backend, outcome: null);
    }

    /// <summary>The window closed: its tries stop, its backend is disposed once, here, and it never has one again.</summary>
    private static void OnWindowClosed(WindowSpeech window)
    {
        window.Closed = true;
        window.Kept = true;
        StopTries(window);
        var backend = window.Backend;
        window.Backend = null;
        DetachHandlers(window);
        Apply(window);
        backend?.Dispose();
    }

    private static void OnLiveTextChanged(Control control, AvaloniaPropertyChangedEventArgs change)
    {
        var state = LiveTexts.GetValue(control, static _ => new LiveText());
        if (change.GetNewValue<bool>())
        {
            if (state.Followed)
            {
                return;
            }

            state.Followed = true;
            control.AttachedToVisualTree += OnLiveTextAttached;
            control.DetachedFromVisualTree += OnLiveTextDetached;
            if (TopLevel.GetTopLevel(control) is not null)
            {
                Join(control, state);
            }
        }
        else if (state.Followed)
        {
            state.Followed = false;
            control.AttachedToVisualTree -= OnLiveTextAttached;
            control.DetachedFromVisualTree -= OnLiveTextDetached;
            Leave(control, state);
            if (state.Set)
            {
                // No longer followed, so no later drop reaches it: never left Off.
                state.Set = false;
                AutomationProperties.SetLiveSetting(control, AutomationLiveSetting.Polite);
            }
        }
    }

    private static void OnLiveTextAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control control && LiveTexts.TryGetValue(control, out var state))
        {
            Join(control, state);
        }
    }

    private static void OnLiveTextDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control control && LiveTexts.TryGetValue(control, out var state))
        {
            Leave(control, state);
        }
    }

    /// <summary>The element is in a window: it joins that window's list, and its live setting follows 15.1.5's rule there.</summary>
    private static void Join(Control control, LiveText state)
    {
        if (TopLevel.GetTopLevel(control) is not { } topLevel)
        {
            return;
        }

        var window = TopLevels.GetValue(topLevel, static key => new WindowSpeech(key));
        if (!ReferenceEquals(state.Window, window))
        {
            Leave(control, state);
            window.Elements.Add(new WeakReference<Control>(control));
            state.Window = window;
        }

        // Read after joining: a backend this read makes applies the rule to the list, this element in it.
        state.Set = true;
        AutomationProperties.SetLiveSetting(control, LiveSettingFor(control));
    }

    /// <summary>The element left its window: it leaves that window's list and keeps the setting it has.</summary>
    private static void Leave(Control control, LiveText state)
    {
        if (state.Window is not { } window)
        {
            return;
        }

        window.Elements.RemoveAll(reference => !reference.TryGetTarget(out var element) || ReferenceEquals(element, control));
        state.Window = null;
    }

    /// <summary>A top-level window's speech: its backend or none, whether that is kept, its live elements, its handlers and its tries.</summary>
    private sealed class WindowSpeech
    {
        public WindowSpeech(TopLevel topLevel)
        {
            TopLevel = topLevel;
            OnActivated = (_, _) => PostFront(this);
            OnFrontGained = () => PostFront(this);
            OnClosed = (_, _) => OnWindowClosed(this);
        }

        public TopLevel TopLevel { get; }

        /// <summary>The window's backend; null for none.</summary>
        public ISpeechBackend? Backend { get; set; }

        /// <summary>The backend, or none, is kept: the window is not asked again (a made one, a definite none, a dropped one, <see cref="UseBackend"/>'s, a closed window).</summary>
        public bool Kept { get; set; }

        /// <summary>The window has closed.</summary>
        public bool Closed { get; set; }

        /// <summary>The window's live elements, attached to its visual tree, as weak references.</summary>
        public List<WeakReference<Control>> Elements { get; } = [];

        public bool HandlersAttached { get; set; }

        public EventHandler OnActivated { get; }

        /// <summary>The window's handler on its backend's <see cref="ISpeechBackend.FrontGained"/> (D487).</summary>
        public Action OnFrontGained { get; }

        public EventHandler OnClosed { get; }

        /// <summary>The backend whose <see cref="ISpeechBackend.FrontGained"/> <see cref="OnFrontGained"/> is on; null for none.</summary>
        public ISpeechBackend? FrontSource { get; set; }

        /// <summary>The backend whose front job (<see cref="PostFront"/>) is posted and has not run yet; null for none.</summary>
        public ISpeechBackend? FrontPending { get; set; }

        /// <summary>The clock of the tries' timer: <see cref="TimeProvider.System"/>, or the one <see cref="UseBackend"/> was given.</summary>
        public TimeProvider Clock { get; set; } = TimeProvider.System;

        /// <summary>The one-shot timer of the next try, armed or fired and its job not yet run; null for none (15.8.3's 3.4).</summary>
        public ITimer? Tries { get; set; }

        /// <summary>Raised at each arming and each disposal of <see cref="Tries"/>: a try's job of another generation calls nothing.</summary>
        public int TriesGeneration { get; set; }
    }

    /// <summary>A live element's state: whether it is followed, the window whose list holds it, and whether this class has set its live setting.</summary>
    private sealed class LiveText
    {
        public bool Followed { get; set; }

        public WindowSpeech? Window { get; set; }

        /// <summary>This class has set the element's live setting since it was last made live (at a join, and through its window's list after it).</summary>
        public bool Set { get; set; }
    }
}
