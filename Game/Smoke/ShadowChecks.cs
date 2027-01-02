using System.Linq;
using System.Text.RegularExpressions;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>What the bay's lights and its self-lit surfaces show in each phase of the orbit.</summary>
public static class ShadowChecks
{
    public static void ExpectSunlit(BreakingBay bay) => Expect(bay, new Lights(true, true, true));

    public static void ExpectFloodlit(BreakingBay bay) => Expect(bay, new Lights(false, true, true));

    public static void ExpectDark(BreakingBay bay) => Expect(bay, new Lights(false, false, false));

    private static void Expect(BreakingBay bay, Lights wanted)
    {
        var lights = bay.GetNode("Floodlights").FindChildren("*", nameof(SpotLight3D), true, false);
        var lit = lights.Cast<SpotLight3D>().Count(light => light.Visible);
        SmokeChecks.ExpectEqual(lights.Count, 4, "the floodlights");
        SmokeChecks.ExpectEqual(lit, wanted.Floods ? 4 : 0, "the floodlights that are on");
        SmokeChecks.ExpectEqual(bay.GetNode<Light3D>("Sun").Visible, wanted.Sun, "whether the sun shines");
        SmokeChecks.ExpectEqual(bay.Crater.ChamberLight.Visible, wanted.Sun, "whether the chamber fill light is on");
        SmokeChecks.ExpectEqual(bay.Player.GetNode<Light3D>("Lamp").Visible, true, "whether the suit lamp is on");
        ExpectGlows(bay, wanted);
        ExpectAmbient(bay, wanted);
    }

    private static void ExpectGlows(BreakingBay bay, Lights wanted)
    {
        var powered = wanted.Station;
        var lamp = bay.GetNode<Light3D>("Shuttle/Cockpit/Lamp");
        SmokeChecks.ExpectEqual(lamp.Visible, powered, "whether the parked shuttle's lamp is on");
        var lens = (StandardMaterial3D)bay.Beams.Emitters[0].GetNode<MeshInstance3D>("Head/Lens").GetActiveMaterial(0);
        SmokeChecks.ExpectEqual(lens.EmissionEnabled, powered, "whether an emitter's lens glows");
        var beam = bay.Beams.Emitters[0].GetNode<GeometryInstance3D>("Beam");
        SmokeChecks.ExpectEqual(beam.Transparency == 0, powered, "whether a tractor beam shows");
        ExpectShaderKeepsTransparency((MeshInstance3D)beam);
        var box = bay.Drops.GetNode<MeshInstance3D>("workshop_bench_box");
        var unshaded = ((StandardMaterial3D)box.GetActiveMaterial(0)).ShadingMode ==
            BaseMaterial3D.ShadingModeEnum.Unshaded;
        SmokeChecks.ExpectEqual(unshaded, powered, "whether a drop point's box shows without light");
        var sign = bay.Drops.GetNode<Label3D>("workshop_bench_sign");
        SmokeChecks.ExpectEqual(sign.Shaded, !powered, "whether a sign takes the light");
    }

    // The Transparency value only hides a shader-drawn beam when the shader scales ALPHA, because
    // assigning it throws away the 1.0 - transparency that the engine starts it from.
    private static void ExpectShaderKeepsTransparency(MeshInstance3D beam)
    {
        var code = ((ShaderMaterial)beam.GetActiveMaterial(0)).Shader.Code;
        SmokeChecks.ExpectEqual(Regex.IsMatch(code, @"\bALPHA\s*="), false, "whether a beam shader assigns ALPHA");
    }

    private static void ExpectAmbient(BreakingBay bay, Lights wanted)
    {
        var sunlit = wanted.Sun;
        var sky = bay.GetNode<WorldEnvironment>("Environment").Environment;
        var ringShine = bay.GetNode<ShadowSky>("Environment").RingShineEnergy;
        var energy = sky.AmbientLightEnergy;
        SmokeChecks.ExpectEqual(Mathf.IsEqualApprox(energy, ringShine), !sunlit, "whether only ring-shine is left");
        var material = (ShaderMaterial)sky.Sky.SkyMaterial;
        SmokeChecks.ExpectEqual(material.GetShaderParameter("shadowed").AsSingle(), sunlit ? 0f : 1f,
            "whether the sky shader shows the correct light phase");
    }

    private readonly record struct Lights(bool Sun, bool Floods, bool Station);
}
