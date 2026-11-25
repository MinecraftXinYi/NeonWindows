using NeonWindows.ApplicationModel;
using NeonWindows.UI.Modern.Xaml.Desktop;
using NeonWindows.UI.Scaling;
using NWBXamlHostTest;
using System.Threading;
using Windows.UI.Xaml.Hosting;

ModernDpiAwareness.SetProcessPerMonitorDpiAware(out _);
//WinAppCompatHelper.TrySetOSMaxVersionTestedForCurrentProcess(WinAppCompatHelper.RecommendedOSMaxVersionTested_1);
App app = new();
Thread thread = STAThreadingModel.CreateSTAThread(() =>
{
    WindowsXamlManager xamlManager = WindowsXamlManager.InitializeForCurrentThread();
    MinXamlWindow minXamlWindow = new(new MainPage())
    {
        Text = "Min Xaml",
        Size = new(150, 150)
    };
    System.Windows.Forms.Application.Run(minXamlWindow);
});
thread.Start();
thread.Join();
