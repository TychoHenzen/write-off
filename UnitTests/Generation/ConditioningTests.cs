using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The conditions the components of a generated hauler roll, from the span of <c>generator.json</c>.</summary>
public sealed class ConditioningTests
{
    public static TheoryData<int> Seeds => new(1, 2, 3, 4, 1234);

    [Theory]
    [MemberData(nameof(Seeds))]
    [Trait("Example", "E8")]
    public static void Define_EveryComponent_ConditionFromFiftyToOneHundredPercent(int seed)
    {
        var conditions = Components(Hauled.Definition(seed)).Select(part => part.Condition);

        Assert.All(conditions, condition => Assert.InRange(condition ?? -1, 0.5, 1));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void Define_EveryComponent_ConditionInWholePercents(int seed) =>
        Assert.All(
            Components(Hauled.Definition(seed)),
            part => Assert.Equal(Math.Round(part.Condition!.Value, 2), part.Condition));

    [Theory]
    [MemberData(nameof(Seeds))]
    [Trait("Example", "E8")]
    public static void Define_ComponentsOfOneShip_NotAllTheSame(int seed) =>
        Assert.True(Components(Hauled.Definition(seed)).Select(part => part.Condition).Distinct().Count() > 1);

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void Define_PlatesAndFrames_LeftAsNew(int seed) =>
        Assert.All(
            Hauled.Definition(seed).Parts.Where(part => part.Kind != PartKind.Component),
            part => Assert.Null(part.Condition));

    [Theory]
    [MemberData(nameof(Seeds))]
    [Trait("Example", "E8")]
    public static void Define_SameSeedAgain_SameConditionsPartByPart(int seed) =>
        Assert.Equal(
            Hauled.Definition(seed).Parts.Select(part => part.Condition),
            Hauled.Definition(seed).Parts.Select(part => part.Condition));

    [Fact]
    public static void Define_TwoSeeds_DifferentConditions() =>
        Assert.NotEqual(
            Components(Hauled.Definition(1)).Select(part => part.Condition).Take(8),
            Components(Hauled.Definition(2)).Select(part => part.Condition).Take(8));

    [Fact]
    public static void Define_SpanNarrowedToOnePoint_EveryComponentAtIt()
    {
        var tunables = Hauled.Tunables with { PartCondition = new SpanTunables { From = 0.7f, To = 0.7f } };

        var ship = GeneratedShipAssembly.Define(Hauled.Ship(1), tunables);

        Assert.All(Components(ship), part => Assert.Equal(0.7, part.Condition));
    }

    // A roll is kept to a whole percent, so a span that can roll under half a percent would store a condition of 0.
    [Theory]
    [InlineData(0, 1)]
    [InlineData(0.001, 0.004)]
    [InlineData(0.005, 1)]
    [InlineData(0.5, 1.5)]
    [InlineData(-0.5, 1)]
    public static void Problems_SpanOutsideOnePercentToOne_NamesIt(float from, float to) =>
        Assert.Contains(
            Conditioning.Problems(new SpanTunables { From = from, To = to }),
            problem => problem.StartsWith("part_condition must stay from 0.01 up to 1", StringComparison.Ordinal));

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void Define_SpanAtOnePercent_EveryComponentBuilds(int seed)
    {
        var span = new SpanTunables { From = 0.01f, To = 0.02f };
        var tunables = Hauled.Tunables with { PartCondition = span };

        var ship = GeneratedShipAssembly.Define(Hauled.Ship(seed), tunables);

        Assert.Empty(Conditioning.Problems(span));
        Assert.All(
            Components(ship).Where(part => part.Look != Remains.Look),
            part => Assert.InRange(part.Condition!.Value, 0.01, 0.02));
    }

    private static IEnumerable<PartDefinition> Components(ShipDefinition ship) =>
        ship.Parts.Where(part => part.Kind == PartKind.Component);
}
