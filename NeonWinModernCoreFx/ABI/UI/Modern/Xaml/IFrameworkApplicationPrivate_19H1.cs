using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Xaml;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTXamlPrivateComGuid.IID_IFrameworkApplicationPrivate)]
public interface IFrameworkApplicationPrivate_19H1
{
    [PreserveSig]
    int StartOnCurrentThread(nint callback);

    [PreserveSig]
    int CreateIsland(out nint island);

    [PreserveSig]
    int CreateIslandWithAppWindow(nint appWindow, out nint island);

    [PreserveSig]
    int CreateIslandWithContentBridge(nint owner, nint contentBridge, out nint island);

    [PreserveSig]
    int RemoveIsland(nint island);

    [PreserveSig]
    int SetSynchronizationWindow(ulong commitResizeWindow);
}
