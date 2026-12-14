using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the player's breathing is heard, slows more and more while a tiredness wave is announced, is at
/// its slowest in the wave and is back to its rested pace once the wave has passed.
/// </summary>
public partial class TirednessBreathSmoke : Node
{
    private const float Close = 0.01f;

    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    [Export]
    public Breathing Breath { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var tired = DataFiles.Load<TirednessTunables>("tiredness.json");
        var breathing = DataFiles.Load<BreathingTunables>("breathing.json");
        var slowest = (float)(breathing.RestedBreathSeconds / breathing.SlowBreathSeconds);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectEqual(Breath.Playing, true, "whether the player's breathing is heard");
        SmokeChecks.ExpectAbove(Breath.PitchScale, 1 - Close, "the pace of a rested player's breathing");

        Tired.SetAwakeSeconds(TirednessChecks.WaveAt(tired, tired.MildAfterSeconds, -tired.AnnounceSeconds));
        await SmokeChecks.PhysicsFrames(tree, 60);
        var early = Breath.PitchScale;
        SmokeChecks.ExpectBelow(early, 1 - Close, "the pace of the breathing a second into the announcement");
        await SmokeChecks.PhysicsFrames(tree, 120);
        var later = Breath.PitchScale;
        SmokeChecks.ExpectBelow(later, early - Close, "the pace of the breathing later in the announcement");

        Tired.SetAwakeSeconds(TirednessChecks.WaveAt(tired, tired.MildAfterSeconds, 0.1));
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectBelow(Breath.PitchScale, slowest + Close, "the pace of the breathing in a wave");

        Tired.SetAwakeSeconds(TirednessChecks.WaveAt(tired, tired.MildAfterSeconds, tired.MildWaveSeconds + 0.1));
        await SmokeChecks.PhysicsFrames(tree, 2);
        SmokeChecks.ExpectAbove(Breath.PitchScale, 1 - Close, "the pace of the breathing after the wave");
        SmokeChecks.Pass(this);
    }
}
