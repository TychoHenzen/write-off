using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Bay;

/// <summary>
/// The way home to the jaws as a pilot sees it: the capture zone in front of the bay drawn as a glowing frame, and
/// the guide lights of the approach corridor, which run out from it and flash in turn toward it. It also says
/// whether a point lies in the zone, and takes the wreck let go there.
/// </summary>
public partial class ApproachGuide : Node3D
{
    private Box _zone;

    /// <summary>A box one metre on a side with the zone frame's material, which the node stretches to fit.</summary>
    [Export]
    public Mesh Frame { get; set; } = null!;

    /// <summary>The mesh of one guide light, with its material.</summary>
    [Export]
    public Mesh Light { get; set; } = null!;

    /// <summary>The bay, whose berth draws in a wreck the jaws take.</summary>
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    /// <summary>The ring, which loses a wreck the jaws take.</summary>
    [Export]
    public RingField Ring { get; set; } = null!;

    public override void _Ready()
    {
        var layout = DataFiles.Load<BayLayout>("bay.json");
        _zone = layout.CaptureZone;
        AddChild(ZoneFrame());
        AddChild(Lights(layout.Approach));
    }

    /// <summary>Whether the global <paramref name="point"/> is in the capture zone in front of the bay.</summary>
    public bool InCaptureZone(Vector3 point) => _zone.Contains(ToLocal(point).ToNumerics());

    /// <summary>
    /// Where <paramref name="wreck"/> stands as the jaws see it: adrift, or in the zone with room in the jaws or none.
    /// </summary>
    public ReleaseSpot SpotOf(WreckBody? wreck) =>
        wreck is not null && InCaptureZone(wreck.Middle) ? JawsReply() : ReleaseSpot.Adrift;

    /// <summary>The jaws take <paramref name="wreck"/>: the ring loses it and the berth draws it in.</summary>
    // ASSUMPTION: the jaws take the wreck as its seed builds it, so the parts it had crushed do not carry over.
    public void Take(WreckBody wreck)
    {
        Ring.Take(wreck);
        Bay.Berth.Receive(wreck);
    }

    private ReleaseSpot JawsReply() => Bay.Berth.Holding ? ReleaseSpot.JawsFull : ReleaseSpot.JawsEmpty;

    private MeshInstance3D ZoneFrame() => new()
    {
        Name = "CaptureZone",
        Mesh = Frame,
        CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        Transform = new Transform3D(Basis.FromScale(_zone.Size.ToGodot()), _zone.Center.ToGodot()),
    };

    // Each pair of lights is two beads, one on each rail, and both carry how far down the corridor they stand.
    private MultiMeshInstance3D Lights(ApproachCorridor corridor)
    {
        var many = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseCustomData = true,
            Mesh = Light,
        };
        many.InstanceCount = 2 * corridor.Pairs;
        var run = corridor.Direction.ToGodot().Normalized();
        var rail = run.Cross(Vector3.Up).Normalized() * (corridor.Width / 2);
        for (var pair = 0; pair < corridor.Pairs; pair++)
        {
            var middle = _zone.Center.ToGodot() + (run * (corridor.Start + (pair * corridor.Spacing)));
            var down = new Color((float)pair / corridor.Pairs, 0, 0);
            many.SetInstanceTransform(2 * pair, new Transform3D(Basis.Identity, middle - rail));
            many.SetInstanceTransform((2 * pair) + 1, new Transform3D(Basis.Identity, middle + rail));
            many.SetInstanceCustomData(2 * pair, down);
            many.SetInstanceCustomData((2 * pair) + 1, down);
        }

        return new MultiMeshInstance3D
        {
            Name = "GuideLights",
            Multimesh = many,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
    }
}
