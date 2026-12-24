using System;
using System.Drawing;
using System.Windows.Forms;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Gdi;

namespace NeonWindows.UI.Scaling;

/// <summary>
/// 辅助 Win32 DPI 应用开发。
/// </summary>
public static class ScaleHelpers
{
    /// <summary>
    /// Windows DPI 的基准值
    /// </summary>
    public const byte DpiBase = (byte)PInvoke.USER_DEFAULT_SCREEN_DPI;

    /// <summary>
    /// 返回指定窗口的每英寸点数 (DPI) 值。
    /// </summary>
    /// <param name="window">要获取其相关信息的窗口。</param>
    /// <returns>窗口的 DPI，取决于窗口的 DPI_AWARENESS 。</returns>
    public static uint WindowDpi(IWin32Window window)
    {
        HWND hwnd = new(window.Handle);
        try
        {
#pragma warning disable CA1416
            return PInvoke.GetDpiForWindow(hwnd);
#pragma warning restore
        }
        catch (TypeLoadException)
        {
            HDC dc = PInvoke.GetDC(hwnd);
            try
            {
                return (uint)PInvoke.GetDeviceCaps(dc, GET_DEVICE_CAPS_INDEX.LOGPIXELSX);
            }
            finally
            {
                _ = PInvoke.ReleaseDC(hwnd, dc);
            }
        }
    }

    /// <summary>
    /// 系统 DPI 值。
    /// </summary>
    public static uint SystemDpi
    {
        get
        {
            try
            {
#pragma warning disable CA1416
                return PInvoke.GetDpiForSystem();
#pragma warning restore
            }
            catch (TypeLoadException)
            {
                HDC dc = PInvoke.GetDC(default);
                try
                {
                    return (uint)PInvoke.GetDeviceCaps(dc, GET_DEVICE_CAPS_INDEX.LOGPIXELSX);
                }
                finally
                {
                    _ = PInvoke.ReleaseDC(default, dc);
                }
            }
        }
    }

    /// <summary>
    /// 返回指定窗口的显示缩放系数值。
    /// </summary>
    /// <param name="window">要获取其相关信息的窗口。</param>
    /// <returns>窗口的显示缩放系数，取决于窗口的 DPI_AWARENESS 。</returns>
    public static float ScaleFactorForWindow(IWin32Window window) => (float)WindowDpi(window) / DpiBase;

    /// <summary>
    /// 系统显示缩放系数值。
    /// </summary>
    public static float ScaleFactorForSystem => (float)SystemDpi / DpiBase;

    /// <summary>
    /// 使用缩放系数对 <see cref="Size"/> 进行缩放。
    /// </summary>
    /// <param name="size">要进行缩放的 <see cref="Size"/> 数据。</param>
    /// <param name="scaleFactor">要使用的缩放系数值。</param>
    /// <returns>经过缩放的 <see cref="Size"/> 数据。</returns>
    public static Size Scale(this Size size, float scaleFactor)
        => new((int)(size.Width * scaleFactor), (int)(size.Height * scaleFactor));

    /// <summary>
    /// 使用每英寸点数 (DPI) 对 <see cref="Size"/> 进行缩放。
    /// </summary>
    /// <param name="size">要进行缩放的 <see cref="Size"/> 数据。</param>
    /// <param name="dpi">要使用的每英寸点数 (DPI) 值。</param>
    /// <returns>经过缩放的 <see cref="Size"/> 数据。</returns>
    public static Size Scale(this Size size, uint dpi)
        => Scale(size, (float)dpi / DpiBase);

    /// <summary>
    /// 使用指定窗口的每英寸点数 (DPI) 对 <see cref="Size"/> 进行缩放。
    /// </summary>
    /// <param name="size">要进行缩放的 <see cref="Size"/> 数据。</param>
    /// <param name="window">要获取其相关信息的窗口。</param>
    /// <returns>经过缩放的 <see cref="Size"/> 数据。</returns>
    public static Size Scale(this Size size, IWin32Window window)
        => Scale(size, WindowDpi(window));

    /// <summary>
    /// 使用缩放系数对 <see cref="Point"/> 进行缩放。
    /// </summary>
    /// <param name="point">要进行缩放的 <see cref="Point"/> 数据。</param>
    /// <param name="scaleFactor">要使用的缩放系数值。</param>
    /// <returns>经过缩放的 <see cref="Point"/> 数据。</returns>
    public static Point Scale(this Point point, float scaleFactor)
        => new((int)(point.X * scaleFactor), (int)(point.Y * scaleFactor));

    /// <summary>
    /// 使用每英寸点数 (DPI) 对 <see cref="Point"/> 进行缩放。
    /// </summary>
    /// <param name="point">要进行缩放的 <see cref="Point"/> 数据。</param>
    /// <param name="dpi">要使用的每英寸点数 (DPI) 值。</param>
    /// <returns>经过缩放的 <see cref="Point"/> 数据。</returns>
    public static Point Scale(this Point point, uint dpi)
        => Scale(point, (float)dpi / DpiBase);

    /// <summary>
    /// 使用指定窗口的每英寸点数 (DPI) 对 <see cref="Point"/> 进行缩放。
    /// </summary>
    /// <param name="point">要进行缩放的 <see cref="Point"/> 数据。</param>
    /// <param name="window">要获取其相关信息的窗口。</param>
    /// <returns>经过缩放的 <see cref="Point"/> 数据。</returns>
    public static Point Scale(this Point point, IWin32Window window)
        => Scale(point, WindowDpi(window));

    /// <summary>
    /// 使用缩放系数对 <see cref="Rectangle"/> 进行缩放。
    /// </summary>
    /// <param name="rectangle">要进行缩放的 <see cref="Rectangle"/> 数据。</param>
    /// <param name="scaleFactor">要使用的缩放系数值。</param>
    /// <returns>经过缩放的 <see cref="Rectangle"/> 数据。</returns>
    public static Rectangle Scale(this Rectangle rectangle, float scaleFactor)
        => new(rectangle.Location.Scale(scaleFactor), rectangle.Size.Scale(scaleFactor));

    /// <summary>
    /// 使用每英寸点数 (DPI) 对 <see cref="Rectangle"/> 进行缩放。
    /// </summary>
    /// <param name="rectangle">要进行缩放的 <see cref="Rectangle"/> 数据。</param>
    /// <param name="dpi">要使用的每英寸点数 (DPI) 值。</param>
    /// <returns>经过缩放的 <see cref="Rectangle"/> 数据。</returns>
    public static Rectangle Scale(this Rectangle rectangle, uint dpi)
        => Scale(rectangle, (float)dpi / DpiBase);

    /// <summary>
    /// 使用指定窗口的每英寸点数 (DPI) 对 <see cref="Rectangle"/> 进行缩放。
    /// </summary>
    /// <param name="rectangle">要进行缩放的 <see cref="Rectangle"/> 数据。</param>
    /// <param name="window">要获取其相关信息的窗口。</param>
    /// <returns>经过缩放的 <see cref="Rectangle"/> 数据。</returns>
    public static Rectangle Scale(this Rectangle rectangle, IWin32Window window)
        => Scale(rectangle, WindowDpi(window));
}
