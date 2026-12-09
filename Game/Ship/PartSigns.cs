using System;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>Paints a part's signs under its mesh, on the hull layer, so they move with the part.</summary>
public static class PartSigns
{
    // A room's name floats large enough to read from across the bay, and a pipe's stencil from under the ship; a
    // fitting's mark reads from a few metres off; a sign on a wall fits it; a screen's words read from across its room
    // and wrap inside its edges.
    private const float OverRoofPixelSize = 0.012f;
    private const float StencilPixelSize = 0.01f;
    private const float TagPixelSize = 0.008f;
    private const float OnWallPixelSize = 0.004f;
    private const float ScreenPixelSize = 0.0012f;
    private const float ScreenFill = 0.9f;
    private const int FontSize = 64;
    private const int OutlineSize = 16;
    private const int ScreenOutlineSize = 6;

    public static void Add(MeshInstance3D mesh, Part part)
    {
        foreach (var sign in part.Signs)
        {
            mesh.AddChild(Create(sign));
        }
    }

    private static Label3D Create(PartSign sign)
    {
        var turns = sign.Facing is SignFacing.Up or SignFacing.Tag;
        var label = new Label3D
        {
            Text = sign.Text,
            Transform = new Transform3D(BasisOf(sign.Facing), sign.At.ToGodot()),
            Billboard = turns ? BaseMaterial3D.BillboardModeEnum.Enabled : BaseMaterial3D.BillboardModeEnum.Disabled,
            DoubleSided = turns,
            PixelSize = PixelSizeOf(sign.Facing),
            FontSize = FontSize,
            OutlineSize = OutlineSize,
            Layers = RenderLayers.Only(RenderLayers.Hull),
        };
        return sign.Width > 0 ? OnScreen(label, sign.Width) : label;
    }

    private static Label3D OnScreen(Label3D label, float width)
    {
        label.PixelSize = ScreenPixelSize;
        label.OutlineSize = ScreenOutlineSize;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.AutowrapTrimFlags = 0;
        label.Width = width * ScreenFill / ScreenPixelSize;
        label.HorizontalAlignment = HorizontalAlignment.Left;

        // Left-aligned words start at the label's middle, so the block moves back by half its width to sit centred.
        label.Offset = new Vector2(-label.Width / 2, 0);
        return label;
    }

    // A label's own +X runs along its words and its +Z out of the face it is read from.
    private static Basis BasisOf(SignFacing facing) => facing switch
    {
        SignFacing.Fore => new Basis(Vector3.Up, MathF.PI),
        SignFacing.Topside => new Basis(Vector3.Back, Vector3.Right, Vector3.Up),
        SignFacing.Underside => new Basis(Vector3.Forward, Vector3.Right, Vector3.Down),
        _ => Basis.Identity,
    };

    private static float PixelSizeOf(SignFacing facing) => facing switch
    {
        SignFacing.Up => OverRoofPixelSize,
        SignFacing.Topside or SignFacing.Underside => StencilPixelSize,
        SignFacing.Tag => TagPixelSize,
        _ => OnWallPixelSize,
    };
}
