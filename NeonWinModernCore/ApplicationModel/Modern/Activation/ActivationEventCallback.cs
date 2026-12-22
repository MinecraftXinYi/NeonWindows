using NeonWindows.ABI.ApplicationModel.Modern.Activation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ApplicationModel.Modern.Activation;

/// <summary>
/// 表示 WinRT 应用激活事件回调。必须继承此类。
/// </summary>
[GeneratedComClass]
public unsafe abstract partial class ActivationEventCallback : IActivationEventCallback
{
    public int GetIids(out uint iidCount, out nint iids)
    {
        Type[] interfaces = GetType().GetInterfaces();
        List<Guid> iidlist = [];
        foreach (Type iface in interfaces) iidlist.Add(iface.GUID);
        Guid[] iidarray = [.. iidlist];
        iidCount = (uint)iidarray.Length;
        fixed (Guid* piids = iidarray)
        {
            iids = (nint)piids;
            return 0x00000000;
        }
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
