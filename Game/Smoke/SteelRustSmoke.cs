using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the material overlay off, the steel hull plate's surface shows rust, the orange-brown
/// patches on grey that the eye reads as steel.
/// </summary>
public partial class SteelRustSmoke : Node
{
    // ASSUMPTION: rust reads as rust when at least one texel in twenty is orange-brown: hue from red to 40 degrees,
    // clearly saturated and not black. The issue names no amount, so this is the smallest share a player would notice.
    private const float RustShare = 0.05f;
    private const float RustHueTop = 40f / 360f;
    private const float RustMinSaturation = 0.35f;
    private const float RustMinValue = 0.15f;

    private static readonly PartId SteelPlate = new("hull-port-1");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready()
    {
        var surface = (BaseMaterial3D)PartNodes.MeshOf(Bay.Ship.Bodies.Of(SteelPlate), SteelPlate).Mesh
            .SurfaceGetMaterial(0);

        var share = RustyShare(surface);

        SmokeChecks.ExpectAbove(share, RustShare, "the share of the steel plate's texels that are rust-coloured");
        SmokeChecks.Pass(this);
    }

    // Reads the exported image itself, because a headless run has no renderer to read the imported texture back.
    private static float RustyShare(BaseMaterial3D surface)
    {
        using var image = new Image();
        image.Load(ProjectSettings.GlobalizePath(surface.AlbedoTexture.ResourcePath));
        var rusty = 0;
        for (var y = 0; y < image.GetHeight(); y++)
        {
            for (var x = 0; x < image.GetWidth(); x++)
            {
                rusty += IsRust(image.GetPixel(x, y) * surface.AlbedoColor) ? 1 : 0;
            }
        }

        return (float)rusty / (image.GetWidth() * image.GetHeight());
    }

    private static bool IsRust(Color texel) =>
        texel.H <= RustHueTop && texel.S >= RustMinSaturation && texel.V >= RustMinValue;
}
