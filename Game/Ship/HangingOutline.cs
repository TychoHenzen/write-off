using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// The outline of something that hangs straight down from where it set, such as a drip of melt or an icicle: for each
/// ring from top to tip, how far down it lies as a share of the length, and how wide it is as a share of the width.
/// </summary>
internal sealed record HangingOutline(float[] Down, float[] Wide, int Sides)
{
    /// <summary>The rings from <paramref name="top"/> down to the tip, each in <paramref name="colour"/>.</summary>
    public List<TubeRing> Rings(Vector3 top, HangingSize size, Color colour) =>
        this.Down.Zip(this.Wide)
            .Select(step => Ring(top + (Vector3.Down * (size.Length * step.First)), size.Width * step.Second))
            .Select(points => new TubeRing(points, colour))
            .ToList();

    // Seen from below, which is the end a hanging thing runs toward, its points run counter-clockwise.
    private List<Vector3> Ring(Vector3 centre, float radius) => Enumerable.Range(0, this.Sides)
        .Select(side => Mathf.Tau * side / this.Sides)
        .Select(angle => centre + (new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle)) * radius))
        .ToList();
}
