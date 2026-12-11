namespace WriteOff.Core.Generation;

/// <summary>The state a generated ship's years left it in, which a scanner reads from outside.</summary>
public sealed record ShipCondition
{
    /// <summary>How long ago the ship was built, in years.</summary>
    public required float Age { get; init; }

    /// <summary>The power still flowing aboard, in kilowatts, which a scanner reads as its power signature.</summary>
    public required float Power { get; init; }

    /// <summary>The air in each module's room, in the order of <see cref="GeneratedShip.Modules"/>.</summary>
    public required IReadOnlyList<RoomAir> Rooms { get; init; }
}
