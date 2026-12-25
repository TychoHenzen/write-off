namespace WriteOff.Core.Generation;

/// <summary>What the modules of a role wear on the outside of the hull, so the role shows from afar.</summary>
public sealed record OutfitTunables
{
    /// <summary>The tanks that stand on both sides of a tank module's skin.</summary>
    public required TankTunables Tank { get; init; }

    /// <summary>The row of portholes along both sides of each deck of cabins.</summary>
    public required PortholeTunables Porthole { get; init; }

    /// <summary>The door in the aisle face of each cabin: its size, with its thickness along X.</summary>
    public required FittingTunables CabinDoor { get; init; }

    internal IEnumerable<string> Problems() =>
        Tank.Problems("outfit.tank")
            .Concat(Porthole.Problems("outfit.porthole"))
            .Concat(CabinDoor.Problems("outfit.cabin_door"));
}
