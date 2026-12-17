using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>
/// What a hard knock does to the hand-built hauler's parts, by the shipped data files, and what the tool panel then
/// reads. The ship's parts are clamped in the jaws, so a free piece is always the lighter body of a hit with them.
/// </summary>
public sealed class HaulerKnockTests
{
    private const double GrappleThrow = 6;

    [Fact]
    [Trait("Example", "E9")]
    public static void Panel_AfterThePanelHitTheConsoleAtThrowSpeed_TenPointsLower()
    {
        var ship = Worn.At(Shipped.Hauler(), "console", 0.9);

        var knocked = Knocking.Hit(ship, [Strike(ship, "panel-port-1a", "console")], Worn.Knocks);

        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(knocked!.Graph, "console")[^1]);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Hit_ThePanelAt6MetresASecond_CarriesTenPointsOfEnergyForBothParts()
    {
        var ship = Shipped.Hauler();

        var blow = Strike(ship, "panel-port-1a", "console");

        Assert.Equal(1080, blow.Energy);
        Assert.Equal(["panel-port-1a", "console"], blow.Parts.Select(part => part.Value));
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Hit_ThePanelAt6MetresASecond_ThePanelLosesTenPointsToo()
    {
        var ship = Shipped.Hauler();

        var knocked = Knocking.Hit(ship, [Strike(ship, "panel-port-1a", "console")], Worn.Knocks);

        Assert.Equal(0.9, knocked!.Graph.Part(new PartId("panel-port-1a")).Condition, 12);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Panel_AfterTheConsoleHitTheHullAtThrowSpeed_SixteenPointsLower()
    {
        var ship = Worn.At(Shipped.Hauler(), "console", 0.9);

        var knocked = Knocking.Hit(ship, [Strike(ship, "console", "hull-port-1")], Worn.Knocks);

        Assert.Equal(
            "Part value 633 credits at 74% condition, scrap value 285 credits",
            Shipped.Panel(knocked!.Graph, "console")[^1]);
    }

    [Fact]
    [Trait("Example", "E10")]
    public static void Hit_TheConsoleAt6MetresASecond_CarriesSixteenPointsOfEnergyAndTheHullTakesThemToo()
    {
        var ship = Shipped.Hauler();
        var blow = Strike(ship, "console", "hull-port-1");

        var knocked = Knocking.Hit(ship, [blow], Worn.Knocks);

        Assert.Equal(1620, blow.Energy);
        Assert.Equal(0.84, knocked!.Graph.Part(new PartId("hull-port-1")).Condition, 12);
    }

    [Fact]
    [Trait("Keeps", "a part that drifts into the parts rack at 0.5 m/s keeps its condition")]
    public static void Hit_TheConsoleDriftingAtHalfAMetreASecond_KeepsItsCondition()
    {
        var ship = Shipped.Hauler();
        var drift = Knocking.Energy(ship.Part(new PartId("console")).Mass, double.PositiveInfinity, 0.5);

        var knocked = Knocking.Hit(ship, [Worn.Hit(drift, "console")], Worn.Knocks);

        Assert.Null(knocked);
        Assert.Equal(
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            Shipped.Panel(ship, "console")[^1]);
    }

    // A hit at the grapple's throw speed between a free part and a part of the clamped ship, which cannot move.
    private static Blow Strike(StructureGraph ship, string thrown, string struck)
    {
        var mass = ship.Part(new PartId(thrown)).Mass;
        return Worn.Hit(Knocking.Energy(mass, double.PositiveInfinity, GrappleThrow), thrown, struck);
    }
}
