using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Preview;

/// <summary>
/// The batch preview: the ships of a batch's seeds side by side, each on a card that docks its hauler, picked with the
/// mouse or with the arrow keys and Enter. The next-role key narrows it to the ships of one role at a time. It pauses
/// play and frees the mouse while open, so a click works no tool.
/// </summary>
public partial class BatchPreview : CanvasLayer
{
    private Berth _berth = null!;
    private ShipRole? _role;

    [Export]
    public GridContainer Grid { get; set; } = null!;

    /// <summary>The line that tells which role the cards show.</summary>
    [Export]
    public Label Hint { get; set; } = null!;

    /// <summary>The scene of one seed's card.</summary>
    [Export]
    public PackedScene Card { get; set; } = null!;

    /// <summary>The cards of the batch's seeds, in seed order. None until the preview first opens.</summary>
    public IReadOnlyList<BatchCard> Ships => [.. Grid.GetChildren().Cast<BatchCard>()];

    /// <summary>Sets where the batch comes from and where a picked ship docks.</summary>
    public void Configure(Berth berth) => _berth = berth;

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed(UiActions.BatchNextRole))
        {
            GetViewport().SetInputAsHandled();
            _role = ShipBatch.RoleAfter(_role);
            Fill();
            Grid.GetChildOrNull<Control>(0)?.GrabFocus();
            return;
        }
        if (!@event.IsActionPressed(UiActions.BatchPreview))
        {
            return;
        }

        GetViewport().SetInputAsHandled();

        if (Grid.GetChildCount() == 0)
        {
            Fill();
        }

        Toggle();
    }

    private void Fill()
    {
        BatchGrid.Clear(Grid);
        BatchGrid.Describe(Hint, _role);
        var looks = _berth.Yard.Looks();
        foreach (var entry in _berth.Yard.Batch(_role))
        {
            var card = Card.Instantiate<BatchCard>();
            card.Text = entry.Label;
            card.Disabled = entry.Failed;
            card.Pressed += () => Pick(entry.Seed);
            Grid.AddChild(card);
            if (entry.Ship is { } ship)
            {
                card.Portray(_berth.Yard.Assemble(ship, Shipyard.GeneratorFile), looks, _role);
            }
        }

        BatchGrid.LinkInSeedOrder(Ships);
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
        Input.MouseMode = Visible ? Input.MouseModeEnum.Visible : MouseLook.Held;
        if (Visible)
        {
            Ships[0].GrabFocus();
        }
    }
}
