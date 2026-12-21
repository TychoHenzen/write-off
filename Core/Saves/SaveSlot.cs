using WriteOff.Core.Readouts;

namespace WriteOff.Core.Saves;

/// <summary>One save on the list the player picks from.</summary>
public sealed record SaveSlot
{
    public required string Path { get; init; }

    public required int Day { get; init; }

    public required DateTime SavedAt { get; init; }

    public string Label => Wording.Invariant($"Day {Day}, saved {SavedAt:yyyy-MM-dd HH:mm:ss}");
}
