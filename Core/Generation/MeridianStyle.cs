using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>Meridian Kinetic: middle-era aluminium, with a labelled breaker and valve at every module joint.</summary>
internal sealed record MeridianStyle()
    : MakerStyle(ShipMaker.MeridianKinetic, ShipEra.Middle, new Material("light_alloy"))
{
    public override IReadOnlyList<ShipFitting> Fittings(IReadOnlyList<ShipModule> modules) =>
        [.. Enumerable.Range(1, modules.Count - 1).SelectMany(AtJoint)];

    public override string Stencil(NetworkKind network, ModuleKind module) => "";

    private static ShipFitting[] AtJoint(int rear) =>
        [Labelled(FittingKind.Breaker, rear), Labelled(FittingKind.Valve, rear)];

    private static ShipFitting Labelled(FittingKind kind, int rear) =>
        new ShipFitting(kind, rear - 1, rear) { Label = kind.ToString().ToUpperInvariant() };
}
