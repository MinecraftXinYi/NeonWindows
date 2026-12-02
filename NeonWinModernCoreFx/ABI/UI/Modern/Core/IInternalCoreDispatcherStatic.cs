using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Core;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTCoreUIComGuid.IID_IInternalCoreDispatcherStatic)]
public interface IInternalCoreDispatcherStatic
{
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
