using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class GeneratedShipAssemblyTests
{
    private const float Slack = 0.02f;

    // Joints nearer than this, in metres, the radius of a joint's marker, look like one.
    private const float MarkerRadius = 0.12f;

    [Theory]
    [Trait("Example", "E1")]
    [InlineData(1, "Halvorsen Yards, early, 55 m")]
    [InlineData(2, "Meridian Kinetic, middle, 55 m")]
    public static void Define_Seed_NamesTheShipByMakerEraAndLength(int seed, string name) =>
        Assert.Equal(name, Hauled.Definition(seed).Name);

    [Theory]
    [Trait("Example", "E1")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    public static void Define_Seed_IsAsLongAsItsStatsSay(int seed)
    {
        var parts = Hauled.Definition(seed).Parts;

        var bounds = Box.Around(parts.SelectMany(part =>
            new[] { part.Center - (part.Size / 2), part.Center + (part.Size / 2) }));

        Assert.Equal(Hauled.Ship(seed).Stats.Length, bounds.Size.Z, 0.001f);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public static void Define_Seed_AssemblesIntoOnePieceAroundTheKeel(int seed)
    {
        var graph = Hauled.Graph(seed);

        Assert.Equal(graph.Parts.Count, graph.ConnectedTo(graph.Keel).Count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    public static void Define_Seed_NoTwoPartsOverlap(int seed)
    {
        var parts = Hauled.Definition(seed).Parts;

        var overlapping = parts.SelectMany((part, at) => parts.Skip(at + 1)
            .Where(other => Clearances.Gap(Hauled.Bounds(part), Hauled.Bounds(other)) < -Slack)
            .Select(other => $"{part.Id} and {other.Id}"));

        Assert.Empty(overlapping);
    }

    [Fact]
    public static void Define_SeedsOneTo200_NoTwoJointsOfTheSamePartsLookLikeOne() =>
        Assert.All(Enumerable.Range(1, 200), seed => Assert.Empty(
            Hauled.Definition(seed).Joints
                .GroupBy(joint => (joint.A, joint.B))
                .Where(pair => pair.Zip(pair.Skip(1))
                    .Any(next => Vector3.Distance(next.First.At, next.Second.At) < MarkerRadius))
                .Select(pair => pair.Key)));

    [Fact]
    public static void Define_SameSeed_GivesTheSameShip() =>
        Assert.Equal(Places(Hauled.Definition(1)), Places(Hauled.Definition(1)));

    [Fact]
    public static void Define_ThingStandingOverAnOpenChannel_FailsNamingIt()
    {
        var cargo = Hauled.Tunables.Modules.Cargo;
        var kit = cargo.Kits[0];
        var astray = cargo with { Kits = [kit with { Props = [kit.Props[0] with { X = 1.5f }] }] };
        var tunables = Hauled.Tunables with { Modules = Hauled.Tunables.Modules with { Cargo = astray } };

        var error = Assert.Throws<InvalidDataException>(() =>
            GeneratedShipAssembly.Define(Hauled.Ship(1), tunables));

        Assert.Equal("cargo3-crate-0 stands over no deck plate", error.Message);
    }

    private static IEnumerable<(string, Vector3, Vector3)> Places(ShipDefinition ship) =>
        ship.Parts.Select(part => (part.Id, part.Center, part.Size));
}
