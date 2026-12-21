using System.Text.Json;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The size and contents of one kind of module.</summary>
public sealed record ModuleTunables
{
    /// <summary>
    /// The module's share of the ship's length, against the shares of the other modules on the spine. A pod has none,
    /// since it is as long as the module it hangs beside.
    /// </summary>
    public float LengthShare { get; init; }

    /// <summary>How many stretches of plating the module has between its end walls.</summary>
    public required int Bays { get; init; }

    /// <summary>Between the middles of the posts on either side, in metres.</summary>
    public required float Width { get; init; }

    /// <summary>The height of the middle of the roof beams in the ship's frame, in metres.</summary>
    public required float Roof { get; init; }

    /// <summary>The open channels in the deck, or none.</summary>
    public TrenchTunables? Trench { get; init; }

    /// <summary>The ways to furnish the module. Each ship takes one of the kits that fit its maker and class.</summary>
    public required IReadOnlyList<KitTunables> Kits { get; init; }

    // How far the module's own machinery sticks out behind its rear wall, in metres, whichever kit it takes.
    internal float SternDepth =>
        Kits.SelectMany(kit => kit.Props)
            .Where(prop => prop.Mount == PropMount.Stern)
            .Select(prop => prop.Size.Z)
            .DefaultIfEmpty(0)
            .Max();

    /// <summary>The kits a ship of <paramref name="stats"/>'s maker and class may take, in the order listed.</summary>
    internal IReadOnlyList<KitTunables> KitsFor(ShipStats stats) =>
        [.. Kits.Where(kit => kit.Fits(stats.Maker, stats.Class))];

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.bays", Bays)
            .Concat(TuningChecks.Positive($"{name}.width", Width))
            .Concat(Trench?.Problems($"{name}.trench") ?? [])
            .Concat(Kits.SelectMany((kit, index) => kit.Problems($"{name}.kits[{index}]")))
            .Concat(Unfurnished(name));

    // Every maker's ships of every class need at least one kit to choose from.
    private IEnumerable<string> Unfurnished(string name) =>
        from maker in Enum.GetValues<ShipMaker>()
        from size in Enum.GetValues<ShipClass>()
        where !Kits.Any(kit => kit.Fits(maker, size))
        select $"{name}.kits has none for {Named(maker)} ships of class {Named(size)}";

    private static string Named<T>(T value)
        where T : struct, Enum =>
        JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString());
}
