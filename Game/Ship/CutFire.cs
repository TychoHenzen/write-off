using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The flames of a live cut, one fire for each part the cut set alight. Tongues of flame rise over the part that held
/// the fuel and burst from the cut, with a flickering light on what is around them. The fire burns as long as
/// <c>Data/hazards.json</c> says, then stops feeding and dies out. Its size follows the part, and the node stands still
/// in the ship's frame.
/// </summary>
public partial class CutFire : Node3D
{
    private float _age;
    private float _burn;
    private float _brightness;

    /// <summary>The tongues over the burning part.</summary>
    [Export]
    public CpuParticles3D Cover { get; set; } = null!;

    /// <summary>The tongues that burst from the cut.</summary>
    [Export]
    public CpuParticles3D Burst { get; set; } = null!;

    /// <summary>The flickering light on the surfaces around the fire.</summary>
    [Export]
    public OmniLight3D Glow { get; set; } = null!;

    /// <summary>How far from the cut the flames spread over a long part, such as a fuel line, in metres.</summary>
    [Export]
    public float Reach { get; set; } = 3;

    /// <summary>Tongues for each square metre of the burning part's surface.</summary>
    [Export]
    public float TonguesPerSquareMetre { get; set; } = 1.5f;

    /// <summary>
    /// How tall a tongue stands for each metre of the burning part, which is as big as its two longest sides.
    /// </summary>
    [Export]
    public float TongueSize { get; set; } = 0.7f;

    /// <summary>
    /// Lights the fires of <paramref name="cut"/> on <paramref name="ship"/>, one for each part it burns.
    /// </summary>
    public static void Light(ShipView ship, Severance cut)
    {
        // ASSUMPTION: the fire stays at the joint in the ship's frame, even when the cut sets a piece adrift, since
        // #146 gives no rule for where the flames travel and the burn lasts only a few seconds.
        foreach (var part in cut.Burned)
        {
            var fire = ship.Art.Flames.Instantiate<CutFire>();
            var joint = cut.Severed.Position.ToGodot();
            fire.Position = joint;
            fire.Cover.Position = FireSize.Fit(fire, ship.Graph.Part(part).Shape.Bounds(), joint);
            fire._brightness = fire.Glow.LightEnergy;
            fire._burn = ship.Hazards.FireSeconds;
            CutEffects.Of(ship).AddChild(fire);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        _age += (float)delta;
        var feeding = _age < _burn;
        Cover.Emitting = feeding;
        Burst.Emitting = feeding;
        var fade = Mathf.Clamp(1 - ((_age - _burn) / (float)Cover.Lifetime), 0, 1);
        Glow.LightEnergy = _brightness * fade * Flicker(_age);
        if (!feeding && fade <= 0)
        {
            QueueFree();
        }
    }

    private static float Flicker(float age) => 0.8f + (0.2f * Mathf.Sin(age * 23) * Mathf.Sin((age * 9.1f) + 1));
}
