using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.UI.Modern.Xaml;

[GeneratedComInterface]
[Guid(WinRTXamlPrivateComGuid.IID_IFrameworkApplicationPrivate)]
public partial interface IFrameworkApplicationPrivate_19H1
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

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
