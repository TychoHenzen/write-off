using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped drop points sit in the bay, well apart, and clear of the hauler, its jaws and the spawn.</summary>
public sealed class DropPointsFileTests
{
    // The open space, in metres, between any two drop points, so each box reads on its own from across the bay and
    // the player can fly between any two of them.
    private const float OpenSpace = 6;

    private static readonly IReadOnlyList<DropPoint> Points = DataFile.Load<SortingRules>("sorting.json").DropPoints;

    private static readonly BayLayout Bay = DataFile.Load<BayLayout>("bay.json");

    private static readonly StructureGraph Hauler = ShipAssembly.Assemble(
        DataFile.Load<ShipDefinition>("hauler.json"),
        DataFile.Load<StructureTunables>("structure.json"),
        "hauler.json");

    [Fact]
    public static void SortingJson_DropPoints_InsideTheInterior()
    {
        var half = Bay.InteriorSize / 2;

        var outside = Points.Where(point => Vector3.Max(Reach(point.Box), half) != half).Select(point => point.Id);

        Assert.Empty(outside);
    }

    [Fact]
    public static void SortingJson_DropPoints_OpenSpaceBetweenEachPair()
    {
        var crowded = Points.SelectMany((point, index) => Points.Skip(index + 1)
            .Where(other => Gap(point.Box, other.Box) < OpenSpace)
            .Select(other => $"{point.Id} and {other.Id}"));

        Assert.Empty(crowded);
    }

    [Fact]
    public static void SortingJson_DropPoints_ClearOfTheHaulerAndItsJaws()
    {
        var keel = Hauler.Part(Hauler.Keel).Shape.Bounds();
        var blockers = Bay.JawsAround(keel).Append(Hull()).ToList();

        var blocked = Points.Where(point => blockers.Any(box => Overlap(point.Box, box))).Select(point => point.Id);

        Assert.Empty(blocked);
    }

    [Fact]
    public static void SortingJson_DropPoints_ClearOfThePlayerSpawn() =>
        Assert.DoesNotContain(Points, point => point.Box.Contains(Bay.PlayerSpawn));

    /// <summary>The box round the hauler at the ship origin, in the bay frame.</summary>
    private static Box Hull()
    {
        var corners = Hauler.Parts.SelectMany(part => part.Shape.Corners()).Select(corner => corner + Bay.ShipOrigin);
        var min = corners.Aggregate(Vector3.Min);
        var max = corners.Aggregate(Vector3.Max);
        return new Box((min + max) / 2, max - min);
    }

    /// <summary>How far the box reaches from the bay's centre along each axis.</summary>
    private static Vector3 Reach(Box box) => Vector3.Abs(box.Center) + (box.Size / 2);

    private static bool Overlap(Box first, Box second) => Gap(first, second) < 0;

    /// <summary>
    /// The widest gap between the boxes along any one axis, negative when they overlap. The true distance between them
    /// is never less.
    /// </summary>
    private static float Gap(Box first, Box second)
    {
        var gaps = Vector3.Abs(first.Center - second.Center) - ((first.Size + second.Size) / 2);
        return MathF.Max(gaps.X, MathF.Max(gaps.Y, gaps.Z));
    }
}
