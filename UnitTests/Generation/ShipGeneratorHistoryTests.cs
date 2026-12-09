using WriteOff.Core.Generation;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ShipGeneratorHistoryTests
{
    // ASSUMPTION: a hauler's engineering is its reactor module, because the generator has no module named engineering
    // and the reactor is where the ship's power plant and its cabling sit.
    [Fact]
    [Trait("Example", "E3")]
    public static void Generate_SeedsOneTo200_SomeHaulersHistoryHoldsAFireInEngineering()
    {
        var events = Enumerable.Range(1, 200).SelectMany(seed => ShipGenerator.Generate(seed).History);

        Assert.Contains(events, served => served is { Kind: ServiceEventKind.Fire, Module: ModuleKind.Reactor });
    }
}
