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
    /// 检测指定进程的 Windows 应用模型。
    /// </summary>
    /// <param name="hProcess">目标进程句柄。</param>
    /// <param name="isAppX">指示目标进程是否为 AppX 应用。</param>
    /// <param name="isUWP">指示目标进程是否为 UWP 应用。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool DetectProcessAppModel(nint hProcess, out bool isAppX, out bool isUWP)
    {
        isAppX = false;
        isUWP = false;
        try
        {
            PROCESS_UICONTEXT_INFORMATION uiContextInfo;
            try
            {
                if (WinUserProcessUIContextApi.NtUserGetProcessUIContextInformation(hProcess, &uiContextInfo) == 0) return false;
            }
            catch (TypeLoadException)
            {
                if (!WinUserProcessUIContextApi.GetProcessUIContextInformation(hProcess, &uiContextInfo)) return false;
            }
            isUWP = uiContextInfo.ProcessUIContext == PROCESS_UICONTEXT.PROCESS_UICONTEXT_IMMERSIVE;
        }
        catch (TypeLoadException)
        {
            try
            {
                if (!ProcessThreadsApi.OpenProcessToken(hProcess, TOKEN_ACCESS_MASK.TOKEN_READ, out nint token)) return false;
                try
                {
                    if (AppModelApi2.AppPolicyGetWindowingModel(token, out AppPolicyWindowingModel windowingModel) != 0) return false;
                    isUWP = windowingModel == AppPolicyWindowingModel.Universal;
                }
                finally
                {
                    HandleApi.CloseHandle(token);
                }
            }
            catch (TypeLoadException)
            {
                return false;
            }
        }
        try
        {
            uint length = sbyte.MaxValue + 1;
            char* buffer = stackalloc char[(int)length];
            isAppX = AppModelApi.GetPackageFamilyName(hProcess, &length, buffer) != AppModelApi.APPMODEL_ERROR_NO_PACKAGE;
        }
        catch (TypeLoadException)
        {
            return false;
        }
        if (!isAppX) isUWP = false;
        return true;
    }

    /// <summary>
    /// 检索指定令牌包含的 Windows 应用模型信息 (仅在 OneCoreUAP 平台上可用) 。
    /// </summary>
    /// <param name="hToken">目标令牌句柄。</param>
    /// <param name="isAppX">指示目标应用模型是否为 AppX 。</param>
    /// <param name="isUWP">指示目标应用模型是否为 UWP 。</param>
    /// <returns>指示操作是否成功。</returns>
    public static bool DetectAppModelInfoFromToken(nint hToken, out bool isAppX, out bool isUWP)
    {
        isAppX = false;
        isUWP = false;
        AppPolicyWindowingModel windowingModel;
        try
        {
            if (AppModelApi2.AppPolicyGetWindowingModel(hToken, out windowingModel) != 0) return false;
        }
        catch (TypeLoadException)
        {
            return false;
        }
        uint length = sbyte.MaxValue + 1;
        char* buffer = stackalloc char[(int)length];
        isAppX = AppModelApi.GetPackageFamilyNameFromToken(hToken, &length, buffer) != AppModelApi.APPMODEL_ERROR_NO_PACKAGE;
        if (isAppX) isUWP = windowingModel == AppPolicyWindowingModel.Universal;
        return true;
    }
}
