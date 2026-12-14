using Windows.ApplicationModel.Activation;
using Windows.System;
using Windows.UI.ViewManagement;

namespace NeonWindows.ApplicationModel.Activation;

/// <summary>
/// 用于 Win32 模式，在启动应用时提供事件信息。
/// </summary>
public sealed partial class Win32LaunchActivatedEventArgs : IActivatedEventArgsWithUser, IApplicationViewActivatedEventArgs, ILaunchActivatedEventArgs2, IPrelaunchActivatedEventArgs, IViewSwitcherProvider
{
    public string Arguments { get; set; } = string.Empty;

    public int CurrentlyShownApplicationViewId { get; } = 0;

    public ActivationKind Kind { get; } = ActivationKind.Launch;

    public bool PrelaunchActivated { get; } = false;

    public ApplicationExecutionState PreviousExecutionState { get; } = ApplicationExecutionState.NotRunning;

    public SplashScreen SplashScreen { get; } = null!;

    public TileActivatedInfo TileActivatedInfo { get; } = null!;

    public string TileId { get; } = string.Empty;

    public User User { get; set; } = null!;

    public ActivationViewSwitcher ViewSwitcher { get; } = null!;
}
