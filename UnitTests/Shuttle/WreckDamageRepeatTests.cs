using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Shuttle;

/// <summary>A generated hauler in tow, hit again where it is crushed already, and hit far from every part.</summary>
public sealed class WreckDamageRepeatTests
{
    private static readonly Vector3 OnTheRichest = Towed.Richest.Center;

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
