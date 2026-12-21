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
    private const int DriveRoll = 3;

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
        var (small, deal) = (seed % 7 == 0, new Deal(seed, tunables.Roll));
        var sizes = small ? tunables.ClassOne : tunables.ClassTwo;
        var size = sizes[deal.Below(sizes.Count, LengthRoll)];
        var cargoPods = small ? [] : CargoPods(deal, size.Holds);
        var modules = Spine(size.Holds - cargoPods.Count);
        var drivePods = small ? [] : Beside(
            ModuleKind.Drive, modules.Length - 1, tunables.DrivePods[deal.Below(tunables.DrivePods.Count, DriveRoll)]);
        return new HaulerLayout { Length = size.Length, Modules = modules, Pods = [.. cargoPods, .. drivePods] };
    }

    // ASSUMPTION: at least one hold stays on the spine, midships, and the seed decides how many of the others move out
    // into pods.
    private static IReadOnlyList<SideModule> CargoPods(Deal deal, int holds)
    {
        var pods = deal.Below(Math.Min(holds - 1, MostCargoPods) + 1, CargoPodRoll);
        var side = deal.Below(2, CargoSideRoll) == 0 ? PodSides.Port : PodSides.Starboard;
        return Beside(ModuleKind.Cargo, FirstHold, pods switch { 0 => PodSides.None, 1 => side, _ => PodSides.Both });
    }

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

    // The seeded choices of one seed within the deal the tunables name.
    private readonly record struct Deal(int Seed, int Number)
    {
        public int Below(int count, int roll) => SeedRoll.Below(count, this.Seed, new Vector3(roll, this.Number, 0));
    }
}
