using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using Windows.ApplicationModel.Activation;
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
    int Load(nint entryPoint);

    /// <summary>
    /// 激活视图。
    /// </summary>
    /// <param name="callback">要使用的应用激活事件回调。</param>
    /// <param name="args">用于激活事件的 <see cref="IActivatedEventArgs"/> 。</param>
    /// <param name="reserved">保留参数，应填 0 。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int Activate([MarshalUsing(typeof(ComInterfaceMarshaller<IActivationEventCallback>))] IActivationEventCallback callback, nint args, nint reserved);
}
