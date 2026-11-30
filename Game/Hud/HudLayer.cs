using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Game.Common;

namespace WriteOff.Game.Hud;

/// <summary>The crosshair, the speed readout and the controls help, which the controls file writes.</summary>
public partial class HudLayer : CanvasLayer
{
    private CharacterBody3D? _body;

    [Export]
    public Label Speed { get; set; } = null!;

    [Export]
    public Label Help { get; set; } = null!;

    /// <summary>Starts showing <paramref name="body"/>'s speed, and lists every bound action in the help.</summary>
    public void Watch(CharacterBody3D body, ControlBindings controls)
    {
        _body = body;
        Help.Text = string.Join('\n', controls.Actions.Select(a => $"{InputBindings.Describe(a)}    {a.Label}"));
        SetProcess(true);
    }

    public override void _Ready() => SetProcess(_body is not null);

    public override void _Process(double delta) =>
        Speed.Text = string.Create(CultureInfo.InvariantCulture, $"{_body!.Velocity.Length():0.0} m/s");

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.ToggleHelp))
        {
            Help.Visible = !Help.Visible;
        }
    }
}
