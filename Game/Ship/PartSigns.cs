using System;
using System.Linq;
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
    private const float LidPixelSize = 0.0025f;
    private const float OnWallPixelSize = 0.004f;
    private const int FontSize = 64;
    private const int OutlineSize = 16;

    /// <summary>
    /// Adds the part's signs under <paramref name="mesh"/>, which already shows the part. A sign with a width is a
    /// screen's words: they take their place and wrap width from the screen of the part's model.
    /// </summary>
    public static void Add(MeshInstance3D mesh, Part part, PartLook look)
    {
        var screen = look.Model is null || mesh.Mesh is not { } shown ? null : ModelScreen.Of(shown);
        foreach (var sign in part.Signs.Where(sign => sign.Facing != SignFacing.Stored))
        {
            var label = Create(sign, screen);
            label.Visible = sign.ShownOn(part);
            mesh.AddChild(label);
        }
    }

    /// <summary>
    /// Shows the signs of <paramref name="part"/> that its power now lets show, on the labels
    /// <see cref="Add"/> put under <paramref name="mesh"/>, in the order of the part's signs.
    /// </summary>
    public static void Relight(MeshInstance3D mesh, Part part)
    {
        var shown = part.Signs.Where(sign => sign.Facing != SignFacing.Stored).ToList();
        var labels = mesh.GetChildren().OfType<Label3D>().ToList();
        for (var at = 0; at < labels.Count && at < shown.Count; at++)
        {
            labels[at].Visible = shown[at].ShownOn(part);
        }
    }

    private static Label3D Create(PartSign sign, Aabb? screen)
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
        return sign.Width > 0 ? ScreenNote.Place(label, screen ?? Boxed(sign)) : label;
    }

    // A part drawn as a plain box has no screen, so its words sit in a square as wide as the sign, centred on it.
    private static Aabb Boxed(PartSign sign) =>
        new(sign.At.ToGodot() - new Vector3(sign.Width / 2, sign.Width / 2, 0), new Vector3(sign.Width, sign.Width, 0));

    // A label's own +X runs along its words and its +Z out of the face it is read from.
    private static Basis BasisOf(SignFacing facing) => facing switch
    {
        SignFacing.Fore => new Basis(Vector3.Up, MathF.PI),
        SignFacing.Topside => new Basis(Vector3.Back, Vector3.Right, Vector3.Up),
        SignFacing.Underside or SignFacing.Lid => new Basis(Vector3.Forward, Vector3.Right, Vector3.Down),
        _ => Basis.Identity,
    };

    private static float PixelSizeOf(SignFacing facing) => facing switch
    {
        SignFacing.Up => OverRoofPixelSize,
        SignFacing.Topside or SignFacing.Underside => StencilPixelSize,
        SignFacing.Lid => LidPixelSize,
        SignFacing.Tag => TagPixelSize,
        _ => OnWallPixelSize,
    };
}
