using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The scanner's structure overlay: a marker on every joint, coloured by joint kind. Markers draw on their own render
/// layer, so the scanner visor shows or hides all of them by changing what the camera sees.
/// </summary>
public partial class StructureOverlay : Node
{
    /// <summary>The group every joint marker joins.</summary>
    public const string MarkerGroup = "joint_markers";

    private readonly Dictionary<JointId, MeshInstance3D> _markers = [];

    [Export]
    public Mesh MarkerMesh { get; set; } = null!;

    [Export]
    public Material WeldMaterial { get; set; } = null!;

    [Export]
    public Material BoltMaterial { get; set; } = null!;

    [Export]
    public Material ClipMaterial { get; set; } = null!;

    /// <summary>Adds a marker for each joint to <paramref name="body"/>, so the markers move with it.</summary>
    public void Mark(Node3D body, IEnumerable<Joint> joints)
    {
        foreach (var joint in joints)
        {
            var marker = new MeshInstance3D
            {
                Name = $"joint-{joint.Id}",
                Mesh = MarkerMesh,
                MaterialOverride = MaterialFor(joint.Kind),
                Position = joint.Position.ToGodot(),
                Layers = RenderLayers.Only(RenderLayers.StructureOverlay),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            };
            body.AddChild(marker);
            marker.AddToGroup(MarkerGroup);
            _markers[joint.Id] = marker;
        }
    }

    /// <summary>
    /// Forgets every marker but those on <paramref name="kept"/>, which stay in play and still carry theirs.
    /// </summary>
    public void Forget(IReadOnlyCollection<RigidBody3D> kept)
    {
        var gone = _markers.Where(entry => entry.Value.GetParent() is not RigidBody3D body || !kept.Contains(body));
        gone.Select(entry => entry.Key).ToList().ForEach(joint => _markers.Remove(joint));
    }

    /// <summary>Forgets the markers on <paramref name="gone"/>, the bodies that leave play with them.</summary>
    public void ForgetOn(IReadOnlyCollection<RigidBody3D> gone)
    {
        var lost = _markers.Where(entry => entry.Value.GetParent() is RigidBody3D body && gone.Contains(body));
        lost.Select(entry => entry.Key).ToList().ForEach(joint => _markers.Remove(joint));
    }

    /// <summary>Removes the marker of a joint that has been undone.</summary>
    public void Unmark(JointId joint)
    {
        if (_markers.Remove(joint, out var marker))
        {
            marker.RemoveFromGroup(MarkerGroup);
            marker.QueueFree();
        }
    }

    /// <summary>
    /// Moves the markers of <paramref name="joints"/> onto <paramref name="body"/>, so they move with it.
    /// </summary>
    public void Carry(IEnumerable<JointId> joints, Node3D body)
    {
        foreach (var joint in joints)
        {
            _markers[joint].Reparent(body);
        }
    }

    private Material MaterialFor(JointKind kind) => kind switch
    {
        JointKind.Weld => WeldMaterial,
        JointKind.Bolt => BoltMaterial,
        JointKind.Clip => ClipMaterial,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown joint kind."),
    };
}
