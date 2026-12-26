using System.Windows.Forms;
using Windows.Win32.UI.WindowsAndMessaging;

namespace NeonWindows.UI.Windowing;

public static class Win32WindowExtensions2
{
    /// <summary>
    /// 为指定窗口设置子窗口样式，并删除其框架样式。
    /// </summary>
    /// <param name="window">要配置的窗口。</param>
    public static void SetAsClientOnlyChildWindow(this IWin32Window window)
    {
        WINDOW_STYLE wndStyle = (WINDOW_STYLE)window.GetLong((int)WINDOW_LONG_PTR_INDEX.GWL_STYLE);
        wndStyle = wndStyle & ~WINDOW_STYLE.WS_OVERLAPPEDWINDOW & ~WINDOW_STYLE.WS_POPUPWINDOW | WINDOW_STYLE.WS_CHILDWINDOW;
        window.SetLong((int)WINDOW_LONG_PTR_INDEX.GWL_STYLE, (int)wndStyle);
        window.UpdateLong();
    }
}
