using WriteOff.Core.Materials;
using WriteOff.Core.Scanning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

/// <summary>The overlay of the catalog of <see cref="Drops"/>: ferrous is #c8423b and light alloy #4fa3e0.</summary>
public sealed class MaterialOverlayTests
{
    private static readonly MaterialOverlay Overlay = new(Drops.Rules.Catalog);

    [Fact]
    public static void Materials_Catalog_InTheFileOrder() =>
        Assert.Equal([Streams.Ferrous, Streams.LightAlloy], Overlay.Materials);

    [Fact]
    public static void ColourOf_ListedMaterial_TheCatalogColour() =>
        Assert.Equal(new Rgb(0x4f, 0xa3, 0xe0), Overlay.ColourOf(Streams.LightAlloy));

    [Fact]
    public static void ColourOf_UnlistedMaterial_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Overlay.ColourOf(Streams.Copper));

    [Fact]
    public static void Shows_CompoundPart_TheMaterialItHoldsMostOf() =>
        Assert.Equal(Streams.LightAlloy, MaterialOverlay.Shows(Drops.Part("panel", 12, 48)));

    [Fact]
    public static void Shows_SlagHeavierThanAnyMaterial_StillTheMainMaterial()
    {
        var beam = Drops.Part("beam", 10, 0);

        Assert.Equal(Streams.Ferrous, MaterialOverlay.Shows(beam with { Slag = 50 }));
    }

    [Fact]
    public static void Constructor_ColourNotHex_Throws() =>
        Assert.Throws<ArgumentException>(() => new MaterialOverlay([Drops.Listing("ferrous", "red")]));
}
