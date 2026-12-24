using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Welds a canopy to the roof it stands on: the slabs that pass through the roof, the front window, the side windows
/// and the low back, are joined to the roof slabs along the line where they cross it.
/// </summary>
internal static class CanopySeat
{
    public static void Weld(Skinning ctx, Place place)
    {
        var (box, roof) = (place.Box, place.Roof);
        var front = Crossing(box, roof);
        var lines = new[]
        {
            ("front-window", new Vector3(box.Left, 0, front), new Vector3(box.Right, 0, front)),
            ("back-low", new Vector3(box.Left, 0, box.Back), new Vector3(box.Right, 0, box.Back)),
            ("left-window", new Vector3(box.Left, 0, front), new Vector3(box.Left, 0, box.Back)),
            ("right-window", new Vector3(box.Right, 0, front), new Vector3(box.Right, 0, box.Back)),
        };
        foreach (var (name, from, to) in lines)
        {
            foreach (var piece in roof.Under(from, to))
            {
                var id = $"{place.Prefix}-{name}";
                SkinBolts.Weld(ctx, new SkinBolts.Seam(id, piece.Slab, piece.From, piece.To));
            }
        }
    }

    /// <summary>A canopy on a roof: the start of its slabs' ids, its block and the roof under it.</summary>
    public readonly record struct Place(string Prefix, CanopyBox Box, SkinRoof Roof);

    // Where along the ship the sloped front passes through the roof.
    private static float Crossing(CanopyBox box, SkinRoof roof)
    {
        var (near, far) = (box.Front, box.Crest);
        for (var step = 0; step < 24; step++)
        {
            var middle = (near + far) / 2;
            var below = box.Floor + ((middle - box.Front) * (box.Top - box.Floor) / box.Rake) < roof.At(middle);
            (near, far) = below ? (middle, far) : (near, middle);
        }

        return (near + far) / 2;
    }
}
