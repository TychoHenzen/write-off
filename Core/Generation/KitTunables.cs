namespace WriteOff.Core.Generation;

/// <summary>
/// One hand-built way to furnish a kind of module: the things it stands in the room. A kit that names makers or a
/// size class furnishes only those makers' ships or ships of that class.
/// </summary>
public sealed record KitTunables
{
    /// <summary>The makers whose modules take the kit, or none listed for every maker.</summary>
    public IReadOnlyList<ShipMaker> Makers { get; init; } = [];

    /// <summary>The size class of the ships that take the kit, or null for every class.</summary>
    public ShipClass? Class { get; init; }

    /// <summary>What the kit stands in the room.</summary>
    public required IReadOnlyList<PropTunables> Props { get; init; }

    internal bool Fits(ShipMaker maker, ShipClass size) =>
        (this.Makers.Count == 0 || this.Makers.Contains(maker)) && (this.Class is null || this.Class == size);

    internal IEnumerable<string> Problems(string name) =>
        Props.SelectMany((prop, index) => prop.Problems($"{name}.props[{index}]"));
}
