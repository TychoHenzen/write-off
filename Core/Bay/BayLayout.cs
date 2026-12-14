using System.Globalization;
using System.Numerics;
using System.Text.Json.Serialization;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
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

    /// <summary>The height of the bay's floor, in metres from its center.</summary>
    [JsonIgnore]
    public float Floor => -InteriorSize.Y / 2;

    /// <summary>Where the capture zone is centered, in metres from the bay's center.</summary>
    // ASSUMPTION: no owner number places or sizes the capture zone, so it is a 120 by 50 by 120 m space right over the
    // bay's mouth, its floor just above the asteroid's top, with room for a Class 2 wreck to sit in it.
    public required Vector3 CaptureZoneCenter { get; init; }

    /// <summary>The capture zone's full size along each axis, in metres.</summary>
    public required Vector3 CaptureZoneSize { get; init; }

    /// <summary>The capture zone in front of the bay: a wreck released inside it is taken by the jaws.</summary>
    [JsonIgnore]
    public Box CaptureZone => new(CaptureZoneCenter, CaptureZoneSize);

    /// <summary>The guide lights that lead a pilot to the capture zone.</summary>
    // ASSUMPTION: no owner number sets the corridor, so its rails are as far apart as the zone is wide, they run out
    // toward the ring, and the lights are spaced so a pilot sees them all from the zone.
    public required ApproachCorridor Approach { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("interior_size", InteriorSize)
            .Concat(TuningChecks.Positive("wall_thickness", WallThickness))
            .Concat(TuningChecks.Positive("capture_zone_size", CaptureZoneSize))
            .Concat(Approach.Problems("approach"))
            .Concat(SpawnProblems());

    /// <summary>
    /// The six slabs of the invisible fence that keeps loose pieces in the bay. Each spans the full outer size across
    /// its face, so corners have no gaps.
    /// </summary>
    public IReadOnlyList<Box> Walls() => WallNormals.Select(Wall).ToList();

    /// <summary>
    /// Where the tractor beams work on <paramref name="ship"/> docked at the ship origin: they hold its keel.
    /// </summary>
    public BeamSite BeamSiteFor(StructureGraph ship)
    {
        var wreck = Box.Around(ship.Parts.SelectMany(part => part.Shape.Corners()));
        return new BeamSite(InBay(ship.Part(ship.Keel).Shape.Bounds()), InBay(wreck));
    }

    private Box InBay(Box inShip) => new(inShip.Center + ShipOrigin, inShip.Size);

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
