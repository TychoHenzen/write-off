using WriteOff.Core.Saves;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

public sealed class SavedHealthTests
{
    [Fact]
    [Trait("Example", "E6")]
    public static void SavedStation_WrittenAndRead_KeepsThePlayersHealth()
    {
        var day = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json")).FirstDay();
        var saved = new SavedStation
        {
            Day = day with { Stored = day.Stored with { Health = 60 } },
            Tired = new TirednessState { TiredSeconds = 0, WaveSeconds = 0 },
            SuitAirSeconds = 0,
        };

        var read = SaveJson.Read<SavedStation>(SaveJson.Write(saved), "test");

        Assert.Equal(60, read.Day.Stored.Health);
    }
}
