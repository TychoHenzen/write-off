using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>The flat roof of a run's skin: how high it stands along the ship, and where its slabs are.</summary>
internal sealed class SkinRoof(IReadOnlyList<Band> bands)
{
    /// <summary>How high the roof stands at <paramref name="z"/>, in metres.</summary>
    public float At(float z) => Ring(z).Apex;

    /// <summary>The ring of the skin at <paramref name="z"/>, between the two rings it lies between.</summary>
    public Station Ring(float z)
    {
        var band = Of(z);
        return band.From.Between(band.To, (z - band.From.Z) / (band.To.Z - band.From.Z));
    }

    /// <summary>The roof slabs under a line from <paramref name="from"/> to <paramref name="to"/>.</summary>
    public IEnumerable<RoofPiece> Under(Vector3 from, Vector3 to)
    {
        if (Math.Abs(to.Z - from.Z) < 1e-4f)
        {
            return [new RoofPiece(Slab(Of(from.Z)), Raised(from), Raised(to))];
        }

        var (low, high) = (Math.Min(from.Z, to.Z), Math.Max(from.Z, to.Z));
        return bands.Where(each => each.From.Z < high && each.To.Z > low).Select(band => new RoofPiece(
            Slab(band),
            On(from, to, Math.Max(low, band.From.Z)),
            On(from, to, Math.Min(high, band.To.Z))));
    }

    private Band Of(float z) => bands.First(each => each.From.Z <= z && z <= each.To.Z);

    private Vector3 Raised(Vector3 place) => place with { Y = At(place.Z) };

    // The place on the line, which runs along the roof, that lies at this z, set at the roof's height there.
    private Vector3 On(Vector3 from, Vector3 to, float z) =>
        Raised(Vector3.Lerp(from, to, (z - from.Z) / (to.Z - from.Z)));

    // The slab along the flat top of the band, whose two corners both stand at the band's apex.
    private static string Slab(Band band)
    {
        var (ring, top) = (band.From, band.From.Apex - 1e-4f);
        return band.Slabs[Enumerable.Range(0, ring.Count)
            .First(at => ring.Ring[at].Y >= top && ring.Ring[(at + 1) % ring.Count].Y >= top)];
    }

    /// <summary>One roof slab and the stretch of a line that lies on it.</summary>
    public readonly record struct RoofPiece(string Slab, Vector3 From, Vector3 To);
}
