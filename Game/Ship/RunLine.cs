using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The middle line of a level run, such as a cable or a pipe: it runs straight down the middle of its box from one end
/// face to the other, so what is drawn along it lies where the run collides, as its box. Distances along it are in
/// metres from its start.
/// </summary>
internal class RunLine
{
    private const double BoxFill = 0.99;
    private const float Elongation = 2;

    private readonly Vector3 _start;
    private readonly Vector3 _along;
    private readonly Vector3 _side;
    private readonly Vector3 _across;

    // ASSUMPTION: the run lies level along X or Z, because Fits draws no other box this way.
    public RunLine(Box box)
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
    }

    public float Length { get; }

    /// <summary>The radius of the run, in metres: half its width.</summary>
    public float Radius { get; }

    public Scatter Scatter { get; }

    /// <summary>
    /// Whether <paramref name="shape"/> can be drawn along a run's line: a level box at least twice as long as it is
    /// wide, as a whole cable or pipe is, and so is a piece cut square across one. A piece cut at a slant is not.
    /// </summary>
    public static bool Fits(Prism shape)
    {
        var size = shape.Bounds().Size;
        var filled = shape.Outline.Area * shape.Thickness >= BoxFill * size.X * size.Y * size.Z;
        return filled && MathF.Max(size.X, size.Z) >= Elongation * MathF.Max(size.Y, MathF.Min(size.X, size.Z));
    }

    public Vector3 Centre(float at) => _start + (_along * at);

    /// <summary>
    /// The directions out from the line, evenly around it. Seen from the end the line runs toward, they run
    /// counter-clockwise, the order a tube's rings take.
    /// </summary>
    public IEnumerable<Spoke> Spokes(int sides) =>
        Enumerable.Range(0, sides).Select(side => Spoke(Mathf.Tau * side / sides));

    /// <summary>
    /// The direction out from the line at <paramref name="angle"/> radians around it: 0 points to its side, a quarter
    /// turn straight up and three quarters straight down.
    /// </summary>
    public Spoke Spoke(float angle) => new(angle, (_side * MathF.Cos(angle)) + (_across * MathF.Sin(angle)));
}
