namespace NeonWindows.ABI.System;

internal static class TOKEN_ACCESS_MASK
{
    internal const uint
        TOKEN_READ_CONTROL = 0x00020000,
        TOKEN_QUERY = 0x00000008,
        TOKEN_READ = 0x00020008;
}
