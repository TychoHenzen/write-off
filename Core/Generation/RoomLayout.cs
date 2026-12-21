namespace WriteOff.Core.Generation;

/// <summary>
/// Places a ship's modules front to back along Z, centred on the ship's origin. The bow and stern walls sit wholly
/// inside the end modules and a wall between two modules half in each. Behind the stern wall, the last module's
/// machinery still fits in the ship's length. A Class 2 hauler's other modules keep their own lengths and its cargo
/// holds share what is left, so a longer hauler has more hold. A Class 1 hauler is too short for that, so all its
/// modules share its length. A pod is as long as the module it hangs beside, its walls clear of the spine's, and stands
/// the pod gap out from that module's side.
/// </summary>
internal static class RoomLayout
{
    // Rooms are numbered by kind, so a room's id stays the same however many holds a ship has: the bridge is 1, the
    // quarters 2, the first hold 3, the reactor 4 and the drive 5, and each further hold takes the next number.
    private const int Kinds = 5;

    public static IReadOnlyList<Room> Of(GeneratedShip ship, GeneratorTunables tunables)
    {
        var shapes = ship.Modules.Select(module => tunables.Modules.For(module.Kind)).ToList();
        var lengths = Lengths(ship, shapes, tunables.Layout.MetresPerShare);
        var cuts = Enumerable.Range(0, shapes.Count + 1)
            .Select(count => lengths.Take(count).Sum() - (ship.Stats.Length / 2))
            .ToList();
        var frame = tunables.Makers.For(ship.Stats.Maker).FrameSize;
        var numbers = Numbers(ship.Modules);
        return ship.Modules
            .Select((module, at) => new Room
            {
                Index = at,
                Number = numbers[at],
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

    private static List<float> Lengths(
        GeneratedShip ship, IReadOnlyList<ModuleTunables> shapes, float metresPerShare)
    {
        if (ship.Stats.Class == ShipClass.One)
        {
            var perShare = ship.Stats.Length / shapes.Sum(shape => shape.LengthShare);
            return [.. shapes.Select(shape => shape.LengthShare * perShare)];
        }

        var fixedLengths = ship.Modules
            .Select((module, at) => module.Kind == ModuleKind.Cargo ? 0 : shapes[at].LengthShare * metresPerShare)
            .ToList();
        var holds = ship.Modules.Count(module => module.Kind == ModuleKind.Cargo);
        var hold = (ship.Stats.Length - fixedLengths.Sum()) / holds;
        return [.. ship.Modules.Select((module, at) => module.Kind == ModuleKind.Cargo ? hold : fixedLengths[at])];
    }

    private static List<int> Numbers(IReadOnlyList<ShipModule> modules)
    {
        var holds = 0;
        return
        [
            .. modules.Select(module => module.Kind switch
            {
                ModuleKind.Bridge => 1,
                ModuleKind.Quarters => 2,
                ModuleKind.Cargo => ++holds == 1 ? 3 : Kinds + holds - 1,
                ModuleKind.Reactor => 4,
                _ => Kinds,
            }),
        ];
    }

    /// <summary>The rooms of the ship's pods, which follow the <paramref name="spine"/> in their numbering.</summary>
    public static IReadOnlyList<Room> Pods(GeneratedShip ship, GeneratorTunables tunables, IReadOnlyList<Room> spine) =>
        [.. ship.Pods.Select((pod, at) => Pod(spine, tunables, pod, spine.Count + at))];

    private static Room Pod(IReadOnlyList<Room> spine, GeneratorTunables tunables, SideModule pod, int index)
    {
        var host = spine[pod.Host];
        var shape = tunables.Modules.ForPod(pod.Kind);
        var plate = tunables.PlateThickness;
        var apart = host.Outer + plate + tunables.Layout.PodGap + plate + ((shape.Width + host.FrameSize) / 2);
        return new Room
        {
            Index = index,
            Number = index + 1,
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
