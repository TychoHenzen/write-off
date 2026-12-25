using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Readouts;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Preview;

/// <summary>The grid of a batch preview's cards: how they come out and how the keys move between them.</summary>
public static class BatchGrid
{
    /// <summary>Takes every card off the grid at once, so a new batch finds it empty.</summary>
    public static void Clear(GridContainer grid)
    {
        foreach (var card in grid.GetChildren().Cast<BatchCard>())
        {
            grid.RemoveChild(card);
            card.QueueFree();
        }
    }

    /// <summary>Tells under the preview's hint line which ships the cards show.</summary>
    public static void Describe(Label hint, ShipRole? role)
    {
        const string Base = "base";
        if (!hint.HasMeta(Base))
        {
            hint.SetMeta(Base, hint.Text);
        }

        var key = BayControls.Keys(UiActions.BatchNextRole);
        hint.Text = $"{hint.GetMeta(Base)}\n" + (role is { } only
            ? $"Only {Wording.Words(only)} ships. Press {key} for the next role."
            : $"The first seeds of the bay. Press {key} to show one role at a time.");
    }

    // Godot's own search stops at the end of a row, so left and right are linked from each card to the next seed's.
    public static void LinkInSeedOrder(IReadOnlyList<Button> ships)
    {
        for (var at = 0; at < ships.Count; at++)
        {
            var next = ships[(at + 1) % ships.Count];
            ships[at].FocusNeighborRight = ships[at].GetPathTo(next);
            next.FocusNeighborLeft = next.GetPathTo(ships[at]);
        }
    }
}
