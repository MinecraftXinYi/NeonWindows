using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel.Modern.Activation;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTAppActivationComGuid.IID_IActivationEventCallback)]
public interface IActivationEventCallback
{
    [PreserveSig]
    int ActivationHandled();
}
