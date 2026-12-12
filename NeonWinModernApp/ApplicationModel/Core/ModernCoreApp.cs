using NeonWindows.ApplicationModel.Activation;
using NeonWindows.ApplicationModel.Modern.Core;
using NeonWindows.UI.Modern.Desktop;
using NeonWindows.UI.Scaling;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.ApplicationModel.Core;

namespace NeonWindows.ApplicationModel.Core;

public static class ModernCoreApp
{
    private static IFrameworkViewSource? mainViewSource;

    public static CoreApplicationView CreateNewView()
    {
        if (CurrentWinAppModel.IsRunningAsUwp) return CoreApplication.CreateNewView();
        if (mainViewSource is null) throw new InvalidOperationException();
        Task<CoreAppViewWindow> task = CoreAppViewWindow.CreateOnNewThread(mainViewSource);
        task.Wait();
        return task.Result.CoreApplicationView;
    }

    public static CoreApplicationView CreateNewView(IFrameworkViewSource viewSource)
    {
        if (CurrentWinAppModel.IsRunningAsUwp) return CoreApplication.CreateNewView(viewSource);
        if (mainViewSource is null) throw new InvalidOperationException();
        Task<CoreAppViewWindow> task = CoreAppViewWindow.CreateOnNewThread(viewSource);
        task.Wait();
        return task.Result.CoreApplicationView;
    }

    public static void Run(IFrameworkViewSource viewSource)
    {
        if (CurrentWinAppModel.IsRunningAsUwp) RunUwp(viewSource);
        else RunWin32(viewSource);
    }

    private static void RunUwp(IFrameworkViewSource viewSource)
    {
        RegisterEventsUwp();
        CoreApplication.Run(viewSource);
    }

    internal static void RunWin32(IFrameworkViewSource viewSource, Action? action = null)
    {
        RegisterEventsWin32();
        RunWin32Core(viewSource, action);
    }

    private static void RunWin32Core(IFrameworkViewSource viewSource, Action? action)
    {
        if (viewSource is null) return;
        ModernDpiAwareness.SetProcessPerMonitorDpiAware(out _);
        mainViewSource = viewSource;
        IActivatedEventArgs args;
        try
        {
            args = AppInstance.GetActivatedEventArgs() ?? new Win32LaunchActivatedEventArgs();
        }
        catch (COMException)
        {
            args = new Win32LaunchActivatedEventArgs();
        }
        void mainViewProc()
        {
            if (action is not null) action();
            IFrameworkView frameworkView = viewSource.CreateView();
            CoreAppViewWindow window = new(frameworkView);
            CustomActivationEventCallback activationEventCallback = new();
            NonImmersiveViewDirect.ActivateView(window.CoreApplicationView, activationEventCallback, args);
            window.Show();
            frameworkView.Run();
            frameworkView.Uninitialize();
        }
        Thread mainViewThread = STAThreadingModel.CreateSTAThread(mainViewProc);
        mainViewThread.Start();
        mainViewThread.Join();
    }

    public static void Exit()
    {
        if (CurrentWinAppModel.IsRunningAsUwp) CoreApplication.Exit();
        else Application.Exit();
    }

    private static void RegisterEventsUwp()
        => CoreApplication.Exiting += OnExiting;

    private static void RegisterEventsWin32()
        => Application.ApplicationExit += OnExiting;

    private static void OnExiting(object? sender, object e)
        => Exiting?.Invoke(sender, e);

    public static event EventHandler<object> Exiting = null!;
}
