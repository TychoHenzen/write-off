using System;
using System.Collections.Generic;
using System.Linq;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Ship;

/// <summary>
/// The middle line of a melted cable, along which lie the stretches where the sheath has melted off the core.
/// </summary>
internal sealed class CableLine : RunLine
{
    // A cable loses its sheath in one stretch per few metres.
    private const float MetresPerBareStretch = 2.5f;
    private const float BareHalf = 0.2f;
    private const float BareHalfShare = 0.1f;
    private const float BareFrom = 0.25f;
    private const float BareSpread = 0.5f;
    private const int BareSalt = 1;

    private readonly List<BareStretch> _bare;

    public CableLine(Box box)
        : base(box)
    {
        _bare = Stretches(Length, Scatter);
    }

    /// <summary>How far <paramref name="at"/> lies from the nearest bare stretch, in metres: below 0 inside.</summary>
    public float BareGap(float at) => _bare.Min(stretch => stretch.Gap(at));

    private static List<BareStretch> Stretches(float length, Scatter scatter)
    {
        var count = Math.Max(1, (int)(length / MetresPerBareStretch));
        var half = MathF.Min(BareHalf, length * BareHalfShare);
        return Enumerable.Range(0, count)
            .Select(index => (index + BareFrom + (BareSpread * scatter.Share(index, BareSalt))) * length / count)
            .Select(middle => new BareStretch(middle, half))
            .ToList();
    }
}
