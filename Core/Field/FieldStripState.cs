namespace WriteOff.Core.Field;

/// <summary>The valuable parts still on a wreck in the field, and the seconds the cutter has on the next one.</summary>
public sealed record FieldStripState
{
    public required IReadOnlyList<string> Left { get; init; }

    public required double Progress { get; init; }
}
