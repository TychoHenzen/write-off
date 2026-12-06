namespace WriteOff.Core.Generation;

/// <summary>
/// Shares a ship's length among its modules, front to back along Z, centred on the ship's origin. The bow and
/// stern walls sit wholly inside the end modules and a wall between two modules half in each. Behind the stern
/// wall, the last module's machinery still fits in the ship's length.
/// </summary>
internal static class RoomLayout
{
    public static IReadOnlyList<Room> Of(GeneratedShip ship, GeneratorTunables tunables)
    {
        var shapes = ship.Modules.Select(module => tunables.Modules.For(module.Kind)).ToList();
        var perShare = ship.Stats.Length / shapes.Sum(shape => shape.LengthShare);
        var cuts = Enumerable.Range(0, shapes.Count + 1)
            .Select(count => (shapes.Take(count).Sum(shape => shape.LengthShare) * perShare) - (ship.Stats.Length / 2))
            .ToList();
        var frame = tunables.Makers.For(ship.Stats.Maker).FrameSize;
        return ship.Modules
            .Select((module, at) => new Room
            {
                Index = at,
                Module = module,
                Shape = shapes[at],
                FrameSize = frame,
                Start = cuts[at],
                End = cuts[at + 1],
                Fore = cuts[at] + (at == 0 ? tunables.PlateThickness : tunables.PlateThickness / 2),
                Aft = cuts[at + 1] - (at + 1 < shapes.Count
                    ? tunables.PlateThickness / 2
                    : tunables.PlateThickness + shapes[at].SternDepth),
            })
            .ToList();
    }
}
