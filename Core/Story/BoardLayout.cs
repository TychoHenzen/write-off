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
        var size = new Vector2(
            (columns * tunables.ColumnWidth) + (2 * tunables.Margin),
            (rows * tunables.RowSpacing) + tunables.HeadingHeight + (2 * tunables.Margin));

        // The middle of a column, and a distance down from the top of the columns, from the cork's middle.
        Vector2 At(int column, float down) => new(
            (-size.X / 2) + tunables.Margin + ((column + 0.5f) * tunables.ColumnWidth),
            (size.Y / 2) - tunables.Margin - down);
        var headings = groups.Select((group, column) =>
            new PlacedHeading(group.Ship.Name, At(column, tunables.HeadingHeight / 2)));
        var cards = groups.SelectMany((group, column) => group.Pins.Select((pin, row) =>
            new PlacedPin(pin, At(column, tunables.HeadingHeight + ((row + 0.5f) * tunables.RowSpacing)))));
        return new BoardSpread(size, [.. headings], [.. cards]);
    }
}
