namespace WriteOff.Core.Generation;

/// <summary>
/// Places a ship's modules front to back along Z, centred on the ship's origin. The bow and stern walls sit wholly
/// inside the end modules and a wall between two modules half in each. Behind the stern wall, the last module's
/// machinery still fits in the ship's length. A pod is as long as the module it hangs beside, its walls clear of the
/// spine's, and stands the pod gap out from that module's side.
/// </summary>
internal static class RoomLayout
{
    public static IReadOnlyList<Room> Of(GeneratedShip ship, GeneratorTunables tunables)
    {
        var lengths = SpineMeasures.Lengths(ship, tunables);
        var cuts = Enumerable.Range(0, lengths.Count + 1)
            .Select(count => lengths.Take(count).Sum() - (ship.Stats.Length / 2))
            .ToList();
        var maker = tunables.Makers.For(ship.Stats.Maker);
        var numbers = SpineMeasures.Numbers(ship.Modules);
        var plate = tunables.PlateThickness;
        return ship.Modules
            .Select((module, at) => new Room
            {
                Index = at,
                Number = numbers[at],
                Module = module,
                Shape = tunables.Modules.For(module.Kind),
                FrameSize = maker.FrameSize,
                Start = cuts[at],
                End = cuts[at + 1],
                Fore = cuts[at] + (at == 0 ? plate : plate / 2),
                Aft = cuts[at + 1] - (at + 1 < lengths.Count
                    ? plate / 2
                    : plate + tunables.Modules.For(module.Kind).SternDepth),
            })
            .Select(room => Plated(room, maker, tunables))
            .ToList();
    }

    /// <summary>The rooms of the ship's pods, which follow the <paramref name="spine"/> in their numbering.</summary>
    public static IReadOnlyList<Room> Pods(GeneratedShip ship, GeneratorTunables tunables, IReadOnlyList<Room> spine) =>
    [
        .. ship.Pods
            .Select((pod, at) => Pod(pod, spine[pod.Host], tunables) with
            {
                Index = spine.Count + at,
                Number = spine.Count + at + 1,
            })
            .Select(room => Plated(room, tunables.Makers.For(ship.Stats.Maker), tunables)),
    ];

    // A hold too long for its module's bays gets more of them, so it gains rings and not heavier plates. Its widest
    // plates are the roof and the side walls, and a plate is as heavy as its face is large.
    private static Room Plated(Room room, MakerTunables maker, GeneratorTunables tunables)
    {
        if (room.Module.Kind != ModuleKind.Cargo)
        {
            return room;
        }

        var floorBottom = tunables.DeckLevel - tunables.PlateThickness - maker.FrameSize;
        var widest = MathF.Max(2 * room.Outer, room.RoofTop - floorBottom);
        var mass = (room.End - room.Start) * widest * (float)maker.PlateMassPerSquareMetre;
        var bays = (int)MathF.Ceiling(mass / tunables.Layout.HeaviestHoldPlate);
        return room with { Shape = room.Shape with { Bays = Math.Max(room.Shape.Bays, bays) } };
    }

    // Its index and number are left for the caller, which knows where it falls among the pods.
    private static Room Pod(SideModule pod, Room host, GeneratorTunables tunables)
    {
        var shape = tunables.Modules.ForPod(pod.Kind);
        var plate = tunables.PlateThickness;
        var apart = host.Outer + plate + tunables.Layout.PodGap + plate + ((shape.Width + host.FrameSize) / 2);
        return new Room
        {
            Index = 0,
            Number = 0,
            Module = new ShipModule(pod.Kind),
            Shape = shape,
            FrameSize = host.FrameSize,
            Start = host.Start,
            End = host.End,
            Fore = host.Fore,
            Aft = host.Aft,
            Across = pod.Side * apart,
        };
    }
}
