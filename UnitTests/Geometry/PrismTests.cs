using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

public sealed class PrismTests
{
    private static readonly Prism Panel = Prism.FromBox(new Vector3(1, 2, 3), new Vector3(4, 0.5f, 2));

    public static TheoryData<Vector3, Vector3> ThinnestAxes { get; } = new()
    {
        { new(0.1f, 3, 2), Vector3.UnitX },
        { new(3, 0.1f, 2), Vector3.UnitY },
        { new(3, 2, 0.1f), Vector3.UnitZ },
        { new(2, 3, 0.1f), Vector3.UnitZ },
        { new(1, 1, 1), Vector3.UnitX },
    };

    [Theory]
    [MemberData(nameof(ThinnestAxes))]
    public static void FromBox_AnySize_ThinnestAxisIsTheRightHandedNormal(Vector3 size, Vector3 normal)
    {
        var prism = Prism.FromBox(Vector3.Zero, size);

        Assert.Equal(normal, prism.Normal);
        Assert.Equal(Vector3.Dot(size, normal), prism.Thickness);
    }

    [Fact]
    public static void Centroid_FromBox_IsTheBoxCenter() => AssertVector.Near(new Vector3(1, 2, 3), Panel.Centroid);

    [Fact]
    public static void Bounds_FromBox_IsTheBox() =>
        Assert.Equal(new Box(new(1, 2, 3), new(4, 0.5f, 2)), Panel.Bounds());

    [Fact]
    public static void Corners_Rectangle_BackRingThenFrontRing()
    {
        var corners = Panel.Corners();

        Assert.Equal(8, corners.Count);
        Assert.All(corners.Take(4), corner => Assert.Equal(1.75f, corner.Y));
        Assert.All(corners.Skip(4), corner => Assert.Equal(2.25f, corner.Y));
    }

    [Fact]
    public static void Faces_Rectangle_SixFacesPointingOutward()
    {
        var center = Panel.Bounds().Center;

        var faces = Panel.Faces();

        Assert.Equal(6, faces.Count);
        Assert.All(faces, face => Assert.True(Vector3.Dot(face.Normal, Middle(face) - center) > 0));
    }

    [Fact]
    public static void Faces_Rectangle_EachLoopTurnsAroundItsNormal() =>
        Assert.All(Panel.Faces(), face =>
            AssertVector.Near(face.Normal, Vector3.Normalize(Vector3.Cross(
                face.Loop[1] - face.Loop[0],
                face.Loop[2] - face.Loop[1]))));

    public static TheoryData<Vector3, float> Distances { get; } = new()
    {
        { new(1, 2, 3), 0 },
        { new(3, 2.25f, 4), 0 },
        { new(1, 3.25f, 3), 1 },
        { new(6, 2, 3), 3 },
        { new(6, 6.25f, 3), 5 },
    };

    [Theory]
    [MemberData(nameof(Distances))]
    public static void DistanceTo_Point_MeasuresToTheNearestSurface(Vector3 point, float expected) =>
        Assert.Equal(expected, Panel.DistanceTo(point), 4);

    private static Vector3 Middle(PrismFace face) =>
        face.Loop.Aggregate(Vector3.Zero, (sum, corner) => sum + corner) / face.Loop.Count;
}
