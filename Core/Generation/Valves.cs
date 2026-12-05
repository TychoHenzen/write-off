using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>A valve under the fuel pipe where it passes from one module into the next.</summary>
internal static class Valves
{
    public static void Add(ShipDraft draft, HullPlan plan, FittingMount mount)
    {
        var rear = plan.Rooms[mount.Fitting.Aft];
        var fuel = plan.Tunables.Lines.Fuel;
        var size = plan.Tunables.Fittings.Valve.Size;
        var top = plan.FloorBottom - fuel.Size;
        var low = new Vector3(fuel.Offset - (size.X / 2), top - size.Y, rear.Start - (size.Z / 2));
        var part = Stock.Part(PartKind.Component, mount.Id, Box.Around([low, low + size]));
        draft.Add(part with { Materials = plan.Tunables.Fittings.Valve.Materials, Look = "valve" });
        foreach (var room in new[] { plan.Rooms[mount.Fitting.Fore], rear })
        {
            draft.Join(JointKind.Bolt, Pipes.Id(NetworkKind.Fuel, room), mount.Id);
        }
    }
}
