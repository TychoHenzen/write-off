using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Hud;

/// <summary>
/// The crosshair, the ship's nameplate, the speed readout, the tool panel and the controls help, which the controls
/// file writes.
/// </summary>
public partial class HudLayer : CanvasLayer
{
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

    /// <summary>Starts showing the player's speed and tools, and lists every bound action in the help.</summary>
    public void Watch(EvaPlayer player, ControlBindings controls)
    {
        _player = player;
        Help.Text = string.Join('\n', controls.Actions.Select(a => $"{InputBindings.Describe(a)}    {a.Label}"));
        SetProcess(true);
    }

    /// <summary>Shows the name of the ship in the bay.</summary>
    public void ShowShip(string name) => Nameplate.Text = name;

    public override void _Ready() => SetProcess(_player is not null);

    public override void _Process(double delta)
    {
        Speed.Text = string.Create(CultureInfo.InvariantCulture, $"{_player!.Velocity.Length():0.0} m/s");
        Tool.Text = _player.Tools.Readout;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ToggleHelp))
        {
            Help.Visible = !Help.Visible;
        }
    }
}
