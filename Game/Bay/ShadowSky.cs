using Godot;
using WriteOff.Core.Power;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bay's sky and ambient light. In the planet's shadow the sun is gone from the sky, the planet and the ring turn
/// dark, and the only ambient light left is the faint ring-shine.
/// </summary>
public partial class ShadowSky : WorldEnvironment
{
    private Color _sunlitColour;
    private float _sunlitEnergy;
    private ShaderMaterial _sky = null!;

    [Export]
    public Color RingShine { get; set; }

    [Export]
    public float RingShineEnergy { get; set; }

    public override void _Ready()
    {
        // Bay.tscn gives each instance its own environment, sky and material before it enters the tree.
        _sky = (ShaderMaterial)Environment.Sky.SkyMaterial;
        _sunlitColour = Environment.AmbientLightColor;
        _sunlitEnergy = Environment.AmbientLightEnergy;
    }

    public void Show(ShadowPhase phase)
    {
        var sunlit = phase == ShadowPhase.Sunlit;
        Environment.AmbientLightColor = sunlit ? _sunlitColour : RingShine;
        Environment.AmbientLightEnergy = sunlit ? _sunlitEnergy : RingShineEnergy;
        _sky.SetShaderParameter("shadowed", sunlit ? 0f : 1f);
    }
}
