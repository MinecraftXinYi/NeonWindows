using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ApplicationModel.Modern.Activation;

/// <summary>
/// 表示 WinRT 应用激活事件回调。必须继承此类。
/// </summary>
[GeneratedComClass]
public unsafe abstract partial class ActivationEventCallback : IActivationEventCallback
{
    public int GetIids(out ulong iidCount, out nint iids)
    {
        Guid iid = typeof(IActivationEventCallback).GUID;
        iidCount = 1;
        iids = (nint)(&iid);
        return 0x00000000;
    }

    public int GetRuntimeClassName(out nint className)
    {
        className = MarshalString.FromManaged(GetType().FullName);
        return 0x00000000;
    }

    public int GetTrustLevel(out TrustLevel trustLevel)
    {
        trustLevel = TrustLevel.BaseTrust;
        return 0x00000000;
    }

    public abstract int ActivationHandled();
}
