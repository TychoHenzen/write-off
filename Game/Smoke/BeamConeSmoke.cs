using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: with the hauler in the bay, the beam each tractor beam emitter sends to hold the wreck leaves the
/// emitter as wide as its lens, 2.3 m across, and is at least 9.2 m across where it meets the wreck.
/// </summary>
public partial class BeamConeSmoke : Node
{
    // The width of an emitter's lens, which is how wide its beam leaves it, in metres.
    private const float LensWidth = 2.3f;

    // How wide a beam is at least where it meets the wreck, in metres.
    private const float WreckWidth = 9.2f;

    // How far from a beam's end a point of its mesh may lie and still count toward its width there, in metres.
    private const float EndBand = 0.05f;

    // How far a measured width may fall short of or pass its stated value, for rounding, in metres.
    private const float Slack = 0.01f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        foreach (var emitter in Bay.Beams.Emitters)
        {
            // ASSUMPTION: the holding beam is the emitter's Beam node, as TractorBeams.Emitter documents, and its
            // width is the width of its mesh.
            var spots = Spots(emitter.GetNode<MeshInstance3D>("Beam"), emitter.GlobalPosition);
            var atEmitter = WidthAt(spots, spots.Min(spot => spot.Along));
            var atWreck = WidthAt(spots, spots.Max(spot => spot.Along));
            SmokeChecks.ExpectAbove(
                atEmitter, LensWidth - Slack, $"the width in metres where emitter {emitter.Name}'s beam leaves it");
            SmokeChecks.ExpectBelow(
                atEmitter, LensWidth + Slack, $"the width in metres where emitter {emitter.Name}'s beam leaves it");
            SmokeChecks.ExpectAbove(
                atWreck, WreckWidth - Slack, $"the width in metres where emitter {emitter.Name}'s beam ends");
        }

        SmokeChecks.Pass(this);
    }

    // Every point of the beam's mesh, measured along and across the line from the emitter through the mesh's middle.
    private static List<Spot> Spots(MeshInstance3D beam, Vector3 emitter)
    {
        var points = beam.Mesh.GetFaces().Select(point => beam.GlobalTransform * point).ToList();
        var middle = points.Aggregate(Vector3.Zero, (sum, point) => sum + point) / points.Count;
        var axis = (middle - emitter).Normalized();
        return points.Select(point => Spot.Of(point - emitter, axis)).ToList();
    }

    // The beam's width across, in metres, at the points that lie within the end band of end.
    private static float WidthAt(List<Spot> spots, float end) =>
        2 * spots.Where(spot => Mathf.Abs(spot.Along - end) <= EndBand).Max(spot => spot.Across);

    private readonly record struct Spot(float Along, float Across)
    {
        public static Spot Of(Vector3 offset, Vector3 axis)
        {
            var along = offset.Dot(axis);
            return new Spot(along, (offset - (axis * along)).Length());
        }
    }
}
