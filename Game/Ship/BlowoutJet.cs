using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The air of a room that blew out, rushing out of the hole the cut opened: streaks of white air and flying debris
/// along the way the air goes, a spray at the cut itself and a flash of light. The air keeps rushing for as long as
/// <c>Data/hazards.json</c> says. The node stands still in the ship's frame, its Y axis along the jet.
/// </summary>
public partial class BlowoutJet : Node3D
{
    private float _age;
    private float _rushing;
    private float _flash;

    /// <summary>The streaks of air out of the whole hole.</summary>
    [Export]
    public CpuParticles3D Air { get; set; } = null!;

    /// <summary>The bits of the ship the air carries out.</summary>
    [Export]
    public CpuParticles3D Debris { get; set; } = null!;

    /// <summary>The spray at the cut.</summary>
    [Export]
    public CpuParticles3D Spray { get; set; } = null!;

    /// <summary>The flash of light as the room opens.</summary>
    [Export]
    public OmniLight3D Flash { get; set; } = null!;

    /// <summary>How long the flash lasts, in seconds.</summary>
    [Export]
    public float FlashSeconds { get; set; } = 0.4f;

    /// <summary>Shows the air of <paramref name="cut"/>, which blew a room out, rushing out of its hole.</summary>
    public static void Open(ShipView ship, Severance cut)
    {
        var hole = Opening.Of(cut);
        var jet = ship.Art.Jet.Instantiate<BlowoutJet>();
        jet.Position = hole.Center.ToGodot();
        jet.Basis = new Basis(new Quaternion(Vector3.Up, hole.Outward.ToGodot()));
        jet.Fill(hole.Size.ToGodot(), cut.Severed.Position.ToGodot() - jet.Position);
        jet._rushing = ship.Hazards.JetSeconds;
        CutEffects.Of(ship).AddChild(jet);
    }

    public override void _PhysicsProcess(double delta)
    {
        _age += (float)delta;
        var rushing = _age < _rushing;
        Air.Emitting = rushing;
        Debris.Emitting = rushing;
        Spray.Emitting = rushing;
        _flash = Mathf.Max(0, 1 - (_age / FlashSeconds));
        Flash.Visible = _flash > 0;
        Flash.LightEnergy = _flash * 8;
        if (!rushing && !Flash.Visible && _age > _rushing + (float)Air.Lifetime)
        {
            QueueFree();
        }
    }

    // The streaks and the debris leave the whole hole, whatever its size, and the spray and the flash leave the cut.
    private void Fill(Vector3 hole, Vector3 cutFromHole)
    {
        var across = (Basis.Inverse() * hole).Abs() / 2;
        Air.EmissionBoxExtents = across.Max(Air.EmissionBoxExtents);
        Debris.EmissionBoxExtents = across.Max(Debris.EmissionBoxExtents);
        Spray.Position = Basis.Inverse() * cutFromHole;
        Flash.Position = Spray.Position;
    }
}
