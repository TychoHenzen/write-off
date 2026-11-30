namespace WriteOff.Core.Sorting;

/// <summary>What one drop point holds, and the text of its readout.</summary>
public abstract record DropReport
{
    public required DropPoint Point { get; init; }

    /// <summary>The readout: the drop point's title, then a line or more on what it holds.</summary>
    public abstract string Text { get; }
}
