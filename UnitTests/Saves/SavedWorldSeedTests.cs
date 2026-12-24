using WriteOff.Core.Saves;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class SavedWorldSeedTests
{
    private static readonly DateTime Noon = new(2026, 12, 21, 12, 0, 5, 250);

    [Fact]
    [Trait("Example", "E7")]
    public static void Read_ASaveOfAWorld_KeepsItsSeed()
    {
        var game = Worked.Game(Noon, 3) with { WorldSeed = 48213 };

        var read = SaveFiles.Read(SaveJson.Write(game), "test");

        Assert.Equal(48213, read.WorldSeed);
    }

    [Fact]
    public static void Read_ASaveMadeBeforeTheSeedWasKept_HoldsNoWorldSeed()
    {
        var read = SaveFiles.Read(SaveJson.Write(Worked.Game(Noon, 3)), "test");

        Assert.Null(read.WorldSeed);
    }
}
