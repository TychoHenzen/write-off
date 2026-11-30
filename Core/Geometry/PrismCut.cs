using System.Numerics;

namespace WriteOff.Core.Geometry;

/// <summary>
/// A prism cut in two by a plane. The cut runs straight through the thickness, along the line where the plane meets
/// the outline's own plane, so each half is a prism with the same thickness and a convex outline.
/// </summary>
public sealed record PrismCut
{
    // A plane this close to parallel with the outline, as the sine of the angle between them, never crosses it cleanly.
    private const float Parallel = 1e-4f;

    /// <summary>The half on the side the plane's normal points to.</summary>
    public required Prism Front { get; init; }

    public required Prism Back { get; init; }

    /// <summary>The line the cut runs along, in the outline's plane, with <see cref="Front"/> inside.</summary>
    public required HalfPlane Line { get; init; }

    /// <summary>The length of the cut across the outline, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>
    /// Cuts <paramref name="prism"/> where <paramref name="plane"/> crosses it, or null when the plane runs along the
    /// outline or does not leave some of it on each side.
    /// </summary>
    public static PrismCut? Of(Prism prism, Plane plane)
    {
        var across = new Vector2(Vector3.Dot(plane.Normal, prism.U), Vector3.Dot(plane.Normal, prism.V));
        var scale = across.Length();
        if (scale < Parallel * plane.Normal.Length())
        {
            return null;
        }

        var line = new HalfPlane(across / scale, Plane.DotCoordinate(plane, prism.Origin) / scale);
        var front = OutlineClipping.Keep(prism.Outline, line);
        var back = OutlineClipping.Keep(prism.Outline, line.Opposite);
        return front is null || back is null
            ? null
            : new PrismCut
            {
                Front = prism with { Outline = front },
                Back = prism with { Outline = back },
                Line = line,
                Length = (front.Perimeter + back.Perimeter - prism.Outline.Perimeter) / 2,
            };
    }

    /// <summary>Whether <paramref name="point"/>, in the ship's frame, lies on the front half's side.</summary>
    public bool InFront(Vector3 point)
    {
        var offset = point - Front.Origin;
        return Line.Depth(new Vector2(Vector3.Dot(offset, Front.U), Vector3.Dot(offset, Front.V))) >= 0;
    }
}
