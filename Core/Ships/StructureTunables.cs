using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>How ship files become structure graphs, read from <c>Data/structure.json</c>.</summary>
public sealed record StructureTunables : ITunables
{
    /// <summary>How far a joint may sit from either part it holds, in metres.</summary>
    public required float JointTolerance { get; init; }

    /// <summary>
    /// How far assembly pulls each face of a part in, in metres. Ship files draw neighbours touching; the gap keeps
    /// a freed piece from starting in contact with the parts it was joined to.
    /// </summary>
    public required float PartClearance { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("joint_tolerance", JointTolerance)
            .Concat(TuningChecks.Positive("part_clearance", PartClearance));
}
