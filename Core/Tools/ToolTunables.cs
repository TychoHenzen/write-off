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

    /// <summary>
    /// The condition a powered part that holds electronics loses when a tool frees it, as a share of full condition:
    /// 0.4 is 40 points.
    /// </summary>
    public required double Surge { get; init; }

    public required CutterTunables Cutter { get; init; }

    public required DrainTunables DrainKit { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("reach", Reach)
            .Concat(TuningChecks.Positive("pick_radius", PickRadius))
            .Concat(TuningChecks.Positive("surge", Surge))
            .Concat(Surge <= 1 ? [] : ["surge must be at most 1"])
            .Concat(Driver.Weld is null ? [] : ["driver.weld must be left out: the driver cannot undo a weld"])
            .Concat(Driver.Problems("driver"))
            .Concat(Cutter.Problems())
            .Concat(DrainKit.Problems("drain_kit"));
}
