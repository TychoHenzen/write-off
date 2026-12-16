namespace WriteOff.Core.Generation;

/// <summary>
/// One hand-built way to furnish a kind of module: the things it stands in the room. A kit that names a maker or a
/// size class furnishes only that maker's ships or ships of that class.
/// </summary>
public sealed record KitTunables
{
    /// <summary>The maker whose ships take the kit, or null for every maker.</summary>
    public ShipMaker? Maker { get; init; }

    /// <summary>The size class of the ships that take the kit, or null for every class.</summary>
    public ShipClass? Class { get; init; }

    /// <summary>What the kit stands in the room.</summary>
    public required IReadOnlyList<PropTunables> Props { get; init; }

    internal bool Fits(ShipMaker maker, ShipClass size) =>
        (this.Maker is null || this.Maker == maker) && (this.Class is null || this.Class == size);

    internal IEnumerable<string> Problems(string name) =>
        Props.SelectMany((prop, index) => prop.Problems($"{name}.props[{index}]"));
}
