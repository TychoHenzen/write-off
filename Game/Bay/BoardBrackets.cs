using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The brackets a corkboard hangs on: four short square arms that run back from the frame's back, a pair near its top
/// edge and a pair near its bottom edge, each to a foot plate on the outcrop of rock behind the board. The rock is
/// lumpy and leans back as it rises, so each arm is as long as the gap its own spot leaves, which the rock's data
/// gives.
/// </summary>
public static class BoardBrackets
{
    /// <summary>How far an arm runs into the rock past its surface, in metres, so no gap shows at the foot.</summary>
    public const float Sink = 0.15f;

    private const float Section = 0.12f;
    private const float Inset = 0.4f;
    private const float FootSide = 0.4f;
    private const float FootDepth = 0.06f;

    /// <summary>
    /// Adds a bracket named Bracket0 to Bracket3 to <paramref name="hang"/> for each of its four anchors that has rock
    /// behind it.
    /// </summary>
    public static void AddTo(BoardHang hang, BoardWall wall)
    {
        var anchors = Anchors(hang.Spread.Size.ToGodot()).ToList();
        for (var index = 0; index < anchors.Count; index++)
        {
            // ASSUMPTION: no requirement says how tall the board may grow, so a board that grows past the top of the
            // outcrop hangs on the brackets that reach rock, where failing to draw it would stop the game.
            if (wall.Gap(anchors[index]) is { } gap)
            {
                var bracket = Bracket(anchors[index], gap + Sink, hang.Look.Frame);
                bracket.Name = $"Bracket{index}";
                hang.Root.AddChild(bracket);
            }
        }
    }

    // The frame's back, near each of its four corners and in from its edges.
    private static IEnumerable<Vector3> Anchors(Vector2 size) =>
        from height in new[] { Inset, size.Y - Inset }
        from side in new[] { -1, 1 }
        select new Vector3(side * ((size.X / 2) - Inset), height, -BoardHang.FrameDepth);

    // The arm runs from the anchor back along -Z to the rock, and the foot plate sits at its end, flat to the board.
    private static Node3D Bracket(Vector3 anchor, float length, Material material)
    {
        var bracket = new Node3D { Position = anchor };
        var arm = BoardBox.Of(new Vector3(Section, Section, length), new Vector3(0, 0, -length / 2), material);
        arm.Name = "Arm";
        var foot = new Vector3(FootSide, FootSide, FootDepth);
        bracket.AddChild(arm);
        bracket.AddChild(BoardBox.Of(foot, new Vector3(0, 0, Sink - length), material));
        return bracket;
    }
}
