using NeonWindows.ApplicationModel.Core;
using NeonWindows.UI.Modern.Xaml.Desktop;
using NeonWindows.UI.Modern.Xaml.Hosting;
using System;
using Windows.UI.Xaml;

namespace NeonWindows.UI.Modern.Xaml;

/// <summary>
/// Encapsulates the app and its available services.
/// </summary>
public static class ModernXamlApp
{
    /// <summary>
    /// Indicates whether there is an OnLaunched activation re-entrance.
    /// </summary>
    public static bool IsLaunchedActivationReEntrance => WindowsXamlHostBase.HasInstanceInitialization || XamlFrameworkManager.IsXamlManagerOnInitialization;

    /// <summary>
    /// Provides the entry point and requests initialization of the application. Use the callback to instantiate the <see cref="Application"/> class.
    /// </summary>
    /// <param name="callback">The callback that should be invoked during the initialization sequence.</param>
    public static void Start(ApplicationInitializationCallback callback)
    {
        if (CurrentWinAppModel.IsRunningAsUWP)
        {
            Application.Start(callback);
            return;
        }
        StartWin32(callback);
    }

    internal static void StartWin32(ApplicationInitializationCallback callback)
    {
        if (callback is null) throw new ArgumentNullException(nameof(callback));
        void callback2() => callback(null);
        ModernCoreApp.RunWin32(new FrameworkViewSource(), callback2);
    }
}
