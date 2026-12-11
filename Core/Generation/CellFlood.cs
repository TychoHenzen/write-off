namespace WriteOff.Core.Generation;

/// <summary>
/// Closes every empty cell of a grid that a path through empty cells reaches from cell 0, which lies outside
/// every wall.
/// </summary>
/// <remarks>
/// It closes a whole stretch of open cells along z at a time, and finds where a stretch ends by searching the array
/// and not by stepping from cell to cell. A hauler has hundreds of thousands of cells but only thousands of
/// stretches, and the unit tests check a thousand haulers, so the work done for one cell decided how long they took.
/// </remarks>
internal sealed class CellFlood
{
    private readonly bool[] _closed;

    // Open cells the flood has reached. Another stretch may close one before the flood takes it.
    private readonly Stack<int> _reached = new([0]);

    private CellFlood(bool[] closed) => _closed = closed;

    /// <summary>Floods <paramref name="grid"/>, whose walls <paramref name="closed"/> already marks.</summary>
    /// <param name="closed">Whether each cell is closed, by cell number. The flood closes the cells it reaches.</param>
    /// <param name="grid">The grid the cells belong to.</param>
    public static void Fill(bool[] closed, CellGrid grid)
    {
        var flood = new CellFlood(closed);
        while (flood._reached.TryPop(out var cell))
        {
            if (!closed[cell])
            {
                flood.Spread(flood.CloseAround(cell, grid.Axes[2].Count), grid);
            }
        }
    }

    // Closes the open cells that reach from an open cell both ways along z, as far as a wall or the grid's end.
    private CellGrid.Run CloseAround(int cell, int deep)
    {
        var column = cell - (cell % deep);
        var below = Array.LastIndexOf(_closed, true, cell, cell - column + 1);
        var above = Array.IndexOf(_closed, true, cell, column + deep - cell);
        var start = below < 0 ? column : below + 1;
        var length = (above < 0 ? column + deep : above) - start;
        Array.Fill(_closed, true, start, length);
        return new(start, length);
    }

    // A stretch along z has the same cells beside it on x and on y all the way, and the first and last cells of an
    // axis have a neighbour on one side only.
    private void Spread(CellGrid.Run stretch, CellGrid grid)
    {
        foreach (var axis in grid.Axes[..2])
        {
            var along = axis.Along(stretch.Start);
            if (along > 0)
            {
                Reach(stretch with { Start = stretch.Start - axis.Stride });
            }

            if (along < axis.Count - 1)
            {
                Reach(stretch with { Start = stretch.Start + axis.Stride });
            }
        }
    }

    // Notes the first cell of each group of open cells among these, and the flood closes the group from there.
    private void Reach(CellGrid.Run cells)
    {
        var end = cells.Start + cells.Length;
        var open = Array.IndexOf(_closed, false, cells.Start, cells.Length);
        while (open >= 0)
        {
            _reached.Push(open);
            var shut = Array.IndexOf(_closed, true, open, end - open);
            open = shut < 0 ? -1 : Array.IndexOf(_closed, false, shut, end - shut);
        }
    }
}
