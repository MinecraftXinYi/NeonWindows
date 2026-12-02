using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.ApplicationModel.Modern.Core;

[GeneratedComInterface]
[Guid(WinRTCoreAppComGuid.IID_ICoreApplicationPrivate2)]
public partial interface ICoreApplicationPrivate2
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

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
