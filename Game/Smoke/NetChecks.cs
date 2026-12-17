using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What a player sees of the cargo net through the cockpit window, at the window's real size: a cut part that flies
/// from the hull into the net, and the net with its load, which is clear of the dashboard and the bottom text.
/// </summary>
public static class NetChecks
{
    // A part in the net is within this many metres of the net's origin. The flight is checked every so many frames.
    private const float InNet = 1.5f;
    private const int FlightFrames = 30;

    // The parts of the shuttle that the net has to stand clear of, above them on the screen.
    private static readonly string[] Solids = ["Dash", "Nose"];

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
