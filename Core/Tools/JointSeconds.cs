using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Tools;

/// <summary>How many seconds a tool takes on each kind of joint. A missing kind is one the tool cannot undo.</summary>
public sealed record JointSeconds
{
    public float? Weld { get; init; }

    public required float Bolt { get; init; }

    public required float Clip { get; init; }

    /// <summary>The seconds for <paramref name="kind"/>, or null when the tool cannot undo it.</summary>
    public float? For(JointKind kind) => kind switch
    {
        JointKind.Weld => Weld,
        JointKind.Bolt => Bolt,
        JointKind.Clip => Clip,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown joint kind."),
    };

    internal IEnumerable<string> Problems(string name) =>
        (Weld is { } weld ? TuningChecks.Positive($"{name}.weld", weld) : [])
            .Concat(TuningChecks.Positive($"{name}.bolt", Bolt))
            .Concat(TuningChecks.Positive($"{name}.clip", Clip));
}
