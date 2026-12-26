using System;
using System.Runtime.InteropServices;
using Windows.Win32.System.Com;

namespace NeonWindows.ApplicationModel.UndockedRegFree;

public unsafe class CoClassFactory : IDisposable
{
    internal readonly IClassFactory _classFactory;

    internal CoClassFactory(IClassFactory classFactory, bool addRef)
    {
        if (addRef) classFactory.AddRef();
        _classFactory = classFactory;
    }

    public static CoClassFactory UnsafeGetFromPointer(void** ppv, bool addRef = false)
        => new(*(IClassFactory*)&ppv, addRef);

    public static CoClassFactory UnsafeGetFromPointer(void*** pppv, bool addRef = false)
        => new(*(IClassFactory*)pppv, addRef);

    public static CoClassFactory UnsafeGetFromPointer(nint pointer, bool addRef = false)
        => UnsafeGetFromPointer((void**)pointer, addRef);

    public static readonly Guid IID_IClassFactory = typeof(IClassFactory).GUID;

    public static CoClassFactory GetFromModule(CoModule module, ref Guid rclsid)
    {
        Guid iid = IID_IClassFactory;
        Marshal.ThrowExceptionForHR(module.GetClassObject(ref rclsid, ref iid, out nint pv));
        return UnsafeGetFromPointer(pv);
    }

    public static CoClassFactory GetFromModule(CoModule module, Guid clsid)
        => GetFromModule(module, ref clsid);

    public nint CreateInstance(in Guid riid)
    {
        _classFactory.CreateInstance(null, riid, out void* ppv);
        return (nint)ppv;
    }

    public bool LockServer
    {
        set => _classFactory.LockServer(value);
    }

    public void Dispose()
    {
        try
        {
            _classFactory.Release();
        }
        catch (Exception) { }
    }

    ~CoClassFactory() => Dispose();
}
