using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Every engine bell is dark, hot metal with a dark open mouth, so it reads against the pale skin.</summary>
public sealed class HullNozzleLookTests
{
    private const string BellLook = "engine-bell";

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_GivesEveryBellSlabTheBellLookAndNoSkinSlabThatLook()
    {
        foreach (var seed in Enumerable.Range(1, 12))
        {
            var slabs = Hauled.Definition(seed).Parts.Where(part => part.Slab is not null).ToList();
            var bell = slabs.Where(slab => slab.Id.Contains($"{SkinParts.Prefix}bell-", StringComparison.Ordinal));

            Assert.NotEmpty(bell);
            Assert.All(bell, slab => Assert.Equal(BellLook, slab.Look));
            Assert.DoesNotContain(slabs.Except(bell), slab => slab.Look == BellLook);
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_LeavesNoPitsOrIceOnABellSlab()
    {
        foreach (var bell in NozzleBells.All())
        {
            Assert.All(bell.Walls, slab => Assert.True(slab.Marks.Count == 0, $"{bell.Name}: {slab.Id} is marked"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_PlugsEveryThroatWithADiscOfTheBellLook()
    {
        foreach (var bell in NozzleBells.All())
        {
            var parts = Hauled.Definition(bell.Seed).Parts;
            var disc = parts.Single(part => part.Id == $"{SkinParts.Prefix}bell-{bell.Engine.Id}-disc");

            Assert.Equal(BellLook, disc.Look);
            Assert.True(disc.Slab!.Corners.Count >= 16, $"{bell.Name}: the disc has {disc.Slab.Corners.Count} corners");
            Assert.Empty(disc.Marks);
        }
    }
}
