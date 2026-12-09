using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Ship;

/// <summary>
/// Builds the mesh of a cable a fire melted, in place of its box: a round sheath that sags between its clips, slumped
/// and blistered, with drips of melted insulation hanging under it and stretches where it melted off to bare the
/// thinner copper core. The sheath wears its melt over the cable's own colour, and the core is a surface of its own.
/// </summary>
public static class MeltedCable
{
    private const int CoreSides = 8;
    private const float CoreShare = 0.45f;
    private const float CoreRingsPerMetre = 10;
    private const double BoxFill = 0.99;
    private const float Elongation = 2;

    /// <summary>
    /// Whether <paramref name="shape"/> can be drawn melted: a level box at least twice as long as it is wide, as a
    /// whole cable is, and so is a piece cut square across one. A piece cut at a slant is not.
    /// </summary>
    public static bool Fits(Prism shape)
    {
        var size = shape.Bounds().Size;
        var filled = shape.Outline.Area * shape.Thickness >= BoxFill * size.X * size.Y * size.Z;
        return filled && MathF.Max(size.X, size.Z) >= Elongation * MathF.Max(size.Y, MathF.Min(size.X, size.Z));
    }

    /// <summary>The melted cable in <paramref name="shape"/>, whose look is <paramref name="surface"/>.</summary>
    public static ArrayMesh Build(Prism shape, Material surface, MeltedCableArt art)
    {
        var line = new CableLine(shape.Bounds());
        var colour = ColourOf(surface);
        var sheath = new MeltedSheath(line, colour);
        var mesh = new ArrayMesh();
        Commit(mesh, art.Sheath, [sheath.Rings(), .. CableDrips.Of(sheath, colour)]);
        Commit(mesh, art.Core, [CoreRings(line)]);
        return mesh;
    }

    private static void Commit(ArrayMesh mesh, Material material, IEnumerable<IReadOnlyList<TubeRing>> tubes)
    {
        using var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        tool.SetMaterial(material);
        foreach (var tube in tubes)
        {
            TubeMesh.Add(tool, tube);
        }

        tool.GenerateNormals();
        tool.Index();
        tool.Commit(mesh);
    }

    // The core runs the whole length inside the sheath, which hides it everywhere but in the bare stretches.
    private static List<TubeRing> CoreRings(CableLine line)
    {
        var count = Math.Max(1, (int)MathF.Ceiling(line.Length * CoreRingsPerMetre));
        var radius = line.Radius * CoreShare;
        return Enumerable.Range(0, count + 1)
            .Select(ring => line.Length * ring / count)
            .Select(at => line.Spokes(at, CoreSides).Select(spoke => line.Centre(at) + (spoke.Outward * radius)))
            .Select(points => new TubeRing(points.ToList(), Colors.White))
            .ToList();
    }

    // ASSUMPTION: a cable's look is a plain material with a colour, as every cable's in the bay scene is. Melt on any
    // other look runs over white. A vertex colour reaches the shader as it is, so it goes in linear.
    private static Color ColourOf(Material surface) =>
        surface is BaseMaterial3D look ? look.AlbedoColor.SrgbToLinear() : Colors.White;
}
