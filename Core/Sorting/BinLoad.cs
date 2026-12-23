using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>What one bin holds, weighed for the bin's material. Stripped material is all of it.</summary>
internal sealed class BinLoad
{
    private readonly IReadOnlyList<Piece> _pieces;
    private readonly Material _material;
    private readonly double _stream;

    /// <param name="contents">What the bin holds: at least a piece, or some stripped material.</param>
    /// <param name="material">The stream the bin takes.</param>
    public BinLoad(BinContents contents, Material material)
    {
        _pieces = contents.Pieces;
        _material = material;
        _stream = contents.Stripped + contents.Shredded.Metal + _pieces.Sum(piece => piece.Assay.MassOf(material));
        Total = contents.Stripped + contents.Shredded.Total + _pieces.Sum(piece => piece.Assay.Total);
    }

    /// <summary>Everything in the bin, in kg.</summary>
    public double Total { get; }

    /// <summary>The share of the bin's mass that is its material, from 0 to 1.</summary>
    public double Purity => _stream / Total;

    /// <summary>
    /// The mass the bin's price does not pay for, in kg: what tearing took off the scrap value of each torn part's
    /// materials, as mass at the price of the material.
    /// </summary>
    public double Torn(PriceList prices) => _pieces.SelectMany(piece => piece.Parts).Sum(part =>
        part.Composition.Sum(entry => entry.Mass * (1 - prices.Kept(entry.Material, part.TearDamage))));

    /// <summary>
    /// The impure piece whose removal would leave the purest bin, or null when every piece is pure. Taking out the
    /// only piece leaves an empty bin, which counts as pure. Of two equal ones, the first by name wins.
    /// </summary>
    public Piece? Worst() =>
        // ASSUMPTION: the worst piece is the one whose removal helps the grade most, not the least pure one.
        _pieces.Where(piece => piece.Assay.Purity(_material) < 1)
            .OrderByDescending(PurityWithout)
            .ThenBy(piece => piece.Name, StringComparer.Ordinal)
            .FirstOrDefault();

    private double PurityWithout(Piece piece)
    {
        var rest = Total - piece.Assay.Total;
        return rest > 0 ? (_stream - piece.Assay.MassOf(_material)) / rest : 1;
    }
}
