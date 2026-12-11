using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>
/// Space cut into cells at every box edge on each axis. Cell k of an axis lies between cut k - 1 and cut k, so
/// cell 0 and the last cell reach out to infinity. One number names a cell: its place among all the cells, counted
/// from 0 with z running fastest, so the cells of one x and y stand side by side in an array of every cell.
/// </summary>
internal sealed class CellGrid
{
    private readonly float[] _x;
    private readonly float[] _y;
    private readonly float[] _z;
    private readonly Axis[] _axes;

    public CellGrid(List<Extent> boxes)
    {
        _x = CutsAlong(boxes, 0);
        _y = CutsAlong(boxes, 1);
        _z = CutsAlong(boxes, 2);
        var (high, deep) = (_y.Length + 1, _z.Length + 1);
        _axes = [new(high * deep, _x.Length + 1), new(deep, high), new(1, deep)];
    }

    public int CellCount => _axes[0].Stride * _axes[0].Count;

    /// <summary>The x, y and z axes, in that order.</summary>
    public ReadOnlySpan<Axis> Axes => _axes;

    /// <summary>The cells inside <paramref name="box"/>, as one run along z for each x and y the box spans.</summary>
    public IEnumerable<Run> RunsIn(Extent box)
    {
        var wide = Between(_x, box.Low.X, box.High.X);
        var high = Between(_y, box.Low.Y, box.High.Y);
        var deep = Between(_z, box.Low.Z, box.High.Z);
        return from x in Enumerable.Range(wide.Start, wide.Length)
               from y in Enumerable.Range(high.Start, high.Length)
               select deep with { Start = (x * _axes[0].Stride) + (y * _axes[1].Stride) + deep.Start };
    }

    /// <summary>The space of a cell between two cuts on every axis, which no outer cell is.</summary>
    public Box BoundsOf(int cell)
    {
        var (x, y, z) = (_axes[0].Along(cell), _axes[1].Along(cell), _axes[2].Along(cell));
        return Box.Around([new Vector3(_x[x - 1], _y[y - 1], _z[z - 1]), new Vector3(_x[x], _y[y], _z[z])]);
    }

    private static float[] CutsAlong(List<Extent> boxes, int axis) =>
        [.. boxes.SelectMany(box => new[] { box.Low[axis], box.High[axis] }).Distinct().Order()];

    // The cells of one axis between two of its cuts: the first lies past the low cut, the last ends at the high one.
    private static Run Between(float[] cuts, float low, float high) =>
        new(Array.IndexOf(cuts, low) + 1, Array.IndexOf(cuts, high) - Array.IndexOf(cuts, low));

    public readonly record struct Extent(Vector3 Low, Vector3 High);

    /// <summary>Cells that follow one another, the first of them at <paramref name="Start"/>.</summary>
    public readonly record struct Run(int Start, int Length);

    /// <summary>
    /// One axis of the grid. It has <paramref name="Count"/> cells along it, and the numbers of two cells that touch
    /// across it are <paramref name="Stride"/> apart.
    /// </summary>
    public readonly record struct Axis(int Stride, int Count)
    {
        /// <summary>How far along this axis <paramref name="cell"/> lies, counted in cells from 0.</summary>
        public int Along(int cell) => cell / this.Stride % this.Count;
    }
}
