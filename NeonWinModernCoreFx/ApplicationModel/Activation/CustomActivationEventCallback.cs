using NeonWindows.ApplicationModel.Modern.Activation;
using System.Runtime.InteropServices;

namespace NeonWindows.ApplicationModel.Activation;

[ComVisible(true)]
public class CustomActivationEventCallback : ActivationEventCallback
{
    public override int ActivationHandled() => 0x00000000;
}
