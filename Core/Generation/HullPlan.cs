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

    /// <summary>The rooms along the spine, front to back.</summary>
    public required IReadOnlyList<Room> Rooms { get; init; }

    /// <summary>The rooms of the pods beside the spine, each beside the room of the spine its host names.</summary>
    public required IReadOnlyList<Room> Pods { get; init; }

    /// <summary>The position in <see cref="Rooms"/> of the room each of <see cref="Pods"/> hangs beside.</summary>
    public required IReadOnlyList<int> Hosts { get; init; }

    /// <summary>The rooms along the spine, then those of the pods.</summary>
    public IReadOnlyList<Room> AllRooms => [.. this.Rooms, .. this.Pods];

    public MakerTunables Maker => this.Tunables.Makers.For(this.Stats.Maker);

    public float Thickness => this.Tunables.PlateThickness;

    public float DeckLevel => this.Tunables.DeckLevel;

    public float DeckBottom => DeckLevel - Thickness;

    /// <summary>The underside of the floor beams, under which the pipes run and the keel sits.</summary>
    public float FloorBottom => DeckBottom - Maker.FrameSize;

    public static HullPlan Of(GeneratedShip ship, GeneratorTunables tunables)
    {
        var rooms = RoomLayout.Of(ship, tunables);
        return new HullPlan
        {
            Seed = ship.Seed,
            Stats = ship.Stats,
            Crew = tunables.Crew.For(ship.Stats.Class).Of(ship.Seed),
            Tunables = tunables,
            Rooms = rooms,
            Pods = RoomLayout.Pods(ship, tunables, rooms),
            Hosts = [.. ship.Pods.Select(pod => pod.Host)],
        };
    }
}
