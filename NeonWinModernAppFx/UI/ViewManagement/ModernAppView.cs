using Windows.Foundation;
using Windows.UI.ViewManagement;

namespace NeonWindows.UI.ViewManagement;

public abstract class ModernAppView
{
    public abstract bool AdjacentToLeftDisplayEdge { get; }

    public abstract bool AdjacentToRightDisplayEdge { get; }

    public abstract ApplicationViewBoundsMode DesiredBoundsMode { get; }

    public abstract bool IsFullScreenMode { get; }

    public abstract bool IsScreenCaptureEnabled { get; set; }

    public abstract ApplicationViewOrientation Orientation { get; }

    public abstract ApplicationViewMode ViewMode { get; }

    public abstract void ExitFullScreenMode();

    public abstract bool IsViewModeSupported(ApplicationViewMode viewMode);

    public abstract bool SetDesiredBoundsMode(ApplicationViewBoundsMode boundsMode);

    public abstract void SetPreferredMinSize(Size minSize);

    public abstract bool TryEnterFullScreenMode();

    public abstract IAsyncOperation<bool> TryEnterViewModeAsync(ApplicationViewMode viewMode, ViewModePreferences viewModePreferences);

    public abstract IAsyncOperation<bool> TryEnterViewModeAsync(ApplicationViewMode viewMode);

    public abstract bool TryResizeView(Size value);
}
