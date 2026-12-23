using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the checks of the tools share: placing the player, finding joints by where they sit, cutting them at once, and
/// working the grapple.
/// </summary>
public static class BaySmoke
{
    private const float SamePlace = 0.001f;
    private const int SecondFrames = 60;

    /// <summary>
    /// Puts the player at <paramref name="eye"/>, looking at <paramref name="target"/>, both in the ship's frame, then
    /// waits two physics frames so the tools have looked too.
    /// </summary>
    public static async Task LookFrom(BreakingBay bay, Vector3 eye, Vector3 target)
    {
        bay.Player.GlobalPosition = bay.Ship.ToGlobal(eye);
        bay.Player.LookAt(bay.Ship.ToGlobal(target));
        await SmokeChecks.PhysicsFrames(bay.GetTree(), 2);
    }

    /// <summary>
    /// Holds the use key down for a second of physics frames and reels the tether in one notch early on. The key is
    /// still down on return.
    /// </summary>
    public static async Task HoldAndReel(SceneTree tree)
    {
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, 2);
        // ASSUMPTION: a player holding a piece on the grapple may work the reel meanwhile, since the tether hooks at
        // its resting length and the use key alone pulls nothing.
        await SmokeChecks.Tap(tree, ToolControls.ReelIn);
        await SmokeChecks.PhysicsFrames(tree, SecondFrames - 4);
    }

    /// <exception cref="System.InvalidOperationException">The crosshair is not on the joint at that point.</exception>
    public static void ExpectTarget(BreakingBay bay, Vector3 joint)
    {
        var target = bay.Player.Tools.Hand.Target?.Position.ToGodot();
        var miss = target?.DistanceTo(joint) ?? float.PositiveInfinity;
        SmokeChecks.ExpectBelow(miss, SamePlace, $"the distance from the crosshair's joint to the one at {joint}");
    }

    /// <summary>
    /// The joint at <paramref name="position"/>, in the ship's frame, or null once it has been undone.
    /// </summary>
    public static Joint? JointAt(BreakingBay bay, Vector3 position) =>
        bay.Ship.Graph.Joints.FirstOrDefault(joint => joint.Position.ToGodot().DistanceTo(position) < SamePlace);

    /// <summary>
    /// Cuts the skin off the ship and out of the bay, as a player does piece by piece, so the plating stands bare. Each
    /// slab, bell and strut comes away free and is thrown out of the bay.
    /// </summary>
    public static void StripSkin(BreakingBay bay)
    {
        var skin = bay.Ship.Graph.Parts.Where(part => SkinParts.Is(part.Id.Value)).Select(part => part.Id).ToList();
        var joints = skin.SelectMany(bay.Ship.Graph.JointsOf).DistinctBy(joint => joint.Id);
        Sever(bay, joints);
        bay.Ship.Discard([.. skin.Select(bay.Ship.Bodies.Of).OfType<RigidBody3D>().Distinct()]);
    }

    /// <summary>
    /// How many parts of the ship are bolted pieces, not slabs of the skin, which are welded to one another and so stay
    /// in a few pieces when a ship is unbolted.
    /// </summary>
    public static int Bolted(BreakingBay bay) => bay.Ship.Graph.Parts.Count(part => !SkinParts.Is(part.Id.Value));

    /// <summary>Undoes each of <paramref name="joints"/> at once, as if a tool had, and leaves no slag.</summary>
    public static void Sever(BreakingBay bay, IEnumerable<Joint> joints)
    {
        foreach (var joint in joints.ToList())
        {
            bay.Ship.Apply(Severing.Sever(bay.Ship.Graph, joint.Id, 0));
        }
    }
}
