using System.Globalization;
using System.Numerics;
using System.Text.Json.Serialization;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>The breaking bay's shell and where the player starts, read from <c>Data/bay.json</c>.</summary>
public sealed record BayLayout : ITunables
{
    private static readonly Vector3[] WallNormals =
        [Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ];

    /// <summary>The open space inside the walls, centered on the origin, in metres.</summary>
    public required Vector3 InteriorSize { get; init; }

    /// <summary>The thickness of each wall, in metres.</summary>
    public required float WallThickness { get; init; }

    /// <summary>Where the player starts, in metres from the bay's center. Must be inside the interior.</summary>
    public required Vector3 PlayerSpawn { get; init; }

    /// <summary>Where the ship's frame sits, in metres from the bay's center.</summary>
    public required Vector3 ShipOrigin { get; init; }

    public required JawsLayout Jaws { get; init; }

    /// <summary>The height of the bay's floor, in metres from its center.</summary>
    [JsonIgnore]
    public float Floor => -InteriorSize.Y / 2;

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("interior_size", InteriorSize)
            .Concat(TuningChecks.Positive("wall_thickness", WallThickness))
            .Concat(SpawnProblems())
            .Concat(Jaws.Problems());

    /// <summary>
    /// The six slabs of the invisible fence that keeps loose pieces in the bay. Each spans the full outer size across
    /// its face, so corners have no gaps.
    /// </summary>
    public IReadOnlyList<Box> Walls() => WallNormals.Select(Wall).ToList();

    /// <summary>The jaws around the keel, in the bay's frame.</summary>
    /// <param name="keel">The keel's bounds, in metres in the ship's frame.</param>
    public IReadOnlyList<Box> JawsAround(Box keel) =>
        Jaws.Clamp(keel with { Center = keel.Center + ShipOrigin }, Floor);

    private Box Wall(Vector3 normal)
    {
        var across = Vector3.One - Vector3.Abs(normal);
        var outerSize = InteriorSize + new Vector3(2 * WallThickness);
        var center = normal * (InteriorSize + new Vector3(WallThickness)) / 2;
        return new Box(center, (Vector3.Abs(normal) * WallThickness) + (across * outerSize));
    }

    private IEnumerable<string> SpawnProblems()
    {
        var reach = Vector3.Abs(PlayerSpawn) - (InteriorSize / 2);
        if (MathF.Max(reach.X, MathF.Max(reach.Y, reach.Z)) >= 0)
        {
            yield return string.Create(
                CultureInfo.InvariantCulture,
                $"player_spawn [{PlayerSpawn.X}, {PlayerSpawn.Y}, {PlayerSpawn.Z}] is not inside the interior");
        }
    }
}
