using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using VisualCommit.App.Accessibility;
using VisualCommit.App.Accessibility.Win32;
using Xunit;

namespace VisualCommit.App.Tests;

/// <summary>
/// The app's own UI Automation provider, the sender of its notifications (D474 (2), D475;
/// docs/phase-8a-design.md 15.3.4; the facts of 15.3.6, numbered as there), as UI Automation meets
/// it: through the COM object <see cref="StrategyBasedComWrappers"/> makes for it and that object's
/// vtable (slots 0 to 2 IUnknown's, then <c>get_ProviderOptions</c>, <c>GetPatternProvider</c>,
/// <c>GetPropertyValue</c>, <c>get_HostRawElementProvider</c>, UIAutomationCore.h's order). The
/// provider is made with no window, so it never asks UIAutomationCore.dll for a host, and the facts
/// need no Windows call; every CI job runs them (15.7.2, item 16: if the generated COM code cannot run
/// off Windows, CI's first run shows it and the lead decides). Facts 15 to 19 (15.8.5) hold its
/// counting frames and contacts (15.8.3's 3.6), through the same vtable.
/// </summary>
public sealed class SpeechProviderTests
{
    private const string RawElementProviderSimpleIid = "d6dd68d1-86fd-4332-8666-9abedea2d24c";

    private const string RawElementProviderFragmentIid = "f7063da8-8359-439c-9297-bbc5299a7d87";

    private const int SOk = 0;

    private const int ENoInterface = unchecked((int)0x80004002);

    // UIAutomationClient.h's property and control type ids (Microsoft's "Automation Element Property
    // Identifiers" and "Control Type Identifiers").
    private const int ControlTypePropertyId = 30003;

    private const int NamePropertyId = 30005;

    private const int AutomationIdPropertyId = 30011;

    private const int HelpTextPropertyId = 30013;

    private const int LiveSettingPropertyId = 30135;

    private const int TextControlTypeId = 50020;

    private const ushort VtEmpty = 0;

    private const ushort VtI4 = 3;

    private const ushort VtBstr = 8;

    /// <summary>A VARIANT's bytes (oaidl.h): its type and three reserved words, then two pointer-sized words; 24 on 64-bit.</summary>
    private static readonly int VariantBytes = 8 + (2 * IntPtr.Size);

    /// <summary>Bytes after the VARIANT that a return of the right layout never writes.</summary>
    private const int GuardBytes = 16;

    private const byte Guard = 0xCD;

    /// <summary>Fact 1 (15.3.6), a guard: QueryInterface succeeds for <c>IRawElementProviderSimple</c>'s IID and fails for <c>IRawElementProviderFragment</c>'s.</summary>
    [Fact]
    public void The_providers_object_answers_for_IRawElementProviderSimple_and_no_other_interface()
    {
        using var provider = ProviderObject.Make(new SpeechProvider(0));

        var simple = new Guid(RawElementProviderSimpleIid);
        Assert.Equal(SOk, Marshal.QueryInterface(provider.Unknown, in simple, out var simplePointer));
        Assert.NotEqual(0, simplePointer);
        Marshal.Release(simplePointer);

        var fragment = new Guid(RawElementProviderFragmentIid);
        Assert.Equal(ENoInterface, Marshal.QueryInterface(provider.Unknown, in fragment, out var fragmentPointer));
        Assert.Equal(0, fragmentPointer);
    }

    /// <summary>Fact 2 (15.3.6): <c>ProviderOptions_ServerSideProvider</c> (2) without <c>UseComThreading</c>, as Avalonia's own nodes; no pattern for any pattern id.</summary>
    [Fact]
    public void It_is_a_server_side_provider_without_com_threading_and_with_no_pattern()
    {
        using var provider = ProviderObject.Make(new SpeechProvider(0));
        AssertServerSideWithNoPattern(provider);
    }

    /// <summary>Fact 3 (15.3.6): AutomationId <c>VisualCommitSpeech</c>, control type Text, VT_EMPTY for every other property, the window's host's to give; each read from a 24-byte VARIANT that the answer does not overrun.</summary>
    [Fact]
    public void It_names_itself_VisualCommitSpeech_as_text_and_leaves_every_other_property_to_its_window()
    {
        using var provider = ProviderObject.Make(new SpeechProvider(0));
        AssertProperties(provider);
    }

