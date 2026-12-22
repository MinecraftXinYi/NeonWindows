using AppModelCheckTest1;
using NeonWindows.ABI.ApplicationModel;
using NeonWindows.ApplicationModel.Core;
using NeonWindows.System;
using System;
using System.Threading;
using Windows.System;
using Windows.UI.Xaml;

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
Application.Start((p) =>
{
    SynchronizationContext context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
    SynchronizationContext.SetSynchronizationContext(context);
    new App();
});
