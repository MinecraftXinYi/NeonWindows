using NeonWindows.ABI.ApplicationModel;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NeonWindows.ApplicationModel.UndockedRegFree;

public unsafe readonly struct WinRTModule : IEquatable<WinRTModule>
{
    public readonly nint ModuleHandle;

    public WinRTModule(nint hModule) => ModuleHandle = hModule;

    public static readonly WinRTModule Null = default;

    public readonly bool IsNull => ModuleHandle == default;

    public static implicit operator nint(WinRTModule value) => value.ModuleHandle;

    public static explicit operator WinRTModule(nint value) => new(value);

    public static bool operator ==(WinRTModule left, WinRTModule right) => left.ModuleHandle == right.ModuleHandle;

    public static bool operator !=(WinRTModule left, WinRTModule right) => !(left == right);

    public readonly bool Equals(WinRTModule other) => ModuleHandle == other.ModuleHandle;

    public readonly override bool Equals(object obj) => obj is WinRTModule other && Equals(other);

    public readonly override int GetHashCode() => unchecked((int)ModuleHandle);

    public readonly override string ToString() => $"0x{(nuint)ModuleHandle:x}";

    public static explicit operator WinRTModule(void* value) => new((nint)value);

    public static explicit operator WinRTModule(nuint value) => new((nint)value);

    public readonly delegate* unmanaged[Stdcall]<nint, void**, int> DllGetActivationFactory
        => (delegate* unmanaged[Stdcall]<nint, void**, int>)LibLoaderApi.GetProcAddress(ModuleHandle, "DllGetActivationFactory");

    public readonly int GetActivationFactory(nint activatableClassId, out nint factory)
    {
        Unsafe.SkipInit(out factory);
        fixed (nint* pfactory = &factory) return GetActivationFactory(activatableClassId, (void**)pfactory);
    }

    public readonly int GetActivationFactory(nint activatableClassId, void** factory)
    {
        delegate* unmanaged[Stdcall]<nint, void**, int> func = DllGetActivationFactory;
        if (func is null) Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
        return func(activatableClassId, factory);
    }
}
