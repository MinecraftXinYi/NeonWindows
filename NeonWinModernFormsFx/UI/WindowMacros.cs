namespace NeonWindows.UI;

/// <summary>
/// 窗口宏
/// </summary>
public static class WindowMacros
{
    /// <summary>
    /// 创建一个值，用作消息中的 lParam 参数。 该宏连接指定值。
    /// </summary>
    /// <param name="wLow">新值的低序单词。</param>
    /// <param name="wHigh">新值的高序单词。</param>
    /// <returns>返回值为 LPARAM 值。</returns>
    public static nint MakeLParam(ushort wLow, ushort wHigh)
        => (nint)MakeLong(wLow, wHigh);

    /// <summary>
    /// 通过连接指定的值来创建 LONG 值。
    /// </summary>
    /// <param name="wLow">新值的低序单词。</param>
    /// <param name="wHigh">新值的高序单词。</param>
    /// <returns>新值。</returns>
    public static uint MakeLong(ushort wLow, ushort wHigh)
        => wLow | (uint)wHigh << 16;
}
