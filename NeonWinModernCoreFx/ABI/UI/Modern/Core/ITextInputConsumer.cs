using System;
using System.Runtime.InteropServices;

namespace NeonWindows.ABI.UI.Modern.Core;

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]
[Guid(WinRTCoreUIComGuid.IID_ITextInputConsumer)]
public interface ITextInputConsumer
{
    /// <summary>
    /// 获取与此对象关联的 TextInputProducer 实例。
    /// </summary>
    /// <param name="pTextInputProducer">TextInputProducer 对象的指针。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int GetTextInputProducer(out nint pTextInputProducer);

    /// <summary>
    /// 设置与此对象关联的 TextInputProducer 实例。
    /// </summary>
    /// <param name="pTextInputProducer">TextInputProducer 对象的指针。</param>
    /// <returns>**HRESULT**</returns>
    [PreserveSig]
    int SetTextInputProducer(nint pTextInputProducer);
}
