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
/// members: in a counting frame of its own on the calling thread (<see cref="BeginCounting"/>, a raise's
/// letters), as a contact (<see cref="Contacts"/>), or not at all inside the speech window's procedure
/// (<see cref="InWindowProcedure"/>).
/// </summary>
/// <remarks>
/// <para>
/// UI Automation calls the four members on its own threads (Avalonia's nodes marshal theirs to the UI
/// thread for that reason). These answer constants, or ask <c>UiaHostProviderFromHwnd</c> for the
/// window given at the making, and read no Avalonia object; the generated object has no apartment, so
/// any thread is safe. Each first notes its call: the counting frames and the procedure's depth are the
/// calling thread's own (<see cref="ThreadStaticAttribute"/>), so a thread touches only its own frames,
/// and <see cref="Contacts"/>, the one field threads share, changes only by <see cref="Interlocked"/>.
/// Nothing in the note can throw. The generated stubs turn an exception into a failing HRESULT, and the
/// host's member catches its own besides: nothing leaves for UI Automation.
/// </para>
/// <para>
/// Frames nest (15.8.3's 3.6; a raise of another window's backend inside a raise's nested message loop
/// pushes and pops its own frame): a call is counted in the thread's top frame alone, when that frame is
/// this provider's; a call made while another provider's frame is on top is a contact.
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

    /// <summary>The calling thread's top counting frame; null for none.</summary>
    [ThreadStatic]
    private static Frame? _top;

    /// <summary>How deep the calling thread is in the speech window's procedure (<see cref="InWindowProcedure"/>).</summary>
    [ThreadStatic]
    private static int _procedureDepth;

    /// <summary>The hidden child window whose host provider this provider names; zero for none.</summary>
    private readonly nint _window;

    /// <summary>The calls outside a counting frame of this provider and outside the window's procedure; <see cref="Interlocked"/> alone changes it.</summary>
    private int _contacts;

    /// <summary>A provider for the hidden child window <paramref name="window"/>; zero for none.</summary>
    public SpeechProvider(nint window)
    {
        _window = window;
    }

    /// <summary>
    /// Calls of this provider's members made outside a counting frame of it on their thread and outside
    /// <see cref="InWindowProcedure"/>, on any thread, since the provider was made (docs/phase-8a-design.md 15.8.3).
    /// </summary>
    public int Contacts => Volatile.Read(ref _contacts);

    /// <summary>
    /// While the scope lives, calls on the calling thread are neither counted nor contacts: the speech
    /// window's procedure holds it around <c>UiaReturnRawElementProvider</c> (<c>WM_GETOBJECT</c>) and
    /// around <c>WM_DESTROY</c>'s clean-up (15.8.3). Scopes nest.
    /// </summary>
    public static ProcedureScope InWindowProcedure()
    {
        _procedureDepth++;
        return new ProcedureScope(_procedureDepth);
    }

    /// <summary>
    /// Pushes, on the calling thread, a counting frame for this provider (15.8.3): while it is the
    /// thread's top frame, each call of this provider's four members on this thread outside
    /// <see cref="InWindowProcedure"/> adds its letter.
    /// </summary>
    public Counting BeginCounting()
    {
        var frame = new Frame(this, TopFrame());
        _top = frame;
        return new Counting(frame);
    }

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
    /// One call of a member: nothing inside the window's procedure; its letter in the thread's top frame
    /// when that frame is this provider's; otherwise a contact.
    /// </summary>
    private void Note(char letter)
    {
        if (_procedureDepth > 0)
        {
            return;
        }

        if (TopFrame() is { } frame && ReferenceEquals(frame.Provider, this))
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
        public string End()
        {
            if (_frame is not { IsPopped: false } frame)
            {
                return string.Empty;
            }

            frame.IsPopped = true;
            TopFrame();
            return frame.Letters;
        }

        /// <summary><see cref="End"/>, its answer ignored.</summary>
        public void Dispose() => End();
    }

    /// <summary>The window procedure's scope on one thread (<see cref="InWindowProcedure"/>).</summary>
    public readonly struct ProcedureScope : IDisposable
    {
        /// <summary>The thread's depth inside this scope; 0 for a scope made by no call.</summary>
        private readonly int _depth;

        internal ProcedureScope(int depth)
        {
            _depth = depth;
        }

        /// <summary>The thread's depth back to what it was outside this scope; a second disposal does nothing.</summary>
        public void Dispose()
        {
            if (_depth > 0 && _procedureDepth >= _depth)
            {
                _procedureDepth = _depth - 1;
            }
        }
    }

    /// <summary>One counting frame: its provider, the frame below it on its thread, and its letters.</summary>
    internal sealed class Frame(SpeechProvider provider, Frame? below)
    {
        private readonly char[] _letters = new char[LettersKept];

        private int _count;

        private int _more;

        private int _popped;

        public SpeechProvider Provider { get; } = provider;

        public Frame? Below { get; } = below;

        /// <summary>Popped by <see cref="Counting.End"/>; a popped frame above the top is let go at the next look.</summary>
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
