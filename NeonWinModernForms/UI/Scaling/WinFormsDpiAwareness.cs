using NeonWindows.UI.Windowing;
using System;
using System.Reflection;
using System.Windows.Forms;

namespace NeonWindows.UI.Scaling;

public static class WinFormsDpiAwareness
{
    /// <summary>
    /// 调整 WinForms 控件的 DPI 感知属性使其与调用方线程的 DPI 感知设置相匹配。必须在 <see cref="Control.CreateHandle"/> 方法之前调用。
    /// </summary>
    /// <param name="control">目标控件对象。</param>
    public static void AdjustControlDpiAwarenessForCurrentThread(Control control)
        => SetDpiAwarenessForNativeWindow(WinFormsNativeWindowInterop.GetNativeWindowForControl(control), AppDpiAwareness2.CurrentThreadDpiAwarenessMode);

    /// <summary>
    /// 为 <see cref="NativeWindow"/> 设置 DPI 感知。必须在 <see cref="NativeWindow.CreateHandle(CreateParams)"/> 方法之前调用。
    /// </summary>
    /// <param name="nativeWindow">要设置的 <see cref="NativeWindow"/> 对象。</param>
    /// <param name="mode">要设置的 DPI 感知模式。</param>
    public static void SetDpiAwarenessForNativeWindow(NativeWindow nativeWindow, DpiAwarenessMode mode)
    {
        FieldInfo fieldInfo = GetFieldInfo_DpiContext_NativeWindow(out _, out FieldInfo[] fieldTypeStatics);
        fieldInfo.SetValue(nativeWindow, fieldTypeStatics[((int)mode) + 1].GetValue(null));
    }

    internal static FieldInfo GetFieldInfo_DpiContext_NativeWindow(out Type fieldType, out FieldInfo[] fieldTypeStatics)
    {
        FieldInfo fieldInfo = typeof(NativeWindow).GetField(ReflectionHelpers.PropertyBackingFieldName("DpiAwarenessContext"), BindingFlags.Instance | BindingFlags.NonPublic)!;
        fieldType = fieldInfo.FieldType;
        fieldTypeStatics = fieldType.GetFields(BindingFlags.Static | BindingFlags.NonPublic);
        return fieldInfo;
    }
}
