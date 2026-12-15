using System.Runtime.InteropServices;

namespace NeonWindows.ABI.ApplicationModel;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct APPCOMPAT_EXE_DATA
{
    internal fixed ulong Reserved[65];

    public uint Size, Magic;

    public int LoadShimEngine;

    public ushort ExeType;

    public SDBQUERYRESULT SdbQueryResult;

    public fixed byte DbgLogChannels[1024];

    public SWITCH_CONTEXT SwitchContext;
}
