using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Scanning;

/// <summary>The shuttle's scanner: how far and how closely each scan reads, from <c>Data/scanning.json</c>.</summary>
public sealed record ScanTunables : ITunables
{
    // The offsets of one wreck lie in a row of their own, clear of the rows the generator rolls a ship's past in.
    private const int Row = 5;

    /// <summary>
    /// How far a reading may sit off the truth, as a share of its give or take, from 0 up to but not including 1, so
    /// the truth always stays inside the range.
    /// </summary>
    public required double Drift { get; init; }

    public required LongRangeTunables LongRange { get; init; }

    public required ClosePassTunables ClosePass { get; init; }

    /// <summary>The kinds of part the close pass counts as hazards, in the order it names them.</summary>
    public required IReadOnlyList<HazardTunables> Hazards { get; init; }

    public IEnumerable<string> Problems() =>
        (Drift is >= 0 and < 1 ? Array.Empty<string>() : ["drift must be from 0 up to but not including 1"])
            .Concat(LongRange.Problems())
            .Concat(ClosePass.Problems())
            .Concat(Hazards.SelectMany((hazard, number) => hazard.Problems(number)));

    /// <summary>
    /// How far reading <paramref name="number"/> of the wreck of <paramref name="seed"/> sits off the truth, as a share
    /// of its give or take. The seed alone decides it, so a second scan of a wreck reads the same as the first.
    /// </summary>
    internal double Offset(int seed, int number) => Drift * ValueNoise.At(new Vector3(number, Row, 0), seed);
}
