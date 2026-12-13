using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the tractor beam's capped pull moves a heavy wreck less than a light one. The beam locks on
/// the same wreck 170 m off, once with its body a quarter of the weight and once at full weight. The pull is at its cap
/// both times, so the heavy wreck's velocity changes by less, whether it starts at rest and speeds up or starts moving
/// away from the shuttle and slows down.
/// </summary>
public partial class TowMassSmoke : Node
{
    // The spring pulls well past the cap at 80 m of stretch, so the pull sits at max_pull for the whole run.
    private const int PullFrames = 30;
    private const float Light = 20000;
    private const float Heavy = 80000;
    private const float OutwardSpeed = 2;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        var wreck = Hangar.Ring.Bodies[0];

        var lightSpeedsUp = await VelocityChange(tree, wreck, Light, 0);
        var heavySpeedsUp = await VelocityChange(tree, wreck, Heavy, 0);
        SmokeChecks.ExpectAbove(lightSpeedsUp, 0.1f, "the speed the pull gave the light wreck");
        SmokeChecks.ExpectBelow(heavySpeedsUp, lightSpeedsUp * 0.5f, "the speed the pull gave the heavy wreck");

        var lightSlows = await VelocityChange(tree, wreck, Light, OutwardSpeed);
        var heavySlows = await VelocityChange(tree, wreck, Heavy, OutwardSpeed);
        SmokeChecks.ExpectAbove(lightSlows, 0.1f, "the speed the pull took off the light wreck");
        SmokeChecks.ExpectBelow(heavySlows, lightSlows * 0.5f, "the speed the pull took off the heavy wreck");
        SmokeChecks.Pass(this);
    }

    // How much the pull changes the wreck's velocity in PullFrames, with the wreck weighing mass and starting
    // outward m/s away from the shuttle, which sits 170 m off and faces it.
    private async Task<float> VelocityChange(SceneTree tree, WreckBody wreck, float mass, float outward)
    {
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        wreck.Mass = mass;
        Hangar.Craft.Place(wreck.Middle + new Vector3(0, 20, 170), wreck.Middle, ShuttleState.Flying);
        await SmokeChecks.PhysicsFrames(tree, 1);
        var away = (wreck.Middle - Hangar.Craft.GlobalPosition).Normalized();
        wreck.LinearVelocity = away * outward;
        await SmokeChecks.Tap(tree, UiActions.TowLock);

        var before = wreck.LinearVelocity;
        await SmokeChecks.PhysicsFrames(tree, PullFrames);
        return (wreck.LinearVelocity - before).Length();
    }
}
