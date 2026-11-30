using System;
using System.Collections.Generic;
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
