using System.Runtime.InteropServices;
using Windows.Win32.System.WinRT;

namespace NeonWindows.WinRT;

public unsafe static class MarshalInspectable<T>
{
    public static nint FromManaged(T o)
        => Marshal.GetComInterfaceForObject<T, IInspectable>(o);

    public static void CopyManaged(T o, nint dest)
        => *(nint*)dest = o is null ? default : Marshal.GetComInterfaceForObject<T, IInspectable>(o);
}
