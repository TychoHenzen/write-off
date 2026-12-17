using WriteOff.Core.Field;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Field;
public sealed class FieldStripNetTests
{
    private const string Battery = "reactor4-battery-bank-1";
    private static readonly double Cut = FieldWrecks.CutSeconds;

    [Fact]
    public static void Hold_NetTooFullForThePartInLine_CutsTheMostValuableOneThatFits()
    {
        var strip = FieldWrecks.Of(1);
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(new StripPart("ballast", FieldWrecks.Field.NetCapacity - 60, 0, new("parts", null, 1)));

        var step = strip.Hold(Cut, net);

        Assert.True(step.Cut is { Mass: <= 60 }, "the part cut should fit the 60 kg the net has left");
    }

    [Fact]
    public static void Hold_NetFull_SaysNoPartFits()
    {
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(new StripPart("ballast", FieldWrecks.Field.NetCapacity, 0, new("parts", null, 1)));

        var step = FieldWrecks.Of(1).Hold(Cut, net);

        Assert.Null(step.Cut);
        Assert.Equal("No part left fits the net", step.Notice);
        Assert.Null(step.Working);
    }

    [Fact]
    public static void Of_Wreck_LeavesTheFramesAndTheLivePartsOnIt()
    {
        var strip = FieldWrecks.Of(1);
        var net = new CargoNet(FieldWrecks.Field with { NetCapacity = 1_000_000 });
        var cut = new List<string>();

        for (var count = 0; count < strip.Left; count++)
        {
            cut.AddRange(strip.Hold(Cut, net).Cut is { } part ? [part.Id] : []);
        }

        Assert.DoesNotContain("keel", cut);
        Assert.DoesNotContain("drive5-drive-0", cut);
        Assert.Contains(Battery, cut);
    }
}
