using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the material overlay off, the console, made mostly of electronics, wears the electronics
/// surface, a texture exported into <c>Assets/</c>, not a flat colour.
/// </summary>
public partial class ConsoleSurfaceSmoke : Node
{
    private const string AssetsRoot = "res://Assets/";

    private static readonly PartId Console = new("console");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var surface = PartNodes.MeshOf(Bay.Ship.Bodies.Of(Console), Console).Mesh.SurfaceGetMaterial(0);
        var texture = (surface as BaseMaterial3D)?.AlbedoTexture?.ResourcePath ?? "none";

        var exported = texture.StartsWith(AssetsRoot, System.StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(exported, true, $"whether the console's texture {texture} is in Assets/");
        SmokeChecks.Pass(this);
    }
}
