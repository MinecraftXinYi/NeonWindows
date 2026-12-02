using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Xaml;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTXamlPrivateComGuid.IID_IWindowPrivate)]
public interface IWindowPrivate
{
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
