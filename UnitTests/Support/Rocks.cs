using System.Numerics;
using WriteOff.Core.Bay;

namespace WriteOff.UnitTests.Support;

/// <summary>Small rock balls and craters for the bay tests.</summary>
internal static class Rocks
{
    /// <summary>A ball of radius 10 m around (1, 2, 3), with lumps of 1.5 m and 0.5 m.</summary>
    public static RockBall Ball { get; } = new()
    {
        Center = new(1, 2, 3),
        Radius = 10,
        Seed = 4,
        Lumps = [new NoiseLayer { Height = 1.5f, Spacing = 6 }, new NoiseLayer { Height = 0.5f, Spacing = 2 }],
        Rings = 6,
        Segments = 12,
    };

    /// <summary>
    /// A 100 m asteroid around the origin, with <see cref="Ball"/> bitten out of it, a 4 m chamber behind the bite and
    /// a 5 m outcrop of rock off to one side.
    /// </summary>
    public static CraterLayout Crater { get; } = new()
    {
        Asteroid = Ball with { Center = Vector3.Zero, Radius = 100 },
        Bite = Ball,
        Outcrop = Ball with { Center = new(30, 2, 3), Radius = 5 },
        ChamberCenter = new(1, 2, -10),
        ChamberSize = new(4, 4, 4),
    };
}
