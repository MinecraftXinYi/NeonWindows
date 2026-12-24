using System;

namespace NeonWindows.ABI.ApplicationModel.DynamicDependency;

/// <summary>
/// 定义通过使用 MddAddPackageDependency 函数向框架包添加运行时引用时可以应用的选项。
/// </summary>
[Flags]
public enum MddAddPackageDependencyOptions : uint
{
    /// <summary>
    /// 未应用任何选项。
    /// </summary>
    None,

    /// <summary>
    /// 如果包图中存在多个包，其级别与调用 MddAddPackageDependency相同，则解析的包将添加到同一排名的其他包之前。
    /// </summary>
    PrependIfRankCollision
}
