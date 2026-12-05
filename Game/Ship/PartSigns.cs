using System;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>Paints a part's signs under its mesh, on the hull layer, so they move with the part.</summary>
public static class PartSigns
{
    // A room's name floats large enough to read from across the bay; a name over a door fits the wall above it.
    private const float OverRoofPixelSize = 0.012f;
    private const float OverDoorPixelSize = 0.004f;
    private const int FontSize = 64;
    private const int OutlineSize = 16;

    public static void Add(MeshInstance3D mesh, Part part)
    {
        foreach (var sign in part.Signs)
        {
            mesh.AddChild(Create(sign));
        }
    }

    private static Label3D Create(PartSign sign)
    {
        var over = sign.Facing == SignFacing.Up;
        return new Label3D
        {
            Text = sign.Text,
            Position = sign.At.ToGodot(),
            Rotation = new Vector3(0, sign.Facing == SignFacing.Fore ? MathF.PI : 0, 0),
            Billboard = over ? BaseMaterial3D.BillboardModeEnum.Enabled : BaseMaterial3D.BillboardModeEnum.Disabled,
            DoubleSided = over,
            PixelSize = over ? OverRoofPixelSize : OverDoorPixelSize,
            FontSize = FontSize,
            OutlineSize = OutlineSize,
            Layers = RenderLayers.Only(RenderLayers.Hull),
        };
    }
}
