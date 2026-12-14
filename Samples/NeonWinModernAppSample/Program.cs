using NeonWindows.ApplicationModel;
using NeonWindows.ApplicationModel.Core;
using NeonWindows.UI.Modern.Xaml;
using NeonWinModernAppSample;
using System;
using System.Diagnostics;
using System.Threading;
using Windows.System;
using Windows.UI.Xaml;

Debug.WriteLine($"MTID: {Environment.CurrentManagedThreadId}");
if (!CurrentWinAppModel.IsRunningAsAppX) WinAppCompatHelper.TrySetOSMaxVersionTestedForCurrentProcess(WinAppCompatHelper.RecommendedOSMaxVersionTested_1);
//FrameworkViewSource frameworkViewSource = new();
//new App(CurrentWinAppModel.IsRunningAsUwp);
//ModernCoreApp.Run(frameworkViewSource);

ModernXamlApp.Start((p) =>
{
    SynchronizationContext context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
    SynchronizationContext.SetSynchronizationContext(context);
    new App(CurrentWinAppModel.IsRunningAsUwp);
});
