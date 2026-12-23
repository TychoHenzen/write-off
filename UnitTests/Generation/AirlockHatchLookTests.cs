using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// The airlock's outer wall is drawn as a hatch, so it has a look of its own, while its ceiling keeps the plate look
/// that marks the airlock from outside.
/// </summary>
public sealed class AirlockHatchLookTests
{
    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(1234)]
    public static void Define_AnyHauler_GivesEveryAirlockHatchTheHatchLook(int seed)
    {
        var hatches = Hauled.Definition(seed).Parts.Where(part => part.Id.Contains("airlock-hatch")).ToList();

        Assert.NotEmpty(hatches);
        Assert.All(hatches, hatch => Assert.Equal(AirlockEnds.HatchLook, hatch.Look));
        Assert.All(hatches, hatch => Assert.Equal(PartKind.Plate, hatch.Kind));
    }

    [Theory]
    [Trait("Keeps", "ceiling")]
    [InlineData(1)]
    [InlineData(2)]
    public static void Define_AnyHauler_KeepsEveryAirlockCeilingAsAPlateWithTheAirlockLook(int seed)
    {
        var ceilings = Hauled.Definition(seed).Parts.Where(part => part.Id.Contains("airlock-ceiling")).ToList();

        Assert.NotEmpty(ceilings);
        Assert.All(ceilings, ceiling => Assert.Equal(AirlockEnds.Look, ceiling.Look));
    }
}
