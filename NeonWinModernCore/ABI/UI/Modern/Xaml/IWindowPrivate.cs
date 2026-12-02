using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.UI.Modern.Xaml;

[GeneratedComInterface]
[Guid(WinRTXamlPrivateComGuid.IID_IWindowPrivate)]
public partial interface IWindowPrivate
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

    [PreserveSig]
    int Get_IsBackgroundTransparent([MarshalAs(UnmanagedType.U1)] out bool value);

    [PreserveSig]
    int Set_IsBackgroundTransparent([MarshalAs(UnmanagedType.U1)] bool value);

    [PreserveSig]
    int Show();

    [PreserveSig]
    int Hide();

    [PreserveSig]
    int MoveWindow(int x, int y, int width, int height);

    [PreserveSig]
    int SetAtlasSizeHint(uint width, uint height);

    [PreserveSig]
    int ReleaseGraphicsDeviceOnSuspend([MarshalAs(UnmanagedType.U1)] bool enable);

    [PreserveSig]
    int SetAtlasRequestCallback(nint callback);

    [PreserveSig]
    int SetSynchronizationInfo(ulong hDCompSyncObject, ulong hCommitResizeWindow);
}
