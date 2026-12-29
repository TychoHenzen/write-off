using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;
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
            Expect(card, entry, role);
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

    private static void Expect(BatchCard card, BatchEntry entry, ShipRole? filter)
    {
        var seed = $"seed {entry.Seed}'s card";
        var drawn = card.Picture.GetChildren().OfType<MeshInstance3D>().Select(part => part.Name.ToString()).ToList();
        SmokeChecks.ExpectEqual(card.Text, entry.Label, $"the words on {seed}");
        SmokeChecks.ExpectEqual(card.Disabled, entry.Failed, $"whether {seed} is disabled");
        SmokeChecks.ExpectEqual(card.Icon is null, entry.Failed, $"whether {seed} lacks a picture");
        if (entry.Ship is not { } ship || entry.Role is not { } role)
        {
            SmokeChecks.ExpectEqual(drawn.Count, 0, $"the parts drawn on {seed}");
            return;
        }

        ExpectRoleParts(drawn, ship.Parts, role, seed);
        BatchEquipment.Expect(card, filter);
    }

    private static void ExpectRoleParts(
        IReadOnlyList<string> drawn,
        IReadOnlyList<PartDefinition> parts,
        ShipRole role,
        string seed)
    {
        var modules = role switch
        {
            ShipRole.Hauler => new[] { "cargo" },
            ShipRole.Tanker => new[] { "tank", "outer-tank" },
            ShipRole.Liner => new[] { "cabins", "porthole" },
            ShipRole.MiningTug => new[] { "rig" },
            ShipRole.Patrol => new[] { "armoury" },
            ShipRole.Yacht => new[] { "salon" },
            ShipRole.ColonyTransport => new[] { "cabins", "cargo" },
            ShipRole.SurveyShip => new[] { "lab" },
            _ => throw new System.ArgumentOutOfRangeException(nameof(role)),
        };
        foreach (var module in modules)
        {
            var actual = parts.Where(part => module is "outer-tank" or "porthole"
                    ? part.Look == module
                    : part.Id.StartsWith(module, StringComparison.Ordinal))
                .Select(part => part.Id);
            SmokeChecks.ExpectEqual(actual.Any(drawn.Contains), true, $"{module} parts shown on {seed}");
        }
    }
}
