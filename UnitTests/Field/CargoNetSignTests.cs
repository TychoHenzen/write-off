using WriteOff.Core.Field;
using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Field;
public sealed class CargoNetSignTests
{
    private static readonly StripPart Part = new("pump", 100, 50, new StockLot("parts", null, 100));
    private static readonly StripPart Plate = new("roof", 391, 391, new StockLot("light_alloy", Grade.A, 391));

    [Fact]
    [Trait("Example", "E18")]
    public static void Sign_NothingHeld_SaysTheNetIsEmpty()
    {
        var net = new CargoNet(FieldWrecks.Field);

        Assert.Equal("Cargo net: empty", net.Sign);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Sign_OnePart_CountsOnePartAndItsMass()
    {
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(Part);

        Assert.Equal("Cargo net: 1 part, 100 kg", net.Sign);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Sign_TwoParts_CountsBothAndTheirMassTogether()
    {
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(Part);
        net.Load(Plate);

        Assert.Equal("Cargo net: 2 parts, 491 kg", net.Sign);
    }

    [Fact]
    [Trait("Example", "E18")]
    public static void Sign_AfterUnloading_SaysTheNetIsEmptyAgain()
    {
        var net = new CargoNet(FieldWrecks.Field);
        net.Load(Part);
        net.Unload();

        Assert.Equal("Cargo net: empty", net.Sign);
    }
}
