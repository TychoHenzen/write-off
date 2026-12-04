using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// The tow beams: one from the nearest emitter to each loose piece the tractor beams carry back. The beams come from a
/// pool, so a frame adds a node only when more pieces are out than ever before.
/// </summary>
public sealed class TowBeams
{
    private readonly List<MeshInstance3D> _pool = [];
    private readonly Node3D _parent;
    private readonly Mesh _mesh;

    /// <summary>Tow beams drawn with <paramref name="mesh"/>, under <paramref name="parent"/>.</summary>
    public TowBeams(Node3D parent, Mesh mesh)
    {
        _parent = parent;
        _mesh = mesh;
    }

    /// <summary>
    /// Shows a beam from the nearest of <paramref name="emitters"/> to each of <paramref name="pieces"/>, both in the
    /// parent's frame, and hides the rest.
    /// </summary>
    public void Show(IReadOnlyList<Vector3> pieces, IReadOnlyList<Node3D> emitters)
    {
        for (var index = 0; index < pieces.Count; index++)
        {
            var piece = pieces[index];
            var from = emitters.Select(emitter => emitter.Position).MinBy(head => head.DistanceSquaredTo(piece));
            var beam = Beam(index);
            BeamLines.Run(beam, from, piece);
            beam.Visible = true;
        }

        foreach (var spare in _pool.Skip(pieces.Count))
        {
            spare.Visible = false;
        }
    }

    private MeshInstance3D Beam(int index)
    {
        if (index < _pool.Count)
        {
            return _pool[index];
        }

        var beam = new MeshInstance3D
        {
            Name = "TowBeam",
            Mesh = _mesh,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        _parent.AddChild(beam);
        _pool.Add(beam);
        return beam;
    }
}
