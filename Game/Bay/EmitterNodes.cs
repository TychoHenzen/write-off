using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>The nodes of one tractor beam emitter, placed in the bay's frame.</summary>
public static class EmitterNodes
{
    /// <summary>
    /// A copy of <paramref name="scene"/> with its head where <paramref name="arm"/> holds it, its beam running to
    /// <paramref name="hold"/>, and its arm reaching back to its foot.
    /// </summary>
    public static Node3D Stand(PackedScene scene, EmitterArm arm, Vector3 hold)
    {
        var head = arm.Head.ToGodot();
        var emitter = scene.Instantiate<Node3D>();
        emitter.Position = head;
        emitter.GetNode<Node3D>("Mount").Basis = BeamLines.Over(head - arm.Foot.ToGodot());
        emitter.GetNode<Node3D>("Head").Basis = BeamLines.Along(hold - head);
        BeamLines.Run(emitter.GetNode<GeometryInstance3D>("Beam"), Vector3.Zero, hold - head);
        return emitter;
    }
}
