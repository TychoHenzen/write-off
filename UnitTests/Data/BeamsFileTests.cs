using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped beams file loads, and its emitters and push fit the crater and its hauler.</summary>
public sealed class BeamsFileTests
{
    private const float Frame = 1f / 60;

    private static readonly BeamTunables Beams = DataFile.Load<BeamTunables>("beams.json");

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    private static readonly BeamSite Site = Bay.BeamSiteFor(ShipAssembly.Assemble(
        DataFile.Load<ShipDefinition>("hauler.json"),
        DataFile.Load<StructureTunables>("structure.json"),
        "hauler.json"));

    private static readonly IReadOnlyList<DropPoint> Points = DataFile.Load<SortingRules>("sorting.json").DropPoints;

    private static Box WorkArea => Beams.WorkArea(Site.Wreck);

    // A plate cut off the hauler's roof drifts up at 1 m/s. Past the work area's edge the beams turn it, carry it
    // back, and brake it so that it stops at the edge rather than swing back into the wreck.
    [Fact]
    [Trait("Example", "E3")]
    public static void BeamsJson_PlateDriftingOffTheRoof_ComesBackAndStopsAtTheWorkAreasEdge()
    {
        var top = WorkArea.Center.Y + (WorkArea.Size.Y / 2);
        var start = Site.Wreck.Center + new Vector3(0, Site.Wreck.Size.Y / 2, 0);
        var piece = new PieceMotion(start, Vector3.UnitY);
        var highest = start.Y;
        for (var step = 0; step < 60 * 60; step++)
        {
            var velocity = piece.Velocity + (Beams.PushOn(WorkArea, piece, Frame) * Frame);
            piece = new PieceMotion(piece.Center + (velocity * Frame), velocity);
            highest = MathF.Max(highest, piece.Center.Y);
        }

        Assert.True(highest > top + 1, $"The plate rose only to {highest}.");
        Assert.InRange(piece.Center.Y, top - 0.2f, top);
        Assert.True(piece.Velocity.Length() < 0.01f, $"The plate still moves at {piece.Velocity}.");
    }

    // The keel the beams hold is dug out too, and the dug-out space is a ball cut off by the floor, so a beam from a
    // dug-out head runs through open space all the way to the keel.
    [Fact]
    public static void BeamsJson_Emitters_ReachOutOfSolidRockIntoTheDugOutCrater()
    {
        var misplaced = Beams.Emitters.Where(arm => !CraterRock.Solid(arm.Foot) || !CraterRock.DugOut(arm.Head));

        Assert.Empty(misplaced);
    }

    // A piece comes to rest at the work area's edge, so an arm inside the area, or an arm or a beam across a drop
    // point, would stand in the way.
    [Fact]
    public static void BeamsJson_ArmsAndBeams_ClearOfTheWorkAreaAndTheDropPoints()
    {
        var holds = Beams.HoldPoints(Site.Clamp);

        var misplaced = Beams.Emitters.Where((arm, index) => Crosses(WorkArea, arm.Foot, arm.Head)
            || Points.Any(point => Crosses(point.Box, arm.Foot, arm.Head))
            || Points.Any(point => Crosses(point.Box, arm.Head, holds[index])));

        Assert.Empty(misplaced);
    }

    // Whether the box holds any point of the line, tried every quarter of a metre or closer.
    private static bool Crosses(Box box, Vector3 from, Vector3 to)
    {
        var steps = (int)MathF.Ceiling(Vector3.Distance(from, to) * 4);
        return Enumerable.Range(0, steps + 1).Any(step => box.Contains(Vector3.Lerp(from, to, step / (float)steps)));
    }
}
