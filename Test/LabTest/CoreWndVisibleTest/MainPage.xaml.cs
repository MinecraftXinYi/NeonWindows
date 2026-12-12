using System;
using System.Diagnostics;
using Windows.System.Profile;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

// https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x804 上介绍了“空白页”项模板

namespace CoreWndVisibleTest
{
    /// <summary>
    /// 可用于自身或导航至 Frame 内部的空白页。
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            int tid = Environment.CurrentManagedThreadId;
            Debug.WriteLine($"ManagedThreadId: {tid}");
            textBox1.Text = AnalyticsInfo.VersionInfo.DeviceFamily;
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            _ = ApplicationView.GetForCurrentView().TryConsolidateAsync();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            _ = App.CreteNewView();
        }
    }
}
