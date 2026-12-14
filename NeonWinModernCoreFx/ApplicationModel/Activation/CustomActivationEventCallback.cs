using NeonWindows.ApplicationModel.Modern.Activation;
using System.Runtime.InteropServices;

namespace NeonWindows.ApplicationModel.Activation;

/// <summary>
/// 表示自定义 WinRT 应用激活事件回调。
/// </summary>
[ComVisible(true)]
public class CustomActivationEventCallback : ActivationEventCallback
{
    public override int ActivationHandled() => 0x00000000;
}
