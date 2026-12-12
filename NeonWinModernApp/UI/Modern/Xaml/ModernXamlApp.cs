using NeonWindows.ApplicationModel;
using NeonWindows.ApplicationModel.Core;
using NeonWindows.UI.Modern.Desktop;
using System.Threading;
using Windows.UI.Xaml;

namespace NeonWindows.UI.Modern.Xaml;

public static class ModernXamlApp
{
    public static void Start(ApplicationInitializationCallback callback)
    {
        if (CurrentWinAppModel.IsRunningAsUwp)
        {
            Application.Start(callback);
            return;
        }
        void threadStart()
        {
            callback(null);
            FrameworkView frameworkView = new();
            CoreAppViewWindow window = new(frameworkView);
            Application.Current.InvokeOnLaunchedMethod(null!);
            window.Show();
            frameworkView.Run();
            frameworkView.Uninitialize();
        }
        if (STAThreadingModel.IsCurrentThreadSTAThread) threadStart();
        else
        {
            Thread thread = STAThreadingModel.CreateSTAThread(threadStart);
            thread.Start();
            thread.Join();
        }
    }
}
