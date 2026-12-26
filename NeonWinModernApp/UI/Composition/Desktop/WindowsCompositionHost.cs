using NeonWindows.ApplicationModel;
using NeonWindows.System;
using NeonWindows.UI.Modern.Desktop.Core;
using System.Drawing;
using System.Windows.Forms;
using Windows.System;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;

namespace NeonWindows.UI.Composition.Desktop;

/// <summary>
/// WindowsCompositionHost hosts WinRT composition content inside Windows Forms.
/// </summary>
public class WindowsCompositionHost : CoreUIHostControl
{
    public override DispatcherQueue DispatcherQueue { get; } = null!;

    public Compositor Compositor { get; } = null!;

    public Visual VisualRoot
    {
        get => compositionTarget.Root;
        set => compositionTarget.Root = value;
    }

    protected readonly DesktopWindowTarget compositionTarget = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="WindowsCompositionHost"/> class.
    /// </summary>
    public WindowsCompositionHost()
    {
        if (ComponentHelper.IsDesigntime) return;
        DispatcherQueue = DispatcherQueue.GetForCurrentThread() ?? DispatcherQueueFactory.CreateDispatcherQueueForCurrentThread(out _);
        Compositor = new();
        compositionTarget = Compositor.CreateDesktopWindowTarget(Handle, true);
    }

    protected override void PaintInDesignMode(PaintEventArgs e)
        // Show 'WinRT Composition Content' with a LightSkyBlue Rectangle placeholder when running in Design mode
        => DefaultPaintInDesignMode(e, Brushes.LightSkyBlue, Brushes.White, "WinRT Composition Content");
}
