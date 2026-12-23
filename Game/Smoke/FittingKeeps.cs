using System.Collections.Generic;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The checks that a fitting keeps what its plain box had, drawn as a model or as that box: its twin on the material
/// overlay has the colour of its stream and its own mesh, and the marks a fire and the ring leave on a part are drawn
/// over it.
/// </summary>
public static class FittingKeeps
{
    private static readonly PartMark[] Worn = [PartMark.Scorched, PartMark.Pitted, PartMark.IceCrust];

    public static void Expect(ShipView ship, IEnumerable<Part> parts)
    {
        var overlay = new MaterialOverlay(DataFiles.Load<SortingRules>("sorting.json").Catalog);
        foreach (var part in parts)
        {
            ExpectPaint(ship.Bodies.Of(part.Id), part, overlay);
            ExpectMarks(ship, part);
        }
    }

    private static void ExpectPaint(Node body, Part part, MaterialOverlay overlay)
    {
        var colour = overlay.ColourOf(MaterialOverlay.Shows(part));
        var twin = PartNodes.OverlayOf(body, part.Id);
        var paint = ((StandardMaterial3D)twin.MaterialOverride).AlbedoColor;
        SmokeChecks.ExpectEqual(paint, Color.Color8(colour.R, colour.G, colour.B), $"the paint of {part.Id}");
        SmokeChecks.ExpectEqual(twin.Mesh, PartNodes.MeshOf(body, part.Id).Mesh, $"the mesh of {part.Id}'s twin");
    }

    // The part is given the marks as a slice would redraw it, so the marks reach the mesh the part wears.
    private static void ExpectMarks(ShipView ship, Part part)
    {
        var body = ship.Bodies.Of(part.Id);
        var worn = part with { Marks = Worn };
        PartNodes.Reshape(body, worn, ship.Looks.For(worn));
        var drawn = MarkPasses.Drawn(PartNodes.MeshOf(body, part.Id).MaterialOverlay);
        SmokeChecks.ExpectEqual(string.Join(' ', drawn), string.Join(' ', Worn), $"the marks drawn over {part.Id}");
    }
}
