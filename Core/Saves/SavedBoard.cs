using WriteOff.Core.Story;

namespace WriteOff.Core.Saves;

/// <summary>The evidence board: every pin found, and every string drawn between two of them.</summary>
public sealed record SavedBoard
{
    public IReadOnlyList<Pin> Pins { get; init; } = [];

    public IReadOnlyList<PinString> Strings { get; init; } = [];

    /// <summary>What is wrong with the board: a pin out of order, or a string that ends on no pin.</summary>
    public IEnumerable<string> Problems()
    {
        var misplaced = Pins.Where((pin, at) => pin.Id.Value != at).Select(pin => $"pin {pin.Id.Value}");
        var loose = Strings.SelectMany(drawn => new[] { drawn.From, drawn.To })
            .Where(end => end.Value < 0 || end.Value >= Pins.Count).Select(end => $"string end {end.Value}");
        return misplaced.Concat(loose);
    }
}
