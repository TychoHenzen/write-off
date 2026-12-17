using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The parts rack and mixed chute of <see cref="Drops"/>. The rack takes components only.</summary>
public sealed class RackAndChuteReportTests
{
    private static readonly Piece Pump = Drops.Lump("pump", 70, 0);
    private static readonly Piece Console = Drops.Lump("console", 60, 0);
    private static readonly Piece Tank = new([Tanks.Ship.Part(Tanks.TankId)]);

    [Fact]
    public static void Rack_TwoTakenOneRefused_EachListedByName()
    {
        var report = RackReport.Of(Drops.Rack, [Tank, Pump, Console], Pricing.Values);

        Assert.Equal(["console", "pump"], report.Taken);
        Assert.Equal(["tank still holds 400 kg fuel and 20 kg water; drain it first"], report.Refused);
    }

    [Fact]
    public static void Rack_Text_TakenWhatItIsWorthThenEachRefusal() =>
        Assert.Equal(
            "Parts rack\n1 part: pump\nWorth 210 credits\n" +
            "Refused: tank still holds 400 kg fuel and 20 kg water; drain it first",
            RackReport.Of(Drops.Rack, [Pump, Tank], Pricing.Values).Text);

    [Fact]
    public static void Rack_TextWhenEmpty_NoParts() =>
        Assert.Equal("Parts rack\nNo parts", RackReport.Of(Drops.Rack, [], Pricing.Values).Text);

    [Fact]
    public static void Chute_TwoPieces_CountAndMass()
    {
        var report = ChuteReport.Of(Drops.Chute, [Pump, Console], Pricing.List);

        Assert.Equal(2, report.Count);
        Assert.Equal(130, report.Mass);
        Assert.Equal(65, report.Worth);
    }

    [Fact]
    public static void Chute_Text_CountMassAndWhatItPays() =>
        Assert.Equal(
            "Mixed chute\n1 piece, 70 kg, pays as mixed scrap\nWorth 35 credits",
            ChuteReport.Of(Drops.Chute, [Pump], Pricing.List).Text);

    [Fact]
    public static void Chute_TextWhenEmpty_Empty() =>
        Assert.Equal("Mixed chute\nEmpty", ChuteReport.Of(Drops.Chute, [], Pricing.List).Text);
}
