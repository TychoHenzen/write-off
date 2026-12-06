using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The doorway in every wall between two rooms. Its sill is the deck.</summary>
public sealed record DoorTunables
{
    /// <summary>In metres, centred on the ship's middle line.</summary>
    public required float Width { get; init; }

    /// <summary>In metres above the deck.</summary>
    public required float Height { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("door.width", Width).Concat(TuningChecks.Positive("door.height", Height));
}
