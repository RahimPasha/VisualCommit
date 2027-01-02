using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;

namespace VisualCommit.App.Accessibility.Win32;

// Source-generated COM and LibraryImport alone (docs/phase-8a-design.md 15.3.4, 15.3.5): no built-in
// COM interop, runtime marshalling left on, nothing of Avalonia's private API. The types above the
// UiaInterop class are platform-neutral, so that SpeechProviderTests can make and query the provider
// on any system; the functions of UIAutomationCore.dll, user32.dll and kernel32.dll are Windows' alone.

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

/// <summary>UI Automation's <c>NotificationKind</c> (UIAutomationCore.h; Windows 10 1709).</summary>
internal enum NotificationKind
{
    ItemAdded = 0,
    ItemRemoved = 1,
    ActionCompleted = 2,
    ActionAborted = 3,
    Other = 4,
}

/// <summary>
/// UI Automation's <c>NotificationProcessing</c> (UIAutomationCore.h; Windows 10 1709). The app uses
/// <see cref="ImportantMostRecent"/>, <see cref="All"/> and <see cref="MostRecent"/>, whose values
/// <see cref="SpeechProcessing"/>'s equal, so that the raiser's cast is the mapping.
/// </summary>
internal enum NotificationProcessing
{
    ImportantAll = 0,
    ImportantMostRecent = 1,
    All = 2,
    MostRecent = 3,
    CurrentThenMostRecent = 4,
}

/// <summary>The interfaces' ids; the tests write theirs out on their own.</summary>
internal static class UiaIids
{
    /// <summary><c>IRawElementProviderSimple</c>.</summary>
    public const string RawElementProviderSimple = "d6dd68d1-86fd-4332-8666-9abedea2d24c";
}

/// <summary>The property and control type ids the provider answers (UIAutomationClient.h; Microsoft's "Automation Element Property Identifiers" and "Control Type Identifiers").</summary>
internal static class UiaIds
{
    /// <summary><c>UIA_ControlTypePropertyId</c>.</summary>
    public const int ControlTypeProperty = 30003;

    /// <summary><c>UIA_AutomationIdPropertyId</c>.</summary>
    public const int AutomationIdProperty = 30011;

    /// <summary><c>UIA_TextControlTypeId</c>.</summary>
    public const int TextControlType = 50020;
}

/// <summary>
/// <c>IRawElementProviderSimple</c> in its vtable's order (UIAutomationCore.idl; Avalonia 12.1.3's
/// <c>Interop/IRawElementProviderSimple.cs</c> has the same): after IUnknown's three,
/// <c>get_ProviderOptions</c> (slot 3), <c>GetPatternProvider</c> (4), <c>GetPropertyValue</c> (5),
/// <c>get_HostRawElementProvider</c> (6). Each is an HRESULT method whose last parameter is the
/// answer's out pointer, which the COM generator writes. The pattern and the host are raw pointers:
/// the provider offers no pattern, and hands its host's pointer on with the reference UI Automation
/// gave, which the caller owns.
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
/// bytes on 32-bit, 24 on 64-bit, x64 and arm64 alike; oaidl.h's <c>tagVARIANT</c>, whose value union
/// is as large as its record pair of two pointers and starts at byte 8). Blittable, so that the COM
/// generator needs no runtime marshalling for it, which the runtime's own variant type as a return
/// would ask of the whole assembly (SYSLIB1051). The caller of <c>GetPropertyValue</c> owns what it
/// returns, a BSTR included, and clears it.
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

    /// <summary>A VT_I4: its four bytes at byte 8, the rest zero (little-endian, as every platform .NET runs on here).</summary>
    public static RawVariant Int32(int value) => new(VtI4, (nint)(uint)value);

    /// <summary>A VT_BSTR, newly allocated: the receiver frees it.</summary>
    public static RawVariant String(string value) => new(VtBstr, Marshal.StringToBSTR(value));
}

/// <summary>
/// The functions of UIAutomationCore.dll, user32.dll and kernel32.dll that the speech window and its
/// raiser call (docs/phase-8a-design.md 15.3.4), and their constants; and <see cref="IsForegroundRoot"/>,
/// the one test of "in front", which the raiser and the start focus's reader of its window's front
/// (<c>WindowFront</c>, D492; 15.14.3) call. Windows' alone: every caller is
/// behind <c>OperatingSystem.IsWindows()</c> or <c>IsWindowsVersionAtLeast(10, 0, 16299)</c>.
/// <c>LibraryImport</c> binds each function at its first call, which never comes elsewhere.
/// </summary>
[SupportedOSPlatform("windows")]
internal static partial class UiaInterop
{
    /// <summary><c>WM_DESTROY</c>.</summary>
    public const uint WmDestroy = 0x0002;

    /// <summary><c>WM_GETOBJECT</c>.</summary>
    public const uint WmGetObject = 0x003D;

    /// <summary><c>WM_NCACTIVATE</c>: the window's caption is to be drawn active (wParam not zero) or inactive (D487).</summary>
    public const uint WmNcActivate = 0x0086;

    /// <summary><c>UiaRootObjectId</c>: <c>WM_GETOBJECT</c>'s object id, in the low 32 bits of its lParam, when UI Automation asks for a provider.</summary>
    public const int UiaRootObjectId = -25;

