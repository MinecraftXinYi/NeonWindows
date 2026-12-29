using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Core;

public unsafe static class MarshalTextInputConsumer
{
    private static nint GetUnmanagedInternal(ITextInputConsumer managed)
        => managed is null ? default : Marshal.GetComInterfaceForObject<ITextInputConsumer, ITextInputConsumer>(managed);

    public static nint ConvertToUnmanaged(this ITextInputConsumer managed)
        => GetUnmanagedInternal(managed);

    public static void CopyUnmanaged(this ITextInputConsumer managed, nint dest)
        => *(nint*)dest = GetUnmanagedInternal(managed);
}
