using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Drops of melted insulation that set hanging under a melted cable: each one a narrow neck that swells into a bead
/// and ends in a point, straight down from the sheath's underside, scattered along the cable.
/// </summary>
internal static class CableDrips
{
    private const int Sides = 8;
    private const float PerMetre = 2.2f;
    private const int Salt = 7;

    // A drip's top sits this share of the radius inside the sheath, so it grows out of it. It is as wide as this share
    // of the radius, and as long as the shortest share plus up to the spread.
    private const float Embed = 0.3f;
    private const float Width = 0.55f;
    private const float ShortestLength = 2f;
    private const float LengthSpread = 2.4f;

    // The drip's outline from top to tip: how far down, as a share of its length, and how wide, as one of its width.
    private static readonly float[] Down = [0, 0.3f, 0.55f, 0.75f, 0.88f, 0.96f, 1];
    private static readonly float[] Wide = [1, 0.65f, 0.5f, 0.7f, 0.65f, 0.4f, 0];

    /// <summary>The rings of each drip, top to tip, in the sheath's colour with an alpha of 1: all melt.</summary>
    public static IEnumerable<IReadOnlyList<TubeRing>> Of(MeltedSheath sheath, Color colour)
    {
        var line = sheath.Line;
        var count = Math.Max(1, (int)MathF.Round(line.Length * PerMetre));
        return Enumerable.Range(0, count)
            .Select(index => new Drip(index, line.Length * (index + line.Scatter.Share(index, Salt)) / count))
            .Where(drip => !sheath.IsBare(drip.At))
            .Select(drip => Rings(sheath, drip, new Color(colour, 1)));
    }

    private static List<TubeRing> Rings(MeltedSheath sheath, Drip drip, Color colour)
    {
        var line = sheath.Line;
        var top = sheath.Underside(drip.At) + (Vector3.Up * (line.Radius * Embed));
        var length = line.Radius * (ShortestLength + (LengthSpread * line.Scatter.Share(drip.Index, Salt + 1)));
        var width = line.Radius * Width;
        return Down.Zip(Wide)
            .Select(step => Ring(top + (Vector3.Down * (length * step.First)), width * step.Second))
            .Select(points => new TubeRing(points, colour))
            .ToList();
    }

    // Seen from below, which is the end a drip runs toward, its points run counter-clockwise.
    private static List<Vector3> Ring(Vector3 centre, float radius) => Enumerable.Range(0, Sides)
        .Select(side => Mathf.Tau * side / Sides)
        .Select(angle => centre + (new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle)) * radius))
        .ToList();

    private readonly record struct Drip(int Index, float At);
}
