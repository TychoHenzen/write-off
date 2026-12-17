using System;
using System.Linq;
using Godot;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What a player sees of the cargo net with a part in it through the cockpit window, at the window's real size of
/// 1280 x 720 pixels: a net as big as a net, to the right of the crosshair and clear of the window posts, the
/// dashboard and the bottom text, with a sign that reads and a lit part in it that is big enough to make out.
/// </summary>
public static class NetChecks
{
    // The net is at least this big on screen, and at least this far right of the screen's middle, in pixels.
    private static readonly Vector2 NetSize = new(240, 190);
    private const float ClearOfMiddle = 50;

    // A part in the net is at least this long on screen, and the sign's text is at least this tall, in pixels.
    private const float PartPixels = 60;
    private const float SignPixels = 14;

    // The parts of the shuttle that the net has to stand clear of: the dashboard and nose below it, the posts round it.
    private static readonly string[] Below = ["Dash", "Nose"];
    private static readonly string[] Round = ["PostLeft", "PostRight", "TopBar"];

    /// <summary>Checks the net, its sign and its one part, as the cockpit of <paramref name="craft"/> shows.</summary>
    public static void ExpectNetShown(ShuttleCraft craft, ShuttleNet gear)
    {
        var rect = Screen(craft.Cockpit, gear.Cargo.GlobalTransform, NetFrame.Bounds);
        var window = Real(craft.Cockpit, CockpitView.Window(craft.Cockpit));
        ExpectEqual(window.Encloses(rect), true, $"whether the net {rect} is inside the window {window}");
        ExpectAbove(rect.Size.X, NetSize.X, "the net's width on screen, in pixels");
        ExpectAbove(rect.Size.Y, NetSize.Y, "the net's height on screen, in pixels");
        ExpectAbove(rect.Position.X, window.GetCenter().X + ClearOfMiddle, "the net's left edge against the crosshair");
        ExpectClear(craft, rect, gear.Scanner.Cockpit);
        ExpectSign(craft.Cockpit, gear);
        ExpectPart(craft.Cockpit, gear.Cargo, rect);
    }

    // The net is above the dashboard, the nose and the bottom text, and apart from the window posts.
    private static void ExpectClear(ShuttleCraft craft, Rect2 rect, ShuttleHud hud)
    {
        var low = Below.Min(name => Solid(craft, name).Position.Y);
        ExpectBelow(rect.End.Y, low, "the net's lowest edge against the dashboard's top edge");
        var text = Real(craft.Cockpit, hud.Notice.GetGlobalRect());
        ExpectBelow(rect.End.Y, text.Position.Y, "the net's lowest edge against the text");
        foreach (var name in Round)
        {
            ExpectEqual(rect.Intersects(Solid(craft, name)), false, $"whether the net {rect} covers the {name}");
        }
    }

    // The sign says what the net holds, and its text is as tall on screen as to read, inside the window.
    private static void ExpectSign(Camera3D camera, ShuttleNet gear)
    {
        var sign = gear.Cargo.Sign;
        ExpectEqual(sign.Text, gear.Net.Sign, "what the sign on the net says");
        ExpectEqual(sign.Text.StartsWith("Cargo net: 1 part, "), true, $"whether the sign counts a part: {sign.Text}");
        var rect = Screen(camera, sign.GlobalTransform, sign.GetAabb());
        var window = Real(camera, CockpitView.Window(camera));
        ExpectEqual(window.Encloses(rect), true, $"whether the sign {rect} is in the window");
        ExpectAbove(rect.Size.Y, SignPixels, "the height of the sign's text on screen, in pixels");
    }

    // The one part is at rest in the net, big enough to make out, and lit in a colour of its own, not the cords'.
    private static void ExpectPart(Camera3D camera, NetModel net, Rect2 rect)
    {
        var part = net.Load.Meshes.Single();
        var seen = Screen(camera, part.GlobalTransform, part.GetAabb());
        ExpectEqual(rect.Encloses(seen), true, $"whether the part {seen} is in the net {rect}");
        ExpectAbove(Math.Max(seen.Size.X, seen.Size.Y), PartPixels, "the part's longest side on screen, in pixels");
        var lit = ((BaseMaterial3D)part.MaterialOverlay).AlbedoColor.H;
        var cord = ((BaseMaterial3D)net.Cord).AlbedoColor.H;
        ExpectAbove(Math.Abs(lit - cord), 0.2f, "how far the lit part's colour is from the cords' on the colour wheel");
    }

    private static Rect2 Solid(ShuttleCraft craft, string name)
    {
        var body = craft.GetNode<MeshInstance3D>(name);
        return Screen(craft.Cockpit, body.GlobalTransform, body.GetAabb());
    }

    private static Rect2 Screen(Camera3D camera, Transform3D frame, Aabb box) =>
        Real(camera, CockpitView.ScreenRect(camera, frame, box));

    private static Rect2 Real(Camera3D camera, Rect2 rect) => CockpitView.Real(camera, rect);
}
