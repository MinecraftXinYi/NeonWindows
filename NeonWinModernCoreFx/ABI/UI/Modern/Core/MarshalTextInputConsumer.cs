using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Core;

public unsafe static class MarshalTextInputConsumer
{
    internal static nint GetUnmanagedPtr(ITextInputConsumer managed)
        => managed is null ? default : Marshal.GetComInterfaceForObject<ITextInputConsumer, ITextInputConsumer>(managed);

    public static nint ToUnmanaged(this ITextInputConsumer managed)
        => GetUnmanagedPtr(managed);

    public static void CopyUnmanaged(this ITextInputConsumer managed, nint dest)
        => *(nint*)dest = GetUnmanagedPtr(managed);
}
