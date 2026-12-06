using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using Stream = WriteOff.Core.Materials.Material;

namespace WriteOff.Game.Ship;

/// <summary>
/// How the ship's parts are drawn: a part wears its look's material, or the surface of its main material stream, or
/// of its kind when the stream has none, and may be drawn as a model in place of its box. Each stream has one flat
/// paint for the material overlay, so a ship of any size shares a handful of materials.
/// </summary>
public sealed class PartLooks
{
    private readonly PartPalette _palette;
    private readonly Dictionary<Stream, StandardMaterial3D> _paints;

    public PartLooks(PartPalette palette, MaterialOverlay overlay)
    {
        _palette = palette;
        _paints = overlay.Materials.ToDictionary(stream => stream, stream => Paint(overlay.ColourOf(stream)));
    }

    public PartLook For(Part part)
    {
        var stream = MaterialOverlay.Shows(part);
        return new PartLook(_palette.Surface(part, stream), _paints[stream], _palette.Model(part));
    }

    // ASSUMPTION: unshaded, so a part in the bay's shadow still shows its stream's colour true.
    private static StandardMaterial3D Paint(Core.Materials.Rgb colour) => new StandardMaterial3D
    {
        AlbedoColor = Color.Color8(colour.R, colour.G, colour.B),
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
    };
}
