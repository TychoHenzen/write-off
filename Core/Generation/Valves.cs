using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// A valve under the fuel pipe: where the pipe passes from one module into the next, or halfway along one module.
/// </summary>
internal static class Valves
{
    public static void Add(ShipDraft draft, HullPlan plan, FittingMount mount)
    {
        var rear = plan.Rooms[mount.Fitting.Aft];
        var fuel = plan.Tunables.Lines.Fuel;
        var size = plan.Tunables.Fittings.Valve.Size;
        var along = mount.Fitting.AtJoint ? rear.Start : rear.MiddleBay.Middle;
        var top = plan.FloorBottom - fuel.Size;
        var low = new Vector3(fuel.Offset - (size.X / 2), top - size.Y, along - (size.Z / 2));
        var part = Stock.Part(PartKind.Component, mount.Id, Box.Around([low, low + size]));
        var signs = mount.Signs(new Vector3(fuel.Offset, low.Y - (size.Y / 2), along), SignFacing.Tag);
        var materials = plan.Tunables.Fittings.Valve.Materials;
        draft.Add(part with { Materials = materials, Look = "valve", Signs = signs });
        foreach (var room in new[] { plan.Rooms[mount.Fitting.Fore], rear }.Distinct())
        {
            draft.Join(JointKind.Bolt, Pipes.Id(NetworkKind.Fuel, room), mount.Id);
        }
    }
}
