using NeonWindows.ABI.UI.Messaging;
using NeonWindows.UI.Messaging;
using NeonWindows.UI.Modern.Core;
using NeonWindows.UI.Scaling;
using NeonWindows.UI.Windowing;
using System;
using System.Windows.Forms;
using Windows.ApplicationModel.Core;
using Windows.System;
using Windows.UI.Core;

namespace NeonWindows.UI.Modern.Desktop.Core;

/// <summary>
/// CoreUIHostWindow2 hosts WinRT CoreWindow content inside Win32 windows.
/// </summary>
public abstract class CoreUIHostWindow2 : CoreUIHostWindow
{
    /// <summary>
    /// The CoreWindow instance associated with this host window
    /// </summary>
    public abstract CoreWindow CoreWindow { get; }

    /// <summary>
    /// The CoreApplicationView instance associated with this host window
    /// </summary>
    public abstract CoreApplicationView CoreApplicationView { get; }

    public override CoreDispatcher Dispatcher => CoreWindow.Dispatcher;

    public override DispatcherQueue DispatcherQueue => CoreWindow.DispatcherQueue;

    /// <summary>
    /// Gets the <see cref="CoreUIHostWindow2"/> instance for the currently active thread.
    /// </summary>
    /// <returns>The <see cref="CoreUIHostWindow2"/> for the currently active thread, or null if no such <see cref="CoreUIHostWindow2"/> exists.</returns>
    public static CoreUIHostWindow2? GetForCurrentThread() => CurrentWindowInstance;

    /// <summary>
    /// The <see cref="CoreUIHostWindow2"/> instance for the currently active thread
    /// </summary>
    protected internal static CoreUIHostWindow2? CurrentWindowInstance => _current;

    /// <summary>
    /// Sets up the <see cref="CoreUIHostWindow2"/> instance for the currently active thread.
    /// </summary>
    protected void SetAsCurrentWindowInstance() => _current = this;

    [ThreadStatic]
    private static CoreUIHostWindow2? _current;

    public CoreUIHostWindow2()
    {
        if (_current is not null) throw new NotSupportedException();
    }

    protected override void CreateHandle()
    {
        ModernDpiAwareness.SetThreadPerMonitorDpiAware(out _);
        base.CreateHandle();
    }

    protected override void OnActivated(EventArgs e)
    {
        SetCoreWindowActivation();
        AsyncCoreWindowVisibleProperty();
        base.OnActivated(e);
    }

    protected override void OnDeactivate(EventArgs e)
    {
        SetCoreWindowActivation(false);
        AsyncCoreWindowVisibleProperty();
        base.OnDeactivate(e);
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        AsyncCoreWindowSize();
        base.OnClientSizeChanged(e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        AsyncCoreWindowTitle();
        base.OnTextChanged(e);
    }

    /// <summary>
    /// Initializes the user input framework for the CoreWindow.
    /// </summary>
    protected virtual void InitializeInputFramework()
    {
        if (CoreWindow is not null) CoreUITextInputPatch.FixTextInputBehavioursForCoreWindow(CoreWindow);
    }

    /// <summary>
    /// Sets up the Win32 window object associated with this CoreWindow instance.
    /// </summary>
    /// <returns>If the function succeeds, the return value is <see cref="true"/>.</returns>
    protected bool InitializeWin32CoreWindow()
    {
        if (CoreWindow is null) return false;
        Win32CoreWindow = new Win32Window(CoreWindow.GetWindowHandle());
        return true;
    }

    /// <summary>
    /// Win32 window associated with this CoreWindow instance
    /// </summary>
    protected IWin32Window? Win32CoreWindow { get; private set; }

    /// <summary>
    /// Attaches CoreWindow to the host window.
    /// </summary>
    /// <param name="initialize">To determine if this window is initializing.</param>
    protected void SetCoreWindowParent(bool initialize = false)
    {
        if (Win32CoreWindow is null) return;
        if (initialize) Win32CoreWindow.SetAsClientOnlyChildWindow();
        if (!Win32CoreWindow.IsParent(this)) Win32CoreWindow.SetParent(this);
    }

    /// <summary>
    /// Sets CoreWindow size using dimensions of the host window.
    /// </summary>
    protected virtual void AsyncCoreWindowSize()
        => Win32CoreWindow?.SetRectangle(new(default, ClientSize));

    /// <summary>
    /// Activates or deactivates the CoreWindow.
    /// </summary>
    /// <param name="activate">Activates or deactivates</param>
    protected void SetCoreWindowActivation(bool activate = true)
        => Win32CoreWindow?.SendMessage(Messages.WM_ACTIVATE, activate ? Messages.WA_CLICKACTIVE : Messages.WA_INACTIVE, default);

    /// <summary>
    /// Makes the CoreWindow visible.
    /// </summary>
    protected void SetCoreWindowVisible()
        => Win32CoreWindow?.ShowAsync(false);

    /// <summary>
    /// Sets CoreWindow title using the text of the host window.
    /// </summary>
    protected void AsyncCoreWindowTitle()
        => Win32CoreWindow?.SetTitle(Text);

    /// <summary>
    /// Fixes the <see cref="CoreWindow.Visible"/> property.
    /// </summary>
    protected void AsyncCoreWindowVisibleProperty()
        => Win32CoreWindow?.SendMessage(Messages.WM_ICONERASEBKGND, default, Convert.ToByte(Visible && WindowState != FormWindowState.Minimized));
}
