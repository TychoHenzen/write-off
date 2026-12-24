using Godot;
using WriteOff.Core.Station;

namespace WriteOff.Game.Bay;

/// <summary>
/// The computer terminal on the station beside the workshop bench. Its screen reads what the relay's public registry
/// says about the ship in the jaws: the ship, and each serial plate it carries with the registry's entry for it.
/// </summary>
public partial class StationTerminal : Node3D
{
    private string _shown = "";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    /// <summary>The words on the screen.</summary>
    [Export]
    public Label3D Screen { get; set; } = null!;

    public override void _PhysicsProcess(double delta)
    {
        var words = RegistryScreen.Of(Bay.Berth.Fitting.Docked?.Ship);
        if (words != _shown)
        {
            _shown = words;
            Screen.Text = words;
        }
    }
}
