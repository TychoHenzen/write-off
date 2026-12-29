using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Hud;

/// <summary>
/// The crosshair, the ship's nameplate and what the validation pass found on it, the speed readout, the tool panel,
/// the rescue's notice and the controls help, which the controls file writes.
/// </summary>
public partial class HudLayer : CanvasLayer
{
    private double _impactSeconds;
    private EvaPlayer? _player;

    [Export]
    public Label Speed { get; set; } = null!;

    [Export]
    public Label Tool { get; set; } = null!;

    [Export]
    public Label Help { get; set; } = null!;

    /// <summary>Names the ship in the bay: its maker, era and length for a generated one.</summary>
    [Export]
    public Label Nameplate { get; set; } = null!;

    /// <summary>What the validation pass found on a generated ship. A hand-built one leaves it empty.</summary>
    [Export]
    public Label Inspection { get; set; } = null!;

    /// <summary>The day, the station's stores with what a day uses of each, morale and the next meal.</summary>
    [Export]
    public Label Supplies { get; set; } = null!;

    /// <summary>The notice of a rescue, which stays up for some seconds of play wherever the player is.</summary>
    [Export]
    public RescueNotice Rescue { get; set; } = null!;

    [Export]
    public Label Impact { get; set; } = null!;

    /// <summary>Starts showing the player's speed and tools, and lists every bound action in the help.</summary>
    public void Watch(EvaPlayer player, ControlBindings controls)
    {
        _player = player;
        Help.Text = string.Join('\n', controls.Listed.Select(a => $"{InputBindings.Describe(a)}    {a.Label}"));
        SetProcess(true);
    }

    /// <summary>Shows the name of the ship in the bay, and under it what the validation pass found.</summary>
    public void ShowShip(string name, string inspection)
    {
        Nameplate.Text = name;
        Inspection.Text = inspection;
    }

    /// <summary>Shows the supplies panel's text.</summary>
    public void ShowSupplies(string readout) => Supplies.Text = readout;

    /// <summary>Shows the injury caused by a loose-piece contact for a moment.</summary>
    public void ShowImpact(double damage)
    {
        Impact.Text = damage > 0 ? $"Impact: -{damage:0} health" : "Light impact: no injury";
        Impact.Show();
        _impactSeconds = 4;
    }

    /// <summary>Shows what the rescue was and cost for <paramref name="seconds"/> of play, then hides it.</summary>
    public void ShowRescue(string notice, double seconds) => Rescue.Announce(notice, seconds);

    /// <summary>Hides the suit's readouts, the supplies and the bay ship's name while the player is aboard.</summary>
    public void Board()
    {
        System.Array.ForEach(SuitReadouts, label => label.Hide());
        SetProcess(false);
    }

    /// <summary>Shows the suit's readouts, the supplies and the bay ship's name once the player is out again.</summary>
    public void Disembark()
    {
        System.Array.ForEach(SuitReadouts, label => label.Show());
        SetProcess(true);
    }

    public override void _Ready() => SetProcess(_player is not null);

    public override void _Process(double delta)
    {
        Speed.Text = string.Create(CultureInfo.InvariantCulture, $"{_player!.Velocity.Length():0.0} m/s");
        Tool.Text = _player.Tools.Readout;
        _impactSeconds -= delta;
        if (_impactSeconds <= 0)
        {
            Impact.Hide();
        }
    }

    // ASSUMPTION: the supplies hide in the cockpit too, because its scan column covers the same right edge.
    private Label[] SuitReadouts => [Speed, Tool, Nameplate, Inspection, Supplies];

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ToggleHelp))
        {
            Help.Visible = !Help.Visible;
        }
    }
}
