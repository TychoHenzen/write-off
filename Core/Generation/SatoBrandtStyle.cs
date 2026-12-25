using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>Sato-Brandt: late polymer-composite ships that hide their junction boxes behind the ceiling trim.</summary>
internal sealed record SatoBrandtStyle()
    : MakerStyle(ShipMaker.SatoBrandt, ShipEra.Late, new Material("polymer"))
{
    public override bool HidesJunctions => true;

    // ASSUMPTION: Sato-Brandt puts its one breaker and valve in the reactor room like Halvorsen, because the GDD
    // states only its hidden junction boxes.
    public override IReadOnlyList<ShipFitting> Fittings(
        IReadOnlyList<ShipModule> modules, IReadOnlyList<SideModule> pods) => InReactor(modules);

    public override string Stencil(NetworkKind network, ModuleKind module) => "";
}
