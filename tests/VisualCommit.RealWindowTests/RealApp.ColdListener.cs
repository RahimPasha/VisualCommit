using System.Collections.Concurrent;
using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.EventHandlers;
using FlaUI.UIA3;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;
using UIA = Interop.UIAutomationClient;

namespace VisualCommit.RealWindowTests;

/// <summary>
/// The cold listener's driver (Phase8aColdListener; D:/Projects/Personal/phase8-work/gate/narrator/found-prove.md
/// sections 0 to 2): a recording of what UI Automation tells a screen reader that never reads below what it is handed,
/// and the focused element in words. Added beside the other drivers; nothing of theirs changes. Every call here is one
/// a screen reader certainly makes: the desktop's root element, the window this <see cref="RealApp"/> already took by its
/// handle, event registrations, UI Automation's focused element, and reads of the properties of the focused element and
/// of event senders, their own properties alone (one <c>GetCurrentPropertyValueEx</c> each, no cache). None returns
/// another element of the app's tree: no search, no walk, no parent, no Selection pattern, no point.
/// </summary>
public sealed partial class RealApp
{
    /// <summary>
    /// Starts the cold listener on this app (<see cref="ColdListener"/>): call it before the first key, and dispose it
    /// before the app closes.
    /// </summary>
    public ColdListener ListenCold() => new(_automation, Window, _process.Id);

    /// <summary>
    /// UI Automation's focused element in words for run.txt, read as a screen reader reads it: <c>GetFocusedElement</c>,
    /// then its own id, control type and name; <c>none</c> when there is none or it cannot be read.
    /// </summary>
    public string FocusedInWords()
    {
        if (FocusedElement() is not { } focused)
        {
            return "none";
        }

        var id = ReadOr(() => focused.Properties.AutomationId.ValueOrDefault, NotReadable);
        var type = ReadOr(() => focused.Properties.ControlType.ValueOrDefault.ToString(), NotReadable);
        var name = ReadOr(() => focused.Properties.Name.ValueOrDefault, NotReadable);
        var process = ReadOr<int?>(() => focused.Properties.ProcessId.ValueOrDefault, null);
        var whose = process == _process.Id ? string.Empty : $", process {process?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "unknown"}, not the app's";
        return $"{(string.IsNullOrEmpty(id) ? "(no id)" : id)} ({type}) \"{name}\"{whose}";
    }

    /// <summary>
    /// The events a screen reader that never reads below what it is handed is told, recorded from before the first key:
    /// <list type="bullet">
    /// <item>focus changes, system-wide (<c>AddFocusChangedEventHandler</c>, which cannot be narrowed);</item>
    /// <item>LiveRegionChanged and Notification events on the desktop's subtree;</item>
    /// <item>for the record only, never counted: Name, HelpText, ItemStatus and the Selection pattern's Selection changes,
    /// and StructureChanged, on the window's subtree (the spike's S1 had Name, HelpText and Selection registered so on
    /// the window and the row stayed cold).</item>
    /// </list>
    /// Each handler only queues its kind, its sender, its arguments and the time, and makes no UI Automation call. A reader
    /// thread of the listener's own, started before the first registration, takes each queued event at once and reads its
    /// sender's own properties then, within milliseconds of the event's arrival, as a screen reader reads a live region's
    /// name on its event: never later, when a text that moved on would give its later words. It reads the process id
    /// first; for a sender of another process nothing more (another program is not asked); for a sender of the app's
    /// process, or one whose process could not be read, its id, control type, class, name, live setting (raw, and through
    /// FlaUI's typed property for the record) and runtime id, and for a focus event from the app onto
    /// <c>GraphSelectedRow</c> also its PositionInSet, SizeOfSet and SelectionItem's IsSelected, what Narrator's ListItem
    /// template adds. No cache request is made: FlaUI 5.0.0 passes none to the registrations, and every read is a current
    /// one. <see cref="Drain"/> gives what the reader has read, once it has caught up. Disposing it removes every handler and
    /// stops the reader.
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
        private readonly int _appProcessId;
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
        private int _unread;
        private volatile bool _stopping;
        private bool _disposed;

