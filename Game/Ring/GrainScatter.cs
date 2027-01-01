using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ring;

/// <summary>Draws the grains of one kind as one multi-mesh, however many there are.</summary>
public static class GrainScatter
{
    public static async Task<MultiMeshInstance3D> Of(IReadOnlyList<Grain> grains, Mesh mesh, RingFrameBudget budget)
    {
        var many = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = mesh };
        many.InstanceCount = grains.Count;
        for (var number = 0; number < grains.Count; number++)
        {
            var grain = grains[number];
            var basis = new Basis(grain.Turn.ToGodot()) * Basis.FromScale(grain.Size.ToGodot());
            many.SetInstanceTransform(number, new Transform3D(basis, grain.Position.ToGodot()));
            await budget.Checkpoint();
        }

        return new MultiMeshInstance3D { Multimesh = many };
    }
}
