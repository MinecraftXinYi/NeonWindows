using Windows.ApplicationModel.Activation;
using Windows.System;
using Windows.UI.ViewManagement;

namespace NeonWindows.ApplicationModel.Activation;

public partial class Win32LaunchActivatedEventArgs : IActivatedEventArgsWithUser, IApplicationViewActivatedEventArgs, ILaunchActivatedEventArgs2, IPrelaunchActivatedEventArgs, IViewSwitcherProvider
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
