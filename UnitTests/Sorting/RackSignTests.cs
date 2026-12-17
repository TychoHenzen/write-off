using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The sign over the parts rack, <see cref="DropReport.SignWith"/>, with parts in store.</summary>
public sealed class RackSignTests
{
    private static readonly StockLot Battery = new("parts", null, 140, "reactor4-battery-bank-1");
    private static readonly RackReport Empty = RackReport.Of(Drops.Rack, [], Pricing.Values);

    [Fact]
    [Trait("Example", "E18")]
    public static void SignWith_AStoredPart_CountsAndNamesItInsteadOfSayingNoParts()
    {
        var sign = Empty.SignWith(Stockroom.Empty.Plus([Battery]));

        Assert.Equal("Parts rack\nIn store: 1 part, 140 kg: reactor4-battery-bank-1", sign);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void SignWith_TwoStoredParts_CountsThemAndNamesEach()
    {
        var other = new StockLot("parts", null, 60, "pump-2");

        var sign = Empty.SignWith(Stockroom.Empty.Plus([Battery, other]));

        Assert.Equal("Parts rack\nIn store: 2 parts, 200 kg: reactor4-battery-bank-1, pump-2", sign);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void SignWith_ALoosePartAndAStoredOne_ListsBoth()
    {
        var rack = RackReport.Of(Drops.Rack, [Drops.Lump("pump", 70, 0)], Pricing.Values);

        var sign = rack.SignWith(Stockroom.Empty.Plus([Battery]));

        Assert.Equal(
            "Parts rack\n1 part: pump\nWorth 210 credits\nIn store: 1 part, 140 kg: reactor4-battery-bank-1",
            sign);
    }

    [Fact]
    public static void SignWith_NothingInStore_IsTheRacksOwnReadout() =>
        Assert.Equal("Parts rack\nNo parts", Empty.SignWith(Stockroom.Empty));

    [Fact]
    public static void SignWith_ARefusedPieceWhileStocked_KeepsTheRefusal()
    {
        var tank = new Piece([Tanks.Ship.Part(Tanks.TankId)]);
        var rack = RackReport.Of(Drops.Rack, [tank], Pricing.Values);

        var sign = rack.SignWith(Stockroom.Empty.Plus([Battery]));

        Assert.Equal(
            "Parts rack\nRefused: tank still holds 400 kg fuel and 20 kg water; drain it first\n" +
            "In store: 1 part, 140 kg: reactor4-battery-bank-1",
            sign);
    }
}
