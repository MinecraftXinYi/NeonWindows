namespace NeonWindows.ABI.ApplicationModel;

public unsafe static class AppCompatDataInterop
{
    public static APPCOMPAT_EXE_DATA* GetAppCompatExeDataAddressFromPEB(void* peb)
        => *(APPCOMPAT_EXE_DATA**)((nint)peb + (sizeof(nint) >= sizeof(long) ? PEBFieldOffsets.pShimData_64 : PEBFieldOffsets.pShimData_32));
}
