using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Sorting;

/// <summary>The test rack takes components only.</summary>
public sealed class RackRuleTests
{
    private static readonly RackRule Rack = Drops.Rules.PartsRack;

    private static readonly Part Pump = Drops.Part("pump", 70, 0);

    [Fact]
    public static void Refusal_LoneDrainedComponent_None() => Assert.Null(Rack.Refusal(new Piece([Pump])));

    [Fact]
    public static void Refusal_BenchComponentOfAComponent_SortedMaterial()
    {
        var stripped = Benches.Strip(Benches.Ship(), Benches.Panel.Id);
        var left = stripped.Graph.Part(stripped.Components[0]);

        var refusal = Rack.Refusal(new Piece([left]));

        Assert.Equal(PartKind.Component, left.Kind);
        Assert.Equal("12 kg ferrous from panel is sorted material, not an intact part", refusal);
    }

    [Fact]
    public static void Refusal_StillJoined_CountsTheOtherParts()
    {
        var joined = new Piece([Pump, Drops.Part("a", 5, 0), Drops.Part("b", 5, 0)]);

        Assert.Equal("pump is still joined to 2 parts", Rack.Refusal(joined));
    }

    [Fact]
    public static void Refusal_Plate_NamesTheKind()
    {
        var plate = Pump with { Kind = PartKind.Plate };

        Assert.Equal("pump is a plate, which the rack does not take", Rack.Refusal(new Piece([plate])));
    }

    [Fact]
    public static void Refusal_UndrainedTank_NamesEachFluid() =>
        Assert.Equal(
            "tank still holds 400 kg fuel and 20 kg water; drain it first",
            Rack.Refusal(new Piece([Tanks.Ship.Part(Tanks.TankId)])));

    [Fact]
    public static void Refusal_LanceSlag_Scorched()
    {
        var cut = Pump with { Slag = 2 };

        Assert.Equal("pump is scorched by the lance", Rack.Refusal(new Piece([cut])));
    }
}
