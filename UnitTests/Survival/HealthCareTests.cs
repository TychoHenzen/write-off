using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

public sealed class HealthCareTests
{
    private static readonly HealthTunables Tunables = DataFile.Load<HealthTunables>("health.json");
    private static readonly HealthCare Care = new(Tunables);

    [Fact]
    [Trait("Example", "E2")]
    public static void Injured_BlowoutCost_ReducesHealthByTwenty()
    {
        Assert.Equal(80, HealthCare.Injured(Stored(100), Tunables.BlowoutDamage).Health);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Injured_FireCost_ReducesHealthByTen()
    {
        Assert.Equal(90, HealthCare.Injured(Stored(100), Tunables.FireDamage).Health);
    }

    [Fact]
    [Trait("Example", "E4")]
    public static void Treated_InjuredPlayer_UsesOneTreatmentAndHealsTwentyFive()
    {
        var result = Care.Treated(Stored(60) with { MedicalTreatments = 2 });

        Assert.Equal(85, result.Health);
        Assert.Equal(1, result.MedicalTreatments);
    }

    [Theory]
    [InlineData(400, 1, 90)]
    [InlineData(400, 0.998, 90)]
    [InlineData(2.3, 6, 100)]
    [Trait("Example", "E7")]
    public static void HitByPiece_MassAndClosingSpeed_ApplyExpectedHealth(double mass, double speed, double expected)
    {
        Assert.Equal(expected, Care.HitByPiece(Stored(100), mass, speed).Health);
    }

    [Fact]
    public static void Treated_FullHealth_LeavesTreatmentInStores()
    {
        var stored = Stored(100) with { MedicalTreatments = 2 };

        Assert.Equal(stored, Care.Treated(stored));
    }

    [Fact]
    public static void Treated_NoTreatmentInStore_LeavesHealthAlone()
    {
        var stored = Stored(60);

        Assert.Equal(stored, Care.Treated(stored));
    }

    private static Supplies Stored(double health) => new()
    {
        FoodKcal = 0,
        WaterLitres = 0,
        OxygenKg = 0,
        Health = health,
    };
}
