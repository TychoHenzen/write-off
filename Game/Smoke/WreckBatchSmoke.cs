using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Ring;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>Proves the ring draws the original triangles, layers and materials in batches.</summary>
public partial class WreckBatchSmoke : Node
{
    [Export]
    public RingField Ring { get; set; } = null!;

    public override async void _Ready()
    {
        await Ring.BuildAsync();
        RingReadoutChecks.ExpectReady(Ring);
        foreach (var body in Ring.Bodies)
        {
            WreckBatchParity.CheckWreck(body);
        }

        await CheckDetach(Ring.Bodies[0]);
        SmokeChecks.Pass(this);
    }

    private async Task CheckDetach(WreckBody wreck)
    {
        var parts = wreck.RenderBatches.Chunks.SelectMany(chunk => chunk.Parts).ToList();
        var part = parts.First(entry => entry.Signs.Count > 0);
        var sign = part.Signs[0];
        var signLocal = sign.Transform;
        await SmokeChecks.PhysicsFrames(GetTree(), 5);
        SmokeChecks.ExpectEqual(sign.GlobalTransform.IsEqualApprox(wreck.GlobalTransform * signLocal),
            true, "the original sign follows the tumbling wreck");
        var bounds = WreckParts.PointOf(wreck, part.Id.Value);
        SmokeChecks.ExpectBelow(bounds.DistanceTo(wreck.ToGlobal(part.HullMesh.GetAabb().GetCenter())),
            0.001f, "the cut target's exact world position");
        var mesh = WreckParts.Detach(wreck, part.Id.Value);
        SmokeChecks.ExpectEqual(mesh.Mesh == part.HullMesh && !mesh.TopLevel,
            true, "the actual mesh and body transform restored for cargo");
        SmokeChecks.ExpectEqual(sign.GetParent() == mesh && sign.Transform.IsEqualApprox(signLocal),
            true, "the original sign restored for cargo");
        SmokeChecks.ExpectEqual(PartNodes.OverlayOf(wreck, part.Id).Mesh == part.PaintMesh,
            true, "the actual scanner paint restored for cargo");
        mesh.QueueFree();
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        foreach (var chunk in wreck.RenderBatches.Chunks)
        {
            WreckBatchParity.CheckChunk(chunk);
        }

        GD.Print($"WRECK BATCH: parts={parts.Count}, chunks={wreck.RenderBatches.Chunks.Count()}, "
            + "exact triangle/material/paint parity after removal");
    }
}
