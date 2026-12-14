using System;
using System.Diagnostics;
using Windows.ApplicationModel.Core;
using Windows.UI.Xaml;

namespace CoreWndVisibleTest
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            int tid = Environment.CurrentManagedThreadId;
            Debug.WriteLine($"ManagedThreadId: {tid}");
            CoreApplication.Exiting += OnExit;
            //Application.Start((p) =>
            //{
            //    tid = Environment.CurrentManagedThreadId;
            //    Debug.WriteLine($"ManagedThreadId: {tid}");
            //    new App();
            //});
            Application.Start(null);
            //FrameworkViewSource viewSource = new FrameworkViewSource();
            //new App();
            //CoreApplication.Run(viewSource);
            CoreApplication.Exiting -= OnExit;
        }

        static void OnExit(object sender, object o)
            => Debug.WriteLine("Exiting...");
    }
}
