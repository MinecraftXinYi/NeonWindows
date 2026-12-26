using System.Windows.Forms;
using Windows.Win32;

namespace NeonWindows.UI.Messaging;

public static class Win32WindowMsgExtensions
{
    /// <summary>
    /// 在与创建指定窗口的线程关联的消息队列中发布消息，并在不等待线程处理消息的情况下返回。
    /// </summary>
    /// <param name="window">与目标消息队列关联的窗口。</param>
    /// <param name="message">要发布的消息。</param>
    /// <param name="wParam">其他特定于消息的信息。</param>
    /// <param name="lParam">其他特定于消息的信息。</param>
    public static void PostMessage(this IWin32Window window, uint message, nuint wParam, nint lParam)
        => PInvoke.PostMessage(new(window.Handle), message, wParam, lParam);

    /// <summary>
    /// 将指定的消息发送到窗口。 SendMessage 函数调用指定窗口的窗口过程，在窗口过程处理消息之前不会返回。
    /// </summary>
    /// <param name="window">窗口过程的句柄将接收消息。</param>
    /// <param name="message">要发送的消息。</param>
    /// <param name="wParam">其他特定于消息的信息。</param>
    /// <param name="lParam">其他特定于消息的信息。</param>
    public static void SendMessage(this IWin32Window window, uint message, nuint wParam, nint lParam)
        => PInvoke.SendMessage(new(window.Handle), message, wParam, lParam);
}
