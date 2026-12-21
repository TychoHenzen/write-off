using System.Collections.Generic;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>
/// How a wreck shows the parts a hit crushed: pressed flat along the way they were hit, about their own middle, and
/// drawn charred over the ice and soot the ring left on them. It keeps each flattening, so the hull that takes the
/// towed body's place in the berth can show the same parts flat, and a hard tow stays visible once the wreck docks.
/// </summary>
public sealed class CrushedLook
{
    private readonly Material _charred;
    private readonly float _thickness;
    private readonly Dictionary<PartId, Transform3D> _flattened = [];

    /// <param name="charred">What a crushed part is drawn with.</param>
    /// <param name="thickness">The share of its thickness that a crushed part keeps.</param>
    public CrushedLook(Material charred, float thickness)
    {
        _charred = charred;
        _thickness = thickness;
    }

    /// <summary>
    /// Presses <paramref name="part"/> flat on <paramref name="body"/>, along <paramref name="normal"/>, the way the
    /// hit came, both in the body's frame.
    /// </summary>
    public void Flatten(Node body, WreckPart part, Vector3 normal)
    {
        // A part cut off in the field has no mesh left to press flat.
        if (PartNodes.FindMesh(body, part.Id) is not { } mesh)
        {
            return;
        }

        var slack = 1 - _thickness;
        var flat = new Basis(
            Vector3.Right - (slack * normal.X * normal),
            Vector3.Up - (slack * normal.Y * normal),
            Vector3.Back - (slack * normal.Z * normal));
        var middle = part.Space.Center.ToGodot();
        _flattened[part.Id] = new Transform3D(flat, middle - (flat * middle));
        Draw(mesh, _flattened[part.Id]);
    }

    /// <summary>
    /// Presses flat the parts of <paramref name="ship"/> that were crushed, in the pose they had on the towed body.
    /// </summary>
    public void Show(ShipView ship)
    {
        foreach (var (part, flat) in _flattened)
        {
            Draw(PartNodes.MeshOf(ship.Bodies.Of(part), part), flat);
        }
    }

    /// <summary>Each crushed part and the transform that draws it flat, which a save keeps.</summary>
    public IReadOnlyDictionary<PartId, Transform3D> Flattened => _flattened;

    /// <summary>Whether <paramref name="mesh"/> still shows crushed.</summary>
    public bool Shows(MeshInstance3D mesh) => mesh.MaterialOverride == _charred;

    /// <summary>Takes back a flattening of a save, to be shown.</summary>
    public void Restore(PartId part, Transform3D flat) => _flattened[part] = flat;

    /// <summary>Presses flat the meshes <paramref name="body"/> has of the parts that were crushed.</summary>
    public void ShowOn(Node body)
    {
        foreach (var (part, flat) in _flattened)
        {
            if (PartNodes.FindMesh(body, part) is { } mesh)
            {
                Draw(mesh, flat);
            }
        }
    }

    private void Draw(MeshInstance3D mesh, Transform3D flat)
    {
        mesh.Transform = flat;
        mesh.MaterialOverride = _charred;
        mesh.MaterialOverlay = null;
    }
}
