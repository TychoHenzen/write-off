namespace WriteOff.Core.Sorting;

/// <summary>The lot the shredder sent to the bin of one material stream.</summary>
/// <param name="MaterialId">The id of the stream the bin takes, such as <c>ferrous</c>.</param>
/// <param name="Lot">What the shredder left in the bin.</param>
public readonly record struct ShreddedBin(string MaterialId, ShreddedLot Lot);
