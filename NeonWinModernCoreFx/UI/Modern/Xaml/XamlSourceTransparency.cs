using NeonWindows.ABI.UI.Modern.Xaml;
using System.Runtime.InteropServices;
using Windows.UI.Xaml;

namespace NeonWindows.UI.Modern.Xaml;

public static class XamlSourceTransparency
{
    /// <summary>
    /// 获取一个值，该值指定线程上所有 UWP Xaml 内容的背景是否透明。
    /// </summary>
    /// <param name="window">与线程关联的窗口。</param>
    /// <returns>如果窗口背景透明，则为 true ；否则，为 false 。</returns>
    public static bool IsBackgroundTransparent(this Window window)
    {
        Marshal.ThrowExceptionForHR(((IWindowPrivate)(object)window).Get_IsBackgroundTransparent(out bool enabled));
        return enabled;
    }

    /// <summary>
    /// 设置一个值，该值指定线程上所有 UWP Xaml 内容的背景是否透明。
    /// </summary>
    /// <param name="window">与线程关联的窗口。</param>
    /// <param name="enabled">如果窗口背景透明，则为 true ；否则，为 false 。</param>
    public static void SetBackgroundTransparent(this Window window, bool enabled)
        => Marshal.ThrowExceptionForHR(((IWindowPrivate)(object)window).Set_IsBackgroundTransparent(enabled));
}
