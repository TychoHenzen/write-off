using Godot;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What a player sees of the glow on a cut part in flight, at the window's real size of 1280 x 720 pixels: it is wide
/// enough to see, inside the window and above the dashboard, with its trail running back behind it.
/// </summary>
public static class GlowChecks
{
    // The glow is at least this wide on screen at every moment of the flight, in pixels.
    private const float GlowPixels = 40;

    // A glow just lit has its trail on the part, so the trail's end is no nearer the net than the part, in metres.
    private const float Slack = 0.01f;

    /// <summary>Checks <paramref name="glow"/>, a lit glow of a part on its way to <paramref name="net"/>.</summary>
    public static void ExpectSeen(ShuttleCraft craft, NetModel net, PartGlow glow)
    {
        var camera = craft.Cockpit;
        var at = glow.Head.GlobalPosition;
        var halo = glow.Head.GetNode<MeshInstance3D>("Halo");
        var width = CockpitView.Pixels(camera, at, halo.GetAabb().Size.X * glow.Head.Scale.X);
        ExpectAbove(width * CockpitView.Scale(camera), GlowPixels, "the glow's width on screen, in pixels");
        var seen = CockpitView.Sees(camera, at);
        ExpectEqual(seen, true, $"whether the glow is in the window, at {camera.UnprojectPosition(at)}");
        var dash = craft.GetNode<MeshInstance3D>("Dash");
        var top = CockpitView.ScreenRect(camera, dash.GlobalTransform, dash.GetAabb()).Position.Y;
        ExpectBelow(camera.UnprojectPosition(at).Y, top, "the glow's height against the dashboard's top edge");
        var behind = glow.Tail.GlobalPosition.DistanceTo(net.GlobalPosition);
        ExpectAbove(behind + Slack, at.DistanceTo(net.GlobalPosition), "how far the trail's end is from the net");
    }
}
