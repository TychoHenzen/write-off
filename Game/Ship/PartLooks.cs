using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using Stream = WriteOff.Core.Materials.Material;

namespace WriteOff.Game.Ship;

/// <summary>
/// How the ship's parts are drawn: a part wears its look's material, or the surface of its main material stream, or
/// of its kind when the stream has none, and may be drawn as a model in place of its box. A component off the strip
/// bench wears its stream's colour instead of its kind's surface. Each stream has one flat paint for the material
/// overlay and one lit one for components, so a ship of any size shares a handful of materials.
/// </summary>
public sealed class PartLooks
{
    private readonly PartPalette _palette;
    private readonly Dictionary<Stream, StandardMaterial3D> _paints;
    private readonly Dictionary<Stream, StandardMaterial3D> _solids;

    public PartLooks(PartPalette palette, MaterialOverlay overlay)
    {
        _palette = palette;

        // ASSUMPTION: unshaded, so a part in the bay's shadow still shows its stream's colour true.
        _paints = Paints(overlay, BaseMaterial3D.ShadingModeEnum.Unshaded);
        _solids = Paints(overlay, BaseMaterial3D.ShadingModeEnum.PerPixel);
    }

    public PartLook For(Part part)
    {
        var stream = MaterialOverlay.Shows(part);
        var model = _palette.Model(part);
        var (surface, mark) = (Surface(part, stream), model is { BearsMarks: false } ? null : _palette.Mark(part));
        return new PartLook(surface, _paints[stream], model, mark, _palette.Melted(part), _palette.Leak(part));
    }

    private static Dictionary<Stream, StandardMaterial3D> Paints(
        MaterialOverlay overlay, BaseMaterial3D.ShadingModeEnum shading) =>
        overlay.Materials.ToDictionary(stream => stream, stream => Paint(overlay.ColourOf(stream), shading));

    private static StandardMaterial3D Paint(Core.Materials.Rgb colour, BaseMaterial3D.ShadingModeEnum shading) =>
        new StandardMaterial3D { AlbedoColor = Color.Color8(colour.R, colour.G, colour.B), ShadingMode = shading };

    // A bench component is one material, and its kind's graybox would not say which: two of them would look the same.
    private Material Surface(Part part, Stream stream) => part.StrippedFrom is null
        ? _palette.Surface(part, stream)
        : _palette.StreamSurface(stream) ?? _solids[stream];
}
