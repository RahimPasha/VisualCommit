using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.EventHandlers;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;
using VisualCommit.App.Services;
using VisualCommit.Core;
using VisualCommit.Core.Session;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;
using UIA = Interop.UIAutomationClient;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// The cold listener's driver (Phase8aColdListener; D474 (3), D477; docs/phase-8a-design.md 15.4.2): a recording of
/// what UI Automation tells a screen reader that never reads below what it is handed, and the focused element in words.
/// Every call here is one a screen reader makes, or one harmless to the app's tree: the desktop's root element, the window
/// taken by its handle, event registrations (the focus, live regions' and notifications', which a screen reader makes; the
/// window's record-only property and structure registrations, which add no node, since the bridge has no
/// IRawElementProviderAdviseEvents), UI Automation's focused element, and reads of the properties of the focused element and
/// of event senders, their own properties alone (one <c>GetCurrentPropertyValueEx</c> each, no cache; a focus sender's class
/// and live setting among them, which the bridge answers from the sender's own peer). None returns another element of the
/// app's tree (no search, no walk, no Selection pattern, no point) but one: <see cref="FocusedWithContext"/> reads the
/// focused element's ancestors in the control view, as a screen reader reads the context it says with the focus, and only
/// the first-run facts call it (D490, docs/phase-8a-design.md 15.13.4), whose screen has no graph row whose node it could
/// make. One call reads an element a test found on purpose, and only a control or a fact warm by design makes it:
/// <see cref="LiveSettingOf"/>. The keys of one input (<see cref="PressInOneInput"/>) and a start whose process the listener
/// knows from its first instant (<see cref="LaunchHeard"/>) are the listener's too.
/// </summary>
public sealed partial class RealApp
{
    /// <summary>
    /// Starts the cold listener on this app (<see cref="ColdListener"/>), with this app's own UI Automation, after its
    /// start: call it before the first key, and dispose it before the app closes. Launch 13 records with it too (design
    /// 15.4.6).
    /// </summary>
    public ColdListener ListenCold() => new(_automation, ownsAutomation: false, Window, _process.Id);

    /// <summary>
    /// Starts the built app as <see cref="Launch(string, SessionState, IReadOnlyDictionary{string, string?}?)"/> does (the
    /// session written first when one is given; none written when <paramref name="session"/> is null), for a listener
    /// registered before the start (<see cref="ColdListener.BeforeLaunch"/>): the listener is told the app's process the
    /// moment <c>Process.Start</c> returns, before the app can have made a window or raised an event, so that its reader
    /// reads the app's senders as they arrive from the first one on (the first-run screen's start focus, D490,
    /// docs/phase-8a-design.md 15.13.4). The rest is <see cref="Launch(string, IReadOnlyDictionary{string, string?}?)"/>'s own
    /// body (<c>Start</c>, one method for both): the main window waited for, kept above every other window, the app idle; a
    /// listener that refuses the process (one that listens to another already) stops the app before the exception leaves.
    /// The caller then calls <see cref="ColdListener.Attach"/>.
    /// </summary>
    public static RealApp LaunchHeard(ColdListener ears, string dataDirectory, SessionState? session, IReadOnlyDictionary<string, string?>? environment = null)
    {
        ArgumentNullException.ThrowIfNull(ears);
        ArgumentException.ThrowIfNullOrEmpty(dataDirectory);
        if (session is not null)
        {
            JsonSessionStore.Write(new AppPaths(dataDirectory).SessionFile, session);
        }

        // Launch's own body, the listener told the process right after Process.Start (a hook that throws stops the app).
        return Start(dataDirectory, environment, process => ears.Expect(process.Id));
    }

    /// <summary>
    /// UI Automation's focused element in words for run.txt, read as a screen reader reads it: <c>GetFocusedElement</c>,
    /// then its process; for the app's (or one whose process could not be read), its own id, control type and name; for
    /// another program's, its process alone, as the listener's reader asks another program nothing; <c>none</c> when there is
    /// none or it cannot be read.
    /// </summary>
    public string FocusedInWords()
    {
        if (FocusedElement() is not { } focused)
        {
            return "none";
        }

        var process = ReadOr<int?>(() => focused.Properties.ProcessId.ValueOrDefault, null);
        if (process is { } other && other != _process.Id)
        {
            return $"an element of another program (process {other.ToString(System.Globalization.CultureInfo.InvariantCulture)}), not the app's";
        }

        var id = ReadOr(() => focused.Properties.AutomationId.ValueOrDefault, NotReadable);
        var type = ReadOr(() => focused.Properties.ControlType.ValueOrDefault.ToString(), NotReadable);
        var name = ReadOr(() => focused.Properties.Name.ValueOrDefault, NotReadable);
        var whose = process is null ? ", process unknown" : string.Empty;
        return $"{(string.IsNullOrEmpty(id) ? "(no id)" : id)} ({type}) \"{name}\"{whose}";
    }

    /// <summary>How many ancestors of the focused element <see cref="FocusedWithContext"/> reads at most: the window's own children lie fewer steps away.</summary>
    private const int MostAncestors = 8;

