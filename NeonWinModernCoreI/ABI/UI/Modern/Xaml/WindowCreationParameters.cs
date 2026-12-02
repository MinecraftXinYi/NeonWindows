using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Xaml;

[StructLayout(LayoutKind.Sequential)]
public struct WindowCreationParameters
{
    public uint Left, Top, Width, Height;

    public byte TransparentBackground, IsCoreNavigationClient;
}
