using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>
/// A hooked piece. The tether is a damped spring that holds the hook at its length out along the aim, so turning the
/// view swings the piece and reeling pulls it in.
/// </summary>
public sealed record Tether
{
    /// <summary>The part the hook is in.</summary>
    public required PartId Part { get; init; }

    /// <summary>Where the hook sits, in the frame of the body carrying the part.</summary>
    public required Vector3 Anchor { get; init; }

    /// <summary>How far out along the aim the tether holds the hook, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>The mass of the hooked piece, in kg.</summary>
    public required double Mass { get; init; }

    /// <summary>The tether on the piece <paramref name="sight"/> shows, or null when the hook cannot take it.</summary>
    public static Tether? On(GrappleSight? sight, GrappleTunables tunables) =>
        sight?.Verdict != HookVerdict.Hookable ? null : new Tether
        {
            Part = sight.Target.Part,
            Anchor = sight.Target.Anchor,
            Length = Math.Min(sight.Target.Distance, tunables.Range),
            Mass = sight.Piece.Mass,
        };

    /// <summary>
    /// The force on the piece at the hook, in newtons, for this tick. It never passes the grapple's <c>MaxPull</c>, so
    /// a heavy piece speeds up slowly and takes as long to stop.
    /// </summary>
    public Vector3 Pull(TetherEnds ends, GrappleTunables tunables)
    {
        var omega = 2 * MathF.PI * tunables.Frequency;
        var stretch = ends.Hand + (ends.Aim * Length) - ends.Hook;
        var closing = ends.HookVelocity - ends.HandVelocity;
        var acceleration = (omega * omega * stretch) - (2 * tunables.DampingRatio * omega * closing);
        var force = acceleration * (float)Mass;
        var size = force.Length();
        return size > tunables.MaxPull ? force * (tunables.MaxPull / size) : force;
    }

    /// <summary>
    /// The tether after <paramref name="notches"/> of the reel: positive takes it in, negative pays it out. It pays out
    /// no further than the range and takes in no shorter than the minimum length, or than it already is.
    /// </summary>
    public Tether Reeled(int notches, GrappleTunables tunables)
    {
        var wanted = Length - (notches * tunables.ReelStep);
        var shortest = Math.Min(Length, tunables.MinLength);
        return this with { Length = Math.Clamp(wanted, shortest, tunables.Range) };
    }
}
