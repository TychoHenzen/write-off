using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Story;

internal static class MapPlotSymbols
{
    public const float WreckRadius = 5;
    public const float PlaceRadius = 10;
    private static readonly Color Station = new(0.4f, 0.85f, 1);
    private static readonly Color Wreck = new(0.75f, 0.78f, 0.8f);
    private static readonly Color Place = new(1, 0.65f, 0.2f);
    private static readonly Color Shuttle = new(0.5f, 1, 0.5f);
    public static Color Band => new(0.12f, 0.17f, 0.22f);
    public static Color StationOutline => Station with { A = 0.5f };
    public static Color Selected => Station;

    public static Color ColourOf(MapMarkKind kind) => kind switch
    {
        MapMarkKind.Station => Station,
        MapMarkKind.Shuttle => Shuttle,
        MapMarkKind.Wreck => Wreck,
        _ => Place,
    };

    public static Vector2[] Triangle(Vector2 at, float heading) =>
        [at + new Vector2(0, -PlaceRadius).Rotated(heading),
            at + (Vector2.One * PlaceRadius).Rotated(heading),
            at + new Vector2(-1, 1).Rotated(heading) * PlaceRadius];
}
