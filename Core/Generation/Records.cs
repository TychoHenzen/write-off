using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Shows the documents about what happened in each room on the screen of the log terminal there.</summary>
internal static class Records
{
    /// <summary>The look of the prop that shows a room's documents.</summary>
    public const string Terminal = "log-terminal";

    /// <exception cref="InvalidDataException">An event happened in a module that holds no log terminal.</exception>
    public static ShipDefinition Post(ShipDefinition ship, HullPlan plan, IReadOnlyList<ServiceEvent> history)
    {
        var parts = ship.Parts.ToList();
        foreach (var room in plan.Rooms.Where(room => DocumentsOf(history, room).Count > 0))
        {
            var at = parts.FindIndex(part => IsTerminalOf(part, room));
            if (at < 0)
            {
                throw new InvalidDataException(
                    $"generator.json: modules.{room.Name.ToLowerInvariant()} has no {Terminal} to show its records");
            }

            parts[at] = Screen(parts[at], DocumentsOf(history, room), plan.Thickness);
        }

        return ship with { Parts = parts };
    }

    private static List<Document> DocumentsOf(IReadOnlyList<ServiceEvent> history, Room room) =>
        [.. history.Where(served => served.Module == room.Module.Kind).SelectMany(served => served.Documents)];

    private static bool IsTerminalOf(PartDefinition part, Room room) =>
        part.Look == Terminal && part.Id.StartsWith($"{room.Id}-", StringComparison.Ordinal);

    // ASSUMPTION: a log terminal stands with its back to the room's rear wall, so its screen is its face toward the
    // bow, and the words float half a plate off it, as a door's sign does off its wall.
    private static PartDefinition Screen(PartDefinition terminal, IReadOnlyList<Document> documents, float thickness)
    {
        var face = terminal.Center - new Vector3(0, 0, (terminal.Size.Z + thickness) / 2);
        var text = string.Join("\n\n", documents.Select(document => document.Shown));
        return terminal with { Signs = [new PartSign(text, face, SignFacing.Fore) { Width = terminal.Size.X }] };
    }
}
