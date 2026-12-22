using NeonWindows.ABI.ApplicationModel;
using NeonWindows.ApplicationModel;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
unsafe
{
    APPCOMPAT_EXE_DATA* data = AppCompatDataInterop.GetAppCompatExeDataAddressFromPEB(RtlGetCurrentPeb());
    Console.WriteLine(data->SwitchContext.Data.OsMaxVersionTested);
    Console.ReadKey();
    WinAppCompatHelper.SetOSMaxVersionTestedForCurrentProcess(new Version(10, 0, 18362, 0));
    Console.WriteLine(data->SwitchContext.Data.OsMaxVersionTested);
    Console.ReadKey();
    WinAppCompatHelper.SetOSMaxVersionTestedForCurrentProcess(new Version(10, 0, 19041, 0));
    Console.WriteLine(data->SwitchContext.Data.OsMaxVersionTested);
    Console.ReadKey();
}

[DllImport("ntdll.dll", ExactSpelling = true)]
[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
unsafe static extern void* RtlGetCurrentPeb();
