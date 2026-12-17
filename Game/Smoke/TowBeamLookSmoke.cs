using System.Text.RegularExpressions;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the tow beam, the thinner beam that pulls a loose piece back into the work area, keeps the look it
/// had before the holding beams began to fade. Its material sets none of the fade values of the beam shader, and the
/// shader leaves each one at 1.0, which keeps the beam as bright all the way along.
/// </summary>
public partial class TowBeamLookSmoke : Node
{
    private static readonly string[] Fades = ["fade_end", "gone_at", "fade_power"];

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        // ASSUMPTION: the tow beam's mesh has one surface, which holds its shader material, as Bay.tscn builds it.
        var material = (ShaderMaterial)Bay.Beams.TowBeam.SurfaceGetMaterial(0);
        foreach (var fade in Fades)
        {
            SmokeChecks.ExpectEqual(
                material.GetShaderParameter(fade).VariantType, Variant.Type.Nil, $"whether the tow beam sets {fade}");
            // A headless run has no shader compiler to ask for a default, so the check reads the shader's source.
            var declared = Regex.IsMatch(material.Shader.Code, $@"uniform float {fade}\b[^;=]*= 1\.0;");
            SmokeChecks.ExpectEqual(declared, true, $"whether the shader leaves {fade} at 1.0 when a beam sets none");
        }

        SmokeChecks.Pass(this);
    }
}
