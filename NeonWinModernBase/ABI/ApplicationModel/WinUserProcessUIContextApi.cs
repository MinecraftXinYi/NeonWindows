using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel;

public unsafe static class WinUserProcessUIContextApi
{
    /// <summary>
    /// Retrieves the UI context and immersive status of a process.
    /// </summary>
    /// <param name="ProcessHandle">A handle to the target process.</param>
    /// <param name="UIContext">Pointer to a <see cref="PROCESS_UICONTEXT_INFORMATION"/> structure receiving the UI context information.</param>
    /// <returns>**LOGICAL** Non-zero on success, zero otherwise.</returns>
    [DllImport(Win32DllName.Win32U, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static extern uint NtUserGetProcessUIContextInformation(nint ProcessHandle, PROCESS_UICONTEXT_INFORMATION* UIContext);

    /// <summary>
    /// Retrieves the UI context and immersive status of a process.
    /// </summary>
    /// <param name="ProcessHandle">A handle to the target process.</param>
    /// <param name="UIContext">Pointer to a <see cref="PROCESS_UICONTEXT_INFORMATION"/> structure receiving the UI context information.</param>
    /// <returns>TRUE if successful, FALSE otherwise.</returns>
    [DllImport(Win32DllName.User32, EntryPoint = "#2521", ExactSpelling = true, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetProcessUIContextInformation(nint ProcessHandle, PROCESS_UICONTEXT_INFORMATION* UIContext);
}
