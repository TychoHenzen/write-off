using System.Numerics;
using WriteOff.Core.Shuttle;

namespace WriteOff.Core.Scanning;

/// <summary>Picks the wreck the shuttle's scanner reads: the one it points at.</summary>
public sealed class ScanTarget
{
    private readonly LongRangeTunables _scanner;

    public ScanTarget(LongRangeTunables scanner) => _scanner = scanner;

    /// <summary>
    /// The wreck a scan reads from <paramref name="sight"/>: of the wrecks within reach and inside the cone, the one
    /// nearest the line of sight. The scanner works only out in the ring.
    /// </summary>
    /// <param name="state">Where the shuttle is.</param>
    /// <param name="sight">Where the scanner looks from and the way it faces.</param>
    /// <param name="wrecks">The middle of each wreck, in the frame of <paramref name="sight"/>.</param>
    public ScanAim Aim(ShuttleState state, Sight sight, IReadOnlyList<Vector3> wrecks)
    {
        if (state != ShuttleState.Flying)
        {
            return new ScanAim(null, "Launch the shuttle into the ring to scan wrecks");
        }

        var seen = Enumerable.Range(0, wrecks.Count)
            .Where(number => InSight(sight, wrecks[number]))
            .OrderBy(number => AngleOff(sight, wrecks[number]))
            .Select(number => (int?)number)
            .FirstOrDefault();
        return new ScanAim(seen, seen is null ? "No wreck in the scanner's sight. Turn toward one" : "");
    }

    private bool InSight(Sight sight, Vector3 wreck) =>
        AngleOff(sight, wreck) <= _scanner.Cone && Vector3.Distance(sight.From, wreck) <= _scanner.Reach;

    private static float AngleOff(Sight sight, Vector3 wreck)
    {
        var toward = wreck - sight.From;
        var length = toward.Length();
        return length > 0 ? MathF.Acos(Math.Clamp(Vector3.Dot(toward / length, sight.Forward), -1, 1)) : 0;
    }
}
