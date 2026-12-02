using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel.Modern.Core;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTCoreAppComGuid.IID_ICoreApplicationPrivate2)]
public interface ICoreApplicationPrivate2
{
    [PreserveSig]
    int InitializeForAttach();

    [PreserveSig]
    int WaitForActivate(out nint pCoreWindow);

    /// <summary>
    /// 在调用方 Win32 线程中创建 CoreApplicationView 实例。(从 Windows 10, version 1809 起可用)
    /// </summary>
    /// <param name="pCoreApplicationView">创建的 CoreApplicationView 对象。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int CreateNonImmersiveView(out nint pCoreApplicationView);
}
