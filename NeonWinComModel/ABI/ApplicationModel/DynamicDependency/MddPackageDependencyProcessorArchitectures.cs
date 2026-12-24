using System;

namespace NeonWindows.ABI.ApplicationModel.DynamicDependency;

/// <summary>
/// 定义使用 MddTryCreatePackageDependency 函数创建的框架包依赖项的处理器体系结构。
/// </summary>
[Flags]
public enum MddPackageDependencyProcessorArchitectures : uint
{
    /// <summary>
    /// 未指定处理器体系结构。
    /// </summary>
    None = 0,

    /// <summary>
    /// 指定中性体系结构。
    /// </summary>
    Neutral = 0x00000001,

    /// <summary>
    /// 指定 x86 体系结构。
    /// </summary>
    X86 = 0x00000002,

    /// <summary>
    /// 指定 x64 体系结构。
    /// </summary>
    X64 = 0x00000004,

    /// <summary>
    /// 指定 ARM 体系结构。
    /// </summary>
    Arm = 0x00000008,

    /// <summary>
    /// 指定 ARM64 体系结构。
    /// </summary>
    Arm64 = 0x00000010,

    /// <summary>
    /// 指定 x86/A64 体系结构。
    /// </summary>
    X86OnArm64 = 0x00000020,
}
