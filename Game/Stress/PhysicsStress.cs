using Godot;

namespace WriteOff.Game.Stress;

/// <summary>
/// The physics stress test. It breaks the hauler into ever more free pieces, by halving every plate again and again,
/// and prints a table row of frame times at each count, from <see cref="StressMeter"/>. Run it with
/// <c>node tools/godot-stress/stress.mjs</c>, which builds the game first and then runs this scene headless at a
/// fixed 60 fps.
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
