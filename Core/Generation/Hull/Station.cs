using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>One ring of the hull: the outline of its section at one place along the ship, in metres.</summary>
/// <param name="Z">Where along the ship the ring lies.</param>
/// <param name="Centre">The point the ring grows and shrinks about.</param>
/// <param name="Ring">The outline's corners, counter-clockwise seen from the bow.</param>
internal sealed record Station(float Z, Vector2 Centre, IReadOnlyList<Vector2> Ring)
{
    public int Count => Ring.Count;

    /// <summary>How high the ring's top stands.</summary>
    public float Apex => Ring.Max(corner => corner.Y);

    /// <summary>How wide the ring is, side to side.</summary>
    public float Width => Ring.Max(corner => corner.X) - Ring.Min(corner => corner.X);

    /// <summary>How tall the ring is, floor to top.</summary>
    public float Height => Apex - Ring.Min(corner => corner.Y);

    /// <summary>How far the ring's farthest side stands from its centre.</summary>
    public float Reach => new[]
    {
        Ring.Max(corner => corner.X) - Centre.X,
        Centre.X - Ring.Min(corner => corner.X),
        Ring.Max(corner => corner.Y) - Centre.Y,
        Centre.Y - Ring.Min(corner => corner.Y),
    }.Max();

    public Vector3 Corner(int at) => new(Ring[at % Count].X, Ring[at % Count].Y, Z);

    public Station At(float z) => this with { Z = z };

    /// <summary>The ring part of the way to <paramref name="other"/>, which has as many corners.</summary>
    public Station Between(Station other, float share) => new(
        Z + ((other.Z - Z) * share),
        Vector2.Lerp(Centre, other.Centre, share),
        [.. Ring.Select((corner, at) => Vector2.Lerp(corner, other.Ring[at], share))]);

    public Station Scaled(float factor) =>
        this with { Ring = [.. Ring.Select(corner => Centre + ((corner - Centre) * factor))] };

    /// <summary>The number of the edge that the ring's bottom lies on at <paramref name="across"/>.</summary>
    public int FloorEdge(float across) => Crossing(across).MinBy(at => HeightOn(at, across));

    /// <summary>How high the edge numbered <paramref name="at"/> stands at <paramref name="across"/>.</summary>
    public float HeightOn(int at, float across)
    {
        var (from, to) = (Ring[at], Ring[(at + 1) % Count]);
        var run = to.X - from.X;
        return Math.Abs(run) < 1e-4f ? MathF.Min(from.Y, to.Y) : from.Y + ((to.Y - from.Y) * (across - from.X) / run);
    }

    // The edges that run over the place <paramref name="across"/>.
    private IEnumerable<int> Crossing(float across) => Enumerable.Range(0, Count)
        .Where(at => (Ring[at].X - across) * (Ring[(at + 1) % Count].X - across) <= 0);
}
