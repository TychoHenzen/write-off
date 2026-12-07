using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Finds empty space that a set of walls shuts off from the outside.</summary>
internal static class SealedSpace
{
    // ASSUMPTION: box edges within a millimetre of each other touch. An edge is a centre plus or minus half a
    // size, so parts that touch in a ship file can differ by float error, and that would show as a gap.
    private const int EdgeDecimals = 3;

    /// <summary>Whether the empty space around <paramref name="walls"/> has a pocket that no path leaves.</summary>
    public static bool Exists(IEnumerable<PartDefinition> walls)
    {
        var boxes = walls.Select(ExtentOf).ToList();
        var grid = new Grid(boxes);
        var solid = boxes.SelectMany(grid.CellsIn).ToHashSet();
        var outside = Flood(solid, grid);
        return outside.Count + solid.Count < grid.CellCount;
    }

    private static Extent ExtentOf(PartDefinition wall) =>
        new(Snap(wall.Center - wall.Size / 2), Snap(wall.Center + wall.Size / 2));

    private static Vector3 Snap(Vector3 point) => new(
        MathF.Round(point.X, EdgeDecimals), MathF.Round(point.Y, EdgeDecimals), MathF.Round(point.Z, EdgeDecimals));

    // Everything empty that a path through empty cells reaches from cell 0, 0, 0, which is outside every wall.
    private static HashSet<Cell> Flood(HashSet<Cell> solid, Grid grid)
    {
        var reached = new HashSet<Cell> { new(0, 0, 0) };
        var frontier = new Queue<Cell>(reached);
        while (frontier.Count > 0)
        {
            foreach (var next in grid.Neighbours(frontier.Dequeue()).Where(cell => !solid.Contains(cell)))
            {
                if (reached.Add(next))
                {
                    frontier.Enqueue(next);
                }
            }
        }

        return reached;
    }

    private readonly record struct Extent(Vector3 Low, Vector3 High);

    private readonly record struct Cell(int X, int Y, int Z);

    /// <summary>
    /// Space cut into cells at every box edge on each axis. Cell k of an axis lies between cut k - 1 and cut k, so
    /// cell 0 and the last cell reach out to infinity.
    /// </summary>
    private sealed class Grid
    {
        private static readonly Cell[] Steps =
        [
            new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1),
        ];

        private readonly List<float> _x;
        private readonly List<float> _y;
        private readonly List<float> _z;

        public Grid(List<Extent> boxes)
        {
            _x = CutsAlong(boxes, 0);
            _y = CutsAlong(boxes, 1);
            _z = CutsAlong(boxes, 2);
        }

        public int CellCount => (_x.Count + 1) * (_y.Count + 1) * (_z.Count + 1);

        public IEnumerable<Cell> CellsIn(Extent box) =>
            from x in Between(_x, box.Low.X, box.High.X)
            from y in Between(_y, box.Low.Y, box.High.Y)
            from z in Between(_z, box.Low.Z, box.High.Z)
            select new Cell(x, y, z);

        public IEnumerable<Cell> Neighbours(Cell cell) =>
            Steps.Select(step => new Cell(cell.X + step.X, cell.Y + step.Y, cell.Z + step.Z))
                .Where(next => Inside(next.X, _x.Count) && Inside(next.Y, _y.Count) && Inside(next.Z, _z.Count));

        private static List<float> CutsAlong(List<Extent> boxes, int axis) =>
            boxes.SelectMany(box => new[] { box.Low[axis], box.High[axis] }).Distinct().Order().ToList();

        private static IEnumerable<int> Between(List<float> cuts, float low, float high) =>
            Enumerable.Range(cuts.IndexOf(low) + 1, cuts.IndexOf(high) - cuts.IndexOf(low));

        private static bool Inside(int index, int last) => Math.Clamp(index, 0, last) == index;
    }
}
