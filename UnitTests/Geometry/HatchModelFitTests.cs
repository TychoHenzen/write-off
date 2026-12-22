using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>
/// The airlock hatch's model is 0.1 m deep, 2.9 m tall and 4.2 m wide, and a hatch plate is 0.1 m thick and 2.9 m tall
/// but as wide as its airlock, so the model has to stretch across to close the gap.
/// </summary>
public sealed class HatchModelFitTests
{
    private static readonly Box Hatch = new(new Vector3(0, 1.45f, 0), new Vector3(0.1f, 2.9f, 4.2f));

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(3.725f)]
    [InlineData(4.75f)]
    public static void Lengthwise_HatchPlateOfAnyWidth_FillsThePlateWithoutTurningTheModel(float width)
    {
        var plate = new Box(new Vector3(5, -1.45f, -20), new Vector3(0.1f, 2.9f, width));

        var placed = Placing.Placed(ModelFit.Lengthwise(Hatch, plate), Hatch);

        Placing.Near(plate, placed);
    }
}
