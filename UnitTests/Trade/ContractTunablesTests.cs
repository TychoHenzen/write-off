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
}
