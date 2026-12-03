using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the material overlay off, the aluminium wall panel wears a textured surface exported into
/// <c>Assets/</c>, the bright dented metal the eye reads as aluminium, not a flat colour.
/// </summary>
public partial class AluminiumSurfaceSmoke : Node
{
    private const string AssetsRoot = "res://Assets/";

    private static readonly PartId AluminiumPanel = new("panel-port-1a");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var surface = PartNodes.MeshOf(Bay.Ship.Bodies.Of(AluminiumPanel), AluminiumPanel).Mesh.SurfaceGetMaterial(0);
        var texture = (surface as BaseMaterial3D)?.AlbedoTexture?.ResourcePath ?? "none";

        var exported = texture.StartsWith(AssetsRoot, System.StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(exported, true, $"whether the aluminium panel's texture {texture} is in Assets/");
        SmokeChecks.Pass(this);
    }
}
