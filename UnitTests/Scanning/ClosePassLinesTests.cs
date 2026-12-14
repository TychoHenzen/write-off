using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class ClosePassLinesTests
{
    [Fact]
    [Trait("Example", "E7")]
    public static void Lines_Hauler_EveryReadingSaysGiveOrTake()
    {
        var lines = ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner).Lines;

        var headings = lines.Where(line => line.EndsWith(':')).ToList();

        Assert.Equal(["material mix:", "hazards:"], headings);
        Assert.All(
            lines.Except(headings),
            line => Assert.Contains(", give or take ", line, StringComparison.Ordinal));
    }

    [Fact]
    [Trait("Example", "E7")]
    public static void Lines_Hauler_NamesRoomsAndHazardsLast()
    {
        var lines = ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner).Lines;

        Assert.Matches("^sealed rooms [0-9]+, give or take [0-9]+$", lines[^5]);
        Assert.Matches("^pressurised rooms [0-9]+, give or take [0-9]+$", lines[^4]);
        Assert.Equal("hazards:", lines[^3]);
        Assert.Matches("^  fuel [0-9]+, give or take [0-9]+$", lines[^2]);
        Assert.Matches("^  reactor [0-9]+, give or take [0-9]+$", lines[^1]);
    }

    [Fact]
    public static void Lines_Hauler_LargestMaterialReadingFirst()
    {
        var pass = ClosePass.Of(Scanned.Wreck(1), Scanned.Scanner);

        var largest = pass.Materials.MaxBy(reading => reading.Percent.Reading);

        Assert.StartsWith($"  {largest.Material.Name} ", pass.Lines[1], StringComparison.Ordinal);
    }
}
