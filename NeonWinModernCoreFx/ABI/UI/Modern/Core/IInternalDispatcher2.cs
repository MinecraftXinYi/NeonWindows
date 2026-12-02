using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Core;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTCoreUIComGuid.IID_IInternalDispatcher2)]
public interface IInternalDispatcher2
{
    /// <summary>
    /// 获取该调度程序内部的 DispatcherQueue 。(从 Windows 10, version 1709 起可用)
    /// </summary>
    /// <param name="pDispatcherQueue">该调度程序内部的 DispatcherQueue 。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int GetDispatcherQueue(out nint pDispatcherQueue);
}
