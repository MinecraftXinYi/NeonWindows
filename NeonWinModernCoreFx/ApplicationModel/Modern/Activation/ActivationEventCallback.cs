using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System.Runtime.InteropServices;

namespace NeonWindows.ApplicationModel.Modern.Activation;

/// <summary>
/// 表示 WinRT 应用激活事件回调。必须继承此类。
/// </summary>
[ComVisible(true)]
public abstract class ActivationEventCallback : IActivationEventCallback
{
    public abstract int ActivationHandled();
}
