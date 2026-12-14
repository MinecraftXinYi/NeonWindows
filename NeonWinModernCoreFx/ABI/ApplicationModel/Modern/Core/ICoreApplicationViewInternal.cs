using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System;
using System.Runtime.InteropServices;
using Windows.ApplicationModel.Activation;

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
    int Load(nint entryPoint);

    /// <summary>
    /// 激活视图。
    /// </summary>
    /// <param name="callback">要使用的应用激活事件回调。</param>
    /// <param name="args">用于激活事件的 <see cref="IActivatedEventArgs"/> 。</param>
    /// <param name="reserved">保留参数，应填 0 。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int Activate(IActivationEventCallback callback, nint args, nint reserved);
}
