using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Ships;

/// <summary>
/// Slices plates in two along a plane. A slice stops at the plate's edge, so no other part changes and the ship gains
/// exactly one part. Like <see cref="Severing"/>, each slice returns the ship after it.
/// </summary>
public static class Slicing
{
    /// <summary>
    /// What <paramref name="slice"/> would cut, or null when its part is not a plate, is the keel, or the plane does
    /// not leave some of the plate on each side.
    /// </summary>
    /// <exception cref="KeyNotFoundException">The ship has no such part.</exception>
    public static PlateCut? Cut(StructureGraph graph, PartSlice slice)
    {
        var part = graph.Part(slice.Part);
        var sliceable = part.Kind == PartKind.Plate && part.Id != graph.Keel;
        var halves = sliceable ? PrismCut.Of(part.Shape, slice.Plane) : null;
        return halves is null ? null : new PlateCut(slice, halves);
    }

    /// <summary>
    /// Slices the plate in two. The larger half keeps its id, the front one when both are equal, and the other half
    /// gets a new id. Materials and old slag split by area, the new <paramref name="slag"/> goes half on each half,
    /// and every joint stays with the half on its side of the cut. A joint on the cut goes with the front half.
    /// </summary>
    /// <exception cref="ArgumentException"><see cref="Cut"/> allows no such slice.</exception>
    public static Sliced Slice(StructureGraph graph, PartSlice slice, double slag)
    {
        var halves = Cut(graph, slice)?.Halves
            ?? throw new ArgumentException($"{slice.Part} cannot be sliced along that plane.", nameof(slice));
        var whole = graph.Part(slice.Part);
        var frontKeeps = halves.Front.Outline.Area >= halves.Back.Outline.Area;
        var kept = Kept(whole, frontKeeps ? halves.Front : halves.Back);
        var rest = Offcut(whole, kept, frontKeeps ? halves.Back : halves.Front);
        var offcut = rest with { Id = OffcutId(graph, whole) };
        var joints = graph.Joints.Select(joint =>
            halves.InFront(joint.Position) == frontKeeps ? joint : Rehomed(joint, whole.Id, offcut.Id));
        var parts = graph.Parts.Where(part => part.Id != whole.Id)
            .Append(Slagged(kept, slag / 2))
            .Append(Slagged(offcut, slag / 2));
        return new Sliced(new StructureGraph(graph.Keel, parts, joints), kept.Id, offcut.Id);
    }

    private static Part Kept(Part whole, Prism shape)
    {
        var share = shape.Outline.Area / whole.Shape.Outline.Area;
        var composition = whole.Composition
            .Select(entry => new MaterialMass { Material = entry.Material, Mass = entry.Mass * share })
            .ToList();
        return whole with { Shape = shape, Composition = composition, Slag = whole.Slag * share };
    }

    // The rest of each material, by subtraction, so the two halves always add up to the whole.
    private static Part Offcut(Part whole, Part kept, Prism shape)
    {
        var composition = whole.Composition.Zip(kept.Composition, Less).ToList();
        return whole with { Shape = shape, Composition = composition, Slag = whole.Slag - kept.Slag };
    }

    private static MaterialMass Less(MaterialMass all, MaterialMass taken) =>
        new MaterialMass { Material = all.Material, Mass = all.Mass - taken.Mass };

    private static Part Slagged(Part part, double slag) => part with { Slag = part.Slag + slag };

    private static Joint Rehomed(Joint joint, PartId from, PartId to) =>
        joint.A == from ? joint with { A = to }
        : joint.B == from ? joint with { B = to }
        : joint;

    // The first free id of the form "deck-1-cut1". Godot names nodes after part ids, and these characters are safe.
    private static PartId OffcutId(StructureGraph graph, Part whole)
    {
        var taken = graph.Parts.Select(part => part.Id).ToHashSet();
        return Enumerable.Range(1, int.MaxValue)
            .Select(number => new PartId(FormattableString.Invariant($"{whole.Id.Value}-cut{number}")))
            .First(id => !taken.Contains(id));
    }
}
