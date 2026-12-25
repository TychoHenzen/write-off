using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Every kind of module has two kits to choose from for every maker and size class.</summary>
public sealed class ModuleKitCountTests
{
    private const int FewestKits = 2;

    [Fact]
    [Trait("Example", "E3")]
    public static void Modules_ShippedData_HaveTwoKitsForEveryMakerAndClass()
    {
        var lacking = from entry in Hauled.Tunables.Modules.All
                      from maker in Enum.GetValues<ShipMaker>()
                      from size in Enum.GetValues<ShipClass>()
                      where entry.Value.Kits.Count(kit => kit.Fits(maker, size)) < FewestKits
                      select $"{entry.Key} has fewer than two kits for {maker} ships of class {size}";

        Assert.Empty(lacking);
    }
}
