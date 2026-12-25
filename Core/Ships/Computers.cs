namespace WriteOff.Core.Ships;

/// <summary>
/// The parts that hold a ship's records: the log terminal, which shows them once a power cell is plugged in, and the
/// data core, which stores them to be read at the station. A power cell is a battery bank.
/// </summary>
public static class Computers
{
    /// <summary>The look of a ship computer, which shows its records on a screen.</summary>
    public const string Terminal = "log-terminal";

    /// <summary>The look of a data core, which stores a ship's records.</summary>
    public const string DataCore = "data-core";

    private const string PowerCell = "battery-bank";
    private const string Console = "console";
    private const string Electronics = "electronics";

    /// <summary>Whether <paramref name="part"/> is a ship computer.</summary>
    public static bool IsTerminal(Part part) => part.Look == Terminal;

    /// <summary>
    /// Whether a power cell can be plugged into <paramref name="part"/>: a log terminal, or a bridge console, by its
    /// look or, for a hand-built part with none, by its id.
    /// </summary>
    public static bool TakesPower(Part part) => IsTerminal(part) || LookOrId(part) == Console;

    /// <summary>Whether freeing <paramref name="part"/> surges it: it has power and holds electronics.</summary>
    public static bool Surges(Part part) =>
        part.Powered && part.Composition.Any(entry => entry.MaterialId == Electronics);

    /// <summary>Whether <paramref name="part"/> is a data core.</summary>
    public static bool IsDataCore(Part part) => part.Look == DataCore;

    /// <summary>
    /// Whether <paramref name="part"/> is a power cell: a battery bank, by its look or, for a hand-built part with
    /// none, by its id.
    /// </summary>
    public static bool IsPowerCell(Part part) => LookOrId(part) == PowerCell;

    /// <summary>
    /// The story fragments <paramref name="part"/> shows now: those of a screen that waits for a power cell are not
    /// shown, so a player cannot read them until one is plugged in.
    /// </summary>
    public static IReadOnlyList<string> PapersShown(Part part) =>
        part.Signs.Any(sign => sign.ShownOn(part)) ? part.Papers : [];

    /// <summary>The records stored on <paramref name="core"/>, or nothing when it stores none.</summary>
    public static string RecordsOf(Part core) => core.Signs.Count == 0 ? string.Empty : core.Signs[0].Text;

    /// <summary>The ship with a power cell plugged into <paramref name="computer"/>.</summary>
    public static Plugged Plug(StructureGraph graph, PartId computer) =>
        new(Replaced(graph, graph.Part(computer) with { Powered = true }), computer);

    /// <summary>The ship with the power cell of <paramref name="computer"/> unplugged, so it is dead again.</summary>
    public static Unplugged Unplug(StructureGraph graph, PartId computer) =>
        new(Replaced(graph, graph.Part(computer) with { Powered = false }), computer);

    /// <summary>The ship with the records on <paramref name="core"/> read.</summary>
    public static CoreRead Read(StructureGraph graph, PartId core) =>
        new(Replaced(graph, graph.Part(core) with { Opened = true }), core);

    private static string LookOrId(Part part) => part.Look.Length > 0 ? part.Look : part.Id.Value;

    private static StructureGraph Replaced(StructureGraph graph, Part part) =>
        new(graph.Keel, graph.Parts.Select(each => each.Id == part.Id ? part : each), graph.Joints);
}
