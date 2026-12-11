using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

/// <summary>The shipped scanner draws a silhouette in cells of 1 m, with edges blurred by 2 m.</summary>
public sealed class SilhouetteTests
{
    private static readonly ScanTunables Fine = Scanned.Scanner with
    {
        LongRange = Scanned.Scanner.LongRange with { Outline = new OutlineTunables { Cell = 1, Blur = 1 } },
    };

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_Box_SureHullInsideAMaybeEdge() => Assert.Equal(
        ["++++++++++++", "++++++++++++", "++########++", "++########++", "++++++++++++", "++++++++++++"],
        Drawn(Silhouette.Of(Boxes(new Box(Vector3.Zero, new Vector3(4, 1, 10))), Fine)));

    [Fact]
    public static void Of_TwoBoxesApart_ClearBetweenThem()
    {
        var wreck = Boxes(new Box(new Vector3(0, 0, -8), new Vector3(4, 1, 4)), new Box(new(0, 0, 8), new(4, 1, 4)));

        var rows = Drawn(Silhouette.Of(wreck, Fine));

        Assert.All(rows, row => Assert.Equal(".", row[11..12]));
        Assert.All(rows[2..4], row => Assert.Equal("##", row[2..4]));
    }

    [Theory]
    [MemberData(nameof(Scanned.Seeds), MemberType = typeof(Scanned))]
    [Trait("Example", "E7")]
    public static void Of_Hauler_SureHullNeverWithinTheBlurOfClear(int seed)
    {
        var blur = Scanned.Scanner.LongRange.Outline.BlurCells;
        var rows = Silhouette.Of(Scanned.Wreck(seed), Scanned.Scanner).Rows;

        var cells = rows.SelectMany((row, at) => row.Select((cell, along) => (cell, at, along))).ToList();
        var clear = cells.Where(each => each.cell == SilhouetteCell.Clear).ToList();

        Assert.All(cells.Where(each => each.cell == SilhouetteCell.Hull), hull => Assert.DoesNotContain(
            clear,
            each => Math.Max(Math.Abs(each.at - hull.at), Math.Abs(each.along - hull.along)) <= blur));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Of_Hauler_DrawsSureHullWithMaybeEdges()
    {
        var cells = Silhouette.Of(Scanned.Wreck(1), Scanned.Scanner).Rows.SelectMany(row => row);

        Assert.Equal([SilhouetteCell.Clear, SilhouetteCell.Maybe, SilhouetteCell.Hull], cells.Distinct().Order());
    }

    [Fact]
    public static void Of_Hauler_RunsTheLengthAndWidthWithTheBlurOnEachSide()
    {
        var wreck = Scanned.Wreck(1);

        var silhouette = Silhouette.Of(wreck, Scanned.Scanner);

        Assert.Equal(Math.Ceiling(wreck.Length) + 4, silhouette.Rows[0].Count);
        Assert.Equal(Math.Ceiling(wreck.Width) + 4, silhouette.Rows.Count);
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Line_Shipped_SaysTheEdgesGiveOrTake() => Assert.Equal(
        "silhouette from above, give or take 2 m at its edges",
        Silhouette.Of(Scanned.Wreck(1), Scanned.Scanner).Line);

    private static Wreck Boxes(params Box[] parts)
    {
        var bounds = Box.Around(
            parts.SelectMany(part => new[] { part.Center - (part.Size / 2), part.Center + (part.Size / 2) }));
        return Scanned.Wreck(1) with
        {
            Middle = bounds.Center,
            Length = bounds.Size.Z,
            Width = bounds.Size.X,
            Parts = parts,
        };
    }

    private static List<string> Drawn(Silhouette silhouette) =>
    [
        .. silhouette.Rows.Select(row => string.Concat(row.Select(cell => cell switch
        {
            SilhouetteCell.Hull => '#',
            SilhouetteCell.Maybe => '+',
            _ => '.',
        }))),
    ];
}
