using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Gives a module that another maker built the metal of that maker's plates and frames, in place of the ship's own, so
/// that it looks like its maker's work next to the plating of the rest of the ship: its side plates, roof and deck,
/// its rings, and the two walls that close it in. Only plates and frames change, so every mass stays as it was.
/// </summary>
internal static class ModuleSurfaces
{
    public static void Add(ShipDraft draft, HullPlan plan)
    {
        var ships = new[] { plan.Stats.PlateMaterial.Id, plan.Stats.FrameMaterial.Id };
        foreach (var room in plan.Rooms.Where(room => room.Module.Maker is not null))
        {
            var own = MakerStyles.Named(room.Module.Maker!.Value).Hull;
            Repaint(draft, new Swap(room, ships, own));
        }
    }

    /// <summary>Whether <paramref name="id"/> names a part of the room, or of a wall that closes it.</summary>
    private static bool Belongs(Room room, string id) =>
        id.StartsWith($"{room.Id}-", StringComparison.Ordinal)
        || id.StartsWith($"wall{room.Index}-", StringComparison.Ordinal)
        || id.StartsWith($"wall{room.Index + 1}-", StringComparison.Ordinal);

    private static void Repaint(ShipDraft draft, Swap swap) => draft.Replace(
        part => part.Kind is PartKind.Plate or PartKind.Frame && part.Look.Length == 0 && Belongs(swap.Room, part.Id),
        part => part with
        {
            Materials = [.. part.Materials.Select(mass => swap.From.Contains(mass.MaterialId)
                ? mass with { MaterialId = swap.To.Id }
                : mass)],
        });

    /// <summary>The room to repaint, the ids of the metal it has now and the metal it gets.</summary>
    private readonly record struct Swap(Room Room, IReadOnlyList<string> From, Material To);
}
