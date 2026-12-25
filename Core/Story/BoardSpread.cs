using System.Numerics;

namespace WriteOff.Core.Story;

/// <summary>
/// The cork laid out: its size in metres, each ship's name over its column, and where each pin's card hangs.
/// </summary>
public sealed record BoardSpread(
    Vector2 Size, IReadOnlyList<PlacedHeading> Headings, IReadOnlyList<PlacedPin> Pins)
{
    /// <summary>Where the card of pin <paramref name="id"/> hangs.</summary>
    /// <exception cref="InvalidOperationException">The board has no such pin.</exception>
    public Vector2 CardOf(PinId id) => Pins.Single(placed => placed.Pin.Id == id).At;
}
