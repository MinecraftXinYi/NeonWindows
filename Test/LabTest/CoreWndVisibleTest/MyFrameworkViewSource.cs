using Windows.ApplicationModel.Core;

namespace CoreWndVisibleTest
{
    public class MyFrameworkViewSource : IFrameworkViewSource
    {
        public IFrameworkView CreateView()
        {
            return new MyFrameworkView();
        }
    }
}
