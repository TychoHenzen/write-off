using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped drop points sit in the bay, clear of each other, the hauler, its jaws and the spawn.</summary>
public sealed class DropPointsFileTests
{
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
    public static void SortingJson_DropPoints_ClearOfEachOther()
    {
        var pairs = Points.SelectMany((point, index) => Points.Skip(index + 1)
            .Where(other => Overlap(point.Box, other.Box))
            .Select(other => $"{point.Id} and {other.Id}"));

        Assert.Empty(pairs);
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

    private static bool Overlap(Box first, Box second)
    {
        var gap = Vector3.Abs(first.Center - second.Center) - ((first.Size + second.Size) / 2);
        return gap.X < 0 && gap.Y < 0 && gap.Z < 0;
    }
}
