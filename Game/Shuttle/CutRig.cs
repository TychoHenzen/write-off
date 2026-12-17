using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's cutting beam as the pilot sees it for as long as a cut runs: a bright beam from the emitter to the
/// part being cut, and a glow with sparks where it bites. The glow is drawn without depth, so it shows when the part
/// sits deep inside the hull, and it grows with its distance, so it reads as well at 100 m as it does close by.
/// </summary>
public partial class CutRig : Node3D
{
    // The glow's width as a share of its distance from the shuttle: about 30 px of the 720 px screen at any range.
    private const float GlowShare = 0.07f;

    /// <summary>The beam from the emitter to the part being cut.</summary>
    [Export]
    public TowLine Beam { get; set; } = null!;

    /// <summary>The glow at the part, which holds the sparks.</summary>
    [Export]
    public Node3D Glow { get; set; } = null!;

    /// <summary>The sparks thrown off where the beam bites.</summary>
    [Export]
    public CpuParticles3D Sparks { get; set; } = null!;

    /// <summary>Whether a cut is running: the beam is on.</summary>
    public bool Cutting => Beam.Visible;

    /// <summary>Cuts at <paramref name="point"/> in the world: the beam runs to it and the glow bites there.</summary>
    public void Aim(Vector3 point)
    {
        Beam.Reach(point);
        Glow.GlobalPosition = point;
        Glow.Scale = Vector3.One * (point.DistanceTo(GlobalPosition) * GlowShare);
        Glow.Visible = true;
        Sparks.Emitting = true;
    }

    /// <summary>Puts the beam, the glow and the sparks out.</summary>
    public void Rest()
    {
        Beam.Visible = false;
        Glow.Visible = false;
        Sparks.Emitting = false;
    }
}
