using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ring;

/// <summary>The ring's grains of rock and ice around the wrecks, read from <c>Data/ring.json</c>.</summary>
public sealed record DebrisTunables
{
    // The power a draw is raised to for a grain's size, so most grains are small and a few are large.
    private const float Skew = 3;

    /// <summary>The seed the grains are scattered from.</summary>
    public required int Seed { get; init; }

    /// <summary>How many grains are scattered, before those in a clear space are left out.</summary>
    public required int Count { get; init; }

    /// <summary>The full size of the band the grains lie in, in metres, centred on the ring's origin.</summary>
    public required Vector3 Band { get; init; }

    /// <summary>The radius of the middle of the annular band, in metres.</summary>
    public required float Radius { get; init; }

    /// <summary>The size of the smallest grain, in metres.</summary>
    public required float Smallest { get; init; }

    /// <summary>The size of the largest grain, in metres. Most grains are near the smallest.</summary>
    public required float Largest { get; init; }

    /// <summary>The share of the grains that are ice, from 0 to 1.</summary>
    public required float IceShare { get; init; }

    /// <summary>How far from each clear spot no grain lies, in metres.</summary>
    public required float Clearance { get; init; }

    /// <summary>Maps a radial and along-band position onto the planet-centred annular sector.</summary>
    public Vector3 OnBand(Vector3 flat) => OnBand(flat, Radius);

    /// <summary>The wreck spot in the same curved coordinate frame as the physical ring.</summary>
    public WreckSpot OnBand(WreckSpot spot) => spot with { Position = OnBand(spot.Position, Radius) };

    private static Vector3 OnBand(Vector3 flat, float radius)
    {
        var angle = flat.Z / radius;
        var radial = radius + flat.X;
        return new Vector3(radial * MathF.Sin(angle), flat.Y, radial * MathF.Cos(angle) - radius);
    }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("debris.count", Count)
            .Concat(TuningChecks.Positive("debris.band", Band))
            .Concat(TuningChecks.Positive("debris.radius", Radius))
            .Concat(TuningChecks.Positive("debris.smallest", Smallest))
            .Concat(Largest >= Smallest ? [] : ["debris.largest must not be below debris.smallest"])
            .Concat(IceShare is >= 0 and <= 1 ? [] : ["debris.ice_share must be from 0 to 1"])
            .Concat(TuningChecks.Positive("debris.clearance", Clearance));

    /// <summary>The grains, none within the clearance of a spot in <paramref name="clear"/>.</summary>
    public IReadOnlyList<Grain> Scatter(IReadOnlyList<Vector3> clear) =>
    [
        .. Enumerable.Range(0, Count).Select(GrainAt)
            .Where(grain => clear.All(spot => Vector3.Distance(spot, grain.Position) > Clearance)),
    ];

    // Each draw of a grain is the noise at its own lattice point, so each grain's draws follow from the seed alone.
    private Grain GrainAt(int number)
    {
        var draw = 0;
        float Next() => ValueNoise.At(new Vector3(number, draw++, 0), Seed);
        float Share() => (Next() + 1) / 2;
        var flat = new Vector3(Next(), Next(), Next()) * (Band / 2);
        var position = OnBand(flat);
        var shape = new Vector3(Share(), Share(), Share()) + Vector3.One;
        var axis = Vector3.Normalize(new Vector3(Next(), Next(), 1));
        var angle = Share() * MathF.Tau;
        var size = Smallest + ((Largest - Smallest) * MathF.Pow(Share(), Skew));
        var kind = Share() < IceShare ? GrainKind.Ice : GrainKind.Rock;
        return new Grain(position, shape * (size / 2), Quaternion.CreateFromAxisAngle(axis, angle), kind);
    }
}
