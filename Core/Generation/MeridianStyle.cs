using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>Meridian Kinetic: middle-era aluminium, with a labelled breaker and valve at every module joint.</summary>
internal sealed record MeridianStyle()
    : MakerStyle(ShipMaker.MeridianKinetic, ShipEra.Middle, new Material("light_alloy"))
{
    // A pod's clamp is a module joint too.
    public override IReadOnlyList<ShipFitting> Fittings(
        IReadOnlyList<ShipModule> modules, IReadOnlyList<SideModule> pods) =>
        [
            .. Enumerable.Range(1, modules.Count - 1).SelectMany(rear => AtJoint(rear - 1, rear)),
            .. pods.SelectMany((pod, at) => AtJoint(pod.Host, modules.Count + at)),
        ];

    public override string Stencil(NetworkKind network, ModuleKind module) => "";

    /// <summary>The labelled breaker and valve where module <paramref name="fore"/> meets <paramref name="aft"/>.
    /// </summary>
    internal static ShipFitting[] AtJoint(int fore, int aft) =>
        [Labelled(FittingKind.Breaker, fore, aft), Labelled(FittingKind.Valve, fore, aft)];

    private static ShipFitting Labelled(FittingKind kind, int fore, int aft) =>
        Labelled(new ShipFitting(kind, fore, aft));

    /// <summary>The fitting with its kind stencilled on it, the way Meridian marks every one.</summary>
    internal static ShipFitting Labelled(ShipFitting fitting) =>
        fitting with { Label = fitting.Kind.ToString().ToUpperInvariant() };
}
