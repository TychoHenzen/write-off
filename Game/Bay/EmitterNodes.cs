using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>The nodes of one tractor beam emitter, placed in the bay's frame.</summary>
public static class EmitterNodes
{
    private const string BeamNode = "Beam";

    /// <summary>
    /// A copy of <paramref name="scene"/> with its head where <paramref name="arm"/> holds it, turned toward
    /// <paramref name="toward"/>, and its arm reaching back to its foot. Its beam is off until <see cref="Aim"/> runs
    /// it.
    /// </summary>
    public static Node3D Stand(PackedScene scene, EmitterArm arm, Vector3 toward)
    {
        var head = arm.Head.ToGodot();
        var emitter = scene.Instantiate<Node3D>();
        emitter.Position = head;
        emitter.GetNode<Node3D>("Mount").Basis = BeamLines.Over(head - arm.Foot.ToGodot());
        emitter.GetNode<Node3D>("Head").Basis = BeamLines.Along(toward - head);
        emitter.GetNode<Node3D>(BeamNode).Visible = false;
        return emitter;
    }

    /// <summary>
    /// <see cref="Stand"/> for each of <paramref name="arms"/>, named Emitter1, Emitter2 and so on in the arms' order.
    /// </summary>
    public static List<Node3D> Row(PackedScene scene, IReadOnlyList<EmitterArm> arms, Vector3 toward) =>
        [.. arms.Select((arm, index) => Named(Stand(scene, arm, toward), index + 1))];

    /// <summary>
    /// Turns the head of <paramref name="emitter"/> toward <paramref name="to"/>, a point in its parent's frame, and
    /// runs its beam there. A point on the head itself leaves the beam off, since there is no line to run it along.
    /// </summary>
    public static void Aim(Node3D emitter, Vector3 to)
    {
        var line = to - emitter.Position;
        var beam = emitter.GetNode<GeometryInstance3D>(BeamNode);
        beam.Visible = !line.IsZeroApprox();
        if (beam.Visible)
        {
            emitter.GetNode<Node3D>("Head").Basis = BeamLines.Along(line);
            BeamLines.Run(beam, Vector3.Zero, line);
        }
    }

    private static Node3D Named(Node3D emitter, int number)
    {
        emitter.Name = $"Emitter{number}";
        return emitter;
    }
}
