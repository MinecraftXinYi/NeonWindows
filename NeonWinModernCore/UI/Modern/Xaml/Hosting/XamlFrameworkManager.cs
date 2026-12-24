using System;
using Windows.UI.Xaml.Hosting;

namespace NeonWindows.UI.Modern.Xaml.Hosting;

/// <summary>
/// 一个封装类，用于管理非 UWP 桌面应用程序线程中的 UWP XAML 框架。
/// </summary>
public static class XamlFrameworkManager
{
    [ThreadStatic]
    private static WindowsXamlManager? windowsXamlManager;

    /// <summary>
    /// 指示调用方线程上的 <see cref="WindowsXamlManager"/> 是否正在进行初始化。
    /// </summary>
    [field: ThreadStatic]
    public static bool IsXamlManagerOnInitialization { get; private set; } = false;

    /// <summary>
    /// 在调用方线程上获取或创建 <see cref="WindowsXamlManager"/> ，以初始化非 UWP 桌面应用程序中的 UWP XAML 框架。
    /// </summary>
    /// <returns>一个对象，其中包含对 UWP XAML 框架的引用。</returns>
    public static WindowsXamlManager GetOrCreateXamlManagerForCurrentThread()
    {
        if (windowsXamlManager is null)
        {
            IsXamlManagerOnInitialization = true;
            windowsXamlManager = WindowsXamlManager.InitializeForCurrentThread();
            IsXamlManagerOnInitialization = false;
        }
        return windowsXamlManager;
    }

    /// <summary>
    /// 关闭并异步释放调用方线程上的 <see cref="WindowsXamlManager"/> 使用的任何资源，最后释放该对象。
    /// </summary>
    public static void CloseXamlManagerForCurrentThread()
    {
        if (windowsXamlManager is null) return;
        windowsXamlManager.Dispose();
        windowsXamlManager = null;
    }
}
