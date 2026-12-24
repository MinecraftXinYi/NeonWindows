using System;

namespace NeonWindows.ABI.ApplicationModel.DynamicDependency;

/// <summary>
/// 定义使用 MddTryCreatePackageDependency 函数创建包依赖项时可以应用的选项。
/// </summary>
[Flags]
public enum MddCreatePackageDependencyOptions : uint
{
    /// <summary>
    /// 未应用任何选项。
    /// </summary>
    None,

    /// <summary>
    /// 在固定包依赖项时禁用依赖项解析。 这对于作为目标用户以外的用户上下文运行的安装程序非常有用（例如，作为 LocalSystem 运行的安装程序）。
    /// </summary>
    DoNotVerifyDependencyResolution,

    /// <summary>
    /// 为系统定义包依赖项，可供所有用户访问（默认为为特定用户定义包依赖项）。 此选项要求调用方具有管理员权限。
    /// </summary>
    ScopeIsSystem
}
