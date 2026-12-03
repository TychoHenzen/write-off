using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the material overlay off, the steel hull plate wears a textured surface exported into
/// <c>Assets/</c>, the grey and rust the eye reads as steel, not a flat colour.
/// </summary>
public partial class SteelSurfaceSmoke : Node
{
    private const string AssetsRoot = "res://Assets/";

    private static readonly PartId SteelPlate = new("hull-port-1");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var surface = PartNodes.MeshOf(Bay.Ship.Bodies.Of(SteelPlate), SteelPlate).Mesh.SurfaceGetMaterial(0);
        var texture = (surface as BaseMaterial3D)?.AlbedoTexture?.ResourcePath ?? "none";

        var exported = texture.StartsWith(AssetsRoot, System.StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(exported, true, $"whether the steel plate's texture {texture} is in Assets/");
        SmokeChecks.Pass(this);
    }
}
