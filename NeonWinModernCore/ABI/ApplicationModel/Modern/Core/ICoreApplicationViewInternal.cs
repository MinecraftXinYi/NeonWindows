using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.ApplicationModel.Modern.Core;

[GeneratedComInterface]
[Guid(WinRTCoreAppComGuid.IID_ICoreApplicationViewInternal)]
public partial interface ICoreApplicationViewInternal
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

    [PreserveSig]
    int GetPrivateProperties(out nint properties);

    [PreserveSig]
    int SetWindowAndGetDispatcher(nint factory, ref nint window, ref nint dispatcher);

    [PreserveSig]
    int Load(nint entry_point);

    [PreserveSig]
    int Activate([MarshalUsing(typeof(ComInterfaceMarshaller<IActivationEventCallback>))] IActivationEventCallback callback, nint args, nint reserved);
}
