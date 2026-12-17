using NeonWindows.ABI;
using NeonWindows.ABI.ApplicationModel;
using System;
using System.Collections.Generic;

namespace NeonWindows.ApplicationModel;

public sealed class Win32ModernAppPreloader : IDisposable
{
    internal static readonly string[] preloadDlls = new string[] { WinRTDllName.TWinApiAppCore, WinRTDllName.ThreadPoolWinRT };

    private readonly List<nint> dllHandles = new();

    private bool disposed = false;

    public Win32ModernAppPreloader()
    {
        foreach (string dllName in preloadDlls) dllHandles.Add(LibLoaderApi.LoadLibraryExW(dllName, default, default));
    }

    public void Dispose()
    {
        if (disposed) return;
        foreach (nint dllHandle in dllHandles) LibLoaderApi.FreeLibrary(dllHandle);
        disposed = true;
    }
}
