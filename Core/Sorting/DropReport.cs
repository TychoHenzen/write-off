namespace WriteOff.Core.Sorting;

/// <summary>What one drop point holds, and the text of its readout.</summary>
public abstract record DropReport
{
    /// <summary>What a readout says of a point that holds nothing.</summary>
    protected const string Empty = "Empty";

    public required DropPoint Point { get; init; }

    /// <summary>A line on each piece of crew remains in the point's box, which only the recovery bay takes.</summary>
    public IReadOnlyList<string> Refusals { get; init; } = [];

    /// <summary>The readout: the drop point's title, then a line or more on what it holds.</summary>
    public abstract string Text { get; }

    /// <summary>The line of <see cref="Text"/> that says the point holds nothing, or null when it holds some.</summary>
    public virtual string? Vacant => null;

    /// <summary>
    /// The sign over the drop point: the readout, then a line for the stock <paramref name="stored"/> holds in the
    /// point's channel. A point with stock in store does not say it holds nothing.
    /// </summary>
    public string SignWith(Stockroom stored)
    {
        var held = stored.LinesAt(Point).ToList();
        var lines = Text.Split('\n').Where(line => held.Count == 0 || line != Vacant);
        return string.Join('\n', lines.Concat(held).Concat(Refusals));
    }
}
