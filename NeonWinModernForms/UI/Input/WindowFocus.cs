using NeonWindows.UI.Windowing;
using System.Windows.Forms;
using Windows.Win32;

namespace NeonWindows.UI.Input;

public static class WindowFocus
{
    /// <summary>
    /// 如果窗口附加到调用线程的消息队列，则检索具有键盘焦点的窗口。
    /// </summary>
    /// <returns>具有键盘焦点的窗口。</returns>
    public static Win32Window GetFocus()
        => new(PInvoke.GetFocus());

    /// <summary>
    /// 将键盘焦点设置为指定的窗口。 窗口必须附加到调用线程的消息队列。
    /// </summary>
    /// <param name="window">将接收键盘输入的窗口。</param>
    /// <returns>如果函数成功，则返回值是以前具有键盘焦点的窗口。</returns>
    public static Win32Window SetFocus(this IWin32Window window)
        => new(PInvoke.SetFocus(new(window.Handle)));
}
