using NeonWindows.ABI.ApplicationModel;
using NeonWindows.ABI.System;
using System;

namespace NeonWindows.ApplicationModel;

/// <summary>
/// 检索与 Windows 应用模型相关联的信息。
/// </summary>
public unsafe static class WinAppModel
{
    /// <summary>
    /// 检测指定进程是否为 AppX 应用。
    /// </summary>
    /// <param name="hProcess">目标进程句柄。</param>
    /// <returns>指示目标进程是否为 AppX 应用。</returns>
    public static bool IsAppX(nint hProcess)
    {
        try
        {
            uint length = sbyte.MaxValue + 1;
            char* buffer = stackalloc char[(int)length];
            long error = AppModelApi.GetPackageFamilyName(hProcess, &length, buffer);
            if (error == HandleApi.ERROR_INVALID_HANDLE) return false;
            return error != AppModelApi.APPMODEL_ERROR_NO_PACKAGE;
        }
        catch (TypeLoadException)
        {
            return false;
        }
    }

    /// <summary>
    /// 检测指定进程是否为 UWP 应用。
    /// </summary>
    /// <param name="hProcess">目标进程句柄。</param>
    /// <returns>指示目标进程是否为 UWP 应用。</returns>
    public static bool IsUWP(nint hProcess)
    {
        if (!IsAppX(hProcess)) return false;
        try
        {
            if (!ProcessThreadsApi.OpenProcessToken(hProcess, TOKEN_ACCESS_MASK.TOKEN_READ, out nint hToken)) return false;
            try
            {
                AppModelApi2.AppPolicyGetWindowingModel(hToken, out AppPolicyWindowingModel windowingModel);
                return windowingModel == AppPolicyWindowingModel.Universal;
            }
            finally
            {
                HandleApi.CloseHandle(hToken);
            }
        }
        catch (TypeLoadException)
        {
            try
            {
                return WinUserImrsivProcApi.IsImmersiveProcess(hProcess);
            }
            catch (TypeLoadException)
            {
                return true;
            }
        }
    }
}
