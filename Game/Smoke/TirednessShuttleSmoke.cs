using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the suit boards the shuttle and launches it, and a mild tiredness wave leaves the thrusters under
/// three quarters of the speed they give a rested player in the same time.
/// </summary>
public partial class TirednessShuttleSmoke : Node
{
    private const int ThrustFrames = 20;
    private const float Sluggish = 0.75f;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var rested = await Lift(Hangar.Craft);
        Hangar.Craft.Tired.SetAwakeSeconds(TirednessChecks.WaveAt(tunables, tunables.MildAfterSeconds, 0.1));
        var slowed = await Lift(Hangar.Craft);
        SmokeChecks.ExpectBelow(slowed, rested * Sluggish, "the speed the shuttle gains in a mild wave");
        SmokeChecks.Pass(this);
    }

    // How much upward speed the thrusters give the shuttle over a few frames.
    private async Task<float> Lift(ShuttleCraft craft)
    {
        var before = craft.Velocity.Y;
        await SmokeChecks.Hold(GetTree(), "thrust_up", ThrustFrames);
        return craft.Velocity.Y - before;
    }
}
