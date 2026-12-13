using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Shuttle;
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

    [Fact]
    [Trait("Example", "E8")]
    public static void Hit_WherePartsAreCrushedAlready_CrushesNothingMore()
    {
        var damage = Towed.Fresh();
        damage.Hit(OnTheRichest, Towed.Towing.CrushSpeed);
        var worth = damage.Value;

        var again = damage.Hit(OnTheRichest, Towed.Towing.CrushSpeed);

        Assert.Empty(again);
        Assert.Equal(worth, damage.Value, 3);
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Hit_FarFromEveryPart_CrushesTheNearestPart()
    {
        var far = new Vector3(5000, 5000, 5000);
        var nearest = Towed.Ship.Parts.MinBy(part => Gap(part.Center, part.Size, far))!;

        var crushed = Towed.Fresh().Hit(far, Towed.Towing.CrushSpeed);

        Assert.Equal([nearest.Id], crushed.Select(part => part.Id.Value));
    }

    [Fact]
    [Trait("Example", "E8")]
    public static void Hit_EveryPartCrushed_KeepsTheirShareAndCrushesNothingMore()
    {
        var damage = Towed.Fresh();
        var before = damage.Value;
        damage.Hit(OnTheRichest, 1000);

        var again = damage.Hit(OnTheRichest, 1000);

        Assert.Empty(again);
        Assert.Equal(damage.Parts, damage.Crushed);
        Assert.Equal(before * Towed.Towing.CrushedWorth, damage.Value, 3);
    }

    private static float Gap(Vector3 center, Vector3 size, Vector3 point) =>
        Vector3.Distance(new Box(center, size).ClosestPoint(point), point);
}
