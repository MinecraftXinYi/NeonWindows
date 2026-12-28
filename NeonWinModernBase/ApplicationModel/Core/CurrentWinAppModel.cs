using NeonWindows.ABI.ApplicationModel;
using NeonWindows.ABI.System;
using System;

namespace NeonWindows.ApplicationModel.Core;

/// <summary>
/// 检索与当前运行的 Windows 应用模型相关联的信息。
/// </summary>
public unsafe static class CurrentWinAppModel
{
    /// <summary>
    /// 指示当前应用是否正以 AppX 形式运行。
    /// </summary>
    public static bool IsRunningAsAppX
    {
        get
        {
            try
            {
                uint length = sbyte.MaxValue + 1;
                char* buffer = stackalloc char[(int)length];
                return AppModelApi.GetCurrentPackageFamilyName(&length, buffer) != AppModelApi.APPMODEL_ERROR_NO_PACKAGE;
            }
            catch (TypeLoadException)
            {
                return false;
            }
        }
    }

    /// <summary>
    /// 指示当前应用是否作为 UWP App 运行。
    /// </summary>
    public static bool IsRunningAsUWP
    {
        get
        {
            if (!IsRunningAsAppX) return false;
            try
            {
                PROCESS_UICONTEXT_INFORMATION uiContextInfo;
                try
                {
                    WinUserProcessUIContextApi.NtUserGetProcessUIContextInformation(ProcessThreadsApi.GetCurrentProcess(), &uiContextInfo);
                }
                catch (TypeLoadException)
                {
                    WinUserProcessUIContextApi.GetProcessUIContextInformation(ProcessThreadsApi.GetCurrentProcess(), &uiContextInfo);
                }
                return uiContextInfo.ProcessUIContext == PROCESS_UICONTEXT.PROCESS_UICONTEXT_IMMERSIVE;
            }
            catch (TypeLoadException)
            {
                try
                {
                    AppModelApi2.AppPolicyGetWindowingModel(ProcessThreadsApi.GetCurrentProcessToken(), out AppPolicyWindowingModel windowingModel);
                    return windowingModel == AppPolicyWindowingModel.Universal;
                }
                catch (TypeLoadException)
                {
                    return true;
                }
            }
        }
    }
}