    /// <summary>
    /// UI Automation's focused element and its context, read as a screen reader reads them when it says the focus (D490,
    /// docs/phase-8a-design.md 15.13.4): <c>GetFocusedElement</c>, its own properties (<see cref="ColdElement"/>), then its
    /// ancestors in the control view, nearest first (<c>GetParent</c> of UI Automation's control view walker, each read by its
    /// own properties), up to and including the first that <see cref="ColdHearing.IsPassedOver"/> does not pass over, at most
    /// <see cref="MostAncestors"/>. For an element of another program its process alone, and no ancestor (another program is
    /// asked nothing more). Null and none when nothing has the focus or the read fails. UI Automation's focused element is the
    /// desktop's: call it only while the app's window is the foreground window, or it reads another program's.
    /// </summary>
    public (ColdElement? Focused, IReadOnlyList<ColdElement> Ancestors) FocusedWithContext()
    {
        if (FocusedElement() is not { } focused)
        {
            return (null, []);
        }

        var element = ElementOf(focused);
        if (!element.FromApp && element.ProcessId is not null)
        {
            return (element, []);
        }

        List<ColdElement> ancestors = [];
        var walker = _automation.TreeWalkerFactory.GetControlViewWalker();
        var at = focused;
        for (var step = 0; step < MostAncestors; step++)
        {
            var parent = ReadOr<AutomationElement?>(() => walker.GetParent(at), null);
            if (parent is null)
            {
                break;
            }

            var read = ElementOf(parent);
            ancestors.Add(read);
            if (!ColdHearing.IsPassedOver(read))
            {
                break;
            }

            at = parent;
        }

        return (element, ancestors);
    }

    /// <summary>
    /// One element by its own properties (<see cref="ColdElement"/>): its process id first; for another program's nothing
    /// more; else its automation id, control type, localized control type, name and help text, each
    /// <see cref="NotReadable"/> where its read fails.
    /// </summary>
    private ColdElement ElementOf(AutomationElement element)
    {
        var process = ReadOr<int?>(() => element.Properties.ProcessId.ValueOrDefault, null);
        if (process is { } other && other != _process.Id)
        {
            return new ColdElement(FromApp: false, other, null, null, null, null, null);
        }

        return new ColdElement(
            FromApp: process is not null,
            process,
            ReadOr(() => element.Properties.AutomationId.ValueOrDefault, NotReadable),
            ReadOr(() => element.Properties.ControlType.ValueOrDefault.ToString(), NotReadable),
            ReadOr(() => element.Properties.LocalizedControlType.ValueOrDefault, NotReadable),
            ReadOr(() => element.Properties.Name.ValueOrDefault, NotReadable),
            ReadOr(() => element.Properties.HelpText.ValueOrDefault ?? string.Empty, NotReadable));
    }

    /// <summary>
    /// UI Automation's focused element's automation id and runtime id (its parts joined by dots, as the listener writes a
    /// sender's), read as a screen reader reads them: <c>GetFocusedElement</c>, then two of its own properties. Both null when
    /// nothing has the focus or it cannot be read; <see cref="NotReadable"/> for a read that fails. The cold facts compare the
    /// runtime id with the one of the last focus event onto the row (design 15.4.4 fact 1).
    /// </summary>
    public (string? Id, string? RuntimeId) FocusedIdAndRuntimeId()
    {
        if (FocusedElement() is not { } focused)
        {
            return (null, null);
        }

        return (
            ReadOr(() => focused.Properties.AutomationId.ValueOrDefault, NotReadable),
            ReadOr(() => ColdHearing.Words(focused.Properties.RuntimeId.ValueOrDefault), NotReadable));
    }

    /// <summary>
    /// The live setting of <paramref name="element"/> itself, read raw as the listener's reader reads a sender's
    /// (<c>GetCurrentPropertyValueEx</c> with the default ignored) and put into <see cref="ColdHearing.LiveSettingName"/>'s
    /// words: <c>Off</c>, <c>Polite</c>, <c>Assertive</c>, <c>not supported</c>, or <see cref="NotReadable"/> when the read
    /// fails. For an element a control found on purpose (design 15.4.2, 15.4.5); never for one the listener was not handed.
    /// </summary>
    public string LiveSettingOf(AutomationElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        try
        {
            var native = ((UIA3FrameworkAutomationElement)element.FrameworkAutomationElement).NativeElement;
            var value = native.GetCurrentPropertyValueEx(_automation.PropertyLibrary.Element.LiveSetting.Id, 1);
            return Equals(value, element.Automation.NotSupportedValue) ? "not supported" : ColdHearing.LiveSettingName(value);
        }
        catch (Exception ex) when (IsReadFailure(ex) || ex is InvalidCastException)
        {
            return NotReadable;
        }
    }

    /// <summary>
    /// <paramref name="key"/> pressed <paramref name="times"/> times in one input (design 15.4.2; D478, R3): one
    /// <c>SendInput</c> call of <c>2 × times</c> key events, down and up by turns, so that the app receives every press
    /// before it has handled the first, as from a key held down; a navigation key goes as its extended scan code, as
    /// <see cref="PressKeys"/> sends it. Sent only while the window is the foreground window (else an
    /// <see cref="InvalidOperationException"/> and nothing is sent); a call that Windows takes only in part throws a
    /// <see cref="System.ComponentModel.Win32Exception"/>. Then the app idle, as after every input.
    /// </summary>
    public void PressInOneInput(VirtualKeyShort key, int times)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(times, 1);
        if (!ForegroundIsThis)
        {
            throw new InvalidOperationException($"The app's window is not the foreground window: {times} × {key} in one input would reach another window, so none is sent.");
        }

        var scanCode = ExtendedScanCode(key);
        var inputs = new OneInput.Input[2 * times];
        for (var press = 0; press < times; press++)
        {
            inputs[2 * press] = OneInput.Key(key, scanCode, up: false);
            inputs[(2 * press) + 1] = OneInput.Key(key, scanCode, up: true);
        }

