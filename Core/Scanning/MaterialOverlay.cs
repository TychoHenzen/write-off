using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Scanning;

/// <summary>
/// The scanner's material overlay: it paints each part in the colour <c>Data/sorting.json</c> gives the part's main
/// material.
/// </summary>
public sealed class MaterialOverlay
{
    private readonly Dictionary<Material, Rgb> _colours;

    public MaterialOverlay(IEnumerable<MaterialListing> catalog) =>
        _colours = catalog.ToDictionary(entry => new Material(entry.Id), ColourOf);

    /// <summary>The listed materials, in the catalog's order.</summary>
    public IReadOnlyList<Material> Materials => _colours.Keys.ToList();

    // ASSUMPTION: the overlay paints each part, not each piece: a piece still on the ship holds every material. A
    // compound part, such as a wall panel, shows its main material alone, so it looks the same as a pure one.

    /// <summary>The material <paramref name="part"/> is painted as: the one it holds most of by mass.</summary>
    public static Material Shows(Part part) => Assay.Of(part.Composition, part.Contamination).Main;

    /// <summary>The colour <paramref name="material"/> is painted.</summary>
    public Rgb ColourOf(Material material) => _colours[material];

    private static Rgb ColourOf(MaterialListing entry) =>
        Rgb.Parse(entry.Colour)
        ?? throw new ArgumentException($"{entry.Id}'s colour \"{entry.Colour}\" is not #rrggbb.", nameof(entry));
}
