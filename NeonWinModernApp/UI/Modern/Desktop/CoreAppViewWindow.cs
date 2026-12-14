using NeonWindows.ApplicationModel;
using NeonWindows.ApplicationModel.Modern.Core;
using NeonWindows.UI.Modern.Core;
using NeonWindows.UI.Modern.Desktop.Core;
using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.Core;
using Windows.UI.Core;

namespace NeonWindows.UI.Modern.Desktop;

public class CoreAppViewWindow : CoreUIHostWindow2
{
    public override CoreWindow CoreWindow { get; }

    public override CoreApplicationView CoreApplicationView { get; }

    /// <summary>
    /// Gets the <see cref="CoreAppViewWindow"/> instance for the currently active thread.
    /// </summary>
    /// <returns>The <see cref="CoreAppViewWindow"/> for the currently active thread, or null if no such <see cref="CoreAppViewWindow"/> exists.</returns>
    public new static CoreAppViewWindow? GetForCurrentThread() => CurrentWindowInstance as CoreAppViewWindow;

    public static Task<CoreAppViewWindow> CreateOnNewThread(IFrameworkViewSource frameworkViewSource, string? entryPoint = null)
    {
        TaskCompletionSource<CoreAppViewWindow> taskCompletionSource = new();
        Thread wndThread = STAThreadingModel.CreateSTAThread(() =>
        {
            IFrameworkView frameworkView = frameworkViewSource.CreateView();
            CoreAppViewWindow window = new(frameworkView);
            if (entryPoint is not null) frameworkView.Load(entryPoint);
            taskCompletionSource.SetResult(window);
            frameworkView.Run();
            frameworkView.Uninitialize();
        });
        wndThread.Start();
        return taskCompletionSource.Task;
    }

    public static Task<CoreAppViewWindow> CreateOnNewThread()
    {
        TaskCompletionSource<CoreAppViewWindow> taskCompletionSource = new();
        Thread wndThread = STAThreadingModel.CreateSTAThread(() =>
        {
            CoreAppViewWindow window = new();
            taskCompletionSource.SetResult(window);
            window.Dispatcher.ProcessEvents(CoreProcessEventsOption.ProcessUntilQuit);
        });
        wndThread.Start();
        return taskCompletionSource.Task;
    }

    public CoreAppViewWindow(IFrameworkView frameworkView) : this()
        => SetFrameworkView(frameworkView);

    public void SetFrameworkView(IFrameworkView frameworkView)
    {
        frameworkView.Initialize(CoreApplicationView);
        frameworkView.SetWindow(CoreWindow);
    }

    public CoreAppViewWindow()
    {
        CoreWindow = CoreWindowFactory.CreateImmersiveHostedCoreWindow(string.Empty, new(), Handle);
        InitializeInputFramework();
        InitializeWin32CoreWindow();
        SetCoreWindowParent(true);
        AsyncCoreWindowSize();
        CoreApplicationView = CoreApplication2.CreateNonImmersiveView();
        AsyncCoreWindowTitle();
        SetAsCurrentWindowInstance();
    }

    protected override void OnActivated(EventArgs e)
    {
        SetCoreWindowVisible();
        base.OnActivated(e);
    }

    protected override void OnResizeBegin(EventArgs e)
    {
        SetCoreWindowParent();
        base.OnResizeBegin(e);
    }
}
