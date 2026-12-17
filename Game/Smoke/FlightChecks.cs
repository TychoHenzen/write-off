using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What a player sees of a cut part on its way into the cargo net, at the window's real size of 1280 x 720 pixels: a
/// glow on the part and a trail behind it, wide enough to see at any range, inside the window and above the dashboard
/// at every moment, which go out when the part comes to rest in the net.
/// </summary>
public static class FlightChecks
{
    // A part in the net is within this many metres of the net's origin.
    private const float InNet = 1.5f;

    // While the strip control stays held, the flight is looked at every this many frames, for this many frames after
    // the first cut: they run past the second cut, which comes 180 frames of holding after the first.
    private const int Look = 5;
    private const int Held = 295;

    // The frames from one look at a single flight to the next: the part is a third of a second old at the first look
    // and nearly three seconds old at the last, and a little later it is at rest.
    private static readonly int[] Moments = [30, 60, 60, 40];

    /// <summary>
    /// Follows the part just cut off the wreck: its mesh is the net's at once and far off, and it comes nearer as it
    /// flies, with a glow and a trail in the window all the way. It comes to rest in the net, and the glow goes out.
    /// </summary>
    public static async Task ExpectFlight(SceneTree tree, ShuttleCraft craft, ShuttleNet gear)
    {
        var net = gear.Cargo;
        ExpectEqual(net.Load.Meshes.Count(), 1, "the part meshes in the net as the cut finishes");
        ExpectAbove(Away(net), 20, "how far the cut part is from the net as it leaves the hull, in metres");
        foreach (var frames in Moments)
        {
            GlowChecks.ExpectSeen(craft, net, net.Load.Glows.Single());
            await PhysicsFrames(tree, frames);
        }

        ExpectEqual(net.Load.Arrived, 1, "the parts at rest in the net");
        ExpectEqual(net.Load.Glows.Count(), 0, "the glows still lit once the part is at rest");
        ExpectBelow(Away(net), InNet, "how far the part in the net is from its origin, in metres");
        ExpectEqual(gear.Rig.Cutting, false, "whether the beam is out");
    }

    /// <summary>
    /// Looks every few frames over the <see cref="Held"/> frames after the first cut, while the strip control stays
    /// held: a part is on its way at every look, with its glow in the window, so the player sees one whichever moment
    /// a frame is taken.
    /// </summary>
    public static async Task ExpectOneAlwaysFlying(SceneTree tree, ShuttleCraft craft, ShuttleNet gear)
    {
        var net = gear.Cargo;
        for (var frame = 0; frame < Held; frame += Look)
        {
            ExpectAbove(net.Load.Glows.Count(), 0, $"the parts on their way {frame} frames after the first cut");
            foreach (var glow in net.Load.Glows)
            {
                GlowChecks.ExpectSeen(craft, net, glow);
            }

            await PhysicsFrames(tree, Look);
        }
    }

    // How far the one part's middle is from the net's origin, in metres.
    private static float Away(NetModel net)
    {
        var part = net.Load.Meshes.Single();
        return (part.GlobalTransform * part.GetAabb().GetCenter()).DistanceTo(net.GlobalPosition);
    }
}
