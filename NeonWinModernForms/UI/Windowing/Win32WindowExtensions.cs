using System.Drawing;
using System.Windows.Forms;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace NeonWindows.UI.Windowing;

public static class Win32WindowExtensions
{
    /// <summary>
    /// 检索有关指定窗口的信息。
    /// </summary>
    /// <param name="window">要检索信息的窗口。</param>
    /// <param name="index">要检索的值的从零开始的偏移量。</param>
    /// <returns>如果函数成功，则返回值为请求的值。 如果函数失败，则返回值为零。 若要获取扩展的错误信息，请调用 GetLastError。</returns>
    public static int GetLong(this IWin32Window window, int index)
        => PInvoke.GetWindowLong(new(window.Handle), (WINDOW_LONG_PTR_INDEX)index);

    /// <summary>
    /// 更改指定窗口的属性。
    /// </summary>
    /// <param name="window">要更改属性的窗口。</param>
    /// <param name="index">要设置的值的从零开始的偏移量。</param>
    /// <param name="newLong">替换值。</param>
    /// <returns>如果函数成功，则返回值为指定的 32 位整数的上一个值。 如果函数失败，则返回值为零。 若要获取扩展的错误信息，请调用 GetLastError。</returns>
    public static int SetLong(this IWin32Window window, int index, int newLong)
        => PInvoke.SetWindowLong(new(window.Handle), (WINDOW_LONG_PTR_INDEX)index, newLong);

    /// <summary>
    /// 检查指定窗口是否为另一指定窗口的父窗口。
    /// </summary>
    /// <param name="window">待确定的子窗口。</param>
    /// <param name="parent">待确定的父窗口。</param>
    /// <returns>指示指定窗口是否为另一指定窗口的父窗口。</returns>
    public static bool IsParent(this IWin32Window window, IWin32Window parent)
        => PInvoke.GetParent(new(window.Handle)) == parent.Handle;

    /// <summary>
    /// 更改指定子窗口的父窗口。
    /// </summary>
    /// <param name="window">子窗口。</param>
    /// <param name="parent">新父窗口。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool SetParent(this IWin32Window window, IWin32Window parent)
        => !PInvoke.SetParent(new(window.Handle), new(parent.Handle)).IsNull;

    /// <summary>
    /// 检索指定窗口的边界矩形的尺寸。 尺寸以相对于屏幕左上角的屏幕坐标提供。
    /// </summary>
    /// <param name="window">要检索边界矩形尺寸的窗口。</param>
    /// <returns>一个 <see cref="Rectangle"/> 结构，该结构接收窗口左上角和右下角的屏幕坐标。</returns>
    public static Rectangle GetRectangle(this IWin32Window window)
    {
        PInvoke.GetWindowRect(new(window.Handle), out RECT lpRect);
        return lpRect;
    }

    /// <summary>
    /// 检索窗口工作区的大小。
    /// </summary>
    /// <param name="window">要检索其客户端区域大小的窗口。</param>
    /// <returns>接收客户端区域大小的 <see cref="Size"/> 结构。</returns>
    public static Size GetClientSize(this IWin32Window window)
    {
        PInvoke.GetClientRect(new(window.Handle), out RECT lpRect);
        return lpRect.Size;
    }

    /// <summary>
    /// 更改子窗口、弹出窗口或顶级窗口的位置和大小。
    /// </summary>
    /// <param name="window">要更改位置和大小的窗口。</param>
    /// <param name="rectangle">窗口的新位置和新大小。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool SetRectangle(this IWin32Window window, Rectangle rectangle)
        => PInvoke.SetWindowPos(new(window.Handle), default, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, SET_WINDOW_POS_FLAGS.SWP_NOZORDER | SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE);

    /// <summary>
    /// 更改窗口的 Z 顺序。
    /// </summary>
    /// <param name="window">要更改 Z 顺序的窗口。</param>
    /// <param name="windowInsertAfter">用于在 Z 顺序中定位的窗口，将在更改顺序的窗口之前。</param>
    /// <param name="show">是否显示该窗口。</param>
    /// <param name="activate">是否激活该窗口。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool SetZOrder(this IWin32Window window, IWin32Window windowInsertAfter, bool show = true, bool activate = true)
        => PInvoke.SetWindowPos(new(window.Handle), new(windowInsertAfter.Handle), 0, 0, 0, 0, SET_WINDOW_POS_FLAGS.SWP_NOMOVE | SET_WINDOW_POS_FLAGS.SWP_NOSIZE | (show ? SET_WINDOW_POS_FLAGS.SWP_SHOWWINDOW : default) | (activate ? default : SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE));

    /// <summary>
    /// 更改指定窗口的标题。
    /// </summary>
    /// <param name="window">要更改其标题的窗口。</param>
    /// <param name="title">新的标题。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool SetTitle(this IWin32Window window, string title)
        => PInvoke.SetWindowText(new(window.Handle), title);

    /// <summary>
    /// 显示窗口，而无需等待操作完成。
    /// </summary>
    /// <param name="window">要显示的窗口。</param>
    /// <param name="activate">是否激活该窗口。</param>
    /// <returns>指示操作是否已成功启动。</returns>
    public static bool ShowAsync(this IWin32Window window, bool activate = true)
        => PInvoke.ShowWindowAsync(new(window.Handle), activate ? SHOW_WINDOW_CMD.SW_SHOW : SHOW_WINDOW_CMD.SW_SHOWNOACTIVATE);

    /// <summary>
    /// 显示窗口。
    /// </summary>
    /// <param name="window">要显示的窗口。</param>
    /// <param name="activate">是否激活该窗口。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool Show(this IWin32Window window, bool activate = true)
        => PInvoke.ShowWindow(new(window.Handle), activate ? SHOW_WINDOW_CMD.SW_SHOW : SHOW_WINDOW_CMD.SW_SHOWNOACTIVATE);

    /// <summary>
    /// 应用窗口的新样式集。
    /// </summary>
    /// <param name="window">要应用其新样式集的窗口。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool UpdateLong(this IWin32Window window)
        => PInvoke.SetWindowPos(new(window.Handle), default, 0, 0, 0, 0, SET_WINDOW_POS_FLAGS.SWP_FRAMECHANGED | SET_WINDOW_POS_FLAGS.SWP_NOACTIVATE | SET_WINDOW_POS_FLAGS.SWP_NOMOVE | SET_WINDOW_POS_FLAGS.SWP_NOSIZE | SET_WINDOW_POS_FLAGS.SWP_NOZORDER);

    /// <summary>
    /// 隐藏窗口，而无需等待操作完成。
    /// </summary>
    /// <param name="window">要隐藏的窗口。</param>
    /// <returns>指示操作是否已成功启动。</returns>
    public static bool HideAsync(this IWin32Window window)
        => PInvoke.ShowWindowAsync(new(window.Handle), SHOW_WINDOW_CMD.SW_HIDE);

    /// <summary>
    /// 隐藏窗口。
    /// </summary>
    /// <param name="window">要隐藏的窗口。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool Hide(this IWin32Window window)
        => PInvoke.ShowWindow(new(window.Handle), SHOW_WINDOW_CMD.SW_HIDE);
}
