using System.Numerics;
using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>What the ring map shows: the station, the wrecks adrift and every place a fragment has named.</summary>
public static class RingMap
{
    public sealed record Snapshot(
        RingLayout Layout,
        IReadOnlyList<AdriftWreck> Adrift,
        StoryLog Log,
        IReadOnlyList<AdriftWreck> AnchorWrecks);

    /// <summary>
    /// The station, then each adrift wreck, then each place the player was told of. A wreck the jaws
    /// took home is no longer adrift, so the caller leaves it out and the map no longer marks it.
    /// </summary>
    public static IReadOnlyList<MapMark> Of(Snapshot snapshot)
    {
        var live = snapshot.Adrift;
        var physical = live.Concat(snapshot.AnchorWrecks).ToList();
        return
        [
            new(MapMarkKind.Station, "Station", "station", Across(-snapshot.Layout.Origin)),
            .. live.Select(wreck => new MapMark(MapMarkKind.Wreck, "Wreck", $"wreck:{wreck.Seed}", Across(wreck.At))),
            .. snapshot.Log.Places.Select(place => new MapMark(
                MapMarkKind.Place,
                place.Name,
                $"place:{place.Id}",
                Across(physical.FirstOrDefault(wreck => wreck.Seed == place.Spot.Seed)?.At
                    ?? snapshot.Layout.Debris.OnBand(place.Spot).Position))),
        ];
    }

    /// <summary>
    /// Every wreck the data files set in the ring, where it starts: the ring file's wrecks and those of the story. It
    /// is the ring before any wreck has left it.
    /// </summary>
    public static IReadOnlyList<AdriftWreck> InFiles(RingLayout layout, StoryWorld world) =>
        [.. layout.Wrecks.Concat(world.Spots).Select(layout.Debris.OnBand)
            .Select(spot => new AdriftWreck(spot.Seed, spot.Position))];

    /// <summary>
    /// The wrecks of <paramref name="adrift"/> the map may mark. An anchor wreck that no fragment has named shows
    /// nothing, so the map gives away no place.
    /// </summary>
    public static IReadOnlyList<AdriftWreck> Scattered(StoryWorld world, IEnumerable<AdriftWreck> adrift) =>
        [.. adrift.Where(wreck => !world.IsAnchor(wreck.Seed))];

    /// <summary>The mark of a shuttle that flies <paramref name="inRing"/>, in metres from the ring's origin.</summary>
    public static MapMark ShuttleAt(Vector3 inRing, float headingRadians = 0) =>
        new(MapMarkKind.Shuttle, "Shuttle", "shuttle", Across(inRing), headingRadians);

    /// <summary>The stretch of the middle band the ring file fills with grains, drawn as the ring.</summary>
    public static MapRegion Band(RingLayout layout)
    {
        var half = new Vector2(layout.Debris.Band.X, layout.Debris.Band.Z) / 2;
        var steps = 32;
        var outer = Enumerable.Range(0, steps + 1)
            .Select(step => new Vector2(half.X, -half.Y + (half.Y * 2 * step / steps)))
            .Select(point => layout.Debris.OnBand(new Vector3(point.X, 0, point.Y)))
            .Select(point => new Vector2(point.X, point.Z));
        var inner = Enumerable.Range(0, steps + 1)
            .Select(step => new Vector2(-half.X, half.Y - (half.Y * 2 * step / steps)))
            .Select(point => layout.Debris.OnBand(new Vector3(point.X, 0, point.Y)))
            .Select(point => new Vector2(point.X, point.Z));
        return MapRegion.Polygon([.. outer, .. inner]);
    }

    private static Vector2 Across(Vector3 position) => new(position.X, position.Z);
}
