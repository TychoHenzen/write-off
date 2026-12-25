using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Puts the documents about what happened in each room, the previous owner's notes and the ship's own records on the
/// screen of the log terminal there, which stays dark until a power cell is plugged in, and stores them on the data
/// core beside it.
/// </summary>
internal static class Records
{
    /// <summary>The look of the prop that shows a room's documents.</summary>
    public const string Terminal = Computers.Terminal;

    /// <exception cref="InvalidDataException">An event happened in a module that holds no log terminal.</exception>
    public static ShipDefinition Post(ShipDefinition ship, HullPlan plan, GeneratedShip made)
    {
        var parts = ship.Parts.ToList();
        foreach (var room in plan.Rooms.Where(room => DocumentsOf(made, room).Count > 0))
        {
            var at = parts.FindIndex(part => IsTerminalOf(part, room));
            if (at < 0)
            {
                throw new InvalidDataException(
                    $"generator.json: modules.{room.Name.ToLowerInvariant()} has no {Terminal} to show its records");
            }

            var documents = DocumentsOf(made, room);
            parts[at] = Screen(parts[at], documents, plan.Thickness);
            parts = [.. parts.Select(part => IsCoreOf(part, room) ? Stored(part, documents) : part)];
        }

        return ship with { Parts = Keepsakes.Add(parts, made.Stats) };
    }

    // ASSUMPTION: the previous owner's notes are on the engineering log terminal, because it is the only log
    // terminal a hauler has and nothing yet says which room holds a note. The ship's own maintenance record and nav
    // history are there too, because its computer is the one that keeps them.
    private static List<Document> DocumentsOf(GeneratedShip made, Room room) =>
    [
        .. made.History.Where(served => served.Module == room.Module.Kind).SelectMany(served => served.Documents),
        .. room.Module.Kind == ModuleKind.Reactor ? made.Logs.Concat(made.Notes).ToList() : [],
    ];

    private static bool IsTerminalOf(PartDefinition part, Room room) =>
        part.Look == Terminal && part.Id.StartsWith($"{room.Id}-", StringComparison.Ordinal);

    private static bool IsCoreOf(PartDefinition part, Room room) =>
        part.Look == Computers.DataCore && part.Id.StartsWith($"{room.Id}-", StringComparison.Ordinal);

    // ASSUMPTION: a log terminal stands with its back to the room's rear wall, so its screen is its face toward the
    // bow, and the words float half a plate off it, as a door's sign does off its wall. A terminal drawn as a model
    // shows them on the model's own screen instead, which the game finds from the model's mesh, so this place and
    // width are only for a terminal drawn as a plain box. The words show only once a power cell is plugged in.
    private static PartDefinition Screen(PartDefinition terminal, IReadOnlyList<Document> documents, float thickness)
    {
        var face = terminal.Center - new Vector3(0, 0, (terminal.Size.Z + thickness) / 2);
        var words = Words(documents);
        var screen = new PartSign(words, face, SignFacing.Fore) { Width = terminal.Size.X, NeedsPower = true };
        return terminal with
        {
            Signs = [screen],
            Evidence = [.. documents.Select(document => document.Shown)],
            Papers = [.. documents.Select(document => document.Fragment).OfType<string>()],
        };
    }

    // A data core keeps the same records, which nothing draws: the station reads them off it.
    private static PartDefinition Stored(PartDefinition core, IReadOnlyList<Document> documents) =>
        core with { Signs = [new PartSign(Words(documents), core.Center, SignFacing.Stored)] };

    private static string Words(IReadOnlyList<Document> documents) =>
        string.Join("\n\n", documents.Select(document => document.Shown));
}
