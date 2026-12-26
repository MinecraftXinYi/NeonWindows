using System.ComponentModel;

namespace NeonWindows.ApplicationModel;

/// <summary>
/// 辅助组件开发。
/// </summary>
public static class ComponentHelper
{
    /// <summary>
    /// 指示组件是否正在由视觉设计器或编译器使用。
    /// </summary>
    public static bool IsDesigntime => LicenseManager.UsageMode == LicenseUsageMode.Designtime;
}
