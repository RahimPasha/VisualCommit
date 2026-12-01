using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace VisualCommit.App.Accessibility.Win32;

/// <summary>
/// The app's own UI Automation provider, the sender of its notifications (D474 (2), D475, D486;
/// docs/phase-8a-design.md 15.3.4, 15.8.3): a server-side provider without COM threading, AutomationId
/// <c>VisualCommitSpeech</c>, control type Text, no pattern, every other property left to its host,
/// the host provider of its hidden child window, asked at each call; none for a provider made with no
/// window or off Windows, so the tests can make and query it on any system. It notes each call of its
/// members by the calling thread's top frame alone: in a counting frame of its own (<see cref="BeginCounting"/>,
/// a raise's letters), not at all under the speech window's procedure's barrier
/// (<see cref="InWindowProcedure"/>), and otherwise as a contact (<see cref="Contacts"/>).
/// </summary>
/// <remarks>
/// <para>
/// UI Automation calls the four members on its own threads (Avalonia's nodes marshal theirs to the UI
/// thread for that reason). These answer constants, or ask <c>UiaHostProviderFromHwnd</c> for the
/// window given at the making, and read no Avalonia object; the generated object has no apartment, so
/// any thread is safe. Each first notes its call: the frames are the calling thread's own
/// (<see cref="ThreadStaticAttribute"/>), so a thread touches only its own frames, and
/// <see cref="Contacts"/>, the one field threads share, changes only by <see cref="Interlocked"/>.
/// Nothing in the note can throw. The generated stubs turn an exception into a failing HRESULT, and the
/// host's member catches its own besides: nothing leaves for UI Automation.
/// </para>
/// <para>
/// Frames nest (15.8.3's 3.6; a raise of another window's backend inside a raise's nested message loop
/// pushes and pops its own frame): a call is noted by the thread's top frame alone: counted when that
/// frame is this provider's, nothing when it is the window procedure's barrier (a frame of no provider,
/// the lead's ruling B), a contact when it is another provider's or there is none. So a raise begun
/// inside the procedure, its frame above the barrier, counts its letters as any raise. Each frame, a
/// barrier as a counting one, is popped by its own end alone, lazily: the thread's top is its first frame
/// not popped, so a frame ended before one begun above it leaves that one on top until its own end.
/// </para>
/// <para>
/// Public, with its interface implemented explicitly, only for its tests: the app has no
/// <c>InternalsVisibleTo</c>.
/// </para>
/// </remarks>
[GeneratedComClass]
public sealed partial class SpeechProvider : IRawElementProviderSimple
{
    /// <summary>The AutomationId the notifications' sender reports.</summary>
    internal const string AutomationId = "VisualCommitSpeech";

    /// <summary>The most letters a frame keeps; the calls after them are counted, "+{more}" (15.8.3's 3.2).</summary>
    private const int LettersKept = 16;

    /// <summary>The calling thread's top frame, a counting frame or the window procedure's barrier, popped or not; null for none.</summary>
    [ThreadStatic]
    private static Frame? _top;

    /// <summary>The hidden child window whose host provider this provider names; zero for none.</summary>
    private readonly nint _window;

    /// <summary>The calls made while their thread's top frame was neither a counting frame of this provider nor the window procedure's barrier; <see cref="Interlocked"/> alone changes it.</summary>
    private int _contacts;

    /// <summary>A provider for the hidden child window <paramref name="window"/>; zero for none.</summary>
    public SpeechProvider(nint window)
    {
        _window = window;
    }

    /// <summary>
    /// Calls of this provider's members made, on any thread, while that thread's top frame was neither a
    /// counting frame of it nor the barrier of <see cref="InWindowProcedure"/> (no frame, or another
    /// provider's), since the provider was made (docs/phase-8a-design.md 15.8.3; the lead's ruling B).
    /// </summary>
    public int Contacts => Volatile.Read(ref _contacts);

    /// <summary>
    /// Pushes, on the calling thread, a barrier frame, a frame of no provider (the lead's ruling B): while
    /// it is the thread's top frame, calls on the calling thread are neither counted nor contacts; a
    /// counting frame begun inside the scope is the top frame above it and counts as any. The speech
    /// window's procedure holds it around <c>UiaReturnRawElementProvider</c> (<c>WM_GETOBJECT</c>) and
    /// around <c>WM_DESTROY</c>'s clean-up (15.8.3). Scopes nest; the scope's disposal pops its barrier as
    /// <see cref="Counting.End"/> pops a frame.
    /// </summary>
    public static ProcedureScope InWindowProcedure() => new(Push(provider: null));

    /// <summary>
    /// Pushes, on the calling thread, a counting frame for this provider (15.8.3): while it is the
    /// thread's top frame, each call of this provider's four members on this thread adds its letter.
    /// </summary>
    public Counting BeginCounting() => new(Push(this));

    /// <summary><c>ProviderOptions_ServerSideProvider</c> alone, without <c>UseComThreading</c>, as Avalonia's own nodes.</summary>
    ProviderOptions IRawElementProviderSimple.GetProviderOptions()
    {
        Note('O');
        return ProviderOptions.ServerSideProvider;
    }

    /// <summary>No pattern, whatever the id.</summary>
    nint IRawElementProviderSimple.GetPatternProvider(int patternId)
    {
        Note('P');
        return 0;
    }

