using System;
using System.Diagnostics;
using Windows.ApplicationModel.Core;
using Windows.Foundation;
using Windows.UI.Core;
using Windows.UI.ViewManagement;

namespace CoreWndVisibleTest
{
    public class MyFrameworkView : IFrameworkView
    {
        static bool mainViewLoaded = false;

        CoreWindow coreWindow;

        public void Initialize(CoreApplicationView view)
        {
            int tid = Environment.CurrentManagedThreadId;
            Debug.WriteLine($"ManagedThreadId: {tid}");
        }

        public void SetWindow(CoreWindow window)
        {
            coreWindow = window;
        }

        public void Load(string entryPoint)
        {
            Debug.WriteLine($"EntryPoint: {entryPoint}");
            Debug.WriteLine($"Is entryPoint null: {entryPoint == null}");
            Debug.WriteLine($"Is entryPoint empty: {string.Empty == entryPoint}");
        }

        public void Run()
        {
            coreWindow.Activate();
            if (!mainViewLoaded)
            {
                mainViewLoaded = true;
                CoreApplicationView view = CoreApplication.CreateNewView();
                int viewId = 0;
                IAsyncAction action = view.Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () =>
                {
                    viewId = ApplicationView.GetForCurrentView().Id;
                });
                action.AsTask().Wait();
                _ = ApplicationViewSwitcher.TryShowAsStandaloneAsync(viewId);
                view = CoreApplication.CreateNewView(new MyFrameworkViewSource());
                action = view.Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () =>
                {
                    viewId = ApplicationView.GetForCurrentView().Id;
                });
                action.AsTask().Wait();
                _ = ApplicationViewSwitcher.TryShowAsStandaloneAsync(viewId);
            }
            coreWindow.Dispatcher.ProcessEvents(CoreProcessEventsOption.ProcessUntilQuit);
        }

        public void Uninitialize()
        {
            coreWindow = null;
        }
    }
}