        var sent = OneInput.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<OneInput.Input>());
        if (sent != inputs.Length)
        {
            var error = Marshal.GetLastPInvokeError();
            throw new System.ComponentModel.Win32Exception(error, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"SendInput took {sent} of {inputs.Length} key events of {times} × {key} (error {error})."));
        }

        WaitUntilIdle();
    }

    /// <summary>
    /// The events a screen reader that never reads below what it is handed is told:
    /// <list type="bullet">
    /// <item>focus changes, system-wide (<c>AddFocusChangedEventHandler</c>, which cannot be narrowed);</item>
    /// <item>LiveRegionChanged and Notification events on the desktop's subtree;</item>
    /// <item>for the record only, never counted: Name, HelpText, ItemStatus and the Selection pattern's Selection changes,
    /// and StructureChanged, on the app's window's subtree (the spike's S1 had Name, HelpText and Selection registered so on
    /// the window and the row stayed cold).</item>
    /// </list>
    /// Made after the app's start (<see cref="RealApp.ListenCold"/>, with the app's own UI Automation, all of it registered
    /// at once), or before it (<see cref="BeforeLaunch"/>, with a UI Automation of its own: the first two registered at
    /// once, the window's at <see cref="Attach"/>). Each handler only queues its kind, its sender, its arguments and the time,
    /// and makes no UI Automation call. A reader thread of the listener's own, started before the first registration, takes
    /// each queued event at once and reads its sender's own properties then, within milliseconds of the event's arrival, as a
    /// screen reader reads a live region's name on its event: never later, when a text that moved on would give its later
    /// words. It reads the process id first; for a sender of another process nothing more (another program is not asked), and
    /// while the app's process is not known yet every sender counts as another program's; for a sender of the app's process,
    /// or one whose process could not be read, its id, control type, class, name, live setting (raw, and through FlaUI's
    /// typed property for the record) and runtime id, for a focus event from the app its help text, and for a focus event
    /// from the app onto <c>GraphSelectedRow</c> also its PositionInSet, SizeOfSet and SelectionItem's IsSelected, what
    /// Narrator's ListItem template adds. No cache request is made: FlaUI 5.0.0 passes none to the registrations, and every
    /// read is a current one. <see cref="Drain"/> gives what the reader has read, once it has caught up. Disposing it removes
    /// every handler, stops the reader and, for a listener made before the start, releases its UI Automation.
    /// </summary>
    public sealed class ColdListener : IDisposable
    {
        /// <summary>
        /// UIA_PositionInSetPropertyId (30152; Windows 10 1703 and later), by its name in the Windows SDK's UIAutomationClient,
        /// as the Interop assembly FlaUI ships has it; FlaUI 5.0.0's property library names no PositionInSet.
        /// </summary>
        internal const int PositionInSetPropertyId = UIA.UIA_PropertyIds.UIA_PositionInSetPropertyId;

        /// <summary>UIA_SizeOfSetPropertyId (30153), by its name, as <see cref="PositionInSetPropertyId"/>.</summary>
        internal const int SizeOfSetPropertyId = UIA.UIA_PropertyIds.UIA_SizeOfSetPropertyId;

        /// <summary>
        /// UIA_SelectionItemSelectionContainerPropertyId (30080), by its name: the one property of a sender this listener
        /// must never read, since the bridge answers it by making the graph's node (<c>GetSelectionContainer</c>, a call that
        /// returns another element). Held here only so that ColdListenerRuleTests can hold that no id read is it.
        /// </summary>
        internal const int SelectionContainerPropertyId = UIA.UIA_PropertyIds.UIA_SelectionItemSelectionContainerPropertyId;

        /// <summary>How long <see cref="Drain"/> waits for the reader to read what has arrived before it gives what it has.</summary>
        private static readonly TimeSpan CatchUpLimit = TimeSpan.FromSeconds(1);

        private readonly UIA3Automation _automation;
        private readonly bool _ownsAutomation;
        private readonly int _isSelectedPropertyId;
        private readonly int _liveSettingPropertyId;
        private readonly ConcurrentQueue<Queued> _queue = new();
        private readonly SemaphoreSlim _arrived = new(0);
        private readonly Thread _reader;
        private readonly List<ColdEvent> _events = [];
        private readonly Lock _gate = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly List<IDisposable> _handlers = [];
        private readonly List<string> _registered = [];

        /// <summary>The app's process id; 0 while it is not known (a listener made before the start, before <see cref="Expect"/>).</summary>
        private int _appProcessId;

        private int _unread;
        private volatile bool _stopping;
        private bool _windowRegistered;
        private bool _disposed;

        /// <summary>The event the reader is reading now, taken from the queue and not kept yet; null between reads. Under <see cref="_gate"/>.</summary>
        private Queued? _reading;

        /// <summary>What removing a handler threw at <see cref="Dispose"/>, in words: the other handlers are removed all the same.</summary>
        private readonly List<string> _removalFailures = [];

        internal ColdListener(UIA3Automation automation, bool ownsAutomation, AutomationElement? window, int? appProcessId)
        {
            _automation = automation;
            _ownsAutomation = ownsAutomation;
            _appProcessId = appProcessId ?? 0;

            // FlaUI's own ids, from its property table: no number typed by hand stands between a read and the one id
            // that would warm the graph (SelectionContainer, 30080, beside IsSelected's 30079).
            _isSelectedPropertyId = automation.PropertyLibrary.SelectionItem.IsSelected.Id;
            _liveSettingPropertyId = automation.PropertyLibrary.Element.LiveSetting.Id;
            _reader = new Thread(ReadArrivals) { IsBackground = true, Name = "The cold listener's reader" };
            _reader.Start();
            try
            {
                _handlers.Add(automation.RegisterFocusChangedEvent(sender => Arrive(new Queued(ColdEventKind.Focus, sender, _clock.Elapsed))));
                _registered.Add("FocusChanged (system-wide)");

                var desktop = automation.GetDesktop();
                _handlers.Add(desktop.RegisterAutomationEvent(
                    automation.EventLibrary.Element.LiveRegionChangedEvent,
                    TreeScope.Subtree,
                    (sender, _) => Arrive(new Queued(ColdEventKind.LiveRegion, sender, _clock.Elapsed))));
                _registered.Add("LiveRegionChanged (the desktop's subtree)");

                _handlers.Add(desktop.RegisterNotificationEvent(
                    TreeScope.Subtree,
                    (sender, kind, processing, display, activity) => Arrive(new Queued(ColdEventKind.Notification, sender, _clock.Elapsed)
                    {
                        Notified = kind,
                        Processing = processing,
                        DisplayString = display,
                        ActivityId = activity,
                    })));
                _registered.Add("Notification (the desktop's subtree)");

                if (window is not null)
                {
                    RegisterWindow(window);
                }

                _registered.Add("each sender's own properties read by a reader thread of the listener's own as its event arrives; the handlers only queue");
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        /// <summary>What was registered, in order, for run.txt.</summary>
        public IReadOnlyList<string> Registered
        {
            get
            {
                lock (_gate)
                {
                    return [.. _registered];
                }
            }
        }

        /// <summary>How long the listener has run: a mark to take before a key.</summary>
        public TimeSpan Now => _clock.Elapsed;

        /// <summary>The events that have arrived and that the reader has not read yet: 0 unless a read is held up (a hung sender).</summary>
        public int Unread => Math.Max(0, Volatile.Read(ref _unread));

        /// <summary>
        /// The events that came before <paramref name="mark"/> (their <see cref="ColdEvent.At"/>) and that the reader has not
        /// kept yet: those still queued and the one it is reading. An event that came at or after the mark is not counted, so
        /// that a step ended at the mark is not charged with what came after it (another program's focus event among them).
        /// </summary>
        public int UnreadBefore(TimeSpan mark)
        {
            lock (_gate)
            {
                return _queue.Count(item => item.At < mark) + (_reading is { } reading && reading.At < mark ? 1 : 0);
            }
        }

        /// <summary>
        /// Waits until the reader has kept every event that came before <paramref name="mark"/> (<see cref="UnreadBefore"/> is
        /// 0), at most <see cref="CatchUpLimit"/>, and returns <see cref="UnreadBefore"/> as the wait ended: 0 when the reader
        /// caught up. Taken before a step's events are (<see cref="Drain"/>, <see cref="Since"/>), so that no event that came
        /// before the mark is in neither those events nor the count: when it returns 0 every such event is kept before they
        /// are taken; when it gave up, a caller keeps the larger of what it returned and <see cref="UnreadBefore"/> after the
        /// events were taken, since an event kept between the taking and that later count was not kept when this one was
        /// taken. That larger count may then hold an event the taking caught, and so overstate what is missing: when the reader
        /// catches up during the taking's own second (<see cref="Drain"/>'s catch-up), the taking holds every event that came
        /// before the mark while the count keeps what this wait last saw; it is not 0 only when the reader was held up for
        /// the whole of the limit. Left aside: an event whose handler had read the clock before the mark and had not queued it
        /// yet when the count was taken (<see cref="Arrive"/>'s two statements; inferred negligible).
        /// </summary>
        public int CatchUpBefore(TimeSpan mark)
        {
            var waited = Stopwatch.StartNew();
            var unread = UnreadBefore(mark);
            while (unread > 0 && waited.Elapsed < CatchUpLimit)
            {
                Thread.Sleep(5);
                unread = UnreadBefore(mark);
            }

            return unread;
        }

        /// <summary>What removing a handler threw at <see cref="Dispose"/>, in words, for run.txt; empty when every removal went through.</summary>
        public IReadOnlyList<string> RemovalFailures
        {
            get
            {
                lock (_gate)
                {
                    return [.. _removalFailures];
                }
            }
        }

        /// <summary>
        /// A listener registered before the app starts (design 15.4.2, D477): a UI Automation of its own, focus changes
        /// system-wide, and LiveRegionChanged and Notification on the desktop's subtree, registered now, so that, as a screen
        /// reader's that runs before the app, its registrations are in place when the app makes its window and gives its
        /// first focus (D490, docs/phase-8a-design.md 15.13.4). Every sender counts as another program's until the app's process is known:
        /// <see cref="RealApp.LaunchHeard"/> tells it the moment the process starts, and <see cref="Attach"/> registers the
        /// window's record-only events.
        /// </summary>
        public static ColdListener BeforeLaunch()
        {
            var automation = new UIA3Automation();
            try
            {
                return new ColdListener(automation, ownsAutomation: true, window: null, appProcessId: null);
            }
            catch
            {
                automation.Dispose();
                throw;
            }
        }

        /// <summary>
        /// The registrations of <see cref="BeforeLaunch"/> (a UI Automation of its own, focus changes system-wide,
        /// LiveRegionChanged and Notification on the desktop's subtree, the same constructor), made once the app runs, with
        /// its process known from the first event on, so that no sender of the app's that arrives during the registration is
        /// read as another program's: the spike's arm C's listener (SpikeColdStart's RegisterListener), which
        /// <see cref="ColdRegistration"/> makes on a thread of its own for <c>Cold_first_run_registering</c>.
        /// </summary>
        internal static ColdListener ForProcess(int processId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(processId);
            var automation = new UIA3Automation();
            try
            {
                return new ColdListener(automation, ownsAutomation: true, window: null, appProcessId: processId);
            }
            catch
            {
                automation.Dispose();
                throw;
            }
        }

        /// <summary>
        /// The app's process, as <see cref="RealApp.LaunchHeard"/> knows it right after <c>Process.Start</c>: from now on its
        /// senders are the app's, their own properties read as they arrive.
        /// </summary>
        internal void Expect(int processId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(processId);
            var known = Interlocked.CompareExchange(ref _appProcessId, processId, 0);
            if (known != 0 && known != processId)
            {
                throw new InvalidOperationException($"The listener already listens to the app's process {known}, not {processId}.");
            }
        }

        /// <summary>
        /// Names the app's process, if <see cref="Expect"/> did not, and marks what came from it before as the app's: such a
        /// sender was read as another program's, its process id alone, and is marked so in its <see cref="ColdEvent.Detail"/>
        /// (with <see cref="RealApp.LaunchHeard"/> there is none). Then registers the window's record-only events, on the
        /// window taken by its handle through the listener's own UI Automation. Once.
        /// </summary>
        public void Attach(RealApp app)
        {
            ArgumentNullException.ThrowIfNull(app);
            ObjectDisposedException.ThrowIf(_disposed, this);
            Expect(app.ProcessId);
            lock (_gate)
            {
                for (var index = 0; index < _events.Count; index++)
                {
                    var heard = _events[index];
                    if (!heard.FromApp && heard.ProcessId == app.ProcessId)
                    {
                        _events[index] = heard with
                        {
                            FromApp = true,
                            Detail = (heard.Detail is null ? string.Empty : heard.Detail + "; ") + "it came before the app's process was known: its sender's own properties were not read",
                        };
                    }
                }
            }

            if (!_windowRegistered)
            {
                RegisterWindow(_automation.FromHandle(app.Handle));
            }
        }

        /// <summary>
        /// Every event so far, in the order the reader read them, each with its sender's own properties as they were read
        /// when it arrived (<see cref="Read"/>). Waits first, at most <see cref="CatchUpLimit"/>, until the reader has read
        /// every event that arrived before the call, so that a step's last event is not left out; what it could not read in
        /// that time comes with a later call (<see cref="Unread"/>). Makes no UI Automation call itself and never throws
        /// for a read that fails (<see cref="RealApp.NotReadable"/> stands for it).
        /// </summary>
        public IReadOnlyList<ColdEvent> Drain()
        {
            var waited = Stopwatch.StartNew();
            while (Volatile.Read(ref _unread) > 0 && waited.Elapsed < CatchUpLimit)
            {
                Thread.Sleep(5);
            }

            lock (_gate)
            {
                return [.. _events];
            }
        }

        /// <summary>The events that came at or after <paramref name="mark"/> (<see cref="Drain"/>).</summary>
        public IReadOnlyList<ColdEvent> Since(TimeSpan mark) => [.. Drain().Where(heard => heard.At >= mark)];

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            List<IDisposable> handlers;
            lock (_gate)
            {
                handlers = [.. _handlers];
                _handlers.Clear();
            }

            foreach (var handler in handlers)
            {
                try
                {
                    handler.Dispose();
                }
                catch (Exception ex) when (IsReadFailure(ex))
                {
                    // The app's window went first: UI Automation has dropped the handler with it.
                }
                catch (Exception ex)
                {
                    // Anything else is kept, and the other handlers are removed all the same.
                    lock (_gate)
                    {
                        _removalFailures.Add($"{handler.GetType().Name}: {ex.GetType().Name}: {ex.Message}");
                    }
                }
            }

            _stopping = true;
            _arrived.Release();

            // A reader held up in a read of a hung sender is left to end by itself (it is a background thread); its
            // semaphore, and a UI Automation of the listener's own, are then left too, since a late handler or that read
            // may still use them.
            if (_reader.Join(TimeSpan.FromSeconds(5)))
            {
                _arrived.Dispose();
                if (_ownsAutomation)
                {
                    _automation.Dispose();
                }
            }
        }

        /// <summary>
        /// The window's record-only events (Name, HelpText, ItemStatus, Selection; StructureChanged) on its subtree, registered
        /// once; each handler kept for <see cref="Dispose"/> as soon as it is registered, so that one registered before a
        /// failure is removed too.
        /// </summary>
        private void RegisterWindow(AutomationElement window)
        {
            var properties = _automation.PropertyLibrary;
            var names = window.RegisterPropertyChangedEvent(
                TreeScope.Subtree,
                (sender, property, value) => Arrive(new Queued(ColdEventKind.Property, sender, _clock.Elapsed) { Property = property.Name, Value = value }),
                properties.Element.Name,
                properties.Element.HelpText,
                properties.Element.ItemStatus,
                properties.Selection.Selection);
            lock (_gate)
            {
                _handlers.Add(names);
                _registered.Add("PropertyChanged Name, HelpText, ItemStatus, Selection.Selection (the window's subtree; recorded, never counted)");
            }

            var structure = window.RegisterStructureChangedEvent(
                TreeScope.Subtree,
                (sender, change, _) => Arrive(new Queued(ColdEventKind.Structure, sender, _clock.Elapsed) { Change = change }));
            lock (_gate)
            {
                _handlers.Add(structure);
                _registered.Add("StructureChanged (the window's subtree; recorded, never counted)");
                _windowRegistered = true;
            }
        }

        /// <summary>A handler's only work: the event queued, counted as unread, and the reader woken. No UI Automation call.</summary>
        private void Arrive(Queued queued)
        {
            Interlocked.Increment(ref _unread);
            _queue.Enqueue(queued);
            try
            {
                _arrived.Release();
            }
            catch (ObjectDisposedException)
            {
                // The listener is gone: an event that came while its handlers were being removed.
            }
        }

        /// <summary>
        /// The reader thread: each queued event read at once (<see cref="Read"/>) and kept, until the listener is disposed.
        /// An event is taken from the queue and marked as the one being read in one step under <see cref="_gate"/>, and kept
        /// and unmarked in one, so that <see cref="UnreadBefore"/> counts each event that is not kept yet once.
        /// </summary>
        private void ReadArrivals()
        {
            while (true)
            {
                _arrived.Wait();
                while (true)
                {
                    Queued? queued;
                    lock (_gate)
                    {
                        if (!_queue.TryDequeue(out queued))
                        {
                            break;
                        }

                        _reading = queued;
                    }

                    ColdEvent heard;
                    try
                    {
                        heard = Read(queued);
                    }
                    catch (Exception ex)
                    {
                        // Every read is guarded (Safe, Raw); this keeps the reader alive against anything else, and says so.
                        heard = new ColdEvent { Kind = queued.Kind, At = queued.At, ReadAt = _clock.Elapsed, Detail = $"the reader failed on it: {ex.GetType().Name}: {ex.Message}" };
                    }

                    lock (_gate)
                    {
                        _events.Add(heard);
                        _reading = null;
                    }

                    Interlocked.Decrement(ref _unread);
                }

                if (_stopping)
                {
                    return;
                }
            }
        }

        /// <summary>
        /// One queued event with its sender's own properties read now, on the reader thread, as it arrives: the process id
        /// first; for a sender of another process nothing more (another program is not asked), and while the app's process
        /// is not known every sender counts as another program's; for the app's, and for one whose process could not be read
        /// (so that a lost (N) or (L) still shows its words in run.txt; it is never counted), its name first (the time kept,
        /// <see cref="ColdEvent.NameReadAt"/>), its id, for a focus event from the app onto <c>GraphSelectedRow</c> its
        /// IsSelected, for a focus event from the app its help text (design 15.4.2: D463 (3)'s outcomes on a button, the row's
        /// hint), then its control type, class, live setting (raw, put into words by <see cref="ColdHearing.LiveSettingName"/>,
        /// and through FlaUI's typed property) and runtime id, and for the row also its PositionInSet and SizeOfSet. A read
        /// that fails gives <see cref="RealApp.NotReadable"/>.
        /// </summary>
        private ColdEvent Read(Queued queued)
        {
            var sender = queued.Sender;
            var process = Safe<int?>(() => sender.Properties.ProcessId.ValueOrDefault, null);
            var app = Volatile.Read(ref _appProcessId);
            var heard = new ColdEvent
            {
                Kind = queued.Kind,
                At = queued.At,
                ProcessId = process,
                FromApp = app != 0 && process == app,
                NotificationKind = queued.Notified?.ToString(),
                NotificationProcessing = queued.Processing?.ToString(),
                DisplayString = queued.DisplayString,
                ActivityId = queued.ActivityId,
                Detail = queued.Kind switch
                {
                    ColdEventKind.Property => $"{queued.Property} = \"{ColdHearing.Words(queued.Value)}\"",
                    ColdEventKind.Structure => queued.Change?.ToString(),
                    _ => null,
                },
            };
            if (process is not null && !heard.FromApp)
            {
                return heard with { ReadAt = _clock.Elapsed };
            }

            // The name first, then the id, then for an (F) onto the row its IsSelected and help text: what a step judges
            // an (F) by is read nearest its arrival. The row's two cursors answer from the graph's state at the read, and
            // with keys in one input the app may already be handling the next key (design 15.4.4 fact 1, R3); the time
            // the name was read is kept (NameReadAt), so that a rule can tell a name read before the next focus event came.
            // The same reads as before, of the sender alone, in another order.
            var name = Safe(() => sender.Properties.Name.ValueOrDefault, NotReadable);
            var nameReadAt = _clock.Elapsed;
            var id = Safe(() => sender.Properties.AutomationId.ValueOrDefault, NotReadable);
            var focusFromApp = heard.FromApp && queued.Kind == ColdEventKind.Focus;
            var ontoRow = focusFromApp && id == U.SelectedRowId;
            var isSelected = ontoRow ? Raw(sender, _isSelectedPropertyId, ColdHearing.Words) : null;
            var helpText = focusFromApp ? Safe(() => sender.Properties.HelpText.ValueOrDefault ?? string.Empty, NotReadable) : null;
            var controlType = Safe(() => sender.Properties.ControlType.ValueOrDefault.ToString(), NotReadable);
            var className = Safe(() => sender.Properties.ClassName.ValueOrDefault, NotReadable);
            var liveSetting = Raw(sender, _liveSettingPropertyId, ColdHearing.LiveSettingName);
            var liveSettingTyped = Safe(() => sender.Properties.LiveSetting.ValueOrDefault.ToString(), NotReadable);
            var runtimeId = Safe(() => ColdHearing.Words(sender.Properties.RuntimeId.ValueOrDefault), NotReadable);
            return heard with
            {
                AutomationId = id,
                ControlType = controlType,
                ClassName = className,
                Name = name,
                NameReadAt = nameReadAt,
                HelpText = helpText,
                LiveSetting = liveSetting,
                LiveSettingTyped = liveSettingTyped,
                RuntimeId = runtimeId,
                PositionInSet = ontoRow ? Raw(sender, PositionInSetPropertyId, ColdHearing.Words) : null,
                SizeOfSet = ontoRow ? Raw(sender, SizeOfSetPropertyId, ColdHearing.Words) : null,
                IsSelected = isSelected,
                ReadAt = _clock.Elapsed,
            };
        }

        /// <summary>
        /// One read of a sender's own property that never throws: <see cref="RealApp.ReadOr{T}"/>'s rule, and FlaUI's
        /// conversion of the value it read (an <see cref="InvalidCastException"/>) counted as a failed read too, so that a
        /// value FlaUI cannot convert is noted, not the end of the method.
        /// </summary>
        private static T Safe<T>(Func<T> read, T unreadable)
        {
            try
            {
                return read();
            }
            catch (Exception ex) when (IsReadFailure(ex) || ex is InvalidCastException)
            {
                return unreadable;
            }
        }

        /// <summary>
        /// A property of <paramref name="element"/> itself by its UI Automation id, read as UI Automation reports it
        /// (<c>GetCurrentPropertyValueEx</c> with the default ignored): its value in <paramref name="words"/>, <c>not supported</c>
        /// when the element does not give it, <see cref="RealApp.NotReadable"/> when the read fails.
        /// </summary>
        private string Raw(AutomationElement element, int propertyId, Func<object?, string> words)
        {
            try
            {
                var native = ((UIA3FrameworkAutomationElement)element.FrameworkAutomationElement).NativeElement;
                var value = native.GetCurrentPropertyValueEx(propertyId, 1);
                return Equals(value, _automation.NotSupportedValue) ? "not supported" : words(value);
            }
            catch (Exception ex) when (IsReadFailure(ex) || ex is InvalidCastException)
            {
                return NotReadable;
            }
        }

        /// <summary>An event as its handler queued it: kind, sender, time, and its own arguments.</summary>
        private sealed record Queued(ColdEventKind Kind, AutomationElement Sender, TimeSpan At)
        {
            public NotificationKind? Notified { get; init; }

            public NotificationProcessing? Processing { get; init; }

            public string? DisplayString { get; init; }

            public string? ActivityId { get; init; }

            public string? Property { get; init; }

            public object? Value { get; init; }

            public StructureChangeType? Change { get; init; }
        }
    }

    /// <summary>
    /// The cold listener's registration made on a thread of its own, begun at a moment the caller chooses
    /// (<c>Cold_first_run_registering</c>; the lead's ruling 10.9 of ruling 125: at the app's main window's first sight, from
    /// <see cref="FrontStart.AtFirstSight"/>, while the start's steps go on beside it on the test's thread, Win32 alone):
    /// <see cref="ColdListener.ForProcess"/>, the registrations of <see cref="ColdListener.BeforeLaunch"/> with the app's
    /// process known, as the spike's arm C made them, so that the first-run screen's start focus is given while a client
    /// registers (D490, docs/phase-8a-design.md 15.13.4; in the spike's C-1 the registration took 1,029.5 ms). Its begin and
    /// its end on the wall clock (the
    /// clock of the app's log's stamps) and as Stopwatch ticks. <see cref="Take"/> waits for its end and hands the listener
    /// over; a listener not taken (the wait gave up, or the fact stopped first) is disposed, its handlers removed, by
    /// <see cref="Dispose"/>, or by the registration's thread as soon as it is made when <see cref="Dispose"/> came first.
    /// Nothing escapes the registration's thread: a failure there is kept, and <see cref="Take"/> throws it.
    /// </summary>
    public sealed class ColdRegistration : IDisposable
    {
        private readonly Lock _gate = new();
        private readonly ManualResetEventSlim _ended = new(initialState: false);
        private Thread? _thread;
        private ColdListener? _listener;
        private Exception? _failure;
        private DateTimeOffset? _beganAt;
        private DateTimeOffset? _endedAt;
        private long _beganTicks;
        private long _endedTicks;
        private bool _taken;
        private bool _abandoned;

        /// <summary>The wall clock just before the registration's thread was started; null before <see cref="Begin"/>.</summary>
        public DateTimeOffset? BeganAt
        {
            get
            {
                lock (_gate)
                {
                    return _beganAt;
                }
            }
        }

        /// <summary>The wall clock just after the registrations returned, or failed; null while they run, and before.</summary>
        public DateTimeOffset? EndedAt
        {
            get
            {
                lock (_gate)
                {
                    return _endedAt;
                }
            }
        }

        /// <summary>How long the registration ran, by Stopwatch ticks, in milliseconds; null while it runs, and before.</summary>
        public double? Milliseconds
        {
            get
            {
                lock (_gate)
                {
                    return _endedAt is null ? null : (_endedTicks - _beganTicks) * 1000.0 / Stopwatch.Frequency;
                }
            }
        }

        /// <summary>
        /// Begins the registration for the app's process <paramref name="processId"/> on a thread of its own and returns at
        /// once, with its words for run.txt. Once per object; made for <see cref="FrontStart.AtFirstSight"/>.
        /// </summary>
        public string Begin(int processId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(processId);
            var thread = new Thread(() => Register(processId)) { IsBackground = true, Name = "The cold listener's registration" };
            lock (_gate)
            {
                if (_thread is not null)
                {
                    throw new InvalidOperationException("A ColdRegistration registers once: make a new one for each launch.");
                }

                _thread = thread;
                _beganTicks = Stopwatch.GetTimestamp();
                _beganAt = DateTimeOffset.Now;
            }

            thread.Start();
            return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"the listener's registration asked to begin on a thread of its own (FocusChanged system-wide, LiveRegionChanged and Notification on the desktop's subtree, as ColdListener.BeforeLaunch makes them, the app's process {processId} known from the first event on; this line's time is the call's, and the registration's own begin and end are noted after the launch); the start's steps go on beside it");
        }

        /// <summary>
        /// Waits at most <paramref name="within"/> for the registration's end and hands its listener over, to be disposed by
        /// the caller. Throws <see cref="InvalidOperationException"/> when it was never begun or failed (its failure inside),
        /// and <see cref="TimeoutException"/> when it did not end in time.
        /// </summary>
        public ColdListener Take(TimeSpan within)
        {
            lock (_gate)
            {
                if (_thread is null)
                {
                    throw new InvalidOperationException("The listener's registration was never begun: the start did not reach the main window's first sight.");
                }
            }

            if (!_ended.Wait(within))
            {
                throw new TimeoutException(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The listener's registration, begun at {BeganAt?.ToString(ColdHearing.LogTimeFormat, System.Globalization.CultureInfo.InvariantCulture)}, did not end within {within.TotalSeconds:0} s of the wait for it."));
            }

            lock (_gate)
            {
                if (_failure is { } failure)
                {
                    throw new InvalidOperationException($"The listener's registration failed: {failure.GetType().Name}: {failure.Message}", failure);
                }

                if (_abandoned || _listener is null)
                {
                    throw new InvalidOperationException("The listener's registration was given up before its listener was taken.");
                }

                _taken = true;
                return _listener;
            }
        }

        /// <summary>A listener made and not taken is disposed, now or, when it is not made yet, by the registration's thread as soon as it is.</summary>
        public void Dispose()
        {
            ColdListener? left;
            lock (_gate)
            {
                if (_abandoned)
                {
                    return;
                }

                _abandoned = true;
                left = _taken ? null : _listener;
                _listener = null;
            }

            left?.Dispose();

            // The event is no longer used once it is set (the thread sets it last but for a dispose of its own listener).
            if (_ended.IsSet)
            {
                _ended.Dispose();
            }
        }

        /// <summary>The registration's thread: the listener made, its end kept, the event set; a listener given up meanwhile disposed. Nothing leaves it.</summary>
        private void Register(int processId)
        {
            ColdListener? made = null;
            Exception? failure = null;
            try
            {
                made = ColdListener.ForProcess(processId);
            }
            catch (Exception ex)
            {
                failure = ex;
            }

            var endedTicks = Stopwatch.GetTimestamp();
            var endedAt = DateTimeOffset.Now;
            bool dispose;
            lock (_gate)
            {
                _listener = made;
                _failure = failure;
                _endedTicks = endedTicks;
                _endedAt = endedAt;
                dispose = _abandoned;
            }

            _ended.Set();
            if (dispose)
            {
                try
                {
                    made?.Dispose();
                }
                catch (Exception)
                {
                    // A background thread must not end the test process: a handler not removed here is the test process's
                    // until it ends, and the fact that gave it up has failed already.
                }
            }
        }
    }

    /// <summary>
    /// <c>SendInput</c> for <see cref="PressInOneInput"/>: the keyboard's <c>INPUT</c> as Windows lays it out (its union as
    /// large as a mouse input, so that <c>cbSize</c> is Windows' own), a key's down and up by its virtual key or by its
    /// extended scan code.
    /// </summary>
    private static class OneInput
    {
        private const uint InputKeyboard = 1;
        private const uint KeyEventExtendedKey = 0x0001;
        private const uint KeyEventKeyUp = 0x0002;
        private const uint KeyEventScanCode = 0x0008;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint count, [In] Input[] inputs, int size);

        /// <summary>One key's down or up: by its extended scan code when it has one (a navigation key), else by its virtual key.</summary>
        public static Input Key(VirtualKeyShort key, ushort? scanCode, bool up)
        {
            var keyboard = scanCode is { } scan
                ? new KeyboardInput { VirtualKey = 0, ScanCode = scan, Flags = KeyEventScanCode | KeyEventExtendedKey | (up ? KeyEventKeyUp : 0) }
                : new KeyboardInput { VirtualKey = (ushort)key, ScanCode = 0, Flags = up ? KeyEventKeyUp : 0 };
            return new Input { Type = InputKeyboard, Union = new InputUnion { Keyboard = keyboard } };
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Input
        {
            public uint Type;
            public InputUnion Union;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)]
            public MouseInput Mouse;

            [FieldOffset(0)]
            public KeyboardInput Keyboard;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MouseInput
        {
            public int X;
            public int Y;
            public uint Data;
            public uint Flags;
            public uint Time;
            public IntPtr ExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KeyboardInput
        {
            public ushort VirtualKey;
            public ushort ScanCode;
            public uint Flags;
            public uint Time;
            public IntPtr ExtraInfo;
        }
    }
}
