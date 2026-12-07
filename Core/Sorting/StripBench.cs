using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>
/// The strip bench at work. It takes a part of several materials, on its own and drained, apart one at a time, and
/// leaves a loose component of each of the part's materials.
/// </summary>
public sealed class StripBench
{
    private readonly Box _box;

    /// <param name="rules">The sorting file, which holds the bench's drop point and its rule.</param>
    /// <exception cref="InvalidOperationException">The sorting file has no strip bench.</exception>
    public StripBench(SortingRules rules)
    {
        Rule = rules.StripBench;
        _box = rules.DropPoints.First(point => point.Kind == DropKind.StripBench).Box;
    }

    public StripRule Rule { get; }

    /// <summary>The clean material the bench has sent to each bin.</summary>
    public StrippedStock Stock { get; } = new();

    /// <summary>The part the bench is stripping, or null while it is idle.</summary>
    public BenchWork? Work { get; private set; }

    /// <summary>Why the bench will not strip <paramref name="piece"/>, or null when it will.</summary>
    public static string? Refusal(Piece piece) =>
        PieceChecks.Joined(piece) ?? PieceChecks.Holding(piece) ?? OneMaterial(piece);

    /// <summary>
    /// Works <paramref name="seconds"/> more on a part in the box. The bench keeps at the part it started on while that
    /// part stays in the box; otherwise it starts on the first by name it takes. Work on a part that leaves is lost.
    /// </summary>
    /// <returns>The ship once the part is stripped, with a loose component of each of its materials; otherwise
    /// null.</returns>
    public Stripped? Step(StructureGraph graph, IReadOnlyList<LoosePiece> loose, float seconds)
    {
        var piece = Next(loose);
        Work = piece is null ? null : Advanced(piece, seconds);
        if (Work is not { Done: true } done)
        {
            return null;
        }

        Work = null;
        var stripped = Stripping.Strip(graph, done.Part);
        return WithComponents(stripped, graph.Part(done.Part));
    }

    /// <summary>The ship after <paramref name="stripped"/>, with a loose component of each material of
    /// <paramref name="whole"/> where the part was.</summary>
    private static Stripped WithComponents(Stripped stripped, Part whole)
    {
        var components = stripped.Materials.Select(material => Component(whole, material)).ToList();
        var rest = stripped.Graph;
        var graph = new StructureGraph(rest.Keel, rest.Parts.Concat(components), rest.Joints);
        return stripped with { Graph = graph, Components = components.Select(part => part.Id).ToList() };
    }

    // ASSUMPTION: nothing yet says what kind or size a component is, so it takes those of the whole part.
    private static Part Component(Part whole, MaterialMass material) => new Part
    {
        // The signs show a piece by its part's id, so the id says what the component is and where it came from.
        Id = new PartId(Wording.Invariant($"{material.Mass:0} kg {material.Material.Name} from {whole.Id.Value}")),
        Kind = whole.Kind,
        Shape = whole.Shape,
        Composition = [material],
    };

    // ASSUMPTION: stripping a part of one material gains nothing, so the bench sends the player to its bin.
    private static string? OneMaterial(Piece piece) =>
        piece.Assay.Materials.Count > 1 ? null : $"{piece.Name} is all {piece.Assay.Main.Name}; bin it as it is";

    private Piece? Next(IReadOnlyList<LoosePiece> loose)
    {
        var ready = loose.Where(entry => _box.Contains(entry.Center)).Select(entry => entry.Piece)
            .Where(piece => Refusal(piece) is null)
            .OrderBy(piece => piece.Name, StringComparer.Ordinal)
            .ToList();
        return ready.Find(piece => piece.Parts[0].Id == Work?.Part) ?? ready.FirstOrDefault();
    }

    private BenchWork Advanced(Piece piece, float seconds)
    {
        var before = Work is { } work && work.Part == piece.Parts[0].Id ? work.Seconds : 0;
        return new BenchWork { Piece = piece, Seconds = before + seconds, Needed = Rule.Seconds(piece) };
    }
}
