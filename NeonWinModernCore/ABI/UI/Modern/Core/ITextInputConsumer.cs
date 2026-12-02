using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using WinRT;

namespace NeonWindows.ABI.UI.Modern.Core;

[GeneratedComInterface]
[Guid(WinRTCoreUIComGuid.IID_ITextInputConsumer)]
public partial interface ITextInputConsumer
{
    [PreserveSig]
    internal int GetIids(out ulong iidCount, out nint iids);

    [PreserveSig]
    internal int GetRuntimeClassName(out nint className);

    [PreserveSig]
    internal int GetTrustLevel(out TrustLevel trustLevel);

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
