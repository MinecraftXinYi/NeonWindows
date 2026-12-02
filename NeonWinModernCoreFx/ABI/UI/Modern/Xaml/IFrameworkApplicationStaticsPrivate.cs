using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Xaml;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTXamlPrivateComGuid.IID_IFrameworkApplicationStaticsPrivate)]
public interface IFrameworkApplicationStaticsPrivate
{
    [PreserveSig]
    int StartInCoreWindowHostingMode(WindowCreationParameters initialWindowConfiguration, nint callback);
}
