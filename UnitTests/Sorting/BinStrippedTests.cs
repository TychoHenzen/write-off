using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>Clean material the strip bench sends to the light alloy bin of <see cref="Drops"/>.</summary>
public sealed class BinStrippedTests
{
    private static readonly Piece Panel = Drops.Lump("panel", 12, 48);

    [Fact]
    public static void Of_OnlyStrippedMaterial_PureWithNoWorst()
    {
        var report = Of(48);

        Assert.Equal(0, report.Count);
        Assert.Equal(48, report.Mass);
        Assert.Equal(new BinGrade(1, Grade.A), report.Graded);
        Assert.Null(report.Worst);
    }

    [Fact]
    public static void Of_StrippedMaterialAndAPiece_PurityCountsBoth() =>
        Assert.Equal(new BinGrade(348.0 / 360, Grade.B), Of(300, Panel).Graded);

    [Fact]
    public static void Of_StrippedMaterial_CountsTowardsTheWorst()
    {
        var mostly = Drops.Lump("mostly", 10, 90);
        var steel = Drops.Lump("steel", 1, 0);

        Assert.Equal("steel", Of(0, mostly, steel).Worst);
        Assert.Equal("mostly", Of(1000, mostly, steel).Worst);
    }

    [Fact]
    public static void Text_PieceAndStrippedMaterial_EachOnItsOwnLine() =>
        Assert.Equal(
            "Light alloy bin\n1 piece, 60 kg\n300 kg stripped\n96.7% light alloy, grade B\nDragging it down: panel",
            Of(300, Panel).Text);

    [Fact]
    public static void Text_OnlyStrippedMaterial_NoPieceLine() =>
        Assert.Equal("Light alloy bin\n48 kg stripped\n100% light alloy, grade A", Of(48).Text);

    [Fact]
    public static void Survey_StrippedPanel_EachMaterialInItsOwnBin()
    {
        var bench = new StripBench(Drops.Rules);
        var ship = Benches.Ship();
        bench.Step(ship, [Benches.At(ship, "panel", 20)], 7);

        var reports = new DropSurvey(Drops.Rules, new TankFarm(), bench).Survey([]);

        Assert.Equal(12, ((BinReport)reports[0]).Stripped);
        Assert.Equal(48, ((BinReport)reports[1]).Stripped);
    }

    private static BinReport Of(double stripped, params Piece[] pieces) =>
        BinReport.Of(Drops.AlloyBin, new BinContents { Pieces = pieces, Stripped = stripped }, Drops.Grades);
}
