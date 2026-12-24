using NeonWindows.ApplicationModel.Activation;
using NeonWindows.ApplicationModel.Modern.Core;
using NeonWindows.UI.Modern.Core;
using NeonWindows.UI.Modern.Desktop;
using NeonWindows.UI.Scaling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.ApplicationModel.Core;

namespace NeonWindows.ApplicationModel.Core;

/// <summary>
/// Enables apps to handle state changes, manage windows, and integrate with a variety of UI frameworks.
/// </summary>
public static class ModernCoreApp
{
    /// <summary>
    /// Indicates whether the app is a UWP app.
    /// </summary>
    public static bool IsUWP { get; } = CurrentWinAppModel.IsRunningAsUWP;

    private static IFrameworkViewSource? mainViewSource;

    /// <summary>
    /// Creates a new view for the app.
    /// </summary>
    /// <returns>The view.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static CoreApplicationView CreateNewView()
    {
        if (IsUWP) return CoreApplication.CreateNewView();
        if (mainViewSource is null) throw new InvalidOperationException();
        Task<CoreAppViewWindow> task = CoreAppViewWindow.CreateOnNewThread(mainViewSource, string.Empty);
        task.Wait();
        return task.Result.CoreApplicationView;
    }

    /// <summary>
    /// Creates a new view for the app.
    /// </summary>
    /// <param name="viewSource">The view provider for the new view.</param>
    /// <returns>The view.</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static CoreApplicationView CreateNewView(IFrameworkViewSource viewSource)
    {
        if (IsUWP) return CoreApplication.CreateNewView(viewSource);
        if (mainViewSource is null) throw new InvalidOperationException();
        Task<CoreAppViewWindow> task = CoreAppViewWindow.CreateOnNewThread(viewSource, string.Empty);
        task.Wait();
        return task.Result.CoreApplicationView;
    }

    /// <summary>
    /// Runs an external view provider factory to obtain a view provider.
    /// </summary>
    /// <param name="viewSource">An implementation of a view provider factory.</param>
    public static void Run(IFrameworkViewSource viewSource)
    {
        if (IsUWP) RunUwp(viewSource);
        else RunWin32(viewSource);
    }

    private static void RunUwp(IFrameworkViewSource viewSource)
    {
        RegisterEventsUwp();
        CoreApplication.Run(viewSource);
    }

    /// <summary>
    /// Runs an external view provider factory to obtain a view provider in Win32 mode.
    /// </summary>
    /// <param name="viewSource">An implementation of a view provider factory.</param>
    /// <param name="mainAction">The callback that runs when the main view thread starts.</param>
    internal static void RunWin32(IFrameworkViewSource viewSource, Action? mainAction = null)
    {
        RegisterEventsWin32();
        RunWin32Core(viewSource, mainAction);
    }

    private static void RunWin32Core(IFrameworkViewSource viewSource, Action? mainAction)
    {
        if (viewSource is null) return;
        ModernDpiAwareness.SetProcessPerMonitorDpiAware(out _);
        mainViewSource = viewSource;
        IActivatedEventArgs args;
        List<string> cmdArgs = Environment.GetCommandLineArgs().ToList();
        cmdArgs.Remove(Application.ExecutablePath);
        try
        {
            args = AppInstance.GetActivatedEventArgs();
            if (args is null)
            {
                try
                {
                    cmdArgs.Remove(cmdArgs.First((arg) => arg.StartsWith("-ServerName")));
                }
                catch (InvalidOperationException) { }
                args = new Win32LaunchActivatedEventArgs() { Arguments = string.Join(" ", cmdArgs) };
            }
        }
        catch (COMException)
        {
            args = new Win32LaunchActivatedEventArgs() { Arguments = string.Join(" ", cmdArgs) };
        }
        void mainViewProc()
        {
            CoreDispatcherFactory.GetOrCreateDispatcherForCurrentThread();
            if (mainAction is not null) mainAction();
            IFrameworkView frameworkView = viewSource.CreateView();
            CoreAppViewWindow window = new(frameworkView);
            CustomActivationEventCallback activationEventCallback = new();
            frameworkView.Load(string.Empty);
            NonImmersiveViewDirect.ActivateView(window.CoreApplicationView, activationEventCallback, args);
            window.Show();
            frameworkView.Run();
            frameworkView.Uninitialize();
        }
        Thread mainViewThread = STAThreadingModel.CreateSTAThread(mainViewProc);
        mainViewThread.Start();
        mainViewThread.Join();
    }

    /// <summary>
    /// Shuts down the app.
    /// </summary>
    public static void Exit()
    {
        if (IsUWP) CoreApplication.Exit();
        else Application.Exit();
    }

    private static void RegisterEventsUwp()
        => CoreApplication.Exiting += OnExiting;

    private static void RegisterEventsWin32()
        => Application.ApplicationExit += OnExiting;

    private static void OnExiting(object? sender, object e)
        => Exiting?.Invoke(sender, e);

    /// <summary>
    /// Occurs when the app is shutting down.
    /// </summary>
    public static event EventHandler<object> Exiting = null!;
}
