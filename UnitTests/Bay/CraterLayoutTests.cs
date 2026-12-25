using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Bay;

/// <summary>A 100 m asteroid with a 10 m bite around (1, 2, 3), whose lumps reach 2 m further.</summary>
public sealed class CraterLayoutTests
{
    [Fact]
    public static void AboveFloor_FloorThroughTheBite_RunsFromTheFloorToTheTopOfTheBite() =>
        Assert.Equal(new Box(new(1, 4, 3), new(24, 20, 24)), Rocks.Crater.AboveFloor(-6));

    [Fact]
    public static void AboveFloor_BiteStretchedAlongX_WidensTheBoxAlongX() =>
        Assert.Equal(
            new Box(new(1, 4, 3), new(48, 20, 24)),
            (Rocks.Crater with { Bite = Rocks.Ball with { Stretch = new(2, 1, 1) } }).AboveFloor(-6));

    [Fact]
    public static void Chamber_ReadAsCentreAndSize_IsThatBox() =>
        Assert.Equal(new Box(new(1, 2, -10), new(4, 4, 4)), Rocks.Crater.Chamber);

    [Fact]
    public static void Problems_UsableCrater_None() => Assert.Empty(Rocks.Crater.Problems());

    [Fact]
    public static void Problems_UnusableValues_NamesEachWithItsPart()
    {
        var broken = Rocks.Crater with
        {
            Asteroid = Rocks.Ball with { Radius = -1 },
            Bite = Rocks.Ball with { Rings = 0 },
            Outcrop = Rocks.Ball with { Segments = 2 },
            ChamberSize = new Vector3(4, 0, 4),
        };

        var names = broken.Problems().Select(problem => problem.Split(' ')[0]).ToList();

        Assert.Equal(
            ["asteroid.radius", "asteroid.lumps", "bite.rings", "outcrop.segments", "chamber_size.y"], names);
    }
}
