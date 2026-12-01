using WriteOff.Core.Physics;
using Xunit;

namespace WriteOff.UnitTests.Physics;

/// <summary>A budget with a cap of two awake pieces. Each piece is a name, with its claim looked up by name.</summary>
public sealed class ActiveBodyBudgetTests
{
    private static readonly ActiveBodyBudget Budget = new(new PhysicsTunables { ActiveBodyCap = 2 });

    private static readonly Dictionary<string, BodyClaim> Claims = new()
    {
        ["near"] = new BodyClaim(1, InUse: false),
        ["middle"] = new BodyClaim(5, InUse: false),
        ["far"] = new BodyClaim(9, InUse: false),
        ["also-far"] = new BodyClaim(9, InUse: false),
        ["held-far"] = new BodyClaim(20, InUse: true),
    };

    [Fact]
    public static void Cap_FromTheTunables_TheSame() => Assert.Equal(2, Budget.Cap);

    [Fact]
    public static void OverCap_FewerThanTheCap_None() => Assert.Empty(OverCap("far"));

    [Fact]
    public static void OverCap_ExactlyTheCap_None() => Assert.Empty(OverCap("far", "near"));

    [Fact]
    public static void OverCap_PastTheCap_TheFurthestSleeps() =>
        Assert.Equal(["far"], OverCap("far", "near", "middle"));

    [Fact]
    public static void OverCap_PieceInUse_StaysAwakeThoughFurthest() =>
        Assert.Equal(["middle"], OverCap("middle", "held-far", "near"));

    [Fact]
    public static void OverCap_EqualDistances_TheLaterInTheListSleeps() =>
        Assert.Equal(["also-far"], OverCap("near", "far", "also-far"));

    [Fact]
    public static void OverCap_FarPastTheCap_EveryPieceButTheTwoStrongest() =>
        Assert.Equal(["middle", "far", "also-far"], OverCap("far", "near", "also-far", "held-far", "middle"));

    private static IReadOnlyList<string> OverCap(params string[] awake) => Budget.OverCap(awake, name => Claims[name]);
}
