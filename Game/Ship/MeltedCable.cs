using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Ship;

/// <summary>
/// Builds the mesh of a cable a fire melted, in place of its box: a round sheath down the middle of the box, slumped
/// and blistered, with drips of melted insulation hanging under it and stretches where it melted off to bare the
/// thinner copper core. The sheath wears its melt over the cable's own colour, and the core is a surface of its own.
/// </summary>
public static class MeltedCable
{
    private const int CoreSides = 8;
    private const float CoreShare = 0.45f;
    private const float CoreRingsPerMetre = 10;

    /// <summary>
    /// The melted cable in <paramref name="shape"/>, which <see cref="RunLine.Fits"/>, whose look is
    /// <paramref name="surface"/>.
    /// </summary>
    public static ArrayMesh Build(Prism shape, Material surface, MeltedCableArt art)
    {
        var line = new CableLine(shape.Bounds());
        var colour = LookColour.Of(surface);
        var sheath = new MeltedSheath(line, colour);
        var mesh = new ArrayMesh();
        TubeMesh.Commit(mesh, art.Sheath, [sheath.Rings(), .. CableDrips.Of(sheath, colour)]);
        TubeMesh.Commit(mesh, art.Core, [CoreRings(line)]);
        return mesh;
    }

    // The core runs the whole length inside the sheath, which hides it everywhere but in the bare stretches.
    private static List<TubeRing> CoreRings(CableLine line)
    {
        var count = Math.Max(1, (int)MathF.Ceiling(line.Length * CoreRingsPerMetre));
        var radius = line.Radius * CoreShare;
        return Enumerable.Range(0, count + 1)
            .Select(ring => line.Length * ring / count)
            .Select(at => line.Spokes(CoreSides).Select(spoke => line.Centre(at) + (spoke.Outward * radius)))
            .Select(points => new TubeRing(points.ToList(), Colors.White))
            .ToList();
    }
}
