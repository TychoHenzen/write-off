using System;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The objects that stand for stock in store: a crate for a stored part, which sits on the parts rack's pallet, and a
/// slab for a lot of plates, which lies in a bin or the chute. A bin's slab takes its stream's colour on
/// <paramref name="overlay"/>, as the bin's box does, and the chute's takes <paramref name="plate"/> as it is.
/// </summary>
public sealed class StoredObjects(Material crate, Material plate, MaterialOverlay overlay)
{
    // The top of the rack's pallet above its box floor: the pallet's 0.23 m grown to fill the box (ModelFit.Upright).
    private const float PalletTop = 0.96f;

    // The inside floor of a bin's skip above its box floor, and how thick one slab of plates is, in metres.
    private const float SkipFloor = 0.35f;
    private const float SlabThickness = 0.25f;

    /// <summary>
    /// The object for the <paramref name="index"/>th lot <paramref name="lot"/> in <paramref name="point"/>, or null
    /// for a drop point that keeps no stock to look at.
    /// </summary>
    public MeshInstance3D? Of(DropPoint point, StockLot lot, int index) =>
        point.Kind switch
        {
            DropKind.PartsRack => Crate(point, lot, index),
            DropKind.Bin or DropKind.MixedChute => Slab(point, lot, index),
            _ => null,
        };

    // A stored part is a crate that grows with its mass, set on the pallet in rows of three, and stacked after nine.
    private MeshInstance3D Crate(DropPoint point, StockLot lot, int index)
    {
        var edge = Math.Clamp(0.25f * MathF.Cbrt((float)lot.Kilograms), 0.4f, 1.8f);
        var size = point.Size.ToGodot();
        var row = new Vector3(1 + (2 * (index % 3)), 0, 1 + (2 * (index / 3 % 3)));
        var at = point.Center.ToGodot() - (size / 2) + row;
        at.Y += PalletTop + (edge / 2) + (1.9f * (index / 9));
        var box = Named(point, index, new BoxMesh { Size = Vector3.One * edge, Material = crate });
        box.Position = at;
        return box;
    }

    // A lot of plates is a slab on the skip's floor, wider as the lot is heavier, and each lot lies on the one before.
    private MeshInstance3D Slab(DropPoint point, StockLot lot, int index)
    {
        var size = point.Size.ToGodot();
        var width = Math.Min(1.2f + (0.35f * MathF.Cbrt((float)lot.Kilograms)), size.X * 0.4f);
        var floor = point.Center.ToGodot() - new Vector3(0, size.Y / 2, 0);
        var at = floor + new Vector3(0, SkipFloor + ((index + 0.5f) * SlabThickness), 0);
        var slab = new BoxMesh { Size = new Vector3(width, SlabThickness, width * 0.7f), Material = Tinted(point) };
        var plates = Named(point, index, slab);
        plates.Position = at;
        return plates;
    }

    private static MeshInstance3D Named(DropPoint point, int index, Mesh mesh) =>
        new() { Name = $"{point.Id}_stored_{index}", Mesh = mesh };

    private Material Tinted(DropPoint point)
    {
        if (point.Kind != DropKind.Bin || plate.Duplicate() is not BaseMaterial3D tinted)
        {
            return plate;
        }

        var colour = overlay.ColourOf(point.Material);
        tinted.AlbedoColor = Color.Color8(colour.R, colour.G, colour.B);
        return tinted;
    }
}
