using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>Models are placed by the box their corners land in, so most tests compare that box.</summary>
public sealed class ModelFitTests
{
    // A model 2 m wide, 1 m tall and 1 m deep, drawn off its own origin as model files often are.
    private static readonly Box Console = new(new Vector3(5, 5, 5), new Vector3(2, 1, 1));

    // A girder model 2 m long along X, 0.2 m tall and 0.1 m wide.
    private static readonly Box Girder = new(Vector3.Zero, new Vector3(2, 0.2f, 0.1f));

    private static readonly Box Roomy = new(new Vector3(10, 0, 0), new Vector3(4, 4, 4));

    [Fact]
    public static void Upright_RoomToGrow_GrowsEvenlyUntilItMeetsTheBox()
    {
        var placed = Placing.Placed(ModelFit.Upright(Console, Roomy), Console);

        AssertVector.Near(new Vector3(4, 2, 2), placed.Size);
    }

    [Fact]
    public static void Upright_RoomAbove_RestsOnTheFloorCentredAcross()
    {
        var placed = Placing.Placed(ModelFit.Upright(Console, Roomy), Console);

        AssertVector.Near(new Vector3(10, -1, 0), placed.Center);
    }

    [Fact]
    public static void Upright_BoxLongAcrossTheModel_TurnsAQuarterToFit()
    {
        var part = new Box(Vector3.Zero, new Vector3(1, 1, 2));

        var placed = Placing.Placed(ModelFit.Upright(Console, part), Console);

        AssertVector.Near(part.Size, placed.Size);
    }

    [Fact]
    public static void Lengthwise_UprightPost_StretchesAlongThePost()
    {
        var post = new Box(new Vector3(-4, 0.4f, -12), new Vector3(0.4f, 6.8f, 0.4f));

        var placed = Placing.Placed(ModelFit.Lengthwise(Girder, post), Girder);

        Placing.Near(post, placed);
    }

    [Theory]
    [InlineData(0.4f, 6.8f, 0.4f)]
    [InlineData(8.4f, 0.4f, 0.4f)]
    [InlineData(1.2f, 1.2f, 32)]
    public static void Lengthwise_AnyBeam_NeverMirrorsTheModel(float x, float y, float z)
    {
        var fit = ModelFit.Lengthwise(Girder, new Box(Vector3.Zero, new Vector3(x, y, z)));

        Assert.True(fit.GetDeterminant() > 0);
    }

    [Fact]
    public static void Into_Frame_FillsItsBox()
    {
        var keel = Placing.Part(PartKind.Frame, new Vector3(1.2f, 1.2f, 32));

        var placed = Placing.Placed(ModelFit.Into(keel, Girder), Girder);

        Placing.Near(keel.Shape.Bounds(), placed);
    }

    [Fact]
    public static void Into_Component_GrowsEvenlyAlongTheLongSide()
    {
        var tank = Placing.Part(PartKind.Component, new Vector3(1.4f, 1.8f, 2.4f));

        var placed = Placing.Placed(ModelFit.Into(tank, Console), Console);

        AssertVector.Near(new Vector3(1.2f, 1.2f, 2.4f), placed.Size);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    public static void Upright_FlatModel_Throws(float x, float y, float z) =>
        Assert.Throws<ArgumentException>(() => ModelFit.Upright(new Box(Vector3.Zero, new Vector3(x, y, z)), Roomy));

    [Fact]
    public static void Lengthwise_FlatModel_Throws() =>
        Assert.Throws<ArgumentException>(() => ModelFit.Lengthwise(new Box(Vector3.Zero, Vector3.UnitX), Roomy));
}
