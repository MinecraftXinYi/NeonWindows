using NeonWindows.ABI.UI.Windowing;
using NeonWindows.ApplicationModel;
using NeonWindows.UI.Scaling;
using System.Drawing;
using System.Windows.Forms;
using Windows.System;

namespace NeonWindows.UI.Modern.Desktop.Core;

/// <summary>
/// CoreUIHostControl hosts WinRT GUI content inside Windows Forms.
/// </summary>
public abstract class CoreUIHostControl : ContainerControl
{
    /// <summary>
    /// Gets the DispatcherQueue for the control.
    /// </summary>
    public abstract DispatcherQueue DispatcherQueue { get; }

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
            if (!ComponentHelper.IsDesigntime) cp.ExStyle |= (int)WINDOW_EX_STYLE.WS_EX_NOREDIRECTIONBITMAP;
            return cp;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (ComponentHelper.IsDesigntime)
        {
            PaintInDesignMode(e);
            return;
        }
        base.OnPaint(e);
    }

    protected virtual void PaintInDesignMode(PaintEventArgs e) { }

    protected void DefaultPaintInDesignMode(PaintEventArgs e, Brush rectBrush, Brush textBrush, string text)
    {
        // Rectangle
        e.Graphics.FillRectangle(rectBrush, ClientRectangle);
        e.Graphics.DrawRectangle(Pens.Black, ClientRectangle);
        // Text
        StringFormat stringFormat = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        e.Graphics.DrawString(text, SystemFonts.DefaultFont, textBrush, ClientRectangle, stringFormat);
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        // Do not draw the background
        return;
    }
}
