using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel.Modern.Core;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTCoreAppComGuid.IID_ICoreApplicationViewInternal)]
public interface ICoreApplicationViewInternal
{
    [PreserveSig]
    int GetPrivateProperties(out nint properties);

    [PreserveSig]
    int SetWindowAndGetDispatcher(nint factory, ref nint window, ref nint dispatcher);

    [PreserveSig]
    int Load(nint entry_point);

    [PreserveSig]
    int Activate(IActivationEventCallback callback, nint args, nint reserved);
}
