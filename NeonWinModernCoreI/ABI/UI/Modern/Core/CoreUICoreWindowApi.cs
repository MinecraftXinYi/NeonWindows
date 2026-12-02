using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Core;

public static class CoreUICoreWindowApi
{
    /// <summary>
    /// 在调用方线程中创建 CoreWindow 实例。(从 Build 10041 起可用)
    /// </summary>
    /// <param name="WindowType">CoreWindow 窗口类型。</param>
    /// <param name="pWindowTitle">窗口标题。</param>
    /// <param name="X">窗口的初始水平位置。</param>
    /// <param name="Y">窗口的初始垂直位置。</param>
    /// <param name="uWidth">窗口的宽度。</param>
    /// <param name="uHeight">窗口的高度。</param>
    /// <param name="dwAttributes">未知参数，应填 0。</param>
    /// <param name="hOwnerWindow">正在创建的窗口的父窗口或所有者窗口的句柄。</param>
    /// <param name="riid">对象的接口 ID。必须设置为 ICoreWindow 的 UUID，CoreWindow 的默认接口。</param>
    /// <param name="ppv">用于接收 CoreWindow 对象的指针。</param>
    /// <returns>**HRESULT**</returns>
    [DllImport(WinRTDllName.WindowsUI, EntryPoint = "#1500", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern int PrivateCreateCoreWindow_TH1(
        WINDOW_TYPE WindowType,
        [MarshalAs(UnmanagedType.LPWStr)] string pWindowTitle,
        int X, int Y, uint uWidth, uint uHeight,
        uint dwAttributes,
        nint hOwnerWindow,
        Guid riid,
        out nint ppv);

    /// <summary>
    /// 在调用方线程中创建 CoreWindow 实例。(从 Build 9200 起可用，直到 Build 10041)
    /// </summary>
    /// <param name="WindowType">CoreWindow 窗口类型。</param>
    /// <param name="pWindowTitle">窗口标题。</param>
    /// <param name="X">窗口的初始水平位置。</param>
    /// <param name="Y">窗口的初始垂直位置。</param>
    /// <param name="uWidth">窗口的宽度。</param>
    /// <param name="uHeight">窗口的高度。</param>
    /// <param name="hOwnerWindow">正在创建的窗口的父窗口或所有者窗口的句柄。</param>
    /// <param name="riid">对象的接口 ID。必须设置为 ICoreWindow 的 UUID，CoreWindow 的默认接口。</param>
    /// <param name="ppv">用于接收 CoreWindow 对象的指针。</param>
    /// <returns>**HRESULT**</returns>
    [DllImport(WinRTDllName.WindowsUI, EntryPoint = "#1500", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern int PrivateCreateCoreWindow_EIGHT(
        WINDOW_TYPE WindowType,
        [MarshalAs(UnmanagedType.LPWStr)] string pWindowTitle,
        int X, int Y, uint uWidth, uint uHeight,
        nint hOwnerWindow,
        Guid riid,
        out nint ppv);
}
