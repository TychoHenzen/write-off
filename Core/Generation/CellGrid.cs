using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>
/// Space cut into cells at every box edge on each axis. Cell k of an axis lies between cut k - 1 and cut k, so
/// cell 0 and the last cell reach out to infinity.
/// </summary>
internal sealed class CellGrid
{
    private static readonly Cell[] Steps =
    [
        new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1),
    ];

    private readonly List<float> _x;
    private readonly List<float> _y;
    private readonly List<float> _z;

    public CellGrid(List<Extent> boxes)
    {
        _x = CutsAlong(boxes, 0);
        _y = CutsAlong(boxes, 1);
        _z = CutsAlong(boxes, 2);
    }

    public int CellCount => (_x.Count + 1) * (_y.Count + 1) * (_z.Count + 1);

    /// <summary>Where a cell stands among all <see cref="CellCount"/> of them, counted from 0.</summary>
    public int IndexOf(Cell cell) => (((cell.X * (_y.Count + 1)) + cell.Y) * (_z.Count + 1)) + cell.Z;

    public IEnumerable<Cell> Cells =>
        from x in Enumerable.Range(0, _x.Count + 1)
        from y in Enumerable.Range(0, _y.Count + 1)
        from z in Enumerable.Range(0, _z.Count + 1)
        select new Cell(x, y, z);

    public IEnumerable<Cell> CellsIn(Extent box) =>
        from x in Between(_x, box.Low.X, box.High.X)
        from y in Between(_y, box.Low.Y, box.High.Y)
        from z in Between(_z, box.Low.Z, box.High.Z)
        select new Cell(x, y, z);

    // A plain loop, because a query built for every one of a hauler's cells took most of a docking's pause.
    public IEnumerable<Cell> Neighbours(Cell cell)
    {
        foreach (var step in Steps)
        {
            var next = new Cell(cell.X + step.X, cell.Y + step.Y, cell.Z + step.Z);
            if (Inside(next.X, _x.Count) && Inside(next.Y, _y.Count) && Inside(next.Z, _z.Count))
            {
                yield return next;
            }
        }
    }

    /// <summary>The space of a cell between two cuts on every axis, which no outer cell is.</summary>
    public Box BoundsOf(Cell cell) => Box.Around(
    [
        new Vector3(_x[cell.X - 1], _y[cell.Y - 1], _z[cell.Z - 1]),
        new Vector3(_x[cell.X], _y[cell.Y], _z[cell.Z]),
    ]);

    private static List<float> CutsAlong(List<Extent> boxes, int axis) =>
        boxes.SelectMany(box => new[] { box.Low[axis], box.High[axis] }).Distinct().Order().ToList();

    private static IEnumerable<int> Between(List<float> cuts, float low, float high) =>
        Enumerable.Range(cuts.IndexOf(low) + 1, cuts.IndexOf(high) - cuts.IndexOf(low));

    private static bool Inside(int index, int last) => Math.Clamp(index, 0, last) == index;

    public readonly record struct Extent(Vector3 Low, Vector3 High);

    public readonly record struct Cell(int X, int Y, int Z);
}
