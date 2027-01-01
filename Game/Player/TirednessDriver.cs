using Godot;
using WriteOff.Core.Survival;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The player's tiredness in the game, and the one place that reads where it stands. Each physics tick it lets the
/// time awake pass, softens the view and plays a yawn as a wave is announced, and darkens the view when the player
/// dozes off. The suit asks it how much of the controls a wave leaves, whether the use key counts as held, and where
/// the hand points.
/// </summary>
public partial class TirednessDriver : Node
{
    private Tiredness _tiredness = null!;
    private TirednessTunables _tunables = null!;
    private TirednessPhase _phase;
    private float _haze;
    private float _darkness;

    [Export]
    public TirednessView View { get; set; } = null!;

    /// <summary>Plays the yawn. Without a stream of its own it plays <see cref="YawnTone"/>.</summary>
    [Export]
    public AudioStreamPlayer Yawn { get; set; } = null!;

    /// <summary>How much of its normal response the suit's thrust and look keep, from 0 to 1.</summary>
    public float ControlResponse => (float)_tiredness.ControlResponse;
    public Tiredness Tiredness => _tiredness;

    public override void _Ready()
    {
        _tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        _tiredness = new Tiredness(_tunables);
        Yawn.Stream ??= YawnTone.Build();
        if (OS.IsDebugBuild())
        {
            AddChild(new TirednessDevKeys { Driver = this });
        }
    }

    /// <summary>
    /// How long the use key counts as held over a tick of <paramref name="delta"/> seconds: the tick if the player
    /// holds it, and also if they have dozed off holding it.
    /// </summary>
    public float Held(double delta)
    {
        var key = !InputOwnership.CanUse(ToolControls.UseTool) ? UseKeyState.Interrupted
            : Input.IsActionPressed(ToolControls.UseTool) ? UseKeyState.Held : UseKeyState.Released;
        return _tiredness.UseKey(key) ? (float)delta : 0;
    }

    /// <summary>Where the hand points from <paramref name="camera"/>, which a heavy wave drifts off the mark.</summary>
    public AimRay Aim(Camera3D camera) => new(camera, _tiredness.AimDrift);

    /// <summary>
    /// Sets how long the player has been awake, in seconds of play, and shows the view as it stands at once. The next
    /// tick yawns if a wave is announced. Sleep sets it to 0. The debug keys and smoke checks reach a late hour by it.
    /// </summary>
    public void SetAwakeSeconds(double seconds)
    {
        _tiredness.Rest();
        _tiredness.Pass(seconds);
        _haze = (float)_tiredness.Haze;
        _darkness = _tiredness.Dozing ? 1 : 0;
        View.Soften(_haze, _darkness);
    }

    public override void _PhysicsProcess(double delta)
    {
        _tiredness.Pass(delta);
        Announce();
        Settle((float)(delta / _tunables.ViewEaseSeconds));
        View.Soften(_haze, _darkness);
    }

    // The yawn starts the moment a wave is announced.
    private void Announce()
    {
        if (_tiredness.Phase == TirednessPhase.Announced && _phase != TirednessPhase.Announced)
        {
            Yawn.Play();
        }

        _phase = _tiredness.Phase;
    }

    // The haze builds along the announcement, so it follows the player's tiredness up and eases off once the wave is
    // over. The eyes shut and open over the ease time.
    private void Settle(float step)
    {
        var haze = (float)_tiredness.Haze;
        _haze = haze > _haze ? haze : Mathf.MoveToward(_haze, haze, step);
        _darkness = Mathf.MoveToward(_darkness, _tiredness.Dozing ? 1 : 0, step);
    }
}
