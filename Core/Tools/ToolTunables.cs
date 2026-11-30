using WriteOff.Core.Tuning;

namespace WriteOff.Core.Tools;

/// <summary>The hand tools' numbers, read from <c>Data/tools.json</c>.</summary>
public sealed record ToolTunables : ITunables
{
    /// <summary>How far from the suit the tools work, in metres.</summary>
    public required float Reach { get; init; }

    /// <summary>How close to a joint the crosshair must land for a tool to take it, in metres.</summary>
    public required float PickRadius { get; init; }

    /// <summary>The driver's times. It has no weld time: it cannot undo a weld.</summary>
    public required JointSeconds Driver { get; init; }

    public required CutterTunables Cutter { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("reach", Reach)
            .Concat(TuningChecks.Positive("pick_radius", PickRadius))
            .Concat(Driver.Weld is null ? [] : ["driver.weld must be left out: the driver cannot undo a weld"])
            .Concat(Driver.Problems("driver"))
            .Concat(Cutter.Problems());
}

/// <summary>The cutter's two modes.</summary>
public sealed record CutterTunables
{
    public required JointSeconds Precision { get; init; }

    public required JointSeconds Lance { get; init; }

    /// <summary>The slag one lance cut leaves, in kg, split evenly between the two parts the joint held.</summary>
    public required double LanceSlag { get; init; }

    internal IEnumerable<string> Problems() =>
        Precision.Problems("cutter.precision")
            .Concat(Precision.Weld is null ? ["cutter.precision.weld is missing"] : [])
            .Concat(Lance.Problems("cutter.lance"))
            .Concat(Lance.Weld is null ? ["cutter.lance.weld is missing"] : [])
            .Concat(TuningChecks.Positive("cutter.lance_slag", LanceSlag));
}
