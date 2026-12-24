using System.Windows.Forms;
using Windows.Win32;

namespace NeonWindows.UI.Windowing;

public static class DefaultWindowConfig
{
    /// <summary>
    /// 配置 <see cref="CreateParams"/> 使其在创建窗口时使用系统默认的位置和大小。
    /// </summary>
    /// <param name="cp">要配置的 <see cref="CreateParams"/> 。</param>
    public static void SetUseDefaultRectangle(CreateParams cp)
    {
        cp.Width = PInvoke.CW_USEDEFAULT;
        cp.X = PInvoke.CW_USEDEFAULT;
    }
}
