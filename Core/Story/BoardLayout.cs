using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>
/// Lays the board's groups out on the cork: one column for each ship, its name on top and its pins in the order found
/// below, so that two ships never share a column. A band holds at most <see cref="BoardTunables.MaxColumns"/> ships,
/// and a ship past that starts the next band below, so the cork grows taller rather than wider.
/// </summary>
public static class BoardLayout
{
    /// <summary>The cork's size, and where each name and card goes, for <paramref name="groups"/>.</summary>
    public static BoardSpread Spread(IReadOnlyList<PinGroup> groups, BoardTunables tunables)
    {
        var bands = groups.Chunk(tunables.MaxColumns).ToList();
        var columns = Math.Min(tunables.MaxColumns, Math.Max(tunables.MinColumns, groups.Count));
        var bandRows = bands.Select(band => Rows(band, tunables)).DefaultIfEmpty(tunables.MinRows).ToList();
        var bandHeights = bandRows.Select(rows => tunables.HeadingHeight + (rows * tunables.RowSpacing)).ToList();
        var size = new Vector2(
            (columns * tunables.ColumnWidth) + (2 * tunables.Margin),
            bandHeights.Sum() + (2 * tunables.Margin));

        // The middle of a column in a band, and a distance down from the top of that band, from the cork's middle.
        Vector2 At(int band, int column, float down) => new(
            (-size.X / 2) + tunables.Margin + ((column + 0.5f) * tunables.ColumnWidth),
            (size.Y / 2) - tunables.Margin - bandHeights.Take(band).Sum() - down);
        var headings = new List<PlacedHeading>();
        var cards = new List<PlacedPin>();
        for (var band = 0; band < bands.Count; band++)
        {
            for (var column = 0; column < bands[band].Length; column++)
            {
                var group = bands[band][column];
                headings.Add(new PlacedHeading(group.Ship.Name, At(band, column, tunables.HeadingHeight / 2)));
                cards.AddRange(group.Pins.Select((pin, row) => new PlacedPin(
                    pin,
                    At(band, column, tunables.HeadingHeight + ((row + 0.5f) * tunables.RowSpacing)))));
            }
        }

        return new BoardSpread(size, [.. headings], [.. cards]);
    }

    private static int Rows(PinGroup[] band, BoardTunables tunables) =>
        Math.Max(tunables.MinRows, band.Max(group => group.Pins.Count));
}
