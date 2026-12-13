namespace WriteOff.Core.Scanning;

/// <summary>
/// A scan reading: the value the scanner reads, give or take an error wide enough to hold the true value, both in the
/// unit of the value read.
/// </summary>
public readonly record struct Estimate(double Reading, double GiveOrTake)
{
    /// <summary>The least the true value can be.</summary>
    public double Low => Reading - GiveOrTake;

    /// <summary>The most the true value can be.</summary>
    public double High => Reading + GiveOrTake;
}
