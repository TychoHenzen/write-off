using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>Which ship the bay builds and how big its pieces are, read from <c>Data/generator.json</c>.</summary>
public sealed record GeneratorTunables : ITunables
{
    /// <summary>The seed of the ship the bay builds.</summary>
    public required int Seed { get; init; }

    /// <summary>The height of the top of the deck in the ship's frame, in metres.</summary>
    public required float DeckLevel { get; init; }

    /// <summary>The thickness of every plate and wall, in metres.</summary>
    public required float PlateThickness { get; init; }

    /// <summary>How far each bolt sits in from the ends of the seam it holds, in metres.</summary>
    public required float BoltInset { get; init; }

    /// <summary>How far a room's name floats above its roof, in metres.</summary>
    public required float SignLift { get; init; }

    /// <summary>
    /// How far a thing on a room's deck moves along the room from its kit's place, in metres, at most and either way.
    /// </summary>
    public required float FurnitureMove { get; init; }

    public required KeelTunables Keel { get; init; }

    public required DoorTunables Door { get; init; }

    public required AirlockTunables Airlock { get; init; }

    /// <summary>
    /// How wide the player's suit is, in metres. Only an opening wider than this lets the suit into a room.
    /// </summary>
    public required float SuitWidth { get; init; }

    /// <summary>How many ships in a row may break a rule before the generator gives up.</summary>
    public required int MaxRejects { get; init; }

    /// <summary>How many seeds the batch preview shows.</summary>
    public required int BatchSize { get; init; }

    /// <summary>
    /// How many seeds the batch preview looks through, from the first seed up, when it is asked for the ships of one
    /// role.
    /// </summary>
    public required int BatchScan { get; init; }

    /// <summary>How many crew each size class of ship carried.</summary>
    public required CrewSetTunables Crew { get; init; }

    /// <summary>The span of conditions that a generated ship's components are rolled from, from 0 to 1.</summary>
    public required SpanTunables PartCondition { get; init; }

    public required MakerSetTunables Makers { get; init; }

    public required ModuleSetTunables Modules { get; init; }

    /// <summary>The roles, how common each is and the module list each one builds.</summary>
    public required RoleSetTunables Roles { get; init; }

    /// <summary>The lengths, the cargo holds and the pods of haulers.</summary>
    public required LayoutTunables Layout { get; init; }

    public required LineSetTunables Lines { get; init; }

    public required FittingSetTunables Fittings { get; init; }

    /// <summary>The tanks and portholes that show a role on the outside of the hull.</summary>
    public required OutfitTunables Outfit { get; init; }

    public required HistoryTunables History { get; init; }

    /// <summary>Who a ship's crew were and which of them stayed aboard.</summary>
    public required RemainsTunables Remains { get; init; }

    /// <summary>The serial plate on a hauler's hull, and what the relay's public registry says about it.</summary>
    public required RegistryTunables Registry { get; init; }

    /// <summary>
    /// The prices and the band that decide whether a ship is worth too much or too little. ASSUMPTION: the prices are
    /// starting figures, because the real prices come with the economy (#60).
    /// </summary>
    public required ValueTunables Value { get; init; }

    public IEnumerable<string> Problems() => GeneratorChecks.Problems(this);
}
