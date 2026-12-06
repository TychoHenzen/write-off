using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>
/// The stretch of a cable along one room's side wall, and where it turns inward to go on through a doorway.
/// <c>FromFront</c> and <c>ToRear</c> say whether it comes from the room in front and goes on to the room behind.
/// </summary>
internal sealed record CableStretch
{
    public required HullPlan Plan { get; init; }

    public required LineStretch Line { get; init; }

    public required bool FromFront { get; init; }

    public required bool ToRear { get; init; }

    public LineTunables Cable => this.Plan.Tunables.Lines.For(this.Line.Network);

    public int Side => MathF.Sign(Cable.Offset);

    public float Height => this.Plan.DeckLevel + Cable.Height;

    // A turn sits in the middle of the end post's depth, so it can be clipped to the post.
    public float TurnGap => (this.Line.Room.FrameSize - Cable.Size) / 2;

    /// <summary>How far from the middle line the stretch runs through a doorway, hugging its side.</summary>
    public float DoorX => Side * (this.Plan.Tunables.Door.Width - Cable.Size) / 2;

    public string Id(string part) => CableId(this.Line, part);

    public static string CableId(LineStretch line, string part) => string.Concat(
        line.Network.ToString().ToLowerInvariant(), "-", part, "-", line.Room.Id);

    /// <summary>The box between two corners seen from above, as (x, z), at the cable's height.</summary>
    public Box Block(Vector2 from, Vector2 to)
    {
        var half = Cable.Size / 2;
        return Box.Around([new Vector3(from.X, Height - half, from.Y), new Vector3(to.X, Height + half, to.Y)]);
    }
}
