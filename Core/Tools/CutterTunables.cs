using WriteOff.Core.Tuning;

namespace WriteOff.Core.Tools;

/// <summary>The cutter's two modes.</summary>
public sealed record CutterTunables
{
    public required JointSeconds Precision { get; init; }

    public required JointSeconds Lance { get; init; }

    /// <summary>The slag one lance cut leaves, in kg, split evenly between the two parts the joint held.</summary>
    public required double LanceSlag { get; init; }

    public required SliceTunables Slice { get; init; }

    internal IEnumerable<string> Problems() =>
        Precision.Problems("cutter.precision")
            .Concat(Precision.Weld is null ? ["cutter.precision.weld is missing"] : [])
            .Concat(Lance.Problems("cutter.lance"))
            .Concat(Lance.Weld is null ? ["cutter.lance.weld is missing"] : [])
            .Concat(TuningChecks.Positive("cutter.lance_slag", LanceSlag))
            .Concat(Slice.Problems());
}
