using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check for the headless smoke run (<c>tools/godot-smoke/smoke.mjs</c>). It sets how long the player has
/// been awake and checks what each wave does in the game: the announcement softens the view and plays the yawn, a mild
/// wave slows the thrusters, a heavy wave turns the hand off the crosshair, and a severe wave shuts the view and keeps
/// the use key held after the player lets go of it.
/// </summary>
public partial class TirednessSmoke : Node
{
    private const int ThrustFrames = 20;
    private const int BrakeFrames = 20;
    private const float Sluggish = 0.75f;
    private const float Open = 0.01f;

    private TirednessTunables _tunables = null!;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        _tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        var tired = Bay.Player.Tired;
        var rested = await Thrust(Bay.Player);
        SmokeChecks.ExpectBelow(Drift(tired), Open, "how far a rested player's hand is off the crosshair");
        await CheckAnnounced(tired);
        tired.SetAwakeSeconds(WaveAt(_tunables.MildAfterSeconds, 0.1));
        SmokeChecks.ExpectBelow(await Thrust(Bay.Player), rested * Sluggish, "the speed after thrust in a mild wave");
        tired.SetAwakeSeconds(WaveAt(_tunables.HeavyAfterSeconds, _tunables.MildWaveSeconds / 2));
        await SmokeChecks.PhysicsFrames(GetTree(), 1);
        var peak = (float)_tunables.HeavyDriftRadians;
        SmokeChecks.ExpectAbove(Drift(tired), peak / 2, "how far a heavy wave drifts the hand off the crosshair");
        await CheckDozing(tired);
        await CheckSleep(tired);
        SmokeChecks.Pass(this);
    }

    private async Task CheckAnnounced(TirednessDriver tired)
    {
        tired.SetAwakeSeconds(WaveAt(_tunables.MildAfterSeconds, -_tunables.AnnounceSeconds / 2));
        await SmokeChecks.PhysicsFrames(GetTree(), 3);
        SmokeChecks.ExpectAbove(tired.View.Haze, 0, "how far the view has softened while a wave is announced");
        SmokeChecks.ExpectEqual(tired.Yawn.Playing, true, "whether the yawn plays when a wave is announced");
    }

    // The player holds the use key into a severe wave and lets go of it once dozing.
    private async Task CheckDozing(TirednessDriver tired)
    {
        tired.SetAwakeSeconds(WaveAt(_tunables.SevereAfterSeconds, -0.5));
        Input.ActionPress("use_tool");
        await SmokeChecks.PhysicsFrames(GetTree(), 75);
        Input.ActionRelease("use_tool");
        await SmokeChecks.PhysicsFrames(GetTree(), 60);
        SmokeChecks.ExpectAbove(tired.Held(1), 0, "how long the use key counts as held once the player dozed off");
        SmokeChecks.ExpectAbove(tired.View.Darkness, 1 - Open, "how far the eyes have shut in a severe wave");
        SmokeChecks.ExpectBelow(await Thrust(Bay.Player), Open, "the speed after thrust while dozing");
        tired.SetAwakeSeconds(WaveAt(_tunables.SevereAfterSeconds, _tunables.MildWaveSeconds + 0.1));
        await SmokeChecks.PhysicsFrames(GetTree(), 1);
        SmokeChecks.ExpectBelow(tired.Held(1), Open, "how long the use key counts as held once the wave is over");
        SmokeChecks.ExpectBelow(tired.View.Darkness, Open, "how far the eyes are shut once the wave is over");
    }

    // Ending the day is a night's sleep: a player who has dozed off wakes with the controls back.
    private async Task CheckSleep(TirednessDriver tired)
    {
        tired.SetAwakeSeconds(WaveAt(_tunables.SevereAfterSeconds, 1));
        SmokeChecks.ExpectBelow(tired.ControlResponse, Open, "how much of the controls a dozing player keeps");
        await SmokeChecks.Tap(GetTree(), UiActions.EndDay);
        SmokeChecks.ExpectAbove(tired.ControlResponse, 1 - Open, "how much of the controls a player keeps after sleep");
    }

    private double WaveAt(double after, double into) => TirednessChecks.WaveAt(_tunables, after, into);

    private static float Drift(TirednessDriver tired)
    {
        var camera = tired.GetViewport().GetCamera3D();
        return (-camera.GlobalBasis.Z).AngleTo(tired.Aim(camera).Ahead);
    }

    private async Task<float> Thrust(EvaPlayer player)
    {
        await SmokeChecks.Hold(GetTree(), "thrust_forward", ThrustFrames);
        var speed = player.Velocity.Length();
        await SmokeChecks.Hold(GetTree(), "brake", BrakeFrames);
        return speed;
    }
}
