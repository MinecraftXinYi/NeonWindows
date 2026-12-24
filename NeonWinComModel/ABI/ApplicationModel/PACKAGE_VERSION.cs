using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel;

/// <summary>
/// 表示包版本信息。
/// </summary>
[StructLayout(LayoutKind.Explicit, Pack = 4)]
public struct PACKAGE_VERSION
{
    /// <summary>
    /// 以单个整型值表示的包的完整版本号。
    /// </summary>
    [FieldOffset(0)]
    public ulong Version;

    [FieldOffset(0)]
    public Anonymous__Struct Anonymous;

    public struct Anonymous__Struct
    {
        /// <summary>
        /// 包的修订版本号。
        /// </summary>
        public ushort Revision;

        /// <summary>
        /// 包的内部版本号。
        /// </summary>
        public ushort Build;

        /// <summary>
        /// 包的次要版本号。
        /// </summary>
        public ushort Minor;

        /// <summary>
        /// 包的主版本号。
        /// </summary>
        public ushort Major;
    }
}
