using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// A valve under the fuel pipe: where the pipe passes from one module into the next, or halfway along one module. At a
/// pod's clamp it sits under the pipe that feeds the pod, halfway across the gap.
/// </summary>
internal static class Valves
{
    public static void Add(ShipDraft draft, HullPlan plan, FittingMount mount)
    {
        if (mount.Fitting.Aft >= plan.Rooms.Count)
        {
            AtPod(draft, plan, mount);
            return;
        }

        var rear = plan.Rooms[mount.Fitting.Aft];
        var fuel = plan.Tunables.Lines.Fuel;
        var size = plan.Tunables.Fittings.Valve.Size;
        var along = mount.Fitting.AtJoint ? rear.Start : rear.MiddleBay.Middle;
        var top = plan.FloorBottom - fuel.Size;
        Hang(draft, plan, mount, new Vector3(fuel.Offset, top, along));
        foreach (var room in new[] { plan.Rooms[mount.Fitting.Fore], rear }.Distinct())
        {
            draft.Join(JointKind.Bolt, Pipes.Id(NetworkKind.Fuel, room), mount.Id);
        }
    }

    private static void AtPod(ShipDraft draft, HullPlan plan, FittingMount mount)
    {
        var clamp = PodClamp.Of(plan, mount.Fitting.Aft - plan.Rooms.Count);
        var line = plan.Tunables.Lines.For(clamp.Network);
        var across = clamp.Side * (clamp.HostFace + (plan.Tunables.Layout.PodGap / 2));
        Hang(draft, plan, mount, new Vector3(across, plan.FloorBottom - line.Size, clamp.PipeZ));
        draft.Join(JointKind.Bolt, clamp.PipeFeed, mount.Id);
    }

    // The valve and its label, with the middle of its top at the point given.
    private static void Hang(ShipDraft draft, HullPlan plan, FittingMount mount, Vector3 top)
    {
        var size = plan.Tunables.Fittings.Valve.Size;
        var low = top - new Vector3(size.X / 2, size.Y, size.Z / 2);
        var part = Stock.Part(PartKind.Component, mount.Id, Box.Around([low, low + size]));
        var signs = mount.Signs(top - (Vector3.UnitY * size.Y * 1.5f), SignFacing.Tag);
        var materials = plan.Tunables.Fittings.Valve.Materials;
        draft.Add(part with { Materials = materials, Look = "valve", Signs = signs });
    }
}
