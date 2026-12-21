using WriteOff.Core.Ships;

namespace WriteOff.Core.Saves;

/// <summary>
/// What was changed on a wreck since it was generated. A save keeps the wreck as its seed and this record, so the
/// wreck comes back as the seed makes it, with the cuts, slices, draining, stripping and wear put back.
/// </summary>
public sealed record ShipRecord
{
    public required IReadOnlyList<PartId> RemovedParts { get; init; }

    /// <summary>Each part that is new, such as a slice's offcut, or that is no longer as it was made.</summary>
    public required IReadOnlyList<Part> Parts { get; init; }

    public required IReadOnlyList<JointId> RemovedJoints { get; init; }

    public required IReadOnlyList<Joint> Joints { get; init; }

    /// <summary>The changes that turn the ship <paramref name="made"/> into the ship <paramref name="now"/>.</summary>
    public static ShipRecord Between(StructureGraph made, StructureGraph now)
    {
        var joints = made.Joints.ToDictionary(joint => joint.Id);
        var kept = now.Joints.Select(joint => joint.Id).ToHashSet();
        return new ShipRecord
        {
            RemovedParts = [.. made.Parts.Where(part => !now.Has(part.Id)).Select(part => part.Id)],
            Parts = [.. now.Parts.Where(part => !made.Has(part.Id) || Differs(made.Part(part.Id), part))],
            RemovedJoints = [.. made.Joints.Select(joint => joint.Id).Where(id => !kept.Contains(id))],
            Joints = [.. now.Joints.Where(joint => joints.GetValueOrDefault(joint.Id) != joint)],
        };
    }

    /// <summary>The ship <paramref name="made"/> with these changes made to it.</summary>
    public StructureGraph On(StructureGraph made)
    {
        var gone = RemovedParts.Concat(Parts.Select(part => part.Id)).ToHashSet();
        var cut = RemovedJoints.Concat(Joints.Select(joint => joint.Id)).ToHashSet();
        var parts = made.Parts.Where(part => !gone.Contains(part.Id)).Concat(Parts);
        var joints = made.Joints.Where(joint => !cut.Contains(joint.Id)).Concat(Joints);
        return new StructureGraph(made.Keel, parts, joints);
    }

    // A part holds lists, so two equal parts are only equal by what they hold.
    private static bool Differs(Part made, Part now) => SaveJson.Write(made) != SaveJson.Write(now);
}
