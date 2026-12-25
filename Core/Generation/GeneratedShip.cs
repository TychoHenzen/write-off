namespace WriteOff.Core.Generation;

/// <summary>A ship that <see cref="ShipGenerator"/> made from a seed.</summary>
public sealed record GeneratedShip
{
    /// <summary>The seed the ship was built from, which is past the seed asked for after a rebuild.</summary>
    public required int Seed { get; init; }

    /// <summary>The facts that describe the ship.</summary>
    public required ShipStats Stats { get; init; }

    /// <summary>The modules along the ship's spine, listed front to back.</summary>
    public required IReadOnlyList<ShipModule> Modules { get; init; }

    /// <summary>The modules clamped beside the spine, the cargo pods first and each pair port first.</summary>
    public IReadOnlyList<SideModule> Pods { get; init; } = [];

    /// <summary>The ship's cables and pipes.</summary>
    public required IReadOnlyList<ShipLine> Lines { get; init; }

    /// <summary>The ship's breakers and valves.</summary>
    public required IReadOnlyList<ShipFitting> Fittings { get; init; }

    /// <summary>What happened to the ship during its service life, oldest first.</summary>
    public required IReadOnlyList<ServiceEvent> History { get; init; }

    /// <summary>The names on the ship's crew roster, one for each bunk, in bunk order.</summary>
    public required IReadOnlyList<string> Roster { get; init; }

    /// <summary>The state the ship's years left it in.</summary>
    public required ShipCondition Condition { get; init; }

    /// <summary>The serial on the ship's hull plate, and what the relay's public registry says about it.</summary>
    public required SerialPlate Plate { get; init; }

    /// <summary>The escape pods the ship carried, and how many the crew launched.</summary>
    public EscapePods Escape { get; init; } = new(0, 0);

    /// <summary>The hand-written notes the previous owner left in the ship, which the seed alone never gives.</summary>
    public IReadOnlyList<Document> Notes { get; init; } = [];

    /// <summary>The ship's maintenance record and nav history, which every ship's computer keeps.</summary>
    public IReadOnlyList<Document> Logs => ShipRecords.Of(this);

    /// <summary>
    /// The logs and messages the crew left about <see cref="History"/>, in the same order, then the <see cref="Logs"/>
    /// and the <see cref="Notes"/>.
    /// </summary>
    public IReadOnlyList<Document> Documents =>
        [.. History.SelectMany(served => served.Documents), .. Logs, .. Notes];
}
