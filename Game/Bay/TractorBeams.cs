using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// The cluster of tractor beams round the work area. Each node under it is one emitter, and the emitter's Beam node is
/// its beam, drawn with a mesh one metre long along Y.
/// </summary>
public partial class TractorBeams : Node3D
{
    public IReadOnlyList<Node3D> Emitters => GetChildren().OfType<Node3D>().ToList();

    /// <summary>Runs each emitter's beam from the emitter to <paramref name="target"/>, in the world frame.</summary>
    public void Aim(Vector3 target)
    {
        foreach (var emitter in Emitters)
        {
            Stretch(emitter.GetNode<Node3D>("Beam"), emitter.ToLocal(target));
        }
    }

    // Stretches the beam's Y axis to the length of the line to its end, then turns that axis onto the line.
    private static void Stretch(Node3D beam, Vector3 end)
    {
        var turn = new Basis(new Quaternion(Vector3.Up, end.Normalized()));
        beam.Transform = new Transform3D(turn * Basis.FromScale(new Vector3(1, end.Length(), 1)), end / 2);
    }
}
