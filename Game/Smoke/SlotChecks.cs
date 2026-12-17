using System;
using System.Linq;
using Godot;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// Where the parts of the cargo net rest: the slots never share a place however many parts the net takes, the first
/// ones are the row nearest the pilot, and the ones in the net's own slots are inside its box.
/// </summary>
public static class SlotChecks
{
    // More parts than the net has slots for, to see that the ones past its last slot stack above it.
    private const int Parts = 40;

    // A part's slot is this many metres across a floor row, which the first slots fill from the pilot's side.
    private const int Row = 3;
    private const float Tolerance = 0.001f;

    /// <summary>Checks <see cref="NetFrame.SlotOf"/> for the first <see cref="Parts"/> parts.</summary>
    public static void ExpectSlotsApart()
    {
        var spots = Enumerable.Range(0, Parts).Select(NetFrame.SlotOf).ToList();
        var nearest = spots.SelectMany((spot, index) => spots.Skip(index + 1).Select(spot.DistanceTo)).Min();
        ExpectAbove(nearest, NetFrame.Cell - Tolerance, "how near two parts' slots are, in metres");
        var floor = spots.Take(Row * Row).Select(spot => spot.Z).Max();
        var apart = spots.Take(Row).Select(spot => Math.Abs(spot.Z - floor)).Max();
        ExpectBelow(apart, Tolerance, "how far the first slots are from the pilot's side, in metres");
        var half = Vector3.One * (NetFrame.Cell / 2);
        var inside = spots.Take(NetFrame.Slots).All(spot => NetFrame.Bounds.Encloses(new Aabb(spot - half, half * 2)));
        ExpectEqual(inside, true, "whether every slot of the net is inside the net's box");
    }
}
