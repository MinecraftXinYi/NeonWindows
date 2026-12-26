using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Immersive;

public static class UXThemeAppModeApi
{
    [DllImport(Win32DllName.UXTheme, EntryPoint = "#135", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern PreferredAppMode SetPreferredAppMode(PreferredAppMode preferredAppMode);

    [DllImport(Win32DllName.UXTheme, EntryPoint = "#136", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern void FlushMenuThemes();
}
