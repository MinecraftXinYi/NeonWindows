using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.UI.Modern.Core;

[GeneratedComInterface]
[Guid(WinRTCoreUIComGuid.IID_IInternalCoreDispatcherStatic)]
public partial interface IInternalCoreDispatcherStatic
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

    /// <summary>
    /// 获取与当前线程关联的 CoreDispatcher 。(从 Windows 10 起可用)
    /// </summary>
    /// <param name="pDispatcher">与当前线程关联的 CoreDispatcher ；如果不存在此类 CoreDispatcher ，则为 null 。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int GetForCurrentThread(out nint pDispatcher);

    /// <summary>
    /// 获取或创建与当前线程关联的 CoreDispatcher 。(从 Windows 10, version 1607 起可用)
    /// </summary>
    /// <param name="pDispatcher">与当前线程关联的 CoreDispatcher 。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int GetOrCreateForCurrentThread(out nint pDispatcher);
}
