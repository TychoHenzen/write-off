using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the parts of a corkboard drawing share: the node they hang from, the laid-out cork, the pin in hand and the
/// looks. The root's origin is the middle of the cork's bottom edge, and the board faces +Z.
/// </summary>
public sealed record BoardHang(
    Node3D Root, BoardSpread Spread, PinId? Held, BoardTunables Tunables, BoardLook Look)
{
    /// <summary>The depth of the cork, and so the distance from its middle to its face.</summary>
    public const float CorkDepth = 0.04f;

    /// <summary>The depth of the frame behind the cork, whose back is the plane the brackets hold.</summary>
    public const float FrameDepth = 0.1f;

    /// <summary>The place <paramref name="at"/> on the cork's face, <paramref name="lift"/> metres off it.</summary>
    public Vector3 Point(System.Numerics.Vector2 at, float lift) =>
        new(at.X, (Spread.Size.Y / 2) + at.Y, (CorkDepth / 2) + lift);
}
