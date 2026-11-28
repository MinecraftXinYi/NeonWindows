using System.Runtime.InteropServices;
using Windows.Win32.System.WinRT;

namespace NeonWindows.WinRT;

public unsafe static class MarshalInspectable<T>
{
    internal static nint GetIInspectableAsPtr(T o)
        => o is null ? default : Marshal.GetComInterfaceForObject<T, IInspectable>(o);

    public static nint FromManaged(T o)
        => GetIInspectableAsPtr(o);

    public static void CopyManaged(T o, nint dest)
        => *(nint*)dest = GetIInspectableAsPtr(o);
}