    /// <summary>Fact 4 (15.3.6), a guard: a provider made with no window has no host.</summary>
    [Fact]
    public void Without_a_window_it_has_no_host()
    {
        using var provider = ProviderObject.Make(new SpeechProvider(0));
        AssertNoHost(provider);
    }

    /// <summary>
    /// Fact 5 (15.3.6; 15.3.4, "Threading and re-entrancy"): facts 2 to 4 again, the calls made from
    /// another thread than the one that made the provider, as UI Automation calls a provider from its
    /// own threads. The other thread is one of the fact's own, started and joined here: a thread-pool
    /// task may run on the very thread that asked for it once that thread is free (a fact's own thread
    /// is the pool's), which CI's run 46487247403 met in four of its six jobs.
    /// </summary>
    [Fact]
    public void Its_answers_are_the_same_from_a_thread_without_a_dispatcher()
    {
        // Made on the test's thread, called from another, as UI Automation calls a provider the UI
        // thread made. The test's thread waits in Join, so the two are never the same thread.
        using var provider = ProviderObject.Make(new SpeechProvider(0));
        var testThread = Environment.CurrentManagedThreadId;
        var otherThread = testThread;
        ExceptionDispatchInfo? failure = null;
        var other = new Thread(() =>
        {
            try
            {
                otherThread = Environment.CurrentManagedThreadId;
                AssertServerSideWithNoPattern(provider);
                AssertProperties(provider);
                AssertNoHost(provider);
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        })
        {
            IsBackground = true,
            Name = "SpeechProviderTests: a caller's thread",
        };
        other.Start();
        Assert.True(other.Join(TimeSpan.FromSeconds(30)), "The other thread did not end within 30 s.");
        failure?.Throw();
        Assert.NotEqual(testThread, otherThread);
    }

    /// <summary>Fact 6 (15.3.6; 15.1.3), a guard: <see cref="SpeechProcessing"/>'s values are UI Automation's <c>NotificationProcessing</c>, so that the raiser's cast is the mapping.</summary>
    [Fact]
    public void The_processing_values_are_UI_Automations()
    {
        // UIAutomationCore.h: NotificationProcessing_ImportantMostRecent = 1, _All = 2, _MostRecent = 3.
        Assert.Equal(1, (int)SpeechProcessing.ImportantMostRecent);
        Assert.Equal(2, (int)SpeechProcessing.All);
        Assert.Equal(3, (int)SpeechProcessing.MostRecent);
    }

    /// <summary>
    /// Fact 15 (15.8.5; 15.8.3's 3.6): while a counting frame of the provider is the thread's top frame,
    /// its four members called on that thread through the vtable add their letters, in order (O, P, V,
    /// H); the same calls from another thread are contacts; a second <c>End</c> answers "".
    /// </summary>
    [Fact]
    public void Its_calls_on_the_counting_thread_are_counted_and_another_threads_are_contacts()
    {
        var managed = new SpeechProvider(0);
        using var provider = ProviderObject.Make(managed);
        using var counting = managed.BeginCounting();

        CallAllFour(provider);
        RunOnAThreadOfItsOwn(() => CallAllFour(provider));

        Assert.Equal("OPVH", counting.End());
        Assert.Equal(4, managed.Contacts);
        Assert.Equal(string.Empty, counting.End());
    }

    /// <summary>
    /// Fact 16 (15.8.5; 15.8.3's 3.6 and 3.7): calls made inside the window procedure's scope, nested
    /// twice, are neither counted nor contacts; the one made after it is counted.
    /// </summary>
    [Fact]
    public void Its_calls_inside_the_window_procedure_are_neither_counted_nor_contacts()
    {
        var managed = new SpeechProvider(0);
        using var provider = ProviderObject.Make(managed);
        using var counting = managed.BeginCounting();

        using (SpeechProvider.InWindowProcedure())
        {
            using (SpeechProvider.InWindowProcedure())
            {
                provider.Options();
                provider.Host();
            }

            provider.Host();
        }

        provider.Options();

        Assert.Equal("O", counting.End());
        Assert.Equal(0, managed.Contacts);
    }

    /// <summary>Fact 17 (15.8.5; 15.8.3's 3.6, "why per provider"): another provider's calls are not counted in this provider's frame; they are that provider's contacts.</summary>
    [Fact]
    public void Another_providers_calls_are_not_counted()
    {
        var managedA = new SpeechProvider(0);
        var managedB = new SpeechProvider(0);
        using var a = ProviderObject.Make(managedA);
        using var b = ProviderObject.Make(managedB);
        using var counting = managedA.BeginCounting();

        b.Options();
        b.Host();
        a.Options();

        Assert.Equal("O", counting.End());
        Assert.Equal(2, managedB.Contacts);
        Assert.Equal(0, managedA.Contacts);
    }

    /// <summary>
    /// Fact 18 (15.8.5; 15.8.3's 3.6; the skeptic's F9, the reviewer's R2): frames nest: a frame of
    /// another provider begun inside one counts its own calls and, while it is on top, the outer
    /// provider's calls are contacts; once it ends the outer frame counts again, its letters as they
    /// were.
    /// </summary>
    [Fact]
    public void Counting_frames_nest()
    {
        var managedA = new SpeechProvider(0);
        var managedB = new SpeechProvider(0);
        using var a = ProviderObject.Make(managedA);
        using var b = ProviderObject.Make(managedB);
        using var outer = managedA.BeginCounting();

        a.Options();
        using (var inner = managedB.BeginCounting())
        {
            b.Host();
            a.Pattern(10000);
            Assert.Equal("H", inner.End());
        }

        a.Host();

        Assert.Equal("OH", outer.End());
        Assert.Equal(1, managedA.Contacts);
        Assert.Equal(0, managedB.Contacts);
    }

    /// <summary>Fact 19 (15.8.5; 15.8.3's 3.2): a frame keeps its first sixteen letters and counts the rest, "+{more}".</summary>
    [Fact]
    public void Its_letters_stop_at_sixteen_and_count_the_rest()
    {
        var managed = new SpeechProvider(0);
        using var provider = ProviderObject.Make(managed);
        using var counting = managed.BeginCounting();

        for (var call = 0; call < 10; call++)
        {
            provider.Options();
        }

        for (var call = 0; call < 8; call++)
        {
            provider.Host();
        }

        Assert.Equal("OOOOOOOOOOHHHHHH+2", counting.End());
        Assert.Equal(0, managed.Contacts);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the Win32 reader's F6; 15.8.3's 3.6, frames popped lazily): a frame ended
    /// before the frame begun inside it leaves that inner frame counting; once the inner one ends too,
    /// the thread has no frame, every call is a contact, and a second <c>End</c> of either answers "".
    /// </summary>
    [Fact]
    public void A_frame_ended_out_of_order_leaves_the_inner_frame_counting()
    {
        var managedA = new SpeechProvider(0);
        var managedB = new SpeechProvider(0);
        using var a = ProviderObject.Make(managedA);
        using var b = ProviderObject.Make(managedB);
        using var outer = managedA.BeginCounting();

        a.Options();
        using var inner = managedB.BeginCounting();
        b.Host();
        Assert.Equal("O", outer.End());

        b.Options();
        a.Host();
        Assert.Equal("HO", inner.End());

        a.Options();
        b.Host();
        Assert.Equal(2, managedA.Contacts);
        Assert.Equal(1, managedB.Contacts);
        Assert.Equal(string.Empty, outer.End());
        Assert.Equal(string.Empty, inner.End());
    }

    /// <summary>
    /// Beyond 15.8.5's list (the Win32 reader's F6; 15.8.3's 3.7, the raiser's <c>using</c>): a frame
    /// popped by its disposal as an exception leaves the raise gives the thread's frame below back its
    /// place: that frame counts its provider's calls again, and the inner provider's are contacts.
    /// </summary>
    [Fact]
    public void A_frame_popped_as_an_exception_leaves_gives_the_frame_below_its_place_again()
    {
        var managedA = new SpeechProvider(0);
        var managedB = new SpeechProvider(0);
        using var a = ProviderObject.Make(managedA);
        using var b = ProviderObject.Make(managedB);
        using var outer = managedA.BeginCounting();

        a.Options();
        Action failingRaise = () =>
        {
            using var raise = managedB.BeginCounting();
            b.Host();
            throw new InvalidOperationException("The raise failed.");
        };
        Assert.Throws<InvalidOperationException>(failingRaise);
        a.Host();
        b.Options();

        Assert.Equal("OH", outer.End());
        Assert.Equal(0, managedA.Contacts);
        Assert.Equal(1, managedB.Contacts);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling B on the Win32 reader's F1; 15.8.3's 3.6): the window
    /// procedure's scope is a barrier frame on the thread's counting stack, not a depth for the whole
    /// thread: a counting frame begun inside it, in nested scopes, is the thread's top frame and counts
    /// its provider's calls as any raise's (a raise begun inside the procedure); the calls made inside the
    /// scopes outside that frame are neither letters nor contacts; once the scopes end, a call with no
    /// frame is a contact again.
    /// </summary>
    [Fact]
    public void A_counting_frame_begun_inside_the_window_procedure_counts_its_letters()
    {
        var managed = new SpeechProvider(0);
        using var provider = ProviderObject.Make(managed);

        using (SpeechProvider.InWindowProcedure())
        {
            provider.Options();
            using (SpeechProvider.InWindowProcedure())
            {
                provider.Pattern(10000);
                var counting = managed.BeginCounting();
                provider.Host();
                Assert.Equal("H", counting.End());
                provider.Options();
            }

            provider.Host();
        }

        Assert.Equal(0, managed.Contacts);
        provider.Host();
        Assert.Equal(1, managed.Contacts);
    }

    /// <summary>
    /// Beyond 15.8.5's list (the lead's ruling B): the rule for a window procedure's scope disposed out of
    /// order is the frames' (15.8.3's 3.6, frames popped lazily): each frame, a scope's barrier as a
    /// counting one, is popped by its own end alone, and the thread's top is its first frame not popped.
    /// So a scope disposed before a counting frame begun inside it leaves that frame on top, counting its
    /// provider's calls (another provider's are contacts), until its own <c>End</c>; then the popped
    /// barrier is skipped and the frame below the scope counts again; a second disposal of the scope does
    /// nothing; with no frame left every call is a contact.
    /// </summary>
    [Fact]
    public void A_window_procedures_scope_ended_before_a_frame_begun_inside_it_leaves_the_stack_consistent()
    {
        var managedA = new SpeechProvider(0);
        var managedB = new SpeechProvider(0);
        using var a = ProviderObject.Make(managedA);
        using var b = ProviderObject.Make(managedB);
        var outer = managedA.BeginCounting();

        a.Options();
        var scope = SpeechProvider.InWindowProcedure();
        a.Host();
        var inner = managedB.BeginCounting();
        b.Host();
        scope.Dispose();
        b.Options();
        a.Pattern(10000);
        Assert.Equal("HO", inner.End());

        a.Host();
        scope.Dispose();
        a.Options();
        Assert.Equal("OHO", outer.End());
        Assert.Equal(1, managedA.Contacts);
        Assert.Equal(0, managedB.Contacts);

        a.Options();
        b.Host();
        Assert.Equal(2, managedA.Contacts);
        Assert.Equal(1, managedB.Contacts);
    }

    /// <summary>Slots 3 to 6, once each: O, P, V, H.</summary>
    private static void CallAllFour(ProviderObject provider)
    {
        provider.Options();
        provider.Pattern(10000);
        provider.Property(AutomationIdPropertyId);
        provider.Host();
    }

    /// <summary>Runs <paramref name="action"/> on a thread of the fact's own, started and joined here (fact 5's reason), and throws what it threw.</summary>
    private static void RunOnAThreadOfItsOwn(Action action)
    {
        ExceptionDispatchInfo? failure = null;
        var other = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        })
        {
            IsBackground = true,
            Name = "SpeechProviderTests: a client's thread",
        };
        other.Start();
        Assert.True(other.Join(TimeSpan.FromSeconds(30)), "The other thread did not end within 30 s.");
        failure?.Throw();
    }

    private static void AssertServerSideWithNoPattern(ProviderObject provider)
    {
        // Slot 3, get_ProviderOptions: ServerSideProvider (0x2) alone, no UseComThreading (0x20).
        Assert.Equal((SOk, 2), provider.Options());

        // Slot 4, GetPatternProvider: none, for every pattern id.
        for (var patternId = 10000; patternId <= 10046; patternId++)
        {
            Assert.Equal((SOk, (nint)0), provider.Pattern(patternId));
        }
    }

    private static void AssertProperties(ProviderObject provider)
    {
        // Slot 5, GetPropertyValue.
        Assert.Equal((VtBstr, "VisualCommitSpeech"), provider.Property(AutomationIdPropertyId));
        Assert.Equal((VtI4, TextControlTypeId.ToString(System.Globalization.CultureInfo.InvariantCulture)), provider.Property(ControlTypePropertyId));
        Assert.Equal((VtEmpty, (string?)null), provider.Property(NamePropertyId));
        Assert.Equal((VtEmpty, (string?)null), provider.Property(HelpTextPropertyId));
        Assert.Equal((VtEmpty, (string?)null), provider.Property(LiveSettingPropertyId));
    }

    private static void AssertNoHost(ProviderObject provider)
    {
        // Slot 6, get_HostRawElementProvider: none without a window.
        Assert.Equal((SOk, (nint)0), provider.Host());
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetInt32(nint self, out int value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetPattern(nint self, int patternId, out nint value);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetProperty(nint self, int propertyId, nint variant);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int GetPointer(nint self, out nint value);

    /// <summary>
    /// The provider's COM object, as UI Automation holds it: the IUnknown that
    /// <see cref="StrategyBasedComWrappers"/> makes for it and its <c>IRawElementProviderSimple</c>,
    /// whose vtable's slots the facts call.
    /// </summary>
    private sealed class ProviderObject : IDisposable
    {
        private readonly SpeechProvider _managed;

        private ProviderObject(SpeechProvider managed, nint unknown, nint simple)
        {
            _managed = managed;
            Unknown = unknown;
            Simple = simple;
        }

        public nint Unknown { get; }

        /// <summary>The IRawElementProviderSimple pointer; zero when QueryInterface refused it.</summary>
        public nint Simple { get; }

        public static ProviderObject Make(SpeechProvider managed)
        {
            var unknown = new StrategyBasedComWrappers().GetOrCreateComInterfaceForObject(managed, CreateComInterfaceFlags.None);
            var iid = new Guid(RawElementProviderSimpleIid);
            var hr = Marshal.QueryInterface(unknown, in iid, out var simple);
            return hr == SOk ? new ProviderObject(managed, unknown, simple) : new ProviderObject(managed, unknown, 0);
        }

        public (int Hr, int Value) Options()
        {
            var hr = Slot<GetInt32>(3)(Simple, out var value);
            return (hr, value);
        }

        public (int Hr, nint Value) Pattern(int patternId)
        {
            var hr = Slot<GetPattern>(4)(Simple, patternId, out var value);
            return (hr, value);
        }

        /// <summary>
        /// One property, read from a VARIANT of <see cref="VariantBytes"/> followed by
        /// <see cref="GuardBytes"/> that must stay as they were: its type at byte 0 and its value at
        /// byte 8, a BSTR's text read and freed here; a VT_I4 as text, VT_EMPTY as null.
        /// </summary>
        public (ushort Type, string? Value) Property(int propertyId)
        {
            var size = VariantBytes + GuardBytes;
            var variant = Marshal.AllocHGlobal(size);
            try
            {
                for (var offset = 0; offset < size; offset++)
                {
                    Marshal.WriteByte(variant, offset, Guard);
                }

                Assert.Equal(SOk, Slot<GetProperty>(5)(Simple, propertyId, variant));
                for (var offset = VariantBytes; offset < size; offset++)
                {
                    Assert.Equal(Guard, Marshal.ReadByte(variant, offset));
                }

                var type = (ushort)Marshal.ReadInt16(variant);
                switch (type)
                {
                    case VtBstr:
                        var bstr = Marshal.ReadIntPtr(variant, 8);
                        var text = Marshal.PtrToStringBSTR(bstr);
                        Marshal.FreeBSTR(bstr);
                        return (type, text);
                    case VtI4:
                        return (type, Marshal.ReadInt32(variant, 8).ToString(System.Globalization.CultureInfo.InvariantCulture));
                    default:
                        return (type, null);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(variant);
            }
        }

        public (int Hr, nint Value) Host()
        {
            var hr = Slot<GetPointer>(6)(Simple, out var value);
            if (value != 0)
            {
                Marshal.Release(value);
            }

            return (hr, value);
        }

        public void Dispose()
        {
            if (Simple != 0)
            {
                Marshal.Release(Simple);
            }

            Marshal.Release(Unknown);
            GC.KeepAlive(_managed);
        }

        private TDelegate Slot<TDelegate>(int index)
            where TDelegate : Delegate
        {
            Assert.NotEqual(0, Simple);
            var vtable = Marshal.ReadIntPtr(Simple);
            return Marshal.GetDelegateForFunctionPointer<TDelegate>(Marshal.ReadIntPtr(vtable, index * IntPtr.Size));
        }
    }
}
