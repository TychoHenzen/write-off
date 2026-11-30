using WriteOff.Core.Geometry;

namespace WriteOff.Core.Ships;

/// <summary>A slice that a plate allows, and the two halves it would leave.</summary>
public sealed record PlateCut(PartSlice Slice, PrismCut Halves)
{
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    /// <summary>The smaller half's area, in square metres.</summary>
    public double SmallerArea => Math.Min(this.Halves.Front.Outline.Area, this.Halves.Back.Outline.Area);
}
