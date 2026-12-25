using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The asteroid the bay is dug into, built as one solid: the asteroid's rock, minus the crater bitten out of it above
/// the bay's floor, minus the chamber dug into the crater's back wall, plus the outcrop behind the workshop bench that
/// the evidence board hangs on. The suit and loose pieces bump into the rock.
/// </summary>
public partial class Crater : CsgCombiner3D
{
    [Export]
    public Material RockMaterial { get; set; } = null!;

    [Export]
    public Material FloorMaterial { get; set; } = null!;

    [Export]
    public Material ChamberMaterial { get; set; } = null!;

    [Export]
    public Node3D ChamberLight { get; set; } = null!;

    /// <summary>Builds the rock from <paramref name="layout"/>, with the crater's floor at height
    /// <paramref name="floor"/>.</summary>
    public void Build(CraterLayout layout, float floor)
    {
        AddChild(Rock("Asteroid", layout.Asteroid));
        var bite = new CsgCombiner3D { Name = "Bite", Operation = OperationEnum.Subtraction };
        bite.AddChild(Rock("Hollow", layout.Bite));
        bite.AddChild(Shape(layout.AboveFloor(floor), FloorMaterial, OperationEnum.Intersection));
        AddChild(bite);
        AddChild(Shape(layout.Chamber, ChamberMaterial, OperationEnum.Subtraction));

        // Added last, so the bite and the chamber, which are dug out of everything before them, never cut it.
        AddChild(Rock("Outcrop", layout.Outcrop));
        ChamberLight.Position = layout.ChamberCenter.ToGodot();
    }

    private CsgMesh3D Rock(string name, RockBall ball) =>
        new CsgMesh3D { Name = name, Mesh = Meshes.ToGodot(ball.Mesh()), Material = RockMaterial };

    private static CsgBox3D Shape(Box box, Material material, OperationEnum operation) => new CsgBox3D
    {
        Position = box.Center.ToGodot(),
        Size = box.Size.ToGodot(),
        Material = material,
        Operation = operation,
    };
}
