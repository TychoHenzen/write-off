using System.Numerics;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>
/// Corvane Haulage: cheap steel haulers from the early or middle era, refitted again and again, so every one has a
/// module that another maker built bolted on somewhere.
/// </summary>
internal sealed record CorvaneStyle(ShipEra Period)
    : MakerStyle(ShipMaker.CorvaneHaulage, Period, new Material("ferrous"))
{
    // The noise points the refit reads, apart from every other seeded roll: the point (0, row, 0).
    private const int ModuleRow = 13;
    private const int MakerRow = 14;

    // ASSUMPTION: the maker of the refitted module is Halvorsen or Meridian, the two makers that built in Corvane's
    // eras, and any module of the spine may be the one, because the GDD says only "somewhere".
    private static readonly ShipMaker[] Donors = [ShipMaker.HalvorsenYards, ShipMaker.MeridianKinetic];

    public override IReadOnlyList<ShipModule> Refitted(IReadOnlyList<ShipModule> modules, int seed)
    {
        var at = SeedRoll.Below(modules.Count, seed, new Vector3(0, ModuleRow, 0));
        var donor = Donors[SeedRoll.Below(Donors.Length, seed, new Vector3(0, MakerRow, 0))];
        return [.. modules.Select((module, index) => index == at ? module with { Maker = donor } : module)];
    }

    // A Meridian module keeps its habit of a labelled breaker and valve where it joins the module in front of it, and
    // labels the pair in its reactor room too, so every fitting inside a Meridian module carries its stencil.
    public override IReadOnlyList<ShipFitting> Fittings(
        IReadOnlyList<ShipModule> modules, IReadOnlyList<SideModule> pods) =>
    [
        .. InReactor(modules).Select(fitting =>
            modules[fitting.Fore].Maker == ShipMaker.MeridianKinetic ? MeridianStyle.Labelled(fitting) : fitting),
        .. Enumerable.Range(1, modules.Count - 1)
            .Where(at => modules[at].Maker == ShipMaker.MeridianKinetic)
            .SelectMany(at => MeridianStyle.AtJoint(at - 1, at)),
    ];

    // The refitted module's own maker stencils the lines through it, so this covers the rest of the ship.
    public override string Stencil(NetworkKind network, ModuleKind module) => "";
}
