using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>Exact positions, UVs and colors, with only the engine's unit-normal encoding tolerance.</summary>
internal sealed record WreckVertex(
    Vector3 Position, Vector3? Normal, Vector4? Tangent, Color? Colour, Vector2? Uv, Vector2? Uv2)
{
    // The engine octahedrally encodes unit normals and tangents again on Commit.
    private const float NormalQuantization = 0.0002f;

    public bool Matches(WreckVertex other) => this.GeometryMatches(other) && this.ShadingMatches(other);

    private bool GeometryMatches(WreckVertex other) =>
        this.Position == other.Position && this.Uv == other.Uv && this.Uv2 == other.Uv2;

    private bool ShadingMatches(WreckVertex other) =>
        Near(this.Normal, other.Normal) && Near(this.Tangent, other.Tangent) && this.Colour == other.Colour;

    private static bool Near(Vector3? a, Vector3? b) => a == b
        || a is { } first && b is { } second && first.DistanceTo(second) < NormalQuantization;

    private static bool Near(Vector4? a, Vector4? b) => a == b
        || a is { } first && b is { } second && first.DistanceTo(second) < NormalQuantization;
}
