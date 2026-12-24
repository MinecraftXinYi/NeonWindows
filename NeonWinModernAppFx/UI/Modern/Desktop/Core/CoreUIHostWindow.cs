using NeonWindows.ABI.UI.Windowing;
using NeonWindows.UI.Composition;
using NeonWindows.UI.Scaling;
using NeonWindows.UI.Windowing;
using System;
using System.Drawing;
using System.Windows.Forms;
using Windows.System;
using Windows.UI.Core;

namespace NeonWindows.UI.Modern.Desktop.Core;

/// <summary>
/// CoreUIHostWindow hosts WinRT GUI content inside Win32 windows.
/// </summary>
public abstract class CoreUIHostWindow : Form
{
    /// <summary>
    /// Gets the event dispatcher for the window.
    /// </summary>
    public abstract CoreDispatcher Dispatcher { get; }

    /// <summary>
    /// Gets the DispatcherQueue for the window.
    /// </summary>
    public abstract DispatcherQueue DispatcherQueue { get; }

    public CoreUIHostWindow() => Text = DesktopWindowInitialization.ModernWindowDefaultTitle;

    protected override void CreateHandle()
    {
        WinFormsDpiAwareness.AdjustControlDpiAwarenessForCurrentThread(this);
        base.CreateHandle();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            DefaultWindowConfig.SetUseDefaultRectangle(cp);
            cp.ExStyle |= (int)WINDOW_EX_STYLE.WS_EX_NOREDIRECTIONBITMAP;
            return cp;
        }
    }

    protected override Size DefaultMinimumSize
        => DesktopWindowInitialization.ModernWindowDefaultMinimumSizeBase.Scale(ScaleHelpers.SystemDpi);

    protected override void OnHandleCreated(EventArgs e)
    {
        SetHostWindowCompositionAttributes();
        base.OnHandleCreated(e);
    }

    /// <summary>
    /// Sets up composition attributes for the host window.
    /// </summary>
    protected virtual void SetHostWindowCompositionAttributes()
        => BackdropComposition.EnableHostBackdropBrush(Handle);

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // Do not draw the background.
        return;
    }
}
