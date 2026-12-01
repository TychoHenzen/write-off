using Godot;

namespace WriteOff.Game.Stress;

/// <summary>
/// The physics stress test. It breaks the hauler into ever more free pieces, by halving every plate again and again,
/// and prints a table row of frame times at each count, from <see cref="StressMeter"/>. Run it headless at a fixed
/// 60 fps: <c>godot --headless --path . --fixed-fps 60 res://Game/Stress/PhysicsStress.tscn</c>.
/// </summary>
public partial class PhysicsStress : Node
{
    private const int Halvings = 7;

    [Export]
    public StressMeter Meter { get; set; } = null!;

    public override async void _Ready()
    {
        GD.Print(StressMeter.Header);
        Breakup.Unbolt(Meter.Bay.Ship);
        for (var halving = 0; halving <= Halvings; halving++)
        {
            GD.Print(await Meter.Row());
            Breakup.HalvePlates(Meter.Bay.Ship);
        }

        GetTree().Quit();
    }
}
