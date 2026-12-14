using Godot;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// Hands the view, the controls and the readouts between the suit and the shuttle's cockpit as the player boards the
/// shuttle and leaves it. The suit waits where the player left it.
/// </summary>
public partial class ShuttleSeat : Node
{
    [Export]
    public EvaPlayer Player { get; set; } = null!;

    /// <summary>The suit's camera, which shows the view while the player is outside the shuttle.</summary>
    [Export]
    public Camera3D SuitCamera { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public ShuttleCraft Craft { get; set; } = null!;

    /// <summary>The tractor beam, whose controls the player has only while aboard.</summary>
    [Export]
    public ShuttleTow Tow { get; set; } = null!;

    /// <summary>How far the suit is from the shuttle's middle, in metres.</summary>
    public float SuitDistance => Player.GlobalPosition.DistanceTo(Craft.GlobalPosition);

    /// <summary>
    /// Puts the player in the cockpit: its camera shows the view, the shuttle takes the mouse look and its release, and
    /// the suit stops.
    /// </summary>
    public void Board()
    {
        Player.ProcessMode = ProcessModeEnum.Disabled;
        Craft.SetProcessUnhandledInput(true);
        Tow.SetProcessUnhandledInput(true);
        Craft.Cockpit.MakeCurrent();
        Hud.Board();
    }

    /// <summary>Puts the player back in the suit.</summary>
    public void Leave()
    {
        Player.ProcessMode = ProcessModeEnum.Inherit;
        Craft.SetProcessUnhandledInput(false);
        Tow.SetProcessUnhandledInput(false);
        SuitCamera.MakeCurrent();
        Hud.Disembark();
    }
}
