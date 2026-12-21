using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ring;

public sealed class DumpTugTests
{
    private static readonly double Limit = FieldWrecks.Field.MaxTowMass;

    private static readonly DumpTug Tug = new(Hauled.Tunables, FieldWrecks.Field);

    [Fact]
    public static void Visit_ARingWithAWreckTheBeamCanTake_BringsNone() =>
        Assert.Null(Tug.Visit([Limit * 2, Limit], 3));

    [Fact]
    [Trait("Example", "E1")]
    public static void Visit_ARingWithOnlyWrecksTooBigToTow_BringsOneTheBeamCanTake()
    {
        var seed = Tug.Visit([Limit * 2], 3);

        Assert.NotNull(seed);
        Assert.True(seed >= 3);
        Assert.False(FieldWrecks.Field.TooBig(Mass(seed.Value)));
    }

    [Fact]
    public static void Visit_AnEmptyRingAfterASeedTooBig_SkipsToTheNextThatCanBeTowed()
    {
        var big = Enumerable.Range(1, 200).First(seed => FieldWrecks.Field.TooBig(Mass(seed)));

        var seed = Tug.Visit([], big);

        Assert.True(seed > big);
        Assert.False(FieldWrecks.Field.TooBig(Mass(seed!.Value)));
    }

    private static double Mass(int seed) =>
        GeneratedShipAssembly.Define(ShipGenerator.Generate(seed, Hauled.Tunables), Hauled.Tunables).Mass();
}
