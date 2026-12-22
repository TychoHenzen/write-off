using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Trade;

public sealed class ContractTunablesTests
{
    [Fact]
    public static void Problems_ContractsWithNoOffer_SayTheyNeedOne()
    {
        var bare = Trading.Trade.Contracts with { Offers = [] };

        var problems = string.Concat(bare.Problems(Trading.Trade.Drift));

        Assert.Contains("at least one offer", problems, StringComparison.Ordinal);
    }

    [Fact]
    public static void Problems_AnOfferWithNegativeStanding_SaysSo()
    {
        var offers = Trading.Trade.Contracts.Offers.Select(offer => offer with { MinStanding = -1 });
        var bad = Trading.Trade.Contracts with { Offers = [.. offers] };

        var problems = string.Concat(bad.Problems(Trading.Trade.Drift));

        Assert.Contains("min_standing must not be below 0", problems, StringComparison.Ordinal);
    }
}
