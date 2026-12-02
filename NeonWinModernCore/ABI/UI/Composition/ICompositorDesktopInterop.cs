using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeonWindows.ABI.UI.Composition;

[GeneratedComInterface]
[Guid(WinRTUICompComGuid.IID_ICompositorDesktopInterop)]
public partial interface ICompositorDesktopInterop
{
    /// <summary>
    /// 为指定的 Win32 窗口创建 DesktopWindowTarget 。(从 Windows 10, version 1803 起可用)
    /// </summary>
    /// <param name="hwndTarget">Win32 窗口句柄。</param>
    /// <param name="isTopmost">指示渲染内容是否在该窗口内置顶。</param>
    /// <param name="test">创建的 DesktopWindowTarget 对象。</param>
    void CreateDesktopWindowTarget(nint hwndTarget, [MarshalAs(UnmanagedType.Bool)] bool isTopmost, out nint test);
}
