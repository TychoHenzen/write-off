using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Power;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bay's floodlights on their poles. They are on while the station has power. Each throws a bounded pool of light
/// down from its pole and leaves the rest of the bay dark. In the sunlit arc the sun swamps them, so they show at a
/// share of their strength.
/// </summary>
public partial class Floodlights : Node3D
{
    private readonly Dictionary<Light3D, float> _full = [];

    /// <summary>The share of their strength the floodlights add to the sunlight.</summary>
    [Export]
    public float SunShare { get; set; }

    /// <summary>The spot on the bay's floor that the floodlights lean toward.</summary>
    [Export]
    public Vector3 AimAt { get; set; }

    /// <summary>How far each floodlight leans from straight down toward <see cref="AimAt"/>, from 0 to 1.</summary>
    [Export]
    public float AimShare { get; set; }

    public override void _Ready()
    {
        foreach (var light in FindChildren("*", "", true, false).OfType<SpotLight3D>())
        {
            _full[light] = light.LightEnergy;
            var from = light.GlobalPosition;
            var target = new Vector3(
                Mathf.Lerp(from.X, AimAt.X, AimShare), AimAt.Y, Mathf.Lerp(from.Z, AimAt.Z, AimShare));
            light.LookAt(target);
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
