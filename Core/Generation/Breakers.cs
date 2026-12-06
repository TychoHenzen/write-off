using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>A breaker, clipped to the power cable and bolted to the wall behind it.</summary>
internal static class Breakers
{
    public static void Add(ShipDraft draft, HullPlan plan, FittingMount mount)
    {
        var site = mount.Fitting.AtJoint
            ? BreakerSites.BehindDoorway(plan, mount.Fitting)
            : BreakerSites.InModule(plan, mount.Fitting);
        var part = Stock.Part(PartKind.Component, mount.Id, site.Box);
        var materials = plan.Tunables.Fittings.Breaker.Materials;
        var signs = mount.Signs(site.LabelAt, site.LabelFacing);
        draft.Add(part with { Materials = materials, Look = "breaker", Signs = signs });
        draft.Join(JointKind.Clip, site.Cable, mount.Id);
        draft.Seam(JointKind.Bolt, site.Wall, mount.Id);
    }
}
