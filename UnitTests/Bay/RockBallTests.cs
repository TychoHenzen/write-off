using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>A ball of radius 10 m around (1, 2, 3) whose lumps add up to 2 m.</summary>
public sealed class RockBallTests
{
    [Fact]
    public static void Mesh_LumpyBall_KeepsEveryPointWithinTheLumpsOfTheRadius() =>
        Assert.All(
            Rocks.Ball.Mesh().Vertices,
            vertex => Assert.InRange(Vector3.Distance(vertex, Rocks.Ball.Center), 8, 12));

    [Fact]
    public static void Mesh_StretchedTwiceAlongX_KeepsEveryPointWithinTheLumpsOnceTheStretchIsUndone()
    {
        var stretched = Rocks.Ball with { Stretch = new(2, 1, 1) };

        Assert.All(
            stretched.Mesh().Vertices,
            vertex => Assert.InRange(((vertex - stretched.Center) / stretched.Stretch).Length(), 8, 12));
    }

    [Fact]
    public static void Mesh_LumpyBall_IsNotASmoothSphere()
    {
        var distances = Rocks.Ball.Mesh().Vertices.Select(vertex => Vector3.Distance(vertex, Rocks.Ball.Center));

        Assert.True(distances.Max() - distances.Min() > 0.5f);
    }

    [Fact]
    public static void Mesh_SameBall_GivesTheSamePoints() =>
        Assert.Equal(Rocks.Ball.Mesh().Vertices, Rocks.Ball.Mesh().Vertices);

    [Fact]
    public static void Mesh_AnotherSeed_MovesThePoints() =>
        Assert.NotEqual(Rocks.Ball.Mesh().Vertices, (Rocks.Ball with { Seed = 5 }).Mesh().Vertices);

    [Fact]
    public static void Mesh_SixRingsOfTwelve_HasAPointPerRingPointAndBothPoles() =>
        Assert.Equal(2 + (6 * 12), Rocks.Ball.Mesh().Vertices.Count);

    [Fact]
    public static void Problems_UsableBall_None() => Assert.Empty(Rocks.Ball.Problems("ball"));

    [Fact]
    public static void Problems_UnusableValues_NamesEach()
    {
        var flat = Rocks.Ball with
        {
            Radius = 0,
            Lumps = [new NoiseLayer { Height = 0, Spacing = -1 }],
            Rings = 0,
            Segments = 2,
        };

        var names = flat.Problems("ball").Select(problem => problem.Split(' ')[0]).ToList();

        Assert.Equal(
            [
                "ball.radius", "ball.lumps[0].height", "ball.lumps[0].spacing", "ball.rings", "ball.segments",
                "ball.lumps",
            ],
            names);
    }

    [Fact]
    public static void Problems_FlatStretch_NamesTheAxis() =>
        Assert.Equal(
            ["ball.stretch.y"],
            (Rocks.Ball with { Stretch = new(1, 0, 1) }).Problems("ball").Select(problem => problem.Split(' ')[0]));

    [Fact]
    public static void Problems_LumpsAsTallAsTheRadius_SaysTheBallTurnsInsideOut() =>
        Assert.Equal(
            ["ball.lumps are as tall as its radius, which turns the ball inside out"],
            (Rocks.Ball with { Radius = 2 }).Problems("ball"));
}
