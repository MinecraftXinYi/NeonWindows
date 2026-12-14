using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel.Modern.Activation;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTAppActivationComGuid.IID_IActivationEventCallback)]
public interface IActivationEventCallback
{
    /// <summary>
    /// 表示已处理激活事件。
    /// </summary>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int ActivationHandled();
}
