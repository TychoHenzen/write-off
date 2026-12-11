using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Finds empty space that a set of walls shuts off from the outside.</summary>
internal static class SealedSpace
{
    // ASSUMPTION: box edges within a millimetre of each other touch. An edge is a centre plus or minus half a
    // size, so parts that touch in a ship file can differ by float error, and that would show as a gap.
    private const int EdgeDecimals = 3;

    /// <summary>
    /// The pieces of empty space around <paramref name="walls"/> that a suit <paramref name="suitWidth"/> metres
    /// across can be in but cannot leave, empty when there are none.
    /// </summary>
    public static IReadOnlyList<Box> Within(IEnumerable<PartDefinition> walls, float suitWidth)
    {
        // Walls grown by half the suit's width leave the places its middle can be, so an opening no wider than the
        // suit closes. ASSUMPTION: the suit is a cube here, which passes every straight opening a ball its width
        // does and is only stricter around corners.
        var boxes = walls.Select(wall => ExtentOf(wall with { Size = wall.Size + new Vector3(suitWidth) })).ToList();
        var grid = new CellGrid(boxes);

        // A cell is closed once it is a grown wall's or the flood has reached it, so what stays open is shut off. A
        // flat array, because a hauler has hundreds of thousands of cells and a set of them stalls each docking.
        var closed = new bool[grid.CellCount];
        foreach (var run in boxes.SelectMany(grid.RunsIn))
        {
            Array.Fill(closed, true, run.Start, run.Length);
        }

        CellFlood.Fill(closed, grid);
        return [.. Open(closed).Select(cell => Swept(grid, cell, suitWidth))];
    }

    // The cells still open, lowest number first. A sound ship has none, and the search then never leaves the array.
    private static IEnumerable<int> Open(bool[] closed)
    {
        for (var cell = Array.IndexOf(closed, false); cell >= 0; cell = Array.IndexOf(closed, false, cell + 1))
        {
            yield return cell;
        }
    }

    // The space the suit takes up with its middle anywhere in the cell.
    private static Box Swept(CellGrid grid, int cell, float suitWidth)
    {
        var middles = grid.BoundsOf(cell);
        return middles with { Size = middles.Size + new Vector3(suitWidth) };
    }

    private static CellGrid.Extent ExtentOf(PartDefinition wall) =>
        new(Snap(wall.Center - wall.Size / 2), Snap(wall.Center + wall.Size / 2));

    private static Vector3 Snap(Vector3 point) => new(
        MathF.Round(point.X, EdgeDecimals), MathF.Round(point.Y, EdgeDecimals), MathF.Round(point.Z, EdgeDecimals));
}
