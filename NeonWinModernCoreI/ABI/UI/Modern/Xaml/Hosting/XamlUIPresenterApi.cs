using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Xaml.Hosting;

public static class XamlUIPresenterApi
{
    /// <summary>
    /// 一个静态创建者函数，可为桌面应用中的呈现图面创建 XamlUIPresenter 。
    /// </summary>
    /// <param name="pPresentSite">现有的托管接口。 请参阅 Internet Explorer 文档中的 IViewObjectPresentNotifySite 。</param>
    /// <param name="ppPresenter">XamlUIPresenter 的 [exclusiveto] 接口。</param>
    /// <returns>标准 HResult， S_OK 成功。</returns>
    [DllImport(WinRTDllName.WindowsUIXaml, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern int CreateXamlUIPresenter(nint pPresentSite, out nint ppPresenter);
}
