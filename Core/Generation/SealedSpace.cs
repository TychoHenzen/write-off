using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Finds empty space that a set of walls shuts off from the outside.</summary>
internal static class SealedSpace
{
    // ASSUMPTION: box edges within a millimetre of each other touch. An edge is a centre plus or minus half a
    // size, so parts that touch in a ship file can differ by float error, and that would show as a gap.
    private const int EdgeDecimals = 3;

    private static readonly Cell[] Steps =
    [
        new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1),
    ];

    /// <summary>Whether the empty space around <paramref name="walls"/> has a pocket that no path leaves.</summary>
    public static bool Exists(IEnumerable<PartDefinition> walls)
    {
        var boxes = walls.Select(ExtentOf).ToList();
        var cuts = Enumerable.Range(0, 3).Select(axis => CutsAlong(boxes, axis)).ToList();
        var solid = boxes.SelectMany(box => Filled(box, cuts)).ToHashSet();
        var last = new Cell(cuts[0].Count, cuts[1].Count, cuts[2].Count);
        var outside = Flood(solid, last);
        return outside.Count + solid.Count < (last.X + 1) * (last.Y + 1) * (last.Z + 1);
    }

    private static Extent ExtentOf(PartDefinition wall) =>
        new(Snap(wall.Center - wall.Size / 2), Snap(wall.Center + wall.Size / 2));

    private static Vector3 Snap(Vector3 point) => new(
        MathF.Round(point.X, EdgeDecimals), MathF.Round(point.Y, EdgeDecimals), MathF.Round(point.Z, EdgeDecimals));

    private static List<float> CutsAlong(List<Extent> boxes, int axis) =>
        boxes.SelectMany(box => new[] { box.Low[axis], box.High[axis] }).Distinct().Order().ToList();

    // Cell k of an axis lies between cut k - 1 and cut k, so cell 0 and the last cell reach out to infinity.
    private static IEnumerable<Cell> Filled(Extent box, List<List<float>> cuts) =>
        from x in Between(cuts[0], box.Low.X, box.High.X)
        from y in Between(cuts[1], box.Low.Y, box.High.Y)
        from z in Between(cuts[2], box.Low.Z, box.High.Z)
        select new Cell(x, y, z);

    private static IEnumerable<int> Between(List<float> cuts, float low, float high) =>
        Enumerable.Range(cuts.IndexOf(low) + 1, cuts.IndexOf(high) - cuts.IndexOf(low));

    // Everything empty that a path through empty cells reaches from cell 0, 0, 0, which is outside every wall.
    private static HashSet<Cell> Flood(HashSet<Cell> solid, Cell last)
    {
        var reached = new HashSet<Cell> { new(0, 0, 0) };
        var frontier = new Queue<Cell>(reached);
        while (frontier.Count > 0)
        {
            foreach (var next in Neighbours(frontier.Dequeue(), last).Where(cell => !solid.Contains(cell)))
            {
                if (reached.Add(next))
                {
                    frontier.Enqueue(next);
                }
            }
        }

        return reached;
    }

    private static IEnumerable<Cell> Neighbours(Cell cell, Cell last) =>
        Steps.Select(step => new Cell(cell.X + step.X, cell.Y + step.Y, cell.Z + step.Z))
            .Where(next => Inside(next.X, last.X) && Inside(next.Y, last.Y) && Inside(next.Z, last.Z));

    private static bool Inside(int index, int last) => Math.Clamp(index, 0, last) == index;

    private readonly record struct Extent(Vector3 Low, Vector3 High);

    private readonly record struct Cell(int X, int Y, int Z);
}
