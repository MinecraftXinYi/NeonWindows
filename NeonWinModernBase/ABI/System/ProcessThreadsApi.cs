using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.System;

internal static class ProcessThreadsApi
{
    /// <summary>
    /// 检索当前进程的伪句柄。
    /// </summary>
    /// <returns>返回值是当前进程的伪句柄。</returns>
    internal static nint GetCurrentProcess()
    {
        try
        {
            [DllImport(Win32DllName.KernelBase, ExactSpelling = true)]
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            static extern nint GetCurrentProcess();
            return GetCurrentProcess();
        }
        catch (TypeLoadException)
        {
            return -1;
        }
    }
}
