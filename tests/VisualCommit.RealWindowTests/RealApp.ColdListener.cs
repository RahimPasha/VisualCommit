using System.Collections.Concurrent;
using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.EventHandlers;
using FlaUI.UIA3;
using static VisualCommit.VisualTests.Phase8a.Phase8aExpectations;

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
    /// Each handler only queues its kind, its sender, its arguments and the time, and makes no UI Automation call. The
    /// senders' own properties are read when the events are taken in (<see cref="Drain"/>), on the caller's thread: the
    /// process id first, and, for a sender of the app's process only, its id, control type, class, name, live setting and
    /// runtime id, and for a focus event onto <c>GraphSelectedRow</c> also its PositionInSet, SizeOfSet and
    /// SelectionItem's IsSelected, what Narrator's ListItem template adds. No cache request is made: FlaUI 5.0.0 passes
    /// none to the registrations, and every read is a current one. Disposing it removes every handler.
    /// </summary>
    public sealed class ColdListener : IDisposable
    {
        /// <summary>UIA_SelectionItemIsSelectedPropertyId, read of the sender itself.</summary>
        private const int IsSelectedPropertyId = 30079;

        /// <summary>UIA_PositionInSetPropertyId (Windows 10 1703 and later), which FlaUI 5.0.0 names no property for.</summary>
        private const int PositionInSetPropertyId = 30152;

        /// <summary>UIA_SizeOfSetPropertyId (Windows 10 1703 and later), which FlaUI 5.0.0 names no property for.</summary>
        private const int SizeOfSetPropertyId = 30153;

        private readonly UIA3Automation _automation;
        private readonly int _appProcessId;
        private readonly ConcurrentQueue<Queued> _queue = new();
        private readonly List<ColdEvent> _events = [];
        private readonly Lock _gate = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly List<IDisposable> _handlers = [];
        private readonly List<string> _registered = [];

        internal ColdListener(UIA3Automation automation, AutomationElement window, int appProcessId)
        {
            _automation = automation;
            _appProcessId = appProcessId;
            try
            {
                _handlers.Add(automation.RegisterFocusChangedEvent(sender => _queue.Enqueue(new Queued(ColdEventKind.Focus, sender, _clock.Elapsed))));
                _registered.Add("FocusChanged (system-wide)");

                var desktop = automation.GetDesktop();
                _handlers.Add(desktop.RegisterAutomationEvent(
                    automation.EventLibrary.Element.LiveRegionChangedEvent,
                    TreeScope.Subtree,
                    (sender, _) => _queue.Enqueue(new Queued(ColdEventKind.LiveRegion, sender, _clock.Elapsed))));
                _registered.Add("LiveRegionChanged (the desktop's subtree)");

                _handlers.Add(desktop.RegisterNotificationEvent(
                    TreeScope.Subtree,
                    (sender, kind, processing, display, activity) => _queue.Enqueue(new Queued(ColdEventKind.Notification, sender, _clock.Elapsed)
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
                    (sender, property, value) => _queue.Enqueue(new Queued(ColdEventKind.Property, sender, _clock.Elapsed) { Property = property.Name, Value = value }),
                    properties.Element.Name,
                    properties.Element.HelpText,
                    properties.Element.ItemStatus,
                    properties.Selection.Selection));
                _registered.Add("PropertyChanged Name, HelpText, ItemStatus, Selection.Selection (the window's subtree; recorded, never counted)");

                _handlers.Add(window.RegisterStructureChangedEvent(
                    TreeScope.Subtree,
                    (sender, change, _) => _queue.Enqueue(new Queued(ColdEventKind.Structure, sender, _clock.Elapsed) { Change = change })));
                _registered.Add("StructureChanged (the window's subtree; recorded, never counted)");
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

        /// <summary>
        /// Every event so far, in the order they came: those queued since the last call taken in, each sender's own
        /// properties read now (<see cref="Read"/>), outside the handlers. Never throws for a read that fails
        /// (<see cref="RealApp.NotReadable"/> stands for it). Call it often while waiting, so that a live region's name is
        /// read soon after its event, as a screen reader reads it.
        /// </summary>
        public IReadOnlyList<ColdEvent> Drain()
        {
            lock (_gate)
            {
                while (_queue.TryDequeue(out var queued))
                {
                    _events.Add(Read(queued));
                }

                return [.. _events];
            }
        }

        /// <summary>The events that came at or after <paramref name="mark"/> (<see cref="Drain"/>).</summary>
        public IReadOnlyList<ColdEvent> Since(TimeSpan mark) => [.. Drain().Where(heard => heard.At >= mark)];

        public void Dispose()
        {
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
        }

        /// <summary>
        /// One queued event with its sender's own properties read now: the process id first; for a sender of another
        /// process nothing more (another program is not asked); for the app's, its id, control type, class, name, live
        /// setting and runtime id, and for a focus event onto <c>GraphSelectedRow</c> its PositionInSet, SizeOfSet and
        /// IsSelected. A read that fails gives <see cref="RealApp.NotReadable"/>.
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
            if (!heard.FromApp)
            {
                return heard with { ReadAt = _clock.Elapsed };
            }

            var id = Safe(() => sender.Properties.AutomationId.ValueOrDefault, NotReadable);
            var ontoRow = queued.Kind == ColdEventKind.Focus && id == U.SelectedRowId;
            return heard with
            {
                AutomationId = id,
                ControlType = Safe(() => sender.Properties.ControlType.ValueOrDefault.ToString(), NotReadable),
                ClassName = Safe(() => sender.Properties.ClassName.ValueOrDefault, NotReadable),
                Name = Safe(() => sender.Properties.Name.ValueOrDefault, NotReadable),
                LiveSetting = Safe(() => sender.Properties.LiveSetting.ValueOrDefault.ToString(), NotReadable),
                RuntimeId = Safe(() => ColdHearing.Words(sender.Properties.RuntimeId.ValueOrDefault), NotReadable),
                PositionInSet = ontoRow ? Raw(sender, PositionInSetPropertyId) : null,
                SizeOfSet = ontoRow ? Raw(sender, SizeOfSetPropertyId) : null,
                IsSelected = ontoRow ? Raw(sender, IsSelectedPropertyId) : null,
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
        /// (<c>GetCurrentPropertyValueEx</c> with the default ignored): its value in words, <c>not supported</c> when the
        /// element does not give it, <see cref="RealApp.NotReadable"/> when the read fails.
        /// </summary>
        private string Raw(AutomationElement element, int propertyId)
        {
            try
            {
                var native = ((UIA3FrameworkAutomationElement)element.FrameworkAutomationElement).NativeElement;
                var value = native.GetCurrentPropertyValueEx(propertyId, 1);
                return Equals(value, _automation.NotSupportedValue) ? "not supported" : ColdHearing.Words(value);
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
