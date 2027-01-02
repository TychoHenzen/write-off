using System;
using Godot;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What a player sees of the cutting beam through the cockpit window, at the window's real size: the beam and the glow
/// where it bites, which read at about 100 m, and what a hit on the cut part does.
/// </summary>
public static class FieldStripChecks
{
    // The glow has to be this wide on screen at about 100 m, in pixels, and the beam this wide where it meets the part.
    private const float GlowPixels = 20;
    private const float BeamPixels = 3;
    private const float MinimumCutDistance = 90;

    // A hit this hard, in m/s, crushes every part where it lands.
    private const float HardHit = 100;

    /// <summary>Where the part the cockpit says it is cutting is on <paramref name="wreck"/>, in the world.</summary>
    public static Vector3 PartBeingCut(WreckBody wreck, string notice)
    {
        ExpectEqual(notice.StartsWith("Cutting "), true, $"whether the cockpit says it is cutting: {notice}");
        return WreckParts.PointOf(wreck, notice["Cutting ".Length..notice.IndexOf(':', StringComparison.Ordinal)]);
    }

    /// <summary>Checks the minimum possible cutting distance regardless of the wreck's rotation.</summary>
    public static void ExpectSafeTumbleDistance(ShuttleCraft craft, Vector3 wreckMiddle, Vector3 point)
    {
        var nearest = craft.GlobalPosition.DistanceTo(wreckMiddle) - point.DistanceTo(wreckMiddle);
        ExpectAbove(nearest, MinimumCutDistance, "the distance to the part at its nearest rotation, in metres");
    }

    /// <summary>Checks the beam, the glow and the sparks while they cut at <paramref name="point"/>.</summary>
    public static void ExpectCutting(ShuttleCraft craft, CutRig rig, Vector3 point)
    {
        var camera = craft.Cockpit;
        ExpectEqual(rig.Cutting && rig.Beam.IsVisibleInTree(), true, "whether the beam shows");
        ExpectEqual(rig.Glow.IsVisibleInTree() && rig.Sparks.Emitting, true, "whether the glow and sparks show");
        ExpectBelow(rig.Glow.GlobalPosition.DistanceTo(point), 0.1f, "how far the glow is from the part");
        ExpectAbove(craft.GlobalPosition.DistanceTo(point), MinimumCutDistance, "the distance to the part, in metres");
        ExpectEqual(CockpitView.Sees(camera, point), true, "whether the part being cut is in the window");
        ExpectAbove(CockpitView.Pixels(camera, point, rig.Glow.Scale.X), GlowPixels, "the glow's width in pixels");
        var beam = ((CylinderMesh)rig.Beam.Mesh).TopRadius * 2;
        ExpectAbove(CockpitView.Pixels(camera, point, beam), BeamPixels, "the beam's width at the part in pixels");
        var halo = (PrimitiveMesh)rig.Glow.GetNode<MeshInstance3D>("Halo").Mesh;
        ExpectEqual(halo.Material is BaseMaterial3D { NoDepthTest: true }, true, "whether the glow shows in the hull");
    }

    /// <summary>
    /// Hits the wreck hard at <paramref name="point"/>, where a part was cut off. The hit crushes the parts there, and
    /// a part that is no longer on the wreck has no mesh to press flat, which it must pass over.
    /// </summary>
    public static void ExpectHitPassesTheCutPart(WreckBody wreck, Vector3 point) =>
        wreck.Hit(wreck.ToLocal(point), Vector3.Up, HardHit);
}
