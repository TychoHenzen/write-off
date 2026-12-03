using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the material overlay off, the aluminium wall panel's surface is dented, so the bay's light
/// catches dents in it instead of a flat painted pattern.
/// </summary>
public partial class AluminiumDentSmoke : Node
{
    private const string AssetsRoot = "res://Assets/";

    private static readonly PartId AluminiumPanel = new("panel-port-1a");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var surface = PartNodes.MeshOf(Bay.Ship.Bodies.Of(AluminiumPanel), AluminiumPanel).Mesh.SurfaceGetMaterial(0);

        var relief = Relief(surface as BaseMaterial3D);

        var dented = relief.StartsWith(AssetsRoot, System.StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(dented, true, $"whether the aluminium panel's dent map {relief} is in Assets/");
        SmokeChecks.Pass(this);
    }

    // ASSUMPTION: dents show as relief that the light shades, which a material gets from a normal map; a dent painted
    // into the colour texture alone reads as a pattern on a flat sheet.
    private static string Relief(BaseMaterial3D? surface) =>
        surface is { NormalEnabled: true } ? surface.NormalTexture?.ResourcePath ?? "none" : "none";
}
