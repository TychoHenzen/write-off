namespace WriteOff.Core.Generation;

/// <summary>The cable or pipe of each network.</summary>
public sealed record LineSetTunables
{
    public required LineTunables Power { get; init; }

    public required LineTunables Data { get; init; }

    public required LineTunables Fuel { get; init; }

    public required LineTunables Coolant { get; init; }

    internal IReadOnlyList<KeyValuePair<string, LineTunables>> All =>
        [new("power", Power), new("data", Data), new("fuel", Fuel), new("coolant", Coolant)];

    internal LineTunables For(NetworkKind network) => network switch
    {
        NetworkKind.Power => Power,
        NetworkKind.Data => Data,
        NetworkKind.Fuel => Fuel,
        _ => Coolant,
    };

    internal IEnumerable<string> Problems() => All.SelectMany(entry => entry.Value.Problems($"lines.{entry.Key}"));
}
