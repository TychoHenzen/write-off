using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>How far along its room a thing can move from where its kit puts it.</summary>
internal readonly record struct Leeway(float From, float To)
{
    // Boxes that only touch, or reach into each other by less than this, in metres, are clear of one another.
    private const float Touch = 0.001f;

    /// <summary>
    /// The places along Z the middle of <paramref name="home"/> can take without coming nearer an end of
    /// <paramref name="room"/> than <paramref name="suit"/> metres unless it already stands there, so the doorways
    /// stay open. It always holds the home place.
    /// </summary>
    public static Leeway Within(Box home, Room room, float suit)
    {
        var at = home.Center.Z;
        var half = home.Size.Z / 2;
        return new Leeway(MathF.Min(at, room.Fore + suit + half), MathF.Max(at, room.Aft - suit - half));
    }

    /// <summary>What is left of this leeway when <paramref name="home"/> may reach into no box of the others.</summary>
    public Leeway ClearOf(Box home, IEnumerable<Box> around) =>
        around.Where(other => InLine(home, other)).Aggregate(this, (left, other) => left.Short(home, other));

    // Whether the two boxes overlap across the room, so that moving one along it can run into the other.
    private static bool InLine(Box first, Box second) =>
        MathF.Abs(first.Center.X - second.Center.X) < ((first.Size.X + second.Size.X) / 2) - Touch &&
        MathF.Abs(first.Center.Y - second.Center.Y) < ((first.Size.Y + second.Size.Y) / 2) - Touch;

    // What is left of this leeway once the other box, which is in line with the home box, is in the way.
    private Leeway Short(Box home, Box other)
    {
        var at = home.Center.Z;
        var apart = (home.Size.Z + other.Size.Z) / 2;
        var ahead = other.Center.Z - at;
        if (MathF.Abs(ahead) < apart - Touch)
        {
            return new Leeway(at, at);
        }

        return ahead > 0
            ? this with { To = MathF.Min(To, MathF.Max(at, other.Center.Z - apart)) }
            : this with { From = MathF.Max(From, MathF.Min(at, other.Center.Z + apart)) };
    }
}
