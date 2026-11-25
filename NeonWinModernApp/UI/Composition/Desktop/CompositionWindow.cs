using NeonWindows.System;
using NeonWindows.UI.Modern.Core;
using NeonWindows.UI.Modern.Desktop.Core;
using System;
using Windows.System;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;
using Windows.UI.Core;

namespace NeonWindows.UI.Composition.Desktop;

public class CompositionWindow : CoreUIHostWindow
{
    public override CoreDispatcher Dispatcher { get; } = null!;

    public override DispatcherQueue DispatcherQueue { get; }

    public Compositor Compositor { get; }

    public Visual VisualRoot
    {
        get => compositionTarget.Root;
        set => compositionTarget.Root = value;
    }

    protected readonly DesktopWindowTarget compositionTarget;

    public CompositionWindow()
    {
        try
        {
            Dispatcher = CoreDispatcherFactory.GetOrCreateDispatcherForCurrentThread();
            DispatcherQueue = Dispatcher.GetDispatcherQueue();
        }
        catch (Exception)
        {
            DispatcherQueue = DispatcherQueue.GetForCurrentThread() ?? DispatcherQueueFactory.CreateDispatcherQueueForCurrentThread(out _);
        }
        Compositor = new();
        compositionTarget = Compositor.CreateDesktopWindowTarget(Handle, true);
    }
}
