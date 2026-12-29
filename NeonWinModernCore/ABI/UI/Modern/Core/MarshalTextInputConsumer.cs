using System.Runtime.InteropServices.Marshalling;

namespace NeonWindows.ABI.UI.Modern.Core;

public unsafe static class MarshalTextInputConsumer
{
    private static nint GetUnmanagedInternal(ITextInputConsumer managed)
        => (nint)ComInterfaceMarshaller<ITextInputConsumer>.ConvertToUnmanaged(managed);

    public static nint ConvertToUnmanaged(this ITextInputConsumer managed)
        => GetUnmanagedInternal(managed);

    public static void CopyUnmanaged(this ITextInputConsumer managed, nint dest)
        => *(nint*)dest = GetUnmanagedInternal(managed);
}
