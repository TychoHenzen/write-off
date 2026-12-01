using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class StrippingTests
{
    private static readonly PartId Panel = Benches.Panel.Id;

    [Fact]
    public static void Strip_FreePart_LeavesTheShipAndSplitsNothing()
    {
        var stripped = Stripping.Strip(Benches.Ship(), Panel);

        Assert.False(stripped.Graph.Has(Panel));
        Assert.Equal(["keel"], stripped.Graph.Parts.Select(part => part.Id.Value));
        Assert.Equal(Panel, stripped.Part);
        Assert.Null(stripped.Split);
    }

    [Fact]
    public static void Strip_RepeatedMaterial_EachMaterialOnceInIdOrder()
    {
        var mixed = Benches.Panel with
        {
            Composition = [MaterialMass.Of(Streams.LightAlloy, 40), MaterialMass.Of(Streams.Ferrous, 12),
                MaterialMass.Of(Streams.LightAlloy, 8)],
        };

        var stripped = Stripping.Strip(new StructureGraph(new PartId("keel"), [Keel, mixed], []), Panel);

        Assert.Equal(
            [MaterialMass.Of(Streams.Ferrous, 12), MaterialMass.Of(Streams.LightAlloy, 48)],
            stripped.Materials);
    }

    [Fact]
    public static void Strip_ScorchedPart_TheSlagReachesNoBin()
    {
        var scorched = Benches.Panel with { Slag = 3 };

        var stripped = Stripping.Strip(new StructureGraph(new PartId("keel"), [Keel, scorched], []), Panel);

        Assert.Equal(60, stripped.Materials.Sum(entry => entry.Mass));
    }

    [Fact]
    public static void Strip_JoinedPart_Throws()
    {
        var joint = new Joint
        {
            Id = new JointId(0),
            Kind = JointKind.Bolt,
            A = Keel.Id,
            B = Panel,
            Position = Vector3.Zero,
        };
        var ship = new StructureGraph(Keel.Id, [Keel, Benches.Panel], [joint]);

        Assert.Throws<ArgumentException>(() => Stripping.Strip(ship, Panel));
    }

    [Fact]
    public static void Strip_Keel_Throws() =>
        Assert.Throws<ArgumentException>(() => Stripping.Strip(Benches.Ship(), new PartId("keel")));

    [Fact]
    public static void Strip_PartHoldingFluid_Throws() =>
        Assert.Throws<ArgumentException>(() => Stripping.Strip(Benches.Ship(Benches.Tank), Benches.Tank.Id));

    [Fact]
    public static void Strip_UnknownPart_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Stripping.Strip(Benches.Ship(), new PartId("nose")));

    private static Part Keel => Benches.Ship().Part(new PartId("keel"));
}
