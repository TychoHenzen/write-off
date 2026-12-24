using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>No slab of the skin outweighs what the grapple moves, however heavy the maker's steel is.</summary>
public sealed class HullSkinSplitTests
{
    [Fact]
    [Trait("Example", "E9")]
    public static void Define_AHeavySkin_IsCutIntoSlabsTheGrappleCanMove()
    {
        var heavy = Heavy(40);

        var light = Slabs(Hauled.Tunables);
        var cut = Slabs(heavy);

        Assert.True(cut.Count > light.Count, "the heavy skin has more slabs");
        Assert.All(cut, slab => Assert.True(slab.Materials.Sum(each => each.Mass) <= heavy.Layout.HeaviestHoldPlate));
    }

    [Fact]
    public static void Define_TheShippedSkin_NeedsNoCutBecauseItIsLight()
    {
        var plan = Slabs(Hauled.Tunables);

        Assert.All(plan, slab => Assert.True(slab.Materials.Sum(each => each.Mass) < 100));
    }

    [Theory]
    [InlineData("skin-hull-0-1", true)]
    [InlineData("skin-bell-drive5-2-0", true)]
    [InlineData("keel", false)]
    [InlineData("cargo3-roof-0", false)]
    public static void Is_AnId_SaysWhetherItIsTheSkins(string id, bool skin) =>
        Assert.Equal(skin, SkinParts.Is(id));

    private static GeneratorTunables Heavy(double mass) => Hauled.Tunables with
    {
        Makers = Hauled.Tunables.Makers with
        {
            MeridianKinetic = Hauled.Tunables.Makers.MeridianKinetic with
            {
                Skin = Hauled.Tunables.Makers.MeridianKinetic.Skin with { MassPerSquareMetre = mass },
            },
        },
    };

    private static IReadOnlyList<WriteOff.Core.Ships.PartDefinition> Slabs(GeneratorTunables tunables) =>
        [.. GeneratedShipAssembly.Define(ShipGenerator.Draft(2, tunables), tunables).Parts
            .Where(part => part.Slab is not null)];
}
