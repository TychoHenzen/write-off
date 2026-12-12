namespace WriteOff.Core.Generation;

/// <summary>Everything the builders need to know about the ship they put together.</summary>
internal sealed record HullPlan
{
    /// <summary>The seed the ship was built from, which picks where its rooms' furniture stands.</summary>
    public required int Seed { get; init; }

    public required ShipStats Stats { get; init; }

    /// <summary>How many crew the ship carried, which sets how many bunks its quarters hold.</summary>
    public required int Crew { get; init; }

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
        Seed = ship.Seed,
        Stats = ship.Stats,
        Crew = tunables.Crew.For(ship.Stats.Class).Of(ship.Seed),
        Tunables = tunables,
        Rooms = RoomLayout.Of(ship, tunables),
    };
}