    /// <summary><c>WS_CHILD</c>.</summary>
    public const uint WsChild = 0x40000000;

    /// <summary><c>WS_DISABLED</c>.</summary>
    public const uint WsDisabled = 0x08000000;

    /// <summary><c>WS_EX_NOPARENTNOTIFY</c>: the parent is sent no <c>WM_PARENTNOTIFY</c> for the window's making or destruction.</summary>
    public const uint WsExNoParentNotify = 0x00000004;

    /// <summary><c>GA_ROOT</c>: <c>GetAncestor</c>'s root window, by the chain of parents.</summary>
    public const uint GaRoot = 2;

    /// <summary><c>ERROR_CLASS_ALREADY_EXISTS</c>.</summary>
    public const int ErrorClassAlreadyExists = 1410;

    /// <summary><c>E_FAIL</c>.</summary>
    public const int EFail = unchecked((int)0x80004005);

    /// <summary><c>UIA_E_ELEMENTNOTAVAILABLE</c>: the sender's window is gone.</summary>
    public const int UiaElementNotAvailable = unchecked((int)0x80040201);

    /// <summary>Raises a notification from <paramref name="provider"/>; an HRESULT (Windows 10 1709 and later).</summary>
    [LibraryImport("UIAutomationCore.dll")]
    [SupportedOSPlatform("windows10.0.16299")]
    public static partial int UiaRaiseNotificationEvent(
        IRawElementProviderSimple provider,
        NotificationKind notificationKind,
        NotificationProcessing notificationProcessing,
        [MarshalAs(UnmanagedType.BStr)] string displayString,
        [MarshalAs(UnmanagedType.BStr)] string activityId);

    /// <summary>
    /// <c>WM_GETOBJECT</c>'s answer for <paramref name="provider"/>, with the message's wParam and
    /// lParam unfiltered; with zeros and null, at <c>WM_DESTROY</c>, it lets UI Automation drop the
    /// window's entries in its map of providers that raised events (returns zero then).
    /// </summary>
    [LibraryImport("UIAutomationCore.dll")]
    public static partial nint UiaReturnRawElementProvider(nint hwnd, nint wParam, nint lParam, IRawElementProviderSimple? provider);

    /// <summary>The host provider of <paramref name="hwnd"/>, as a raw pointer of which the caller owns one reference.</summary>
    [LibraryImport("UIAutomationCore.dll")]
    public static partial int UiaHostProviderFromHwnd(nint hwnd, out nint provider);

    /// <summary>Releases what UI Automation holds of <paramref name="provider"/>: its clients' requests fail from then on.</summary>
    [LibraryImport("UIAutomationCore.dll")]
    public static partial int UiaDisconnectProvider(IRawElementProviderSimple provider);

    [LibraryImport("user32.dll", EntryPoint = "RegisterClassExW", SetLastError = true)]
    public static partial ushort RegisterClassEx(in WindowClass windowClass);

    [LibraryImport("user32.dll", EntryPoint = "CreateWindowExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial nint CreateWindowEx(
        uint exStyle, string className, string? windowName, uint style, int x, int y, int width, int height, nint parent, nint menu, nint instance, nint param);

    [LibraryImport("user32.dll", EntryPoint = "DefWindowProcW")]
    public static partial nint DefWindowProc(nint hwnd, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DestroyWindow(nint hwnd);

    [LibraryImport("user32.dll")]
    public static partial nint GetForegroundWindow();

    [LibraryImport("user32.dll")]
    public static partial nint GetAncestor(nint hwnd, uint flags);

    [LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW", StringMarshalling = StringMarshalling.Utf16)]
    public static partial nint GetModuleHandle(string? moduleName);

    /// <summary>
    /// Whether the root (<c>GA_ROOT</c>) of Windows' foreground window is <paramref name="window"/>: the
    /// one test of "in front" (D474 (2), D487, D492). False while no window is in the foreground, since
    /// <c>GetAncestor(0, …)</c> is 0 and the window's handle is not.
    /// </summary>
    public static bool IsForegroundRoot(nint window) => GetAncestor(GetForegroundWindow(), GaRoot) == window;

    /// <summary>
    /// <c>HRESULT_FROM_WIN32</c> of the last error a <c>SetLastError</c> import left; <see cref="EFail"/>
    /// when it left none, so that a failure never reads as success.
    /// </summary>
    public static int HResultOfLastError()
    {
        var error = Marshal.GetLastPInvokeError();
        return error switch
        {
            0 => EFail,
            < 0 => error,
            _ => unchecked((int)(0x80070000u | ((uint)error & 0xFFFFu))),
        };
    }

    /// <summary><c>WNDCLASSEXW</c>, in its fields' order (winuser.h).</summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct WindowClass
    {
        public uint Size;
        public uint Style;
        public delegate* unmanaged[Stdcall]<nint, uint, nint, nint, nint> WindowProcedure;
        public int ClassExtra;
        public int WindowExtra;
        public nint Instance;
        public nint Icon;
        public nint Cursor;
        public nint Background;
        public char* MenuName;
        public char* ClassName;
        public nint SmallIcon;
    }
}
