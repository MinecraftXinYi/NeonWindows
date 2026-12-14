using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.ApplicationModel.Modern.Activation;

[GeneratedComInterface]
[Guid(WinRTAppActivationComGuid.IID_IActivationEventCallback)]
public partial interface IActivationEventCallback
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

    /// <summary>
    /// 表示已处理激活事件。
    /// </summary>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int ActivationHandled();
}