    /// <summary>
    /// The AutomationId as a BSTR and the control type Text as VT_I4; VT_EMPTY for every other
    /// property, which leaves it to the window's host provider (an empty name, as measured).
    /// </summary>
    RawVariant IRawElementProviderSimple.GetPropertyValue(int propertyId)
    {
        Note('V');
        return propertyId switch
        {
            UiaIds.AutomationIdProperty => RawVariant.String(AutomationId),
            UiaIds.ControlTypeProperty => RawVariant.Int32(UiaIds.TextControlType),
            _ => RawVariant.Empty,
        };
    }

    /// <summary>
    /// <c>UiaHostProviderFromHwnd</c> of the window, asked at each call and handed on with the
    /// reference UI Automation gave, which its caller owns, so that no host pointer outlives its
    /// window; zero without a window, off Windows, or when the ask fails.
    /// </summary>
    nint IRawElementProviderSimple.GetHostRawElementProvider()
    {
        Note('H');
        if (_window == 0 || !OperatingSystem.IsWindows())
        {
            return 0;
        }

        try
        {
            var hr = UiaInterop.UiaHostProviderFromHwnd(_window, out var host);
            if (hr >= 0)
            {
                return host;
            }

            if (host != 0)
            {
                Marshal.Release(host);
            }

            return 0;
        }
        catch (Exception)
        {
            // Called by UI Automation, on its own threads: nothing may leave.
            return 0;
        }
    }

    /// <summary>A frame of <paramref name="provider"/>, or the window procedure's barrier for null, pushed on the calling thread.</summary>
    private static Frame Push(SpeechProvider? provider)
    {
        var frame = new Frame(provider, TopFrame());
        _top = frame;
        return frame;
    }

    /// <summary>Pops <paramref name="frame"/> once, lazily: whether it was not popped before.</summary>
    private static bool Pop(Frame? frame)
    {
        if (frame is not { IsPopped: false })
        {
            return false;
        }

        frame.IsPopped = true;
        TopFrame();
        return true;
    }

    /// <summary>The calling thread's top frame that has not been popped, the popped ones above it let go.</summary>
    private static Frame? TopFrame()
    {
        var top = _top;
        while (top is { IsPopped: true })
        {
            top = top.Below;
        }

        _top = top;
        return top;
    }

    /// <summary>
    /// One call of a member, by the thread's top frame alone: nothing under the window procedure's
    /// barrier; its letter when the frame is this provider's; a contact when it is another provider's or
    /// there is none.
    /// </summary>
    private void Note(char letter)
    {
        var frame = TopFrame();
        if (frame is { Provider: null })
        {
            return;
        }

        if (frame is not null && ReferenceEquals(frame.Provider, this))
        {
            frame.Add(letter);
            return;
        }

        Interlocked.Increment(ref _contacts);
    }

    /// <summary>A counting frame of one provider on one thread (<see cref="BeginCounting"/>).</summary>
    public readonly struct Counting : IDisposable
    {
        private readonly Frame? _frame;

        internal Counting(Frame frame)
        {
            _frame = frame;
        }

        /// <summary>
        /// Pops the frame and answers its letters; "" when it was popped already. The thread's frame
        /// below, if any, is its top frame again, with its letters as they were.
        /// </summary>
        public string End() => _frame is { } frame && Pop(frame) ? frame.Letters : string.Empty;

        /// <summary><see cref="End"/>, its answer ignored.</summary>
        public void Dispose() => End();
    }

    /// <summary>The window procedure's scope on one thread (<see cref="InWindowProcedure"/>): its barrier frame.</summary>
    public readonly struct ProcedureScope : IDisposable
    {
        /// <summary>The scope's barrier; null for a scope made by no call.</summary>
        private readonly Frame? _barrier;

        internal ProcedureScope(Frame barrier)
        {
            _barrier = barrier;
        }

        /// <summary>Pops the scope's barrier as <see cref="Counting.End"/> pops a frame, lazily; a second disposal does nothing.</summary>
        public void Dispose() => Pop(_barrier);
    }

    /// <summary>One frame of a thread: its provider, or none for the window procedure's barrier; the frame below it on its thread; and its letters.</summary>
    internal sealed class Frame(SpeechProvider? provider, Frame? below)
    {
        /// <summary>A barrier counts nothing and keeps no letter.</summary>
        private readonly char[] _letters = provider is null ? [] : new char[LettersKept];

        private int _count;

        private int _more;

        private int _popped;

        /// <summary>The provider whose calls the frame counts; null for the window procedure's barrier.</summary>
        public SpeechProvider? Provider { get; } = provider;

        public Frame? Below { get; } = below;

        /// <summary>Popped by <see cref="Counting.End"/> or <see cref="ProcedureScope.Dispose"/>; a popped frame above the top is let go at the next look.</summary>
        public bool IsPopped
        {
            get => Volatile.Read(ref _popped) != 0;
            set => Volatile.Write(ref _popped, value ? 1 : 0);
        }

        /// <summary>The first <see cref="LettersKept"/> letters, then "+{more}" when there were more.</summary>
        public string Letters =>
            _more == 0
                ? new string(_letters, 0, _count)
                : string.Create(CultureInfo.InvariantCulture, $"{new string(_letters, 0, _count)}+{_more}");

        public void Add(char letter)
        {
            if (_count < LettersKept)
            {
                _letters[_count++] = letter;
            }
            else
            {
                _more++;
            }
        }
    }
}
