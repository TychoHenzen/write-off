using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Preview;

/// <summary>
/// The batch preview: the seeds of a batch side by side, each a button that docks its hauler. It pauses play and frees
/// the mouse while open, so that the click that picks a ship works no tool.
/// </summary>
public partial class BatchPreview : CanvasLayer
{
    private Berth _berth = null!;

    [Export]
    public GridContainer Grid { get; set; } = null!;

    /// <summary>The buttons of the batch's seeds, in seed order. None until the preview first opens.</summary>
    public IReadOnlyList<Button> Ships => [.. Grid.GetChildren().Cast<Button>()];

    /// <summary>Sets where the batch comes from and where a picked ship docks.</summary>
    public void Configure(Berth berth) => _berth = berth;

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed(UiActions.BatchPreview))
        {
            return;
        }

        GetViewport().SetInputAsHandled();

        // The batch builds every ship it shows, so it waits until someone looks.
        if (Grid.GetChildCount() == 0)
        {
            Fill();
        }

        Toggle();
    }

    private void Fill()
    {
        foreach (var entry in _berth.Batch())
        {
            var ship = new Button { Text = entry.Label };
            ship.Pressed += () => Pick(entry.Seed);
            Grid.AddChild(ship);
        }
    }

    private void Pick(int seed)
    {
        _berth.DockSeed(seed);
        Toggle();
    }

    private void Toggle()
    {
        Visible = !Visible;
        GetTree().Paused = Visible;
        Input.MouseMode = Visible ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
    }
}
