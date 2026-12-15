using NeonWindows.ABI;
using NeonWindows.ABI.ApplicationModel;
using System;

namespace NeonWindows.ApplicationModel;

/// <summary>
/// 提供应用程序兼容性设置相关功能。
/// </summary>
public unsafe static class WinAppCompatHelper
{
    /// <summary>
    /// 修改当前进程的 OSMaxVersionTested 属性以兼容一些系统功能 (比如: UWP XAML Islands) 。
    /// </summary>
    /// <param name="version">要设置的版本信息。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool SetOSMaxVersionTestedForCurrentProcess(Version version)
    {
        ulong major = (ulong)version.Major, minor = (ulong)version.Minor, build = (ulong)version.Build, revision = (ulong)version.Revision;
        return SetOSMaxVersionTestedForCurrentProcess((major << 48) | (minor << 24) | (build << 16) | revision);
    }

    /// <summary>
    /// 修改当前进程的 OSMaxVersionTested 属性以兼容一些系统功能 (比如: UWP XAML Islands) 。
    /// </summary>
    /// <param name="newValue">要写入的新数据。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool SetOSMaxVersionTestedForCurrentProcess(ulong newValue)
    {
        try
        {
            APPCOMPAT_EXE_DATA* data = AppCompatDataInterop.GetAppCompatExeDataAddressFromPEB(RtlProcEnvApi.RtlGetCurrentPeb());
            data->SwitchContext.Data.OsMaxVersionTested = newValue;
            return true;
        }
        catch (AccessViolationException)
        {
            return false;
        }
    }
}
