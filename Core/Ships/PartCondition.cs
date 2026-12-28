namespace WriteOff.Core.Ships;

/// <summary>Condition and interaction state carried by a part.</summary>
public record PartCondition
{
    /// <summary>
    /// How much of its worth the part kept, from 0 up to 1: 0.8 is 80% condition. It lowers what the parts rack pays
    /// for the part whole, and never what its materials pay as scrap. A ship starts a part above 0, and hard knocks
    /// (<see cref="Knocking"/>) wear it down to 0 at the lowest. Defaults to 1.
    /// </summary>
    public double Condition { get; init; } = 1;

    /// <summary>
    /// The share of full condition that tearing the part loose cost it, from 0 to 1: 0.2 is 20 condition points. Each
    /// point also lowers what its materials pay as scrap, so a torn part is worth less in the bins too.
    /// </summary>
    public double TearDamage { get; init; }

    /// <summary>Whether a power cell is plugged into the part, so that the signs which need power show.</summary>
    public bool Powered { get; init; }

    /// <summary>Whether the records the part stores have been read, which lowers what a buyer offers.</summary>
    public bool Opened { get; init; }

    /// <summary>
    /// The part the strip bench took this out of, or null for a ship part. A bench component is not an intact part.
    /// </summary>
    public PartId? StrippedFrom { get; init; }

    internal PartCondition SetCondition(double value) => this with { Condition = value };

    internal PartCondition SetTearDamage(double value) => this with { TearDamage = value };

    internal PartCondition SetSource(PartId? value) => this with { StrippedFrom = value };

    internal PartCondition WithPowerCell(bool powerCellConnected) => this with { Powered = powerCellConnected };

    internal PartCondition WithRecordStatus(bool recordsOpened) => this with { Opened = recordsOpened };
}
