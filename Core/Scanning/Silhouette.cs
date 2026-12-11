using System.Numerics;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Scanning;

/// <summary>
/// A wreck's silhouette seen from above, as the long-range scan draws it: a grid of cells, rows from side to side and
/// columns from bow to stern. A cell within the blur of the wreck's true edge reads maybe, so the drawing's edges
/// carry error bars, as the scan's numbers do.
/// </summary>
public sealed record Silhouette
{
    /// <summary>The cells, one list per row, each list running along the wreck's length.</summary>
    public required IReadOnlyList<IReadOnlyList<SilhouetteCell>> Rows { get; init; }

    /// <summary>How far the true edge may lie from the edge of the cells that are hull for sure, in metres.</summary>
    public required float GiveOrTake { get; init; }

    /// <summary>The caption of the drawing, such as "silhouette from above, give or take 2 m at its edges".</summary>
    public string Line => Wording.Invariant($"silhouette from above, give or take {GiveOrTake:0} m at its edges");

    /// <summary>The silhouette of <paramref name="wreck"/>, drawn as <paramref name="scanner"/> says.</summary>
    public static Silhouette Of(Wreck wreck, ScanTunables scanner)
    {
        var outline = scanner.LongRange.Outline;
        var footprint = Footprint.Of(wreck, outline);
        return new Silhouette
        {
            GiveOrTake = outline.BlurCells * outline.Cell,
            Rows =
            [
                .. Enumerable.Range(0, footprint.Hull.Length)
                    .Select(row => (IReadOnlyList<SilhouetteCell>)[.. footprint.Shades(row)]),
            ],
        };
    }

    // Which cells the wreck's parts cover, on a grid around the wreck's middle with a margin of the blur on each side.
    private sealed record Footprint(bool[][] Hull, int Blur)
    {
        public static Footprint Of(Wreck wreck, OutlineTunables outline)
        {
            var blur = outline.BlurCells;
            var columns = (int)MathF.Ceiling((float)wreck.Length / outline.Cell) + (2 * blur);
            var rows = (int)MathF.Ceiling((float)wreck.Width / outline.Cell) + (2 * blur);
            var corner = wreck.Middle - (new Vector3(rows, 0, columns) * outline.Cell / 2);
            Vector3 Middle(int row, int column) => corner + (new Vector3(row + 0.5f, 0, column + 0.5f) * outline.Cell);
            bool[][] hull =
            [
                .. Enumerable.Range(0, rows).Select(row =>
                    Enumerable.Range(0, columns).Select(column => Covers(wreck, Middle(row, column))).ToArray()),
            ];
            return new Footprint(hull, blur);
        }

        public IEnumerable<SilhouetteCell> Shades(int row) =>
            Enumerable.Range(0, Hull[row].Length).Select(column => Shade(row, column));

        private SilhouetteCell Shade(int row, int column)
        {
            var near = Near(row, column).ToList();
            return (near.TrueForAll(covered => covered), near.Contains(true)) switch
            {
                (true, _) => SilhouetteCell.Hull,
                (_, true) => SilhouetteCell.Maybe,
                _ => SilhouetteCell.Clear,
            };
        }

        // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
        private IEnumerable<bool> Near(int row, int column) =>
            from nearRow in Enumerable.Range(row - this.Blur, (2 * this.Blur) + 1)
            from nearColumn in Enumerable.Range(column - this.Blur, (2 * this.Blur) + 1)
            select this.Hull.ElementAtOrDefault(nearRow)?.ElementAtOrDefault(nearColumn) == true;

        private static bool Covers(Wreck wreck, Vector3 point) =>
            wreck.Parts.Any(part => part.Contains(new Vector3(point.X, part.Center.Y, point.Z)));
    }
}
