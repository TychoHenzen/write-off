using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The player's own breathing, heard all the time. It slows as a tiredness wave is announced and the view softens,
/// stays slow through the wave and picks up again as the view clears. Each breath is a little faster and higher or
/// slower and lower than the last, so it sounds like a person and not a machine. Without a stream of its own it plays
/// <see cref="BreathTone"/>.
/// </summary>
public partial class Breathing : AudioStreamPlayer
{
    private BreathingTunables _tunables = null!;
    private BreathVariation _variation = null!;
    private double _speed = 1;

    /// <summary>The veil whose softening the breathing follows, and whose dark edge swells at the slow pace.</summary>
    [Export]
    public TirednessView View { get; set; } = null!;

    /// <summary>The pace of the breathing without a single breath's own variation. 1 is a rested player's.</summary>
    public float Pace => (float)(_tunables.RestedBreathSeconds / _tunables.BreathSeconds(View.Haze));

    public override void _Ready()
    {
        _tunables = DataFiles.Load<BreathingTunables>("breathing.json");
        View.Breathe((float)_tunables.SlowBreathSeconds);
        _variation = new BreathVariation(_tunables.BreathVariation, (int)GD.Randi());
        Stream ??= BreathTone.Build(_tunables.RestedBreathSeconds);
        Finished += Breathe;
        Breathe();
    }

    public override void _ExitTree()
    {
        Finished -= Breathe;
        Stop();
    }

    // The stream holds one rested breath, so playing it slower draws each breath out.
    public override void _PhysicsProcess(double delta) => PitchScale = Pace * (float)_speed;

    // The stream must not loop, because its end is what starts the next breath at a new speed.
    private void Breathe()
    {
        _speed = _variation.NextSpeed();
        PitchScale = Pace * (float)_speed;
        Play();
    }
}
