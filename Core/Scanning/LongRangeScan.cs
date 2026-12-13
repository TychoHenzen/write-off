namespace WriteOff.Core.Scanning;

/// <summary>
/// What a long-range scan reads off a wreck: its mass, its silhouette's length and width, its rough age and its power
/// signature, each as an estimate whose range holds the true value.
/// </summary>
public sealed record LongRangeScan(Estimate Mass, Estimate Length, Estimate Width, Estimate Age, Estimate Power)
{
    private const double KilogramsPerTonne = 1000;

    /// <summary>The scan of <paramref name="wreck"/>.</summary>
    public static LongRangeScan Of(Wreck wreck, ScanTunables scanner)
    {
        var reads = scanner.LongRange;
        Estimate Read(ReadingTunables reading, double truth, int number) =>
            reading.Of(truth, scanner.Offset(wreck.Seed, number));
        return new LongRangeScan(
            Read(reads.Mass, wreck.Mass, 0),
            Read(reads.Length, wreck.Length, 1),
            Read(reads.Width, wreck.Width, 2),
            Read(reads.Age, wreck.Age, 3),
            Read(reads.Power, wreck.Power, 4));
    }

    /// <summary>The readings in words, one to a line, such as "mass 1,400 t, give or take 200 t".</summary>
    public IReadOnlyList<string> Lines =>
    [
        new ScanLine("mass", " t", KilogramsPerTonne).Of(Mass),
        new ScanLine("silhouette length", " m").Of(Length),
        new ScanLine("silhouette width", " m").Of(Width),
        new ScanLine("rough age", " years").Of(Age),
        new ScanLine("power signature", " kW").Of(Power),
    ];
}
