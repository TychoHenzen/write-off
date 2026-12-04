using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using Rgb = WriteOff.Core.Materials.Rgb;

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

    /// <summary>
    /// The box the player sees, which casts no shadow. A bin's box takes its stream's colour on
    /// <paramref name="overlay"/>, so each bin stands apart from its neighbours and matches the pieces it takes.
    /// </summary>
    public static MeshInstance3D Box(DropPoint point, Material material, MaterialOverlay overlay)
    {
        var look = point.Kind == DropKind.Bin ? Tinted(material, overlay.ColourOf(point.Material)) : material;
        var mesh = new BoxMesh { Size = point.Size.ToGodot(), Material = look };
        return new MeshInstance3D
        {
            Name = $"{point.Id}_box",
            Position = point.Center.ToGodot(),
            Mesh = mesh,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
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

    // A copy of the box material in the stream's colour, at the material's own opacity, so the box stays see-through.
    private static Material Tinted(Material material, Rgb colour)
    {
        if (material.Duplicate() is not BaseMaterial3D tinted)
        {
            return material;
        }

        tinted.AlbedoColor = new Color(Color.Color8(colour.R, colour.G, colour.B), tinted.AlbedoColor.A);
        return tinted;
    }
}
