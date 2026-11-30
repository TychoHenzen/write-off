using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class FluidTests
{
    [Fact]
    public static void Name_TwoWordId_LowerCaseWords() =>
        Assert.Equal("hydraulic oil", new Fluid("hydraulic_oil").Name);

    [Fact]
    public static void ToString_TheId() => Assert.Equal("fuel", Tanks.Fuel.ToString());

    [Fact]
    public static void Fluid_OfAnEntry_ReadsItsId() =>
        Assert.Equal(Tanks.Water, new FluidMass { FluidId = "water", Mass = 1 }.Fluid);
}
