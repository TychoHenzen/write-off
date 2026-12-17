using WriteOff.Core.Field;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Field;
public sealed class FieldStripTests
{
    private const string Battery = "reactor4-battery-bank-1";
    private static readonly double Cut = FieldWrecks.CutSeconds;

    [Fact]
    [Trait("Example", "E18")]
    public static void Hold_ForTheWholeCut_CutsTheMostValuablePartIntoTheNet()
    {
        var net = new CargoNet(FieldWrecks.Field);

        var step = FieldWrecks.Of(1).Hold(Cut, net);

        Assert.Equal(Battery, step.Cut?.Id);
        Assert.Equal([Battery], net.Held.Select(part => part.Id));
        Assert.Contains("into the net", step.Notice, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Hold_ForPartOfTheCut_CutsNothingYetAndSaysHowFarItIs()
    {
        var net = new CargoNet(FieldWrecks.Field);

        var step = FieldWrecks.Of(1).Hold(Cut / 2, net);

        Assert.Null(step.Cut);
        Assert.Empty(net.Held);
        Assert.Equal($"Cutting {Battery}: 50%", step.Notice);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Hold_ForPartOfTheCut_SaysWhichPartTheCutterIsOn()
    {
        var step = FieldWrecks.Of(1).Hold(Cut / 2, new CargoNet(FieldWrecks.Field));

        Assert.Equal(Battery, step.Working);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Hold_ForTheWholeCut_StocksTheCutPartByName()
    {
        var step = FieldWrecks.Of(1).Hold(Cut, new CargoNet(FieldWrecks.Field));

        Assert.Equal(Battery, step.Cut?.Lot.Part);
        Assert.Equal(Battery, step.Working);
    }

    [Fact]
    public static void Hold_InSeveralMoments_AddsThemUpToOneCut()
    {
        var strip = FieldWrecks.Of(1);
        var net = new CargoNet(FieldWrecks.Field);

        strip.Hold(Cut / 2, net);
        var step = strip.Hold(Cut / 2, net);

        Assert.Equal(Battery, step.Cut?.Id);
    }

    [Fact]
    public static void Let_HalfACut_DropsItSoTheNextHoldStartsAgain()
    {
        var strip = FieldWrecks.Of(1);
        var net = new CargoNet(FieldWrecks.Field);

        strip.Hold(Cut * 0.9, net);
        strip.Let();
        var step = strip.Hold(Cut * 0.9, net);

        Assert.Null(step.Cut);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Hold_AfterACut_CutsTheNextMostValuablePart()
    {
        var strip = FieldWrecks.Of(1);
        var net = new CargoNet(FieldWrecks.Field);

        strip.Hold(Cut, net);
        var second = strip.Hold(Cut, net);

        Assert.Equal("bridge1-console-0", second.Cut?.Id);
        Assert.Equal(2, net.Held.Count);
    }
}
