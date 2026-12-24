using System.Runtime.InteropServices;

namespace NeonWindows.ABI;

internal unsafe static class RtlProcEnvApi
{
    [DllImport(MsDllName.NTDLL)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static extern void* RtlGetCurrentPeb();
}