        internal ColdListener(UIA3Automation automation, AutomationElement window, int appProcessId)
        {
            _automation = automation;
            _appProcessId = appProcessId;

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

                var properties = automation.PropertyLibrary;
                _handlers.Add(window.RegisterPropertyChangedEvent(
                    TreeScope.Subtree,
                    (sender, property, value) => Arrive(new Queued(ColdEventKind.Property, sender, _clock.Elapsed) { Property = property.Name, Value = value }),
                    properties.Element.Name,
                    properties.Element.HelpText,
                    properties.Element.ItemStatus,
                    properties.Selection.Selection));
                _registered.Add("PropertyChanged Name, HelpText, ItemStatus, Selection.Selection (the window's subtree; recorded, never counted)");

                _handlers.Add(window.RegisterStructureChangedEvent(
                    TreeScope.Subtree,
                    (sender, change, _) => Arrive(new Queued(ColdEventKind.Structure, sender, _clock.Elapsed) { Change = change })));
                _registered.Add("StructureChanged (the window's subtree; recorded, never counted)");
                _registered.Add("each sender's own properties read by a reader thread of the listener's own as its event arrives; the handlers only queue");
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        /// <summary>What was registered, in order, for run.txt.</summary>
        public IReadOnlyList<string> Registered => _registered;

        /// <summary>How long the listener has run: a mark to take before a key.</summary>
        public TimeSpan Now => _clock.Elapsed;

        /// <summary>The events that have arrived and that the reader has not read yet: 0 unless a read is held up (a hung sender).</summary>
        public int Unread => Math.Max(0, Volatile.Read(ref _unread));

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
            foreach (var handler in _handlers)
            {
                try
                {
                    handler.Dispose();
                }
                catch (Exception ex) when (IsReadFailure(ex))
                {
                    // The app's window went first: UI Automation has dropped the handler with it.
                }
            }

            _handlers.Clear();
            _stopping = true;
            _arrived.Release();

            // A reader held up in a read of a hung sender is left to end by itself (it is a background thread); its
            // semaphore is then left too, since a late handler may still release it.
            if (_reader.Join(TimeSpan.FromSeconds(5)))
            {
                _arrived.Dispose();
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

        /// <summary>The reader thread: each queued event read at once (<see cref="Read"/>) and kept, until the listener is disposed.</summary>
        private void ReadArrivals()
        {
            while (true)
            {
                _arrived.Wait();
                while (_queue.TryDequeue(out var queued))
                {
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
        /// first; for a sender of another process nothing more (another program is not asked); for the app's, and for one
        /// whose process could not be read (so that a lost (N) or (L) still shows its words in run.txt; it is never
        /// counted), its id, control type, class, name, live setting (raw, put into words by
        /// <see cref="ColdHearing.LiveSettingName"/>, and through FlaUI's typed property) and runtime id, and for a focus
        /// event from the app onto <c>GraphSelectedRow</c> its PositionInSet, SizeOfSet and IsSelected. A read that fails
        /// gives <see cref="RealApp.NotReadable"/>.
        /// </summary>
        private ColdEvent Read(Queued queued)
        {
            var sender = queued.Sender;
            var process = Safe<int?>(() => sender.Properties.ProcessId.ValueOrDefault, null);
            var heard = new ColdEvent
            {
                Kind = queued.Kind,
                At = queued.At,
                ProcessId = process,
                FromApp = process == _appProcessId,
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

            var id = Safe(() => sender.Properties.AutomationId.ValueOrDefault, NotReadable);
            var ontoRow = heard.FromApp && queued.Kind == ColdEventKind.Focus && id == U.SelectedRowId;
            return heard with
            {
                AutomationId = id,
                ControlType = Safe(() => sender.Properties.ControlType.ValueOrDefault.ToString(), NotReadable),
                ClassName = Safe(() => sender.Properties.ClassName.ValueOrDefault, NotReadable),
                Name = Safe(() => sender.Properties.Name.ValueOrDefault, NotReadable),
                LiveSetting = Raw(sender, _liveSettingPropertyId, ColdHearing.LiveSettingName),
                LiveSettingTyped = Safe(() => sender.Properties.LiveSetting.ValueOrDefault.ToString(), NotReadable),
                RuntimeId = Safe(() => ColdHearing.Words(sender.Properties.RuntimeId.ValueOrDefault), NotReadable),
                PositionInSet = ontoRow ? Raw(sender, PositionInSetPropertyId, ColdHearing.Words) : null,
                SizeOfSet = ontoRow ? Raw(sender, SizeOfSetPropertyId, ColdHearing.Words) : null,
                IsSelected = ontoRow ? Raw(sender, _isSelectedPropertyId, ColdHearing.Words) : null,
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
}
