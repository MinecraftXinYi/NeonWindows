using System;
using System.Reflection;
using System.Windows.Forms;

namespace NeonWindows.UI.Windowing;

public static class WinFormsNativeWindowInterop
{
    /// <summary>
    /// 获取 WinForms 控件内部的 <see cref="NativeWindow"/> 实例。
    /// </summary>
    /// <param name="control">目标控件对象。</param>
    /// <returns>目标控件内部的 <see cref="NativeWindow"/> 对象。</returns>
    public static NativeWindow GetNativeWindowForControl(Control control)
    {
        FieldInfo fieldInfo = GetFieldInfo_NativeWindow_WinFormsControl(out _);
        return (NativeWindow)fieldInfo.GetValue(control)!;
    }

    internal static FieldInfo GetFieldInfo_NativeWindow_WinFormsControl(out Type fieldType)
    {
        FieldInfo fieldInfo = typeof(Control).GetField("_window", BindingFlags.Instance | BindingFlags.NonPublic)!;
        fieldType = fieldInfo.FieldType;
        return fieldInfo;
    }
}
