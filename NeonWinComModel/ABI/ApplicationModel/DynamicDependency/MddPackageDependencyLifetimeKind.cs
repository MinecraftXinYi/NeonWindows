namespace NeonWindows.ABI.ApplicationModel.DynamicDependency;

/// <summary>
/// 指定指示用于定义包依赖项生存期的项目类型的值。
/// </summary>
public enum MddPackageDependencyLifetimeKind
{
    /// <summary>
    /// 当前进程是生存期项目。 进程终止时，将隐式删除包依赖项。
    /// </summary>
    Process,

    /// <summary>
    /// 生存期项目是绝对文件名或路径。 删除包依赖项时将隐式删除。
    /// </summary>
    FilePath,

    /// <summary>
    /// 生存期项目是根\子项格式的注册表项，其中根是下列项之一：HKEY_LOCAL_MACHINE、HKEY_CURRENT_USER、HKEY_CLASSES_ROOT或HKEY_USERS。 删除包依赖项时将隐式删除。
    /// </summary>
    RegistryKey
}
