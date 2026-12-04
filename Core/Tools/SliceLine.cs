using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>Where a slice will run across a plate's face, from edge to edge, in metres in the ship's frame.</summary>
public sealed record SliceLine(Vector3 From, Vector3 To)
{
    /// <summary>The line of <paramref name="cut"/> on the face of the plate toward <paramref name="aimed"/>.</summary>
    internal static SliceLine On(PlateCut cut, Vector3 aimed)
    {
        var half = cut.Halves.Front;
        // ASSUMPTION: a crosshair on the plate's rim, which is on neither face, marks the face it lands nearer to.
        var depth = MathF.CopySign(half.Thickness / 2, Vector3.Dot(aimed - half.Origin, half.Normal));
        // The half's two corners nearest the cut's line are the ones on it.
        var ends = half.Outline.Corners
            .OrderBy(corner => MathF.Abs(cut.Halves.Line.Depth(corner)))
            .Take(2)
            .Select(corner => half.At(corner, depth))
            .ToList();
        return new SliceLine(ends[0], ends[1]);
    }
}
