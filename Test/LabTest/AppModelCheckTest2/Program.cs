using AppModelCheckTest2;
using NeonWindows.ABI.ApplicationModel;
using NeonWindows.ApplicationModel.Core;
using NeonWindows.System;

WinConsole.AttachToConsole();
Console.WriteLine($"IsAppX: {CurrentWinAppModel.IsRunningAsAppX}");
Console.WriteLine($"IsUWP: {CurrentWinAppModel.IsRunningAsUWP}");
unsafe
{
    PROCESS_UICONTEXT_INFORMATION uiContext;
    WinUserProcessUIContextApi.NtUserGetProcessUIContextInformation(-1, &uiContext);
    Console.WriteLine($"UIContext: {uiContext.ProcessUIContext}");
}
Console.ReadKey();
XamlGeneratedProgram.XamlGeneratedMain();
