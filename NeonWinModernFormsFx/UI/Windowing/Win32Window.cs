using System;
using System.Windows.Forms;
using Windows.Win32.Foundation;

namespace NeonWindows.UI.Windowing;

/// <summary>
/// 提供对 Win32 窗口句柄的低级封装。
/// </summary>
public readonly struct Win32Window : IWin32Window, IEquatable<Win32Window>
{
    internal readonly HWND _handle;

    internal Win32Window(HWND hWnd) => _handle = hWnd;

    /// <summary>
    /// 用句柄值初始化一个 <see cref="Win32Window"/> 实例。
    /// </summary>
    /// <param name="hWnd">窗口句柄值。</param>
    public Win32Window(nint hWnd) => _handle = new(hWnd);

    public Win32Window() => _handle = new();

    public static readonly Win32Window Null = default;

    public readonly bool IsNull => _handle.IsNull;

    public readonly nint Handle => _handle;

    public static implicit operator nint(Win32Window value) => value._handle;

    public static explicit operator Win32Window(nint value) => new(value);

    public static bool operator ==(Win32Window left, Win32Window right) => left._handle == right._handle;

    public static bool operator !=(Win32Window left, Win32Window right) => !(left == right);

    public readonly bool Equals(Win32Window other) => _handle == other._handle;

    public readonly override bool Equals(object? obj) => obj is Win32Window other && Equals(other);

    public readonly override int GetHashCode() => _handle.GetHashCode();

    public readonly override string ToString() => _handle.ToString();
}
