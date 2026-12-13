using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Preview;

/// <summary>
/// The batch preview: the ships of a batch's seeds side by side, each on a card that docks its hauler, picked with the
/// mouse or with the arrow keys and Enter. It pauses play and frees the mouse while open, so a click works no tool.
/// </summary>
public partial class BatchPreview : CanvasLayer
{
    private Berth _berth = null!;

    [Export]
    public GridContainer Grid { get; set; } = null!;

    /// <summary>The scene of one seed's card.</summary>
    [Export]
    public PackedScene Card { get; set; } = null!;

    /// <summary>The cards of the batch's seeds, in seed order. None until the preview first opens.</summary>
    public IReadOnlyList<BatchCard> Ships => [.. Grid.GetChildren().Cast<BatchCard>()];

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
        var looks = _berth.Yard.Looks();
        foreach (var entry in _berth.Yard.Batch())
        {
            var card = Card.Instantiate<BatchCard>();
            card.Text = entry.Label;
            card.Disabled = entry.Failed;
            card.Pressed += () => Pick(entry.Seed);
            Grid.AddChild(card);
            if (entry.Ship is { } ship)
            {
                card.Portray(_berth.Yard.Assemble(ship, Shipyard.GeneratorFile), looks);
            }
        }

        LinkInSeedOrder(Ships);
    }

    // Godot's own search stops at the end of a row, so left and right are linked from each card to the next seed's.
    private static void LinkInSeedOrder(IReadOnlyList<Button> ships)
    {
        for (var at = 0; at < ships.Count; at++)
        {
            var next = ships[(at + 1) % ships.Count];
            ships[at].FocusNeighborRight = ships[at].GetPathTo(next);
            next.FocusNeighborLeft = next.GetPathTo(ships[at]);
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
        if (Visible)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            Ships[0].GrabFocus();
        }
        else
        {
            MouseLook.Capture(this);
        }
    }
}
