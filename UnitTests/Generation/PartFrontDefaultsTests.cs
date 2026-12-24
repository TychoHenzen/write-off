using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// The front a part's model looks and the look a slice of it wears come only with the breakers and the airlock hatch,
/// so every other part, whatever model it has, is placed and drawn as it was before they existed.
/// </summary>
public sealed class PartFrontDefaultsTests
{
    private static readonly int[] Seeds = [.. Enumerable.Range(1, 40)];

    [Fact]
    [Trait("Keeps", "models")]
    public static void Define_AnyHauler_GivesEveryPartButABreakerNoFrontOfItsOwn()
    {
        var others = Seeds.SelectMany(seed => Hauled.Definition(seed).Parts).Where(part => part.Look != "breaker");

        Assert.All(others, part => Assert.Null(part.Front));
    }

    [Fact]
    [Trait("Keeps", "models")]
    public static void Define_AnyHauler_GivesEveryPartButAHatchNoSliceLook()
    {
        var others = Seeds.SelectMany(seed => Hauled.Definition(seed).Parts)
            .Where(part => part.Look != AirlockEnds.HatchLook);

        Assert.All(others, part => Assert.Empty(part.SliceLook));
    }

    [Fact]
    [Trait("Keeps", "models")]
    public static void Assemble_HaulerOfSeed1234_LooksEveryPartButABreakerIntoTheRoom()
    {
        var others = Hauled.Graph(1234).Parts.Where(part => part.Look != "breaker");

        Assert.All(others, part => Assert.Equal(PartFront.Room, part.Front));
    }
}
