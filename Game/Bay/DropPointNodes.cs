using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>The nodes of one drop point, placed in the bay's frame.</summary>
public static class DropPointNodes
{
    // How far above the box the sign's bottom line sits, in metres.
    private const float SignGap = 0.5f;

    // About half a metre a line: legible from across the bay.
    private const float SignPixelSize = 0.01f;
    private const int SignFontSize = 48;
    private const int SignOutlineSize = 12;

    /// <summary>
    /// A field over the box that replaces the damping of any body whose centre is in it, so a piece thrown in slows
    /// to rest inside rather than drifting through.
    /// </summary>
    public static Area3D Field(DropPoint point, CatchField catchField)
    {
        var field = new Area3D
        {
            Name = point.Id,
            Position = point.Center.ToGodot(),
            LinearDampSpaceOverride = Area3D.SpaceOverride.Replace,
            LinearDamp = catchField.LinearDamp,
            AngularDampSpaceOverride = Area3D.SpaceOverride.Replace,
            AngularDamp = catchField.AngularDamp,
        };
        field.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = point.Size.ToGodot() } });
        return field;
    }

    /// <summary>The box the player sees, which casts no shadow.</summary>
    public static MeshInstance3D Box(DropPoint point, Material material)
    {
        var mesh = new BoxMesh { Size = point.Size.ToGodot(), Material = material };
        return new MeshInstance3D
        {
            Name = $"{point.Id}_box",
            Position = point.Center.ToGodot(),
            Mesh = mesh,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
    }

    /// <summary>
    /// The model that stands in the box, grown evenly until it meets the box and resting on its floor. It is an empty
    /// node when the drop point's kind has no model or the model's files are missing.
    /// </summary>
    public static MeshInstance3D Model(DropPoint point, DropPointArt art)
    {
        var model = art.Model(point.Kind);
        var node = new MeshInstance3D
        {
            Name = $"{point.Id}_model",
            Mesh = model?.Mesh,
            MaterialOverride = model?.Skin,
        };
        if (model is not null)
        {
            node.Transform = ModelFit.Upright(model.Mesh.GetAabb().ToNumerics(), point.Box).ToGodot();
        }

        return node;
    }

    /// <summary>A sign above the box that always faces the camera and grows upwards as lines are added.</summary>
    public static Label3D Sign(DropPoint point)
    {
        var above = Vector3.Up * ((point.Size.Y / 2) + SignGap);
        return new Label3D
        {
            Name = $"{point.Id}_sign",
            Position = point.Center.ToGodot() + above,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            VerticalAlignment = VerticalAlignment.Bottom,
            PixelSize = SignPixelSize,
            FontSize = SignFontSize,
            OutlineSize = SignOutlineSize,
            Text = point.Title,
        };
    }
}
