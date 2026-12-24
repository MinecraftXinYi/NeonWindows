using NeonWindows.ABI.ApplicationModel;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NeonWindows.ApplicationModel.UndockedRegFree;

public unsafe readonly struct CoModule : IEquatable<CoModule>
{
    public readonly nint ModuleHandle;

    public CoModule(nint hModule) => ModuleHandle = hModule;

    public static readonly CoModule Null = default;

    public readonly bool IsNull => ModuleHandle == default;

    public static implicit operator nint(CoModule value) => value.ModuleHandle;

    public static explicit operator CoModule(nint value) => new(value);

    public static bool operator ==(CoModule left, CoModule right) => left.ModuleHandle == right.ModuleHandle;

    public static bool operator !=(CoModule left, CoModule right) => !(left == right);

    public readonly bool Equals(CoModule other) => ModuleHandle == other.ModuleHandle;

    public readonly override bool Equals(object obj) => obj is CoModule other && Equals(other);

    public readonly override int GetHashCode() => unchecked((int)ModuleHandle);

    public readonly override string ToString() => $"0x{(nuint)ModuleHandle:x}";

    public static explicit operator CoModule(void* value) => new((nint)value);

    public static explicit operator CoModule(nuint value) => new((nint)value);

    public readonly delegate* unmanaged[Stdcall]<Guid*, Guid*, void**, int> DllGetClassObject
        => (delegate* unmanaged[Stdcall]<Guid*, Guid*, void**, int>)LibLoaderApi.GetProcAddress(ModuleHandle, "DllGetClassObject");

    public readonly delegate* unmanaged[Stdcall]<int> DllCanUnloadNow
        => (delegate* unmanaged[Stdcall]<int>)LibLoaderApi.GetProcAddress(ModuleHandle, "DllCanUnloadNow");

    public readonly int GetClassObject(ref Guid rclsid, ref Guid riid, out nint pv)
    {
        Unsafe.SkipInit(out pv);
        fixed (nint* ppv = &pv) return GetClassObject((Guid*)Unsafe.AsPointer(ref rclsid), (Guid*)Unsafe.AsPointer(ref riid), (void**)ppv);
    }

    public readonly int GetClassObject(Guid* rclsid, Guid* riid, void** ppv)
    {
        delegate* unmanaged[Stdcall]<Guid*, Guid*, void**, int> func = DllGetClassObject;
        if (func is null) Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
        return func(rclsid, riid, ppv);
    }

    public readonly bool CanUnloadNow
    {
        get
        {
            delegate* unmanaged[Stdcall]<int> func = DllCanUnloadNow;
            if (func is null) return false;
            return func() == 0;
        }
    }
}
