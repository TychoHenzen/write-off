using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>Halvorsen Yards: heavy early steel, with a stencilled fuel main under the cargo deck.</summary>
internal sealed record HalvorsenStyle()
    : MakerStyle(ShipMaker.HalvorsenYards, ShipEra.Early, new Material("ferrous"))
{
    // ASSUMPTION: Halvorsen puts one breaker and one valve inside the reactor room, away from every joint, because
    // only Meridian's joints are stated and nothing yet says how many fittings a ship has.
    public override IReadOnlyList<ShipFitting> Fittings(
        IReadOnlyList<ShipModule> modules, IReadOnlyList<SideModule> pods)
    {
        var reactor = Enumerable.Range(0, modules.Count).Single(at => modules[at].Kind == ModuleKind.Reactor);
        return [new(FittingKind.Breaker, reactor, reactor), new(FittingKind.Valve, reactor, reactor)];
    }

    // ASSUMPTION: only the fuel main under the cargo deck is stencilled, where Halvorsen's one stated habit runs.
    public override string Stencil(NetworkKind network, ModuleKind module) =>
        network == NetworkKind.Fuel && module == ModuleKind.Cargo ? "FUEL" : "";
}
