using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Smoke;

/// <summary>Exits with real partial wreck meshes and shapes present; scene ownership must release all of them.</summary>
public partial class RingBuildAbortSmoke : Node
{
    [Export]
    public RingField Ring { get; set; } = null!;

    public override async void _Ready()
    {
        _ = Ring.BuildAsync();
        var partial = await WaitForPartial(GetTree(), Ring);
        SmokeChecks.ExpectEqual(Ring.IsBuilt, false, "the ring is genuinely incomplete at exit");
        SmokeChecks.ExpectAbove(partial.GetChildCount(), 0, "the real owned partial wreck nodes");
        GD.Print($"RING ABORT: incomplete seed={partial.Seed}, owned children={partial.GetChildCount()}");
        SmokeChecks.Pass(this);
    }

    internal static async Task<WreckBody> WaitForPartial(SceneTree tree, RingField ring)
    {
        while (ring.IsBuilding)
        {
            var partial = ring.GetChildren().OfType<WreckBody>().FirstOrDefault(body =>
                !ring.Bodies.Contains(body) && body.GetChildren().OfType<CollisionShape3D>().Any());
            if (partial is not null)
            {
                return partial;
            }

            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        throw new InvalidOperationException("The check never observed a partially constructed owned wreck.");
    }
}
