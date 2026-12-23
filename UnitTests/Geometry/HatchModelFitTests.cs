using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>
/// The airlock hatch's model is 0.1 m deep, 2.9 m tall and 4.2 m wide, and a hatch plate is 0.1 m thick and 2.9 m tall
/// but as wide as its airlock, so the model stretches across to close the gap. A narrow hatch is still a door standing
/// up, never one lying on its side.
/// </summary>
public sealed class HatchModelFitTests
{
    private static readonly Box Hatch = new(new Vector3(0, 1.45f, 0), new Vector3(0.1f, 2.9f, 4.2f));

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1.543f)]
    [InlineData(2.023f)]
    [InlineData(3.725f)]
    [InlineData(4.75f)]
    public static void Stretched_HatchPlateOfAnyWidth_FillsThePlateWithoutTurningTheModel(float width)
    {
        var plate = new Box(new Vector3(5, -1.45f, -20), new Vector3(0.1f, 2.9f, width));

        var fit = ModelFit.Stretched(Hatch, plate);

        Placing.Near(plate, Placing.Placed(fit, Hatch));
        AssertVector.Near(Vector3.UnitX, Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitX, fit)));
        AssertVector.Near(Vector3.UnitY, Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitY, fit)));
        Assert.True(Vector3.TransformNormal(Vector3.UnitZ, fit).Z > 0);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Stretched_ModelOfNoSize_Throws()
    {
        var flat = new Box(Vector3.Zero, new Vector3(0, 1, 1));

        Assert.Throws<ArgumentException>(() => ModelFit.Stretched(flat, Hatch));
    }
}
