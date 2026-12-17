using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What a player sees of the field strip through the cockpit window, at the window's real size: the cutting beam and
/// the glow where it bites, which read at about 100 m, a cut part that flies from the hull into the net, and the net
/// with its load, which is clear of the dashboard and the bottom text.
/// </summary>
public static class FieldStripChecks
{
    // The glow has to be this wide on screen at about 100 m, in pixels, and the beam this wide where it meets the part.
    private const float GlowPixels = 20;
    private const float BeamPixels = 3;

    // A part in the net is within this many metres of the net's origin. The flight is checked every so many frames.
    private const float InNet = 1.5f;
    private const int FlightFrames = 30;

    // A hit this hard, in m/s, crushes every part where it lands.
    private const float HardHit = 100;

    // The parts of the shuttle that the net has to stand clear of, above them on the screen.
    private static readonly string[] Solids = ["Dash", "Nose"];

    /// <summary>
    /// Checks the beam, the glow and the sparks while the cockpit says <paramref name="notice"/>, and gives the point
    /// where the part being cut is, in the world.
    /// </summary>
    public static Vector3 ExpectCutting(ShuttleCraft craft, CutRig rig, WreckBody wreck, string notice)
    {
        var point = wreck.PartPoint(notice["Cutting ".Length..notice.IndexOf(':', StringComparison.Ordinal)]);
        var camera = craft.Cockpit;
        ExpectEqual(rig.Cutting && rig.Beam.IsVisibleInTree(), true, $"whether the beam shows while {notice}");
        ExpectEqual(rig.Glow.IsVisibleInTree() && rig.Sparks.Emitting, true, "whether the glow and sparks show");
        ExpectBelow(rig.Glow.GlobalPosition.DistanceTo(point), 0.1f, "how far the glow is from the part");
        ExpectAbove(craft.GlobalPosition.DistanceTo(point), 90, "the distance to the part, in metres");
        ExpectEqual(CockpitView.Sees(camera, point), true, "whether the part being cut is in the window");
        ExpectAbove(CockpitView.Pixels(camera, point, rig.Glow.Scale.X), GlowPixels, "the glow's width in pixels");
        var beam = ((CylinderMesh)rig.Beam.Mesh).TopRadius * 2;
        ExpectAbove(CockpitView.Pixels(camera, point, beam), BeamPixels, "the beam's width at the part in pixels");
        var halo = (PrimitiveMesh)rig.Glow.GetNode<MeshInstance3D>("Halo").Mesh;
        ExpectEqual(halo.Material is BaseMaterial3D { NoDepthTest: true }, true, "whether the glow shows in the hull");
        return point;
    }

    /// <summary>
    /// Hits the wreck hard at <paramref name="point"/>, where a part was cut off. The hit crushes the parts there, and
    /// a part that is no longer on the wreck has no mesh to press flat, which it must pass over.
    /// </summary>
    public static void ExpectHitPassesTheCutPart(WreckBody wreck, Vector3 point) =>
        wreck.Hit(wreck.ToLocal(point), Vector3.Up, HardHit);

    /// <summary>
    /// Follows the part just cut off the wreck: its mesh is the net's at once and far off, it comes nearer as it flies,
    /// and it comes to rest in the net, which is then in the window with its load. The beam is out by then.
    /// </summary>
    public static async Task ExpectFlight(SceneTree tree, ShuttleCraft craft, ShuttleNet gear)
    {
        var net = gear.Cargo;
        ExpectEqual(net.Meshes.Count(), 1, "the part meshes in the net as the cut finishes");
        var first = Away(net);
        ExpectAbove(first, 20, "how far the cut part is from the net as it leaves the hull, in metres");
        await PhysicsFrames(tree, FlightFrames);
        ExpectBelow(Away(net), first, "how far the part is from the net part way through its flight");
        await PhysicsFrames(tree, FlightFrames * 3);
        ExpectEqual(net.Arrived, 1, "the parts at rest in the net");
        ExpectBelow(Away(net), InNet, "how far the part in the net is from its origin, in metres");
        ExpectEqual(gear.Rig.Cutting, false, "whether the beam is out");
        ExpectNetInView(craft, gear.Scanner.Cockpit, net);
    }

    // The net and its part are in the window at 1280 x 720, above the dashboard, the nose and the bottom text.
    private static void ExpectNetInView(ShuttleCraft craft, ShuttleHud hud, NetModel net)
    {
        var camera = craft.Cockpit;
        var rect = CockpitView.ScreenRect(camera, net.GlobalTransform, NetFrame.Bounds);
        var window = CockpitView.Window(camera);
        ExpectEqual(window.Encloses(rect), true, $"whether the net {rect} is inside the window {window}");
        var low = Solids.Select(name => craft.GetNode<MeshInstance3D>(name))
            .Min(body => CockpitView.ScreenRect(camera, body.GlobalTransform, body.GetAabb()).Position.Y);
        ExpectBelow(rect.End.Y, low, "the net's lowest edge against the dashboard's top edge");
        ExpectBelow(rect.End.Y, hud.Notice.GetGlobalRect().Position.Y, "the net's lowest edge against the text");
        var part = net.Meshes.Single();
        var middle = part.GlobalTransform * part.GetAabb().GetCenter();
        var seen = part.IsVisibleInTree() && rect.HasPoint(camera.UnprojectPosition(middle));
        ExpectEqual(seen, true, $"whether the part is in the net in the window, at {camera.UnprojectPosition(middle)}");
    }

    // How far the one part's middle is from the net's origin, in metres.
    private static float Away(NetModel net)
    {
        var part = net.Meshes.Single();
        return (part.GlobalTransform * part.GetAabb().GetCenter()).DistanceTo(net.GlobalPosition);
    }
}
