using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>
/// Lays the board's groups out on the cork: one column for each ship, its name on top and its pins in the order found
/// below, so that two ships never share a column.
/// </summary>
public static class BoardLayout
{
    /// <summary>The cork's size, and where each name and card goes, for <paramref name="groups"/>.</summary>
    public static BoardSpread Spread(IReadOnlyList<PinGroup> groups, BoardTunables tunables)
    {
        var columns = Math.Max(tunables.MinColumns, groups.Count);
        var rows = Math.Max(tunables.MinRows, groups.Select(group => group.Pins.Count).DefaultIfEmpty().Max());
        var grid = new Grid(
            new Vector2(
                (columns * tunables.ColumnWidth) + (2 * tunables.Margin),
                (rows * tunables.RowSpacing) + tunables.HeadingHeight + (2 * tunables.Margin)),
            tunables);
        var headings = groups.Select((group, column) => new PlacedHeading(group.Ship.Name, grid.Heading(column)));
        var cards = groups.SelectMany((group, column) =>
            group.Pins.Select((pin, row) => new PlacedPin(pin, grid.Card(column, row))));
        return new BoardSpread(grid.Size, [.. headings], [.. cards]);
    }

    private readonly record struct Grid(Vector2 Size, BoardTunables Tunables)
    {
        public Vector2 Heading(int column) => At(column, Tunables.HeadingHeight / 2);

        public Vector2 Card(int column, int row) =>
            At(column, Tunables.HeadingHeight + ((row + 0.5f) * Tunables.RowSpacing));

        // The middle of a column, and a distance down from the top of the columns, measured from the cork's middle.
        private Vector2 At(int column, float down) => new(
            (-Size.X / 2) + Tunables.Margin + ((column + 0.5f) * Tunables.ColumnWidth),
            (Size.Y / 2) - Tunables.Margin - down);
    }
}
