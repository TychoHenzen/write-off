using WriteOff.Core.Generation;
using WriteOff.Core.Readouts;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The batch preview shows only the ships of the role it is asked for, a whole batch of them.</summary>
public sealed class ShipRoleBatchTests
{
    public static TheoryData<ShipRole> Roles => new(Enum.GetValues<ShipRole>());

    [Theory]
    [Trait("Example", "E3")]
    [MemberData(nameof(Roles))]
    public static void Of_ARole_GivesAFullBatchOfShipsWithThatRoleAndNoOther(ShipRole role)
    {
        var batch = ShipBatch.Of(Hauled.Tunables, role);

        Assert.Equal(Hauled.Tunables.BatchSize, batch.Count);
        Assert.All(batch, entry => Assert.Equal(role, ShipGenerator.Generate(entry.Seed, Hauled.Tunables).Stats.Role));
        Assert.All(batch, entry => Assert.Equal(role, entry.Role));
        Assert.Equal(batch.Count, batch.Select(entry => entry.Seed).Distinct().Count());
    }

    [Theory]
    [Trait("Example", "E3")]
    [MemberData(nameof(Roles))]
    public static void Of_ARole_LabelsEachCardWithTheSeedAndTheRole(ShipRole role) =>
        Assert.All(
            ShipBatch.Of(Hauled.Tunables, role),
            entry => Assert.StartsWith(
                $"Seed {entry.Seed}, {Wording.Words(role)}\n",
                entry.Label,
                StringComparison.Ordinal));

    [Theory]
    [Trait("Example", "E3")]
    [MemberData(nameof(Roles))]
    public static void Of_ARole_GivesShipsThatKeepEveryRule(ShipRole role) =>
        Assert.All(
            ShipBatch.Of(Hauled.Tunables, role),
            entry => Assert.Empty(ShipValidation.BrokenRules(entry.Ship!, Hauled.Tunables)));

    [Fact]
    [Trait("Example", "E3")]
    public static void Of_NoRole_StillShowsTheTwelveSeedsFromTheBaysOwn() =>
        Assert.Equal(Enumerable.Range(1, 12), ShipBatch.Of(Hauled.Tunables).Select(entry => entry.Seed));

    [Fact]
    [Trait("Example", "E3")]
    public static void Of_ARoleNoSeedInTheScanGives_IsEmpty()
    {
        var narrow = Hauled.Tunables with { BatchScan = 1 };

        Assert.Empty(ShipBatch.Of(narrow, ShipRole.Patrol));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Of_ARoleWhoseScanFindsFewerThanTheBatch_GivesOnlyThose()
    {
        var narrow = Hauled.Tunables with { BatchScan = 12 };

        var batch = ShipBatch.Of(narrow, ShipRole.Hauler);

        Assert.InRange(batch.Count, 1, 11);
        Assert.All(batch, entry => Assert.InRange(entry.Seed, 1, 12));
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void RoleAfter_NoRole_GivesTheFirstRole() =>
        Assert.Equal(Enum.GetValues<ShipRole>()[0], ShipBatch.RoleAfter(null));

    [Fact]
    [Trait("Example", "E3")]
    public static void RoleAfter_TheLastRole_GivesNoRoleAgain() =>
        Assert.Null(ShipBatch.RoleAfter(Enum.GetValues<ShipRole>()[^1]));

    [Fact]
    [Trait("Example", "E3")]
    public static void RoleAfter_EveryRoleInTurn_VisitsEachRoleOnceAndComesBack()
    {
        var seen = new List<ShipRole?>();
        for (var role = ShipBatch.RoleAfter(null); role is not null; role = ShipBatch.RoleAfter(role))
        {
            seen.Add(role);
        }

        Assert.Equal(Enum.GetValues<ShipRole>().Cast<ShipRole?>(), seen);
    }
}
