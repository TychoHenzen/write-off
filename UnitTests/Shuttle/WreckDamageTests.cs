using System.Numerics;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>A generated hauler in tow, hit at different speeds and places.</summary>
public sealed class WreckDamageTests
{
    private static readonly Vector3 OnTheRichest = Towed.Richest.Center;

    [Fact]
    [Trait("Example", "E8")]
    public static void Value_NothingCrushed_IsWhatTheMaterialsAreWorth()
    {
        var damage = Towed.Fresh();

        Assert.Equal(Towed.Prices.WorthOf(Towed.Ship), damage.Value, 3);
        Assert.Equal(0, damage.Lost, 3);
        Assert.Equal(0, damage.Crushed);
        Assert.Equal(Towed.Ship.Parts.Count, damage.Parts);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Hit_BelowTheCrushSpeed_CrushesNothing()
    {
        var damage = Towed.Fresh();

        var crushed = damage.Hit(OnTheRichest, Towed.Towing.CrushSpeed * 0.9f);

        Assert.Empty(crushed);
        Assert.Equal(Towed.Prices.WorthOf(Towed.Ship), damage.Value, 3);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Hit_OnAPartAtTheCrushSpeed_CrushesItAndLowersTheValue()
    {
        var damage = Towed.Fresh();
        var before = damage.Value;

        var crushed = damage.Hit(OnTheRichest, Towed.Towing.CrushSpeed);

        var cost = crushed.Sum(part => part.Worth) * (1 - Towed.Towing.CrushedWorth);
        Assert.Contains(crushed, part => part.Id.Value == Towed.Richest.Id);
        Assert.Equal(crushed.Count, damage.Crushed);
        Assert.True(damage.Value < before, $"The value stayed at {damage.Value}.");
        Assert.Equal(before - cost, damage.Value, 3);
        Assert.Equal(cost, damage.Lost, 3);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Hit_Harder_CrushesMoreParts()
    {
        var soft = Towed.Fresh().Hit(OnTheRichest, Towed.Towing.CrushSpeed).Count;

        var hard = Towed.Fresh().Hit(OnTheRichest, Towed.Towing.CrushSpeed * 5).Count;

        Assert.True(hard > soft, $"A hard hit crushed {hard} parts and a soft one {soft}.");
    }
}
