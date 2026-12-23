using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>A part names which way its model's front looks, and the model turns to that side.</summary>
public sealed class ModelFrontTests
{
    // A breaker model 0.45 m wide along X, 0.6 m tall and 0.3 m deep, its lever and panel on its +Z face.
    private static readonly Box Breaker = new(new Vector3(0, 0, 0.15f), new Vector3(0.45f, 0.6f, 0.3f));

    [Theory]
    [InlineData(-3)]
    [InlineData(3)]
    public static void Into_AftFront_LooksAftWhicheverSideThePartStandsOn(float x)
    {
        var part = Fitting(x, new Vector3(0.45f, 0.6f, 0.3f), PartFront.Aft);

        var fit = ModelFacing.Into(part, Breaker);

        AssertVector.Near(Vector3.UnitZ, Vector3.TransformNormal(Vector3.UnitZ, fit));
        Placing.Near(part.Shape.Bounds(), Placing.Placed(fit, Breaker));
    }

    [Theory]
    [InlineData(-3, -1)]
    [InlineData(3, 1)]
    public static void Into_OutwardFront_LooksAwayFromTheMiddleLine(float x, float away)
    {
        var part = Fitting(x, new Vector3(0.3f, 0.6f, 0.45f), PartFront.Outward);

        var fit = ModelFacing.Into(part, Breaker);

        AssertVector.Near(new Vector3(away, 0, 0), Vector3.TransformNormal(Vector3.UnitZ, fit));
        Placing.Near(part.Shape.Bounds(), Placing.Placed(fit, Breaker));
    }

    [Theory]
    [InlineData(-3, 1)]
    [InlineData(3, -1)]
    public static void Into_RoomFront_LooksTowardTheMiddleLine(float x, float toward)
    {
        var part = Fitting(x, new Vector3(0.3f, 0.6f, 0.45f), PartFront.Room);

        var fit = ModelFacing.Into(part, Breaker);

        AssertVector.Near(new Vector3(toward, 0, 0), Vector3.TransformNormal(Vector3.UnitZ, fit));
        Placing.Near(part.Shape.Bounds(), Placing.Placed(fit, Breaker));
    }

    private static Part Fitting(float x, Vector3 size, PartFront front) => new()
    {
        Id = new PartId("breaker"),
        Kind = PartKind.Component,
        Shape = Prism.FromBox(new Vector3(x, 0, 0), size),
        Composition = [],
        Front = front,
    };
}
