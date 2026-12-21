using System.Numerics;

namespace WriteOff.Core.Generation;

/// <summary>
/// The arrangement a seed gives a hauler: its length, its modules along the spine, front to back, and the pods beside
/// them.
/// </summary>
internal sealed record HaulerLayout
{
    // The noise points these rolls read, apart from every other seeded roll: the point (roll number, deal, 0).
    private const int LengthRoll = 0;
    private const int CargoPodRoll = 1;
    private const int CargoSideRoll = 2;
    private const int DrivePodRoll = 3;

    // ASSUMPTION: a hauler's cargo pods hang beside its first hold, at most one a side.
    private const int FirstHold = 2;
    private const int MostCargoPods = 2;

    public required float Length { get; init; }

    public required IReadOnlyList<ShipModule> Modules { get; init; }

    public required IReadOnlyList<SideModule> Pods { get; init; }

    // ASSUMPTION: every seventh seed gives a Class 1 hauler and every other seed a Class 2 hauler, because nothing yet
    // says how a seed picks its class. A Class 1 hauler carries nothing beside its spine.
    public static HaulerLayout Of(int seed, LayoutTunables tunables)
    {
        var small = seed % 7 == 0;
        var sizes = small ? tunables.ClassOne : tunables.ClassTwo;
        var size = sizes[Roll(sizes.Count, seed, tunables, LengthRoll)];
        var cargoPods = small ? [] : CargoPods(seed, tunables, size.Holds);
        var modules = Spine(size.Holds - cargoPods.Count);
        var drivePods = small ? [] : DrivePods(seed, tunables, modules.Length - 1);
        return new HaulerLayout { Length = size.Length, Modules = modules, Pods = [.. cargoPods, .. drivePods] };
    }

    // ASSUMPTION: at least one hold stays on the spine, midships, and the seed decides how many of the others move out
    // into pods.
    private static IReadOnlyList<SideModule> CargoPods(int seed, LayoutTunables tunables, int holds)
    {
        var pods = Roll(Math.Min(holds - 1, MostCargoPods) + 1, seed, tunables, CargoPodRoll);
        var side = Roll(2, seed, tunables, CargoSideRoll) == 0 ? PodSides.Port : PodSides.Starboard;
        return Beside(ModuleKind.Cargo, FirstHold, pods switch { 0 => PodSides.None, 1 => side, _ => PodSides.Both });
    }

    private static IReadOnlyList<SideModule> DrivePods(int seed, LayoutTunables tunables, int drive) => Beside(
        ModuleKind.Drive, drive, tunables.DrivePods[Roll(tunables.DrivePods.Count, seed, tunables, DrivePodRoll)]);

    private static IReadOnlyList<SideModule> Beside(ModuleKind kind, int host, PodSides sides) =>
        sides switch
        {
            PodSides.Port => [new(kind, host, -1)],
            PodSides.Starboard => [new(kind, host, 1)],
            PodSides.Both => [new(kind, host, -1), new(kind, host, 1)],
            _ => [],
        };

    private static ShipModule[] Spine(int holds) =>
    [
        new(ModuleKind.Bridge),
        new(ModuleKind.Quarters),
        .. Enumerable.Repeat(new ShipModule(ModuleKind.Cargo), holds),
        new(ModuleKind.Reactor),
        new(ModuleKind.Drive),
    ];

    private static int Roll(int count, int seed, LayoutTunables tunables, int number) =>
        SeedRoll.Below(count, seed, new Vector3(number, tunables.Roll, 0));
}
