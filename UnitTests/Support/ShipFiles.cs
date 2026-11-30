using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Small ship files for tests: a keel with a plate on top, which more parts can join.</summary>
internal static class ShipFiles
{
    public static readonly StructureTunables Tunables = new() { JointTolerance = 0.1f, PartClearance = 0.01f };

    /// <summary>A 10 m keel along Z, and a 2 m square plate resting on its middle, welded on.</summary>
    public static ShipDefinition KeelAndPlate { get; } = new()
    {
        Name = "test ship",
        Keel = "keel",
        Parts = [Box("keel", new(0, 0, 0), new(1, 1, 10)), Box("plate", new(0, 0.55f, 0), new(2, 0.1f, 2))],
        Joints = [Joint(JointKind.Weld, ("keel", "plate"), new(0, 0.5f, 0))],
    };

    /// <summary>A 100 kg steel plate.</summary>
    public static PartDefinition Box(string id, Vector3 center, Vector3 size) => new PartDefinition
    {
        Id = id,
        Kind = PartKind.Plate,
        Center = center,
        Size = size,
        Materials = [new MaterialMass { Material = Material.Ferrous, Mass = 100 }],
    };

    /// <summary>A 1 m cube floating above the plate, made of <paramref name="materials"/>.</summary>
    public static PartDefinition Cube(string id, IReadOnlyList<MaterialMass> materials)
    {
        var cube = Box(id, new(0, 2, 0), Vector3.One);
        return cube with { Materials = materials };
    }

    public static JointDefinition Joint(JointKind kind, (string A, string B) ends, Vector3 at) =>
        new JointDefinition { Kind = kind, A = ends.A, B = ends.B, At = at };

    /// <summary>Adds parts and joints to <see cref="KeelAndPlate"/>.</summary>
    public static ShipDefinition With(IEnumerable<PartDefinition> parts, IEnumerable<JointDefinition> joints) =>
        KeelAndPlate with { Parts = [.. KeelAndPlate.Parts, .. parts], Joints = [.. KeelAndPlate.Joints, .. joints] };

    public static StructureGraph Assemble(ShipDefinition ship) => ShipAssembly.Assemble(ship, Tunables, "test.json");
}
