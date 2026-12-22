using System;

namespace NeonWindows.ABI.ApplicationModel;

[Flags]
public enum PROCESS_UI_FLAGS
{
    PROCESS_UIF_NONE,

    /// <summary>
    /// Design mode (WIN://DESIGN_MODE security attribute).
    /// </summary>
    PROCESS_UIF_AUTHORING_MODE,

    /// <summary>
    /// Restrictions disabled. Reporting conditions are unverified.
    /// </summary>
    PROCESS_UIF_RESTRICTIONS_DISABLED
}
