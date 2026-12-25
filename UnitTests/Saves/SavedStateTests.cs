using WriteOff.Core.Field;
using WriteOff.Core.Saves;
using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Saves;

/// <summary>The running state a save takes from the rules, and gives back to fresh ones.</summary>
public sealed class SavedStateTests
{
    [Fact]
    public static void TirednessState_GivenToAFreshPlayer_LeavesThemAsTired()
    {
        var tired = Awake.Until(TirednessLevel.Heavy);
        var fresh = new Tiredness(Awake.Tunables);

        fresh.State = tired.State;

        Assert.Equal(TirednessLevel.Heavy, fresh.Level);
        Assert.Equal(tired.Phase, fresh.Phase);
        Assert.Equal(tired.State, fresh.State);
    }

    [Fact]
    public static void UsedSeconds_GivenToAFreshSuit_LeavesTheSameAir()
    {
        var tunables = DataFile.Load<DistressTunables>("distress.json");
        var used = new SuitAir(tunables) { UsedSeconds = tunables.SuitAirSeconds };

        var fresh = new SuitAir(tunables) { UsedSeconds = used.UsedSeconds };

        Assert.True(fresh.Gone);
    }

    [Fact]
    public static void SavedStation_WrittenAndRead_KeepsTheInstalledBanksAndTheTimeSinceDawn()
    {
        var day = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json")).FirstDay().WithBatteryBank();
        var saved = new SavedStation
        {
            Day = day,
            Tired = new TirednessState { TiredSeconds = 0, WaveSeconds = 0 },
            SuitAirSeconds = 0,
            SecondsSinceDawn = 790,
        };

        var read = SaveJson.Read<SavedStation>(SaveJson.Write(saved), "test");

        Assert.Equal(1, read.Day.BatteryBanks);
        Assert.Equal(790, read.SecondsSinceDawn);
    }

    [Fact]
    [Trait("Example", "E6")]
    public static void SavedStation_WrittenAndRead_KeepsThePlayersHealth()
    {
        var day = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json")).FirstDay() with
        {
            Stored = new Upkeep(DataFile.Load<SurvivalTunables>("survival.json")).FirstDay().Stored with { Health = 60 },
        };
        var saved = new SavedStation
        {
            Day = day,
            Tired = new TirednessState { TiredSeconds = 0, WaveSeconds = 0 },
            SuitAirSeconds = 0,
        };

        var read = SaveJson.Read<SavedStation>(SaveJson.Write(saved), "test");

        Assert.Equal(60, read.Day.Stored.Health);
    }

    [Fact]
    public static void FieldStripState_GivenToAFreshWreck_LeavesTheSamePartsAndCutInHand()
    {
        var net = new CargoNet(FieldWrecks.Field);
        var cut = FieldWrecks.Of(1);
        cut.Hold(FieldWrecks.CutSeconds, net);
        cut.Hold(FieldWrecks.CutSeconds / 2, net);
        var fresh = FieldWrecks.Of(1);

        fresh.State = cut.State;

        Assert.Equal(cut.State.Left, fresh.State.Left);
        Assert.Equal(cut.State.Progress, fresh.State.Progress);
        Assert.Equal(cut.Left, fresh.Left);
    }

    [Fact]
    public static void CrushedParts_GivenToAFreshWreck_CostTheSameValue()
    {
        var hit = Towed.Fresh();
        hit.Hit(Towed.Richest.Center, 30);
        var fresh = Towed.Fresh();

        fresh.CrushedParts = hit.CrushedParts;

        Assert.NotEmpty(fresh.CrushedParts);
        Assert.Equal(hit.Value, fresh.Value);
    }
}
