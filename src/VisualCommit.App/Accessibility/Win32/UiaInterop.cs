using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace VisualCommit.App.Accessibility.Win32;

// Source-generated COM and LibraryImport alone (docs/phase-8a-design.md 15.3.4, 15.3.5): no built-in
// COM interop, runtime marshalling left on, nothing of Avalonia's private API. The types below are
// platform-neutral, so that SpeechProviderTests can make and query the provider on any system; the
// functions of UIAutomationCore.dll, user32.dll and kernel32.dll are Windows' alone.

/// <summary>UI Automation's <c>ProviderOptions</c> (UIAutomationCore.h; Avalonia 12.1.3's own copy agrees).</summary>
[Flags]
internal enum ProviderOptions
{
    ClientSideProvider = 0x1,
    ServerSideProvider = 0x2,
    NonClientAreaProvider = 0x4,
    OverrideProvider = 0x8,
    ProviderOwnsSetFocus = 0x10,
    UseComThreading = 0x20,
}

/// <summary>The interfaces' ids; the tests write theirs out on their own.</summary>
internal static class UiaIids
{
    /// <summary><c>IRawElementProviderSimple</c>.</summary>
    public const string RawElementProviderSimple = "d6dd68d1-86fd-4332-8666-9abedea2d24c";
}

/// <summary>
/// <c>IRawElementProviderSimple</c> in its vtable's order: <c>get_ProviderOptions</c>,
/// <c>GetPatternProvider</c>, <c>GetPropertyValue</c>, <c>get_HostRawElementProvider</c>. The
/// pattern and the host are raw pointers: the provider offers no pattern, and hands its host's
/// pointer on with the reference UI Automation gave.
/// </summary>
[GeneratedComInterface]
[Guid(UiaIids.RawElementProviderSimple)]
internal partial interface IRawElementProviderSimple
{
    ProviderOptions GetProviderOptions();

    nint GetPatternProvider(int patternId);

    RawVariant GetPropertyValue(int propertyId);

    nint GetHostRawElementProvider();
}

/// <summary>
/// A VARIANT as its bytes: the type, three reserved words and two pointer-sized words of value (16
/// bytes on 32-bit, 24 on 64-bit; oaidl.h's <c>tagVARIANT</c>). Blittable, so that the COM generator
/// needs no runtime marshalling for it, which the runtime's own variant type as a return would ask of
/// the whole assembly (SYSLIB1051). The caller of <c>GetPropertyValue</c> owns what it returns, a
/// BSTR included, and clears it.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal readonly struct RawVariant
{
    private const ushort VtI4 = 3;

    private const ushort VtBstr = 8;

    private readonly ushort _type;

    // The reserved words and the second value word are only the VARIANT's layout: always zero.
#pragma warning disable CS0169, CS0649
    private readonly ushort _reserved1;
    private readonly ushort _reserved2;
    private readonly ushort _reserved3;
#pragma warning restore CS0169, CS0649
    private readonly nint _value;
#pragma warning disable CS0169, CS0649
    private readonly nint _record;
#pragma warning restore CS0169, CS0649

    private RawVariant(ushort type, nint value)
    {
        _type = type;
        _value = value;
    }

    /// <summary>VT_EMPTY: the property is left to the host.</summary>
    public static RawVariant Empty => default;

    /// <summary>The variant's type: VT_EMPTY (0), VT_I4 (3) or VT_BSTR (8).</summary>
    public ushort Type => _type;

    /// <summary>The first value word: a VT_I4's value in its low four bytes, a VT_BSTR's pointer.</summary>
    public nint Value => _value;

    /// <summary>A VT_I4.</summary>
    public static RawVariant Int32(int value) => new(VtI4, (nint)(uint)value);

    /// <summary>A VT_BSTR, newly allocated: the receiver frees it.</summary>
    public static RawVariant String(string value) => new(VtBstr, Marshal.StringToBSTR(value));
}
