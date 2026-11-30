using System.Globalization;

namespace WriteOff.Core.Ships;

/// <summary>A joint's number, unique within its ship.</summary>
public readonly record struct JointId(int Value)
{
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public override string ToString() => this.Value.ToString(CultureInfo.InvariantCulture);
}
