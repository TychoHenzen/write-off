namespace WriteOff.Core.Sorting;

/// <summary>What the shredder leaves in one bin: the metal it recovered and the fines that ride along, in kg.</summary>
public readonly record struct ShreddedLot(double Metal, double Fines)
{
    /// <summary>The metal and the fines together, in kg.</summary>
    public double Total => Metal + Fines;

    /// <summary>This lot and <paramref name="more"/> together.</summary>
    public ShreddedLot Plus(ShreddedLot more) => new(Metal + more.Metal, Fines + more.Fines);
}
