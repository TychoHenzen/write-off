using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

public sealed class ModelFacingTests
{
    // A locker model 2 m wide along X, 1 m tall and 1 m deep, its doors on its +Z face, drawn off its own origin.
    private static readonly Box Locker = new(new Vector3(5, 5, 5), new Vector3(2, 1, 1));

    [Theory]
    [InlineData(-3, 1)]
    [InlineData(3, -1)]
    public static void Into_PartToOneSide_TurnsTheFrontToTheMiddleLine(float x, float toward)
    {
        var fit = ModelFacing.Into(Beside(x), Locker);

        AssertVector.Near(new Vector3(toward, 0, 0), Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, fit)));
    }

    [Theory]
    [InlineData(-3)]
    [InlineData(3)]
    public static void Into_PartToOneSide_FillsTheBoxAlongTheWall(float x)
    {
        var part = Beside(x);

        var placed = Placing.Placed(ModelFacing.Into(part, Locker), Locker);

        Placing.Near(part.Shape.Bounds(), placed);
    }

    [Fact]
    public static void Into_PartOnTheMiddleLine_StandsAsAnUprightModel()
    {
        var part = Placing.Part(PartKind.Component, new Vector3(1, 1, 2));

        var fit = ModelFacing.Into(part, Locker);

        Assert.Equal(ModelFit.Upright(Locker, part.Shape.Bounds()), fit);
    }

    [Theory]
    [InlineData(-3)]
    [InlineData(0)]
    [InlineData(3)]
    public static void Fore_PartAnywhereAcrossTheShip_TurnsTheFrontToTheBow(float x)
    {
        var fit = ModelFacing.Fore(Beside(x), Locker);

        AssertVector.Near(new Vector3(0, 0, -1), Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, fit)));
    }

    [Fact]
    public static void Fore_Part_FillsItsBoxAtTheModelsProportions()
    {
        var part = Beside(3);

        var placed = Placing.Placed(ModelFacing.Fore(part, Locker), Locker);

        AssertVector.Near(part.Shape.Bounds().Center - new Vector3(0, 0.25f, 0), placed.Center);
        AssertVector.Near(new Vector3(1, 0.5f, 0.5f), placed.Size);
    }

    // A part 1 m deep across the ship, 1 m tall and 2 m long, its middle x metres to starboard.
    private static Part Beside(float x) => new()
    {
        Id = new PartId("locker"),
        Kind = PartKind.Component,
        Shape = Prism.FromBox(new Vector3(x, 0, 0), new Vector3(1, 1, 2)),
        Composition = [],
    };
}
