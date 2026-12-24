using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel.DynamicDependency;

public static class MsDynamicDependencyApi
{
    /// <summary>
    /// 使用具有指定选项的 MddTryCreatePackageDependency 方法为之前创建的框架包依赖项添加运行时引用。 此方法成功返回后，应用可以激活类型并使用框架包中的内容。
    /// </summary>
    /// <param name="packageDependencyId">要解析的包依赖项的 ID，并将其添加到调用进程的包图中。 此参数必须与调用用户或系统使用 MddTryCreatePackageDependency 函数（通过 ScopeIsSystem 选项）定义的包依赖项匹配，否则将返回错误。</param>
    /// <param name="rank">用于将解析包添加到调用方包图的排名。</param>
    /// <param name="options">添加包依赖项时要应用的选项。</param>
    /// <param name="packageDependencyContext">添加的包依赖项的句柄。 此句柄在传递给 MddRemovePackageDependency 之前有效。</param>
    /// <param name="packageFullName">已解析依赖项的包的完整名称。 使用 HeapAlloc 函数分配此参数的内存，并使用 HeapFree 解除分配内存。</param>
    /// <returns>**HRESULT** 如果函数成功，则返回 ERROR_SUCCESS。 否则，该函数将返回错误代码。</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern int MddAddPackageDependency(nint packageDependencyId, int rank, MddAddPackageDependencyOptions options, out MDD_PACKAGEDEPENDENCY_CONTEXT packageDependencyContext, out nint packageFullName);

    /// <summary>
    /// 删除使用 MddTryCreatePackageDependency 方法之前创建的框架包依赖项的安装时引用。 如果其他应用不依赖于框架包，此方法会通知 OS 删除框架包是安全的。
    /// </summary>
    /// <param name="packageDependencyId">要删除的包依赖项的 ID。</param>
    /// <returns>**HRESULT**</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern int MddDeletePackageDependency(nint packageDependencyId);

    /// <summary>
    /// 返回包图的当前生成 ID。
    /// </summary>
    /// <returns>包图的当前生成 ID。</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern uint MddGetGenerationId();

    /// <summary>
    /// 返回指定上下文句柄的包依赖项。
    /// </summary>
    /// <param name="packageDependencyContext">要返回的包依赖项的句柄。</param>
    /// <param name="packageDependencyId">指定上下文句柄的包依赖项的 ID。 如果无法解析包依赖项，则函数会成功，但此参数在输出时 nullptr。 使用 HeapAlloc 函数分配此参数的内存，并使用 HeapFree 解除分配内存。</param>
    /// <returns>**HRESULT**</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern int MddGetIdForPackageDependencyContext(MDD_PACKAGEDEPENDENCY_CONTEXT packageDependencyContext, out nint packageDependencyId);

    /// <summary>
    /// 返回要解析包依赖项时使用的包全名。 此函数不会将包添加到调用进程的包图。
    /// </summary>
    /// <param name="packageDependencyId">要解析的包依赖项的 ID。 此参数必须与调用用户或系统（通过 ScopeIsSystem 选项）使用 MddTryCreatePackageDependency 函数定义的包依赖项匹配，否则将返回错误。</param>
    /// <param name="packageFullName">已解析依赖项的包的完整名称。 如果无法解析包依赖项，则函数会成功，但此参数在输出时 nullptr。 使用 HeapAlloc 函数分配此参数的内存，并使用 HeapFree 解除分配内存。</param>
    /// <returns>**HRESULT**</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern int MddGetResolvedPackageFullNameForPackageDependency(nint packageDependencyId, out nint packageFullName);

    /// <summary>
    /// 从当前进程的包图中删除已解析的包依赖项（即使用 MddAddPackageDependency 函数添加的框架包依赖项的运行时引用）。
    /// </summary>
    /// <param name="packageDependencyContext">要删除的包依赖项的句柄。</param>
    /// <returns>**HRESULT** 如果函数成功，则返回 ERROR_SUCCESS。 否则，该函数将返回错误代码。</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern int MddRemovePackageDependency(MDD_PACKAGEDEPENDENCY_CONTEXT packageDependencyContext);

    /// <summary>
    /// 使用指定的包系列名称、最低版本和其他条件为当前应用的框架包依赖项创建安装时引用。
    /// </summary>
    /// <param name="user">包依赖项的用户范围。 如果为 NULL，则使用调用方的用户上下文。 如果为参数 options 指定了 scopeIsSystem，则必须为 NULL。</param>
    /// <param name="packageFamilyName">要依赖的框架包的包系列名称。</param>
    /// <param name="minVersion">要依赖的框架包的最低版本。</param>
    /// <param name="packageDependencyProcessorArchitectures">包依赖项的处理器体系结构。</param>
    /// <param name="lifetimeKind">用于定义包依赖项生存期的项目类型。</param>
    /// <param name="lifetimeArtifact">用于定义包依赖项生存期的项目的名称。 如果 lifetimeKind 参数为 Process，则必须为 NULL。</param>
    /// <param name="options">创建包依赖项时要应用的选项。</param>
    /// <param name="packageDependencyId">新包依赖项的 ID。 使用 HeapAlloc 函数分配此参数的内存，并使用 HeapFree 解除分配内存。</param>
    /// <returns>**HRESULT** 如果函数成功，则返回 ERROR_SUCCESS。 否则，该函数将返回错误代码。</returns>
    [DllImport(MsDllName.MicrosoftWindowsAppRuntime, ExactSpelling = true)]
    public static extern int MddTryCreatePackageDependency(nint user, [MarshalAs(UnmanagedType.LPWStr)] string packageFamilyName, PACKAGE_VERSION minVersion,
        MddPackageDependencyProcessorArchitectures packageDependencyProcessorArchitectures, MddPackageDependencyLifetimeKind lifetimeKind, [MarshalAs(UnmanagedType.LPWStr)] string? lifetimeArtifact,
        MddCreatePackageDependencyOptions options, out nint packageDependencyId);
}
