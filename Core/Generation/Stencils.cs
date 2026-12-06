using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// A word stencilled flat along a pipe, halfway along each bay of its room and so clear of the floor beams: on top,
/// where a channel in the deck shows it from inside, and underneath, for a player below the ship.
/// </summary>
internal static class Stencils
{
    public static IReadOnlyList<PartSign> On(HullPlan plan, LineStretch stretch, string word)
    {
        if (word.Length == 0)
        {
            return [];
        }

        var line = plan.Tunables.Lines.For(stretch.Network);
        var lift = plan.Thickness / 2;
        var (top, bottom) = (plan.FloorBottom + lift, plan.FloorBottom - line.Size - lift);
        return [.. stretch.Room.Bays.SelectMany(bay => new PartSign[]
        {
            new(word, new Vector3(line.Offset, top, bay.Middle), SignFacing.Topside),
            new(word, new Vector3(line.Offset, bottom, bay.Middle), SignFacing.Underside),
        })];
    }
}
