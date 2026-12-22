namespace NeonWindows.ABI.ApplicationModel;

public enum PROCESS_UICONTEXT
{
    /// <summary>
    /// Desktop context.
    /// </summary>
    PROCESS_UICONTEXT_DESKTOP,

    /// <summary>
    /// Immersive app context.
    /// </summary>
    PROCESS_UICONTEXT_IMMERSIVE,

    /// <summary>
    /// Immersive broker context.
    /// </summary>
    PROCESS_UICONTEXT_IMMERSIVE_BROKER,

    /// <summary>
    /// Immersive browser context. Usage is unverified.
    /// </summary>
    PROCESS_UICONTEXT_IMMERSIVE_BROWSER
}
