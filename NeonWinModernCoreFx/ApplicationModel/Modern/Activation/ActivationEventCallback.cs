using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System.Runtime.InteropServices;

namespace NeonWindows.ApplicationModel.Modern.Activation;

[ComVisible(true)]
public abstract class ActivationEventCallback : IActivationEventCallback
{
    public abstract int ActivationHandled();
}
