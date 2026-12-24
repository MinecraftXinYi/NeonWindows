using System;
using System.Diagnostics;

namespace NeonWindows.ABI.ApplicationModel.DynamicDependency;

[DebuggerDisplay("{Value}")]
public readonly struct MDD_PACKAGEDEPENDENCY_CONTEXT : IEquatable<MDD_PACKAGEDEPENDENCY_CONTEXT>
{
    public readonly nint Value;

    public MDD_PACKAGEDEPENDENCY_CONTEXT(nint value) => Value = value;

    public static MDD_PACKAGEDEPENDENCY_CONTEXT Null => default;

    public bool IsNull => Value == default;

    public static bool operator ==(MDD_PACKAGEDEPENDENCY_CONTEXT left, MDD_PACKAGEDEPENDENCY_CONTEXT right) => left.Value == right.Value;

    public static bool operator !=(MDD_PACKAGEDEPENDENCY_CONTEXT left, MDD_PACKAGEDEPENDENCY_CONTEXT right) => !(left == right);

    public bool Equals(MDD_PACKAGEDEPENDENCY_CONTEXT other) => Value == other.Value;

    public override bool Equals(object obj) => obj is MDD_PACKAGEDEPENDENCY_CONTEXT other && Equals(other);

    public override int GetHashCode() => unchecked((int)Value);

    public override string ToString() => $"0x{(nuint)Value:x}";

    public static implicit operator nint(MDD_PACKAGEDEPENDENCY_CONTEXT value) => value.Value;

    public static explicit operator MDD_PACKAGEDEPENDENCY_CONTEXT(nint value) => new(value);
}
