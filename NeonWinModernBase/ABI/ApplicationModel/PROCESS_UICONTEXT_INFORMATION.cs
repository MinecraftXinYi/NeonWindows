using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel;

[StructLayout(LayoutKind.Sequential)]
public struct PROCESS_UICONTEXT_INFORMATION
{
    /// <summary>
    /// Immersive UI-context discriminator (PROCESS_UICONTEXT_*).
    /// </summary>
    public PROCESS_UICONTEXT ProcessUIContext;

    /// <summary>
    /// UI flags (PROCESS_UIF_*).
    /// </summary>
    public PROCESS_UI_FLAGS Flags;
}
