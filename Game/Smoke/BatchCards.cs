using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Readouts;
using WriteOff.Game.Common;
using WriteOff.Game.Preview;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the scripted checks expect of the batch preview's cards: one per seed, with the seed's words, and either a
/// picture of its ship built from all the ship's parts, or, when the seed gave no ship, no picture and no way to pick
/// it.
/// </summary>
public static class BatchCards
{
    public static void Expect(BatchPreview preview, GeneratorTunables tunables, ShipRole? role = null)
    {
        var entries = role is { } only ? ShipBatch.Of(tunables, only) : ShipBatch.Of(tunables);
        SmokeChecks.ExpectEqual(preview.Ships.Count, entries.Count, "the number of cards");
        foreach (var (card, entry) in preview.Ships.Zip(entries))
        {
            Expect(card, entry);
        }
    }

    /// <summary>
    /// Presses the next-role key until the roles are used up: each press shows the cards of one role alone, each card
    /// naming that role, and the last press shows every seed again.
    /// </summary>
    public static async Task CycleRoles(SceneTree tree, BatchPreview preview, GeneratorTunables tunables)
    {
        for (var role = ShipBatch.RoleAfter(null); role is { } only; role = ShipBatch.RoleAfter(role))
        {
            await SmokeChecks.Tap(tree, UiActions.BatchNextRole);
            Expect(preview, tunables, only);
            SmokeChecks.ExpectEqual(preview.Ships.Count > 0, true, $"whether any {only} card was found");
            var words = Wording.Words(only);
            SmokeChecks.ExpectEqual(preview.Ships.All(card => card.Text.Contains(words)), true, $"{only} cards");
        }

        await SmokeChecks.Tap(tree, UiActions.BatchNextRole);
        Expect(preview, tunables);
    }

    private static void Expect(BatchCard card, BatchEntry entry)
    {
        var seed = $"seed {entry.Seed}'s card";
        var drawn = card.Picture.GetChildren().OfType<MeshInstance3D>().Count();
        SmokeChecks.ExpectEqual(card.Text, entry.Label, $"the words on {seed}");
        SmokeChecks.ExpectEqual(card.Disabled, entry.Failed, $"whether {seed} is disabled");
        SmokeChecks.ExpectEqual(card.Icon is null, entry.Failed, $"whether {seed} lacks a picture");
        SmokeChecks.ExpectEqual(drawn, entry.Ship?.Parts.Count ?? 0, $"the parts drawn on {seed}");
    }
}
