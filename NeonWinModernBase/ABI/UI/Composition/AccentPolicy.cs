using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Composition;

[StructLayout(LayoutKind.Sequential)]
public struct AccentPolicy
{
    public AccentState AccentState;

    public uint AccentFlags, GradientColor;

    public int AnimationId;
}
