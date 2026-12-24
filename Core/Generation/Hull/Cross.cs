using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// The outer face of one module's plating seen from the bow: the box of its side plates, roof plate and floor beams.
/// </summary>
/// <param name="Across">How far to starboard of the ship's middle line its middle line runs, in metres.</param>
/// <param name="Half">Half its width, in metres.</param>
/// <param name="Top">The top of its roof plate, in metres.</param>
/// <param name="Bottom">The underside of the keel below its floor beams, in metres.</param>
internal readonly record struct Cross(float Across, float Half, float Top, float Bottom)
{
    public Vector2 Centre => new(Across, (Top + Bottom) / 2);

    /// <summary>The four corners of the box, counter-clockwise from the bottom left.</summary>
    public IReadOnlyList<Vector2> Corners =>
    [
        new(Across - Half, Bottom),
        new(Across + Half, Bottom),
        new(Across + Half, Top),
        new(Across - Half, Top),
    ];

    public float Left => Across - Half;

    public float Right => Across + Half;

    /// <summary>
    /// The face of <paramref name="room"/>'s plating, and of the airlock that stands out from the starboard side of a
    /// crewed room, which the skin has to wrap as well.
    /// </summary>
    public static Cross Of(Room room, HullPlan plan)
    {
        var plating = new Cross(
            room.Across,
            room.Outer + plan.Thickness,
            room.RoofTop + plan.Thickness,
            plan.FloorBottom - plan.Tunables.Keel.Size);
        var airlock = room.Across + room.Outer + plan.Tunables.Airlock.Depth + plan.Thickness;
        return room.Module.HasAirlock ? plating.Spanning(plating.Left, airlock) : plating;
    }

    /// <summary>The smallest face holding this one and <paramref name="other"/>.</summary>
    public Cross Max(Cross other) =>
        (this with { Top = MathF.Max(Top, other.Top) })
            .Spanning(MathF.Min(Left, other.Left), MathF.Max(Right, other.Right));

    /// <summary>The smallest face holding this one and <paramref name="other"/>, tall and low enough for both.</summary>
    public Cross Holding(Cross other) =>
        (this with { Top = MathF.Max(Top, other.Top), Bottom = MathF.Min(Bottom, other.Bottom) })
            .Spanning(MathF.Min(Left, other.Left), MathF.Max(Right, other.Right));

    // The face of this height that runs from one side to the other.
    private Cross Spanning(float left, float right) =>
        this with { Across = (left + right) / 2, Half = (right - left) / 2 };
}
