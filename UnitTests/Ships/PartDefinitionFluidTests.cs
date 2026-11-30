using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>The checks a ship file's fluids pass when it loads.</summary>
public sealed class PartDefinitionFluidTests
{
    [Fact]
    public static void Problems_FullTank_None() => Assert.Empty(ShipFiles.With([Tanks.Tank], []).Problems());

    [Fact]
    public static void Problems_FluidListNull_None() =>
        Assert.Empty(ShipFiles.With([Tanks.Tank with { Fluids = null! }], []).Problems());

    [Fact]
    public static void Problems_PlateHoldingFluid_SaysOnlyAComponentCan() =>
        Assert.Equal(
            ["tank holds fluid, but only a component can"],
            ShipFiles.With([Tanks.Tank with { Kind = PartKind.Plate }], []).Problems());

    [Fact]
    public static void Problems_BadMassAndRepeatedFluid_NamesTheFluid()
    {
        var tank = Tanks.Tank with { Fluids = [FluidMass.Of(Tanks.Fuel, -1), FluidMass.Of(Tanks.Fuel, 5)] };

        Assert.Equal(
            ["tank.fuel must be above 0, was -1", "tank lists fuel more than once"],
            ShipFiles.With([tank], []).Problems());
    }
}
