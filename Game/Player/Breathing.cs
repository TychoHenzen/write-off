using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;

namespace WriteOff.Game.Player;

/// <summary>
/// The player's own breathing, heard all the time. It slows as a tiredness wave is announced and the view softens,
/// stays slow through the wave and picks up again as the view clears. Without a stream of its own it plays
/// <see cref="BreathTone"/>.
/// </summary>
public partial class Breathing : AudioStreamPlayer
{
    private BreathingTunables _tunables = null!;

    /// <summary>The veil whose softening the breathing follows, and whose dark edge swells at the slow pace.</summary>
    [Export]
    public TirednessView View { get; set; } = null!;

    public override void _Ready()
    {
        _tunables = DataFiles.Load<BreathingTunables>("breathing.json");
        View.Breathe((float)_tunables.SlowBreathSeconds);
        Stream ??= BreathTone.Build(_tunables.RestedBreathSeconds);
        Play();
    }

    // The stream holds one rested breath, so playing it slower draws each breath out.
    public override void _PhysicsProcess(double delta) =>
        PitchScale = (float)(_tunables.RestedBreathSeconds / _tunables.BreathSeconds(View.Haze));
}
