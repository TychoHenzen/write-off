using System.Numerics;
using WriteOff.Core.Ring;

namespace WriteOff.Core.Story;

/// <summary>What the ring map shows: the station, the wrecks adrift and every place a fragment has named.</summary>
public static class RingMap
{
    /// <summary>
    /// The station, then each wreck of the ring file and each scattered wreck of the story, then each place the
    /// player was told of. An anchor wreck that no fragment has named shows nothing, so the map gives away no place.
    /// </summary>
    public static IReadOnlyList<MapMark> Of(RingLayout layout, StoryWorld world, StoryLog log) =>
    [
        new(MapMarkKind.Station, "Station", Across(-layout.Origin)),
        .. layout.Wrecks.Select(Wreck),
        .. world.Hosts.Where(host => host.Anchor is null).Select(host => Wreck(host.Spot)),
        .. log.Places.Select(place => new MapMark(MapMarkKind.Place, place.Name, Across(place.Spot.Position))),
    ];

    private static MapMark Wreck(WreckSpot spot) => new(MapMarkKind.Wreck, "Wreck", Across(spot.Position));

    private static Vector2 Across(Vector3 position) => new(position.X, position.Z);
}
