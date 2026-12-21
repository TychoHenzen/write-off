using WriteOff.Core.Field;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Saves;

/// <summary>A wreck adrift: its seed, and what hits and the field cutter have done to it since.</summary>
public sealed record SavedWreck
{
    public required int Seed { get; init; }

    public required SavedBody Body { get; init; }

    public required IReadOnlyList<PartId> Crushed { get; init; }

    public required IReadOnlyList<SavedFlat> Flattened { get; init; }

    /// <summary>What is left to cut off in the field, or null for a wreck the beam can tow.</summary>
    public FieldStripState? Strip { get; init; }
}
