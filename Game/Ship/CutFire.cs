using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The flames of a live cut: they burst from the joint, burn for as long as <c>Data/hazards.json</c> says, then stop
/// feeding and die out. The flames' look is the scene's, and the node stands still in the ship's frame.
/// </summary>
public partial class CutFire : CpuParticles3D
{
    private const string Scene = "res://Game/Ship/CutFire.tscn";

    /// <summary>Lights the fire of <paramref name="cut"/> on <paramref name="ship"/>, when the cut was live.</summary>
    public static void Light(Node3D ship, Severance cut)
    {
        if (!cut.Ignited)
        {
            return;
        }

        // ASSUMPTION: the fire stays at the joint in the ship's frame, even when the cut sets a piece adrift, since
        // #146 gives no rule for where the flames travel and the burn lasts only a few seconds.
        var fire = ResourceLoader.Load<PackedScene>(Scene).Instantiate<CutFire>();
        fire.Position = cut.Severed.Position.ToGodot();
        ship.AddChild(fire);
    }

    public override async void _Ready()
    {
        var burn = DataFiles.Load<HazardTunables>("hazards.json").FireSeconds;
        await ToSignal(GetTree().CreateTimer(burn, false, true), SceneTreeTimer.SignalName.Timeout);
        Emitting = false;
        await ToSignal(GetTree().CreateTimer(Lifetime, false, true), SceneTreeTimer.SignalName.Timeout);
        QueueFree();
    }
}
