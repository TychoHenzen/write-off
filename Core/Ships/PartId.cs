namespace WriteOff.Core.Ships;

/// <summary>A part's name, unique within its ship.</summary>
public readonly record struct PartId(string Value)
{
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public override string ToString() => this.Value;
}
