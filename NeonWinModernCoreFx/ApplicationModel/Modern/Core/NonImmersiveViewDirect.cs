using NeonWindows.ABI.ApplicationModel.Modern.Core;
using NeonWindows.ApplicationModel.Modern.Activation;
using System.Runtime.InteropServices;
using Windows.ApplicationModel.Activation;
using Windows.ApplicationModel.Core;

namespace NeonWindows.ApplicationModel.Modern.Core;

/// <summary>
/// 一个 API 集，用于在基元级别访问非沉浸式 <see cref="CoreApplicationView"/> 的内部功能。
/// 不要对从官方 API 正常创建的 <see cref="CoreApplicationView"/> 使用这些方法。
/// </summary>
public static class NonImmersiveViewDirect
{
    /// <summary>
    /// 激活非沉浸式 <see cref="CoreApplicationView"/> 的对应视图。
    /// </summary>
    /// <param name="view">要激活的非沉浸式 <see cref="CoreApplicationView"/> 。</param>
    /// <param name="callback">要使用的激活事件回调。</param>
    /// <param name="args">要使用的激活参数。</param>
    public static void ActivateView(CoreApplicationView view, ActivationEventCallback callback, IActivatedEventArgs args)
    {
        nint pArgs = Marshal.GetComInterfaceForObject<IActivatedEventArgs, IActivatedEventArgs>(args);
        try
        {
            Marshal.ThrowExceptionForHR(((ICoreApplicationViewInternal)(object)view).Activate(callback, pArgs, default));
        }
        finally
        {
            Marshal.Release(pArgs);
        }
    }
}
