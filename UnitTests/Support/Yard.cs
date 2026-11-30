using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Grappling;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// <see cref="ShipFiles.KeelAndPlate"/> with four steel cubes already cut free and floating above it: one of 60 kg, one
/// of 400 kg, one at the test grapple's 500 kg cap, and one of 900 kg over it. A ship file cannot hold loose parts, so
/// the graph is built here rather than assembled.
/// </summary>
internal static class Yard
{
    private static readonly StructureGraph Ship = ShipFiles.Assemble(ShipFiles.KeelAndPlate);

    public static StructureGraph Graph { get; } = new(
        Ship.Keel,
        [
            .. Ship.Parts,
            Loose("light", 60, 0),
            Loose("middling", 400, 3),
            Loose("at-cap", 500, 6),
            Loose("heavy", 900, 9),
        ],
        Ship.Joints);

    /// <summary>The ray on top of <paramref name="part"/>, <paramref name="distance"/> m from the hand.</summary>
    public static GrappleTarget On(string part, float distance) =>
        new(new PartId(part), new Vector3(0, 2.5f, 0), distance);

    /// <summary>A test grapple that has hooked <paramref name="part"/> if it could, the ray on it from 4 m.</summary>
    public static Grapple Hooking(string part)
    {
        var grapple = new Grapple(ToolNumbers.Grapple);
        grapple.Step(Graph, On(part, 4), 0.1f);
        return grapple;
    }

    private static Part Loose(string id, double mass, float x) => new Part
    {
        Id = new PartId(id),
        Kind = PartKind.Plate,
        Shape = Prism.FromBox(new Vector3(x, 2, 0), Vector3.One),
        Composition = [new MaterialMass { Material = Material.Ferrous, Mass = mass }],
    };
}
