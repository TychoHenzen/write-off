using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The middle line of a melted cable: it runs straight down the middle of its box from one end face to the other, so
/// the cable is drawn where it collides, as its box. Along it lie the stretches where the sheath has melted off the
/// core. Distances along it are in metres from its start.
/// </summary>
internal sealed class CableLine
{
    // A cable loses its sheath in one stretch per few metres.
    private const float MetresPerBareStretch = 2.5f;
    private const float BareHalf = 0.2f;
    private const float BareHalfShare = 0.1f;
    private const float BareFrom = 0.25f;
    private const float BareSpread = 0.5f;
    private const int BareSalt = 1;

    private readonly Vector3 _start;
    private readonly Vector3 _along;
    private readonly Vector3 _side;
    private readonly Vector3 _across;
    private readonly List<BareStretch> _bare;

    // ASSUMPTION: the cable runs level along X or Z, because MeltedCable.Fits draws no other box this way.
    public CableLine(Box box)
    {
        var size = box.Size.ToGodot();
        var along = size.X >= size.Z ? Vector3.Right : Vector3.Back;
        _along = along;
        Length = size.Dot(along);
        Radius = (size.X + size.Y + size.Z - Length) / 4;
        _side = along.Cross(Vector3.Down).Normalized();
        _across = along.Cross(_side);
        _start = box.Center.ToGodot() - (along * Length / 2);
        Scatter = Scatter.Of(box.Center.ToGodot());
        _bare = Stretches(Length, Scatter);
    }

    public float Length { get; }

    /// <summary>The radius of the cable before it melted, in metres: half its width.</summary>
    public float Radius { get; }

    public Scatter Scatter { get; }

    public Vector3 Centre(float at) => _start + (_along * at);

    /// <summary>
    /// The directions out from the line, evenly around it. Seen from the end the line runs toward, they run
    /// counter-clockwise, the order a tube's rings take.
    /// </summary>
    public IEnumerable<Spoke> Spokes(int sides) =>
        Enumerable.Range(0, sides)
            .Select(side => Mathf.Tau * side / sides)
            .Select(angle => new Spoke(angle, (_side * MathF.Cos(angle)) + (_across * MathF.Sin(angle))));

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
