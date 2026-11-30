using WriteOff.Core.Materials;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class MaterialTests
{
    [Fact]
    public static void Name_TwoWordId_LowerCaseWords() => Assert.Equal("insulation foam", Streams.InsulationFoam.Name);

    [Fact]
    public static void ToString_TheId() => Assert.Equal("light_alloy", Streams.LightAlloy.ToString());

    [Fact]
    public static void Material_OfAnEntry_ReadsItsId() =>
        Assert.Equal(Streams.Copper, new MaterialMass { MaterialId = "copper", Mass = 1 }.Material);
}
