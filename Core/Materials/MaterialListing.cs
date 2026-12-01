namespace WriteOff.Core.Materials;

/// <summary>
/// A material stream as <c>Data/sorting.json</c> lists it: its id, and the colour the scanner's material overlay
/// paints it.
/// </summary>
public sealed record MaterialListing
{
    /// <summary>The stream's id, such as <c>ferrous</c>.</summary>
    public required string Id { get; init; }

    /// <summary>The overlay colour, written <c>#rrggbb</c>.</summary>
    public required string Colour { get; init; }

    /// <summary>A problem when <see cref="Colour"/> is not a <c>#rrggbb</c> colour.</summary>
    public IEnumerable<string> Problems() =>
        Rgb.Parse(Colour) is null ? [$"materials.{Id}.colour must be #rrggbb, was \"{Colour}\""] : [];
}
