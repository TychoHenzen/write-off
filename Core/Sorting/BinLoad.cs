using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>The pieces in one bin, weighed for the bin's material.</summary>
internal sealed class BinLoad
{
    private readonly IReadOnlyList<Piece> _pieces;
    private readonly Material _material;
    private readonly double _stream;

    /// <param name="pieces">The pieces in the bin, at least one.</param>
    /// <param name="material">The stream the bin takes.</param>
    public BinLoad(IReadOnlyList<Piece> pieces, Material material)
    {
        _pieces = pieces;
        _material = material;
        _stream = pieces.Sum(piece => piece.Assay.MassOf(material));
        Total = pieces.Sum(piece => piece.Assay.Total);
    }

    /// <summary>Everything in the bin, in kg.</summary>
    public double Total { get; }

    /// <summary>The share of the bin's mass that is its material, from 0 to 1.</summary>
    public double Purity => _stream / Total;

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
