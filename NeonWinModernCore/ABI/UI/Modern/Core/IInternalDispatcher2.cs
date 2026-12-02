using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.UI.Modern.Core;

[GeneratedComInterface]
[Guid(WinRTCoreUIComGuid.IID_IInternalDispatcher2)]
public partial interface IInternalDispatcher2
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

    /// <summary>
    /// 获取该调度程序内部的 DispatcherQueue 。(从 Windows 10, version 1709 起可用)
    /// </summary>
    /// <param name="pDispatcherQueue">该调度程序内部的 DispatcherQueue 。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int GetDispatcherQueue(out nint pDispatcherQueue);
}
