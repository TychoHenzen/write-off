namespace WriteOff.Core.Generation;

/// <summary>Everything the builders need to know about the ship they put together.</summary>
internal sealed record HullPlan
{
    public required ShipStats Stats { get; init; }

    public required GeneratorTunables Tunables { get; init; }

    public required IReadOnlyList<Room> Rooms { get; init; }

    public MakerTunables Maker => this.Tunables.Makers.For(this.Stats.Maker);

    public float Thickness => this.Tunables.PlateThickness;

    public float DeckLevel => this.Tunables.DeckLevel;

    public float DeckBottom => DeckLevel - Thickness;

    /// <summary>The underside of the floor beams, under which the pipes run and the keel sits.</summary>
    public float FloorBottom => DeckBottom - Maker.FrameSize;

    public static HullPlan Of(GeneratedShip ship, GeneratorTunables tunables) => new HullPlan
    {
        Stats = ship.Stats,
        Tunables = tunables,
        Rooms = RoomLayout.Of(ship, tunables),
    };
}
