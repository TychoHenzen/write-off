using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Meridian's hull: a round tube section. Its outline is a polygon of fixed edge directions drawn tight round a squared
/// ellipse, with a corner at its very top, so a tube of any size lofts into another of any size in flat slabs.
/// </summary>
internal sealed class TubeProfile(SkinTunables skin) : SkinProfile(skin)
{
    protected override IReadOnlyList<Vector2> Outline(Cross face)
    {
        var sides = Skin.Sides ?? 0;
        var wide = face.Half + Skin.SideReach;
        var high = ((face.Top - face.Bottom) / 2) + Skin.Crown;
        var lines = Enumerable.Range(0, sides).Select(at => Tangent(MathF.Tau * at / sides, wide, high)).ToList();
        return [.. lines.Select((line, at) => face.Centre + Meeting(line, lines[(at + 1) % sides]))];
    }

    // The tangent line of the squared ellipse whose outward normal points along this angle: the points where the
    // normal's dot product is the ellipse's support distance in that direction.
    private Line Tangent(float angle, float wide, float high)
    {
        var dual = (Skin.Roundness ?? 2) / ((Skin.Roundness ?? 2) - 1);
        var reach = MathF.Pow(
            MathF.Pow(wide * MathF.Abs(MathF.Cos(angle)), dual) + MathF.Pow(high * MathF.Abs(MathF.Sin(angle)), dual),
            1 / dual);
        return new Line(angle, reach);
    }

    // Where two neighbouring lines cross, counted from the ellipse's centre.
    private static Vector2 Meeting(Line first, Line second)
    {
        var across = MathF.Sin(second.Angle - first.Angle);
        return new Vector2(
            ((first.Reach * MathF.Sin(second.Angle)) - (second.Reach * MathF.Sin(first.Angle))) / across,
            ((second.Reach * MathF.Cos(first.Angle)) - (first.Reach * MathF.Cos(second.Angle))) / across);
    }

    private readonly record struct Line(float Angle, float Reach);
}
