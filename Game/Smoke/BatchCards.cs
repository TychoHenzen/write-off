using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Preview;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the scripted checks expect of the batch preview's cards: one per seed, with the seed's words, and either a
/// picture of its ship built from all the ship's parts, or, when the seed gave no ship, no picture and no way to pick
/// it.
/// </summary>
public static class BatchCards
{
    public static void Expect(BatchPreview preview, GeneratorTunables tunables)
    {
        SmokeChecks.ExpectEqual(preview.Ships.Count, tunables.BatchSize, "the number of cards");
        foreach (var (card, entry) in preview.Ships.Zip(ShipBatch.Of(tunables)))
        {
            Expect(card, entry);
        }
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
