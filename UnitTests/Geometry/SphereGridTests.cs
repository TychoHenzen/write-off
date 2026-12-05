using System.Numerics;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

/// <summary>Spheres built on a grid of 5 rings of 8 points, unless a test says otherwise.</summary>
public sealed class SphereGridTests
{
    private static readonly IndexedMesh Ball = SphereGrid.Build(5, 8, direction => direction);

    [Fact]
    public static void Build_FiveRingsOfEight_HasBothPolesAndEveryRingPoint()
    {
        Assert.Equal(2 + (5 * 8), Ball.Vertices.Count);
        Assert.Equal(Vector3.UnitY, Ball.Vertices[0]);
        Assert.Equal(-Vector3.UnitY, Ball.Vertices[^1]);
    }

    [Fact]
    public static void Build_FiveRingsOfEight_HasTwoTrianglesPerRingPoint() =>
        Assert.Equal(3 * 2 * 5 * 8, Ball.Triangles.Count);

    [Theory]
    [InlineData(1, 3)]
    [InlineData(5, 8)]
    [InlineData(12, 7)]
    public static void Build_AnyGrid_IsClosedWithEveryEdgeRunOnceEachWay(int rings, int segments)
    {
        var triangles = SphereGrid.Build(rings, segments, direction => direction).Triangles;

        var edges = Enumerable.Range(0, triangles.Count / 3).SelectMany(at => Edges(triangles, 3 * at)).ToList();

        Assert.Equal(edges.Count, edges.Distinct().Count());
        Assert.All(edges, edge => Assert.Contains(new Edge(edge.To, edge.From), edges));
    }

    [Fact]
    public static void Build_UnitSphere_FacesRunClockwiseSeenFromOutside()
    {
        var fine = SphereGrid.Build(40, 80, direction => direction);

        Assert.InRange(InwardVolume(fine), 0.98f * 4 / 3 * MathF.PI, 4 / 3f * MathF.PI);
    }

    [Fact]
    public static void Build_ShiftedSurface_PlacesEachPointWhereTheSurfaceSays()
    {
        var shifted = SphereGrid.Build(5, 8, direction => (2 * direction) + Vector3.UnitX);

        Assert.All(shifted.Vertices, vertex => Assert.Equal(2, Vector3.Distance(vertex, Vector3.UnitX), 4));
    }

    // Clockwise faces seen from outside have normals, by the right-hand rule, that point in, so the volume comes out
    // positive only when it is summed with the sign flipped.
    private static float InwardVolume(IndexedMesh mesh) =>
        -Enumerable.Range(0, mesh.Triangles.Count / 3).Sum(at =>
        {
            var corners = mesh.Triangles.Skip(3 * at).Take(3).Select(index => mesh.Vertices[index]).ToList();
            return Vector3.Dot(corners[0], Vector3.Cross(corners[1], corners[2])) / 6;
        });

    private static IEnumerable<Edge> Edges(IReadOnlyList<int> triangles, int first) =>
    [
        new(triangles[first], triangles[first + 1]),
        new(triangles[first + 1], triangles[first + 2]),
        new(triangles[first + 2], triangles[first]),
    ];

    private readonly record struct Edge(int From, int To);
}
