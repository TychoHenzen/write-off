using WriteOff.Core.Sorting;

namespace WriteOff.UnitTests.Support;

/// <summary>What the recovery bay pays for crew remains, in round numbers for the tests.</summary>
internal static class RecoveryPay
{
    public static RecoveryRule Rule { get; } = new()
    {
        FeeCredits = 600,
        RoughShare = 0.25,
        BonusCredits = 400,
        Morale = 3,
    };
}
