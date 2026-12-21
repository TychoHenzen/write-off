using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Power;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bay's floodlights on their poles. They are on while the station has power. In the sunlit arc the sun swamps
/// them, so they show at a share of their strength.
/// </summary>
public partial class Floodlights : Node3D
{
    private readonly Dictionary<Light3D, float> _full = [];

    /// <summary>The share of their strength the floodlights add to the sunlight.</summary>
    [Export]
    public float SunShare { get; set; }

    public override void _Ready()
    {
        foreach (var light in FindChildren("*", "", true, false).OfType<Light3D>())
        {
            _full[light] = light.LightEnergy;
        }
    }

    public void Show(ShadowPhase phase)
    {
        foreach (var (light, energy) in _full)
        {
            light.Visible = phase != ShadowPhase.Dark;
            light.LightEnergy = phase == ShadowPhase.Sunlit ? energy * SunShare : energy;
        }
    }
}
