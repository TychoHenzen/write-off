using System.Numerics;
using WriteOff.Core.Geometry;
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
        return WithComponents(graph, Stripping.Strip(graph, done.Part));
    }

    /// <summary>
    /// How far to move the components, all together so they stay apart, so that each of <paramref name="centers"/>
    /// lies in the bench's box, in metres in the drop points' frame.
    /// </summary>
    public Vector3 ShiftInto(IReadOnlyList<Vector3> centers)
    {
        var span = Box.Around(centers);
        var room = new Box(_box.Center, Vector3.Max(Vector3.Zero, _box.Size - span.Size));
        return room.ClosestPoint(span.Center) - span.Center;
    }

    /// <summary>The ship after <paramref name="stripped"/>, with the components of the part that was in
    /// <paramref name="before"/> in its place.</summary>
    private Stripped WithComponents(StructureGraph before, Stripped stripped)
    {
        var components = BenchComponents.Of(before, stripped, Rule);
        var rest = stripped.Graph;
        var graph = new StructureGraph(rest.Keel, rest.Parts.Concat(components), rest.Joints);
        return stripped with { Graph = graph, Components = components.Select(part => part.Id).ToList() };
    }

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
