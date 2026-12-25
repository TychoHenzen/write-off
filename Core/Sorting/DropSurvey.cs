using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// Works out what each drop point holds from the free pieces noted in it. A piece is in a drop point when its centre
/// of mass is in the box. A report is built again only when a piece comes into or leaves its box, or when what it reads
/// besides the pieces changes: the tanks, the bench's work, and the shredder's stock for a bin.
/// </summary>
public sealed class DropSurvey
{
    private readonly IReadOnlyList<DropPoint> _points;
    private readonly ReportBuilder _builder;
    private readonly BoxedPieces _noted;
    private readonly DropReport?[] _byPoint;
    private readonly int _benchAt;
    private readonly int _hopperAt;
    private IReadOnlyList<DropReport>? _reports;

    /// <param name="rules">The drop points and their rules.</param>
    /// <param name="prices">What the boxes' contents sell for. It prices every material and fluid of the rules.</param>
    /// <param name="stations">The tanks the tank farm shows, and the strip bench, which sends material to bins.</param>
    /// <exception cref="InvalidDataException">
    /// <paramref name="prices"/> leaves out a material or fluid the rules list, or prices one they do not.
    /// </exception>
    public DropSurvey(SortingRules rules, PriceList prices, Stations stations)
    {
        // A report cannot price a material the price file leaves out, so a mismatch stops here, naming it.
        TuningJson.ThrowIfAny(rules.PriceProblems(prices), "prices.json");
        _points = rules.DropPoints;
        _builder = new ReportBuilder(rules, prices, stations);
        _noted = new BoxedPieces(_points);
        _byPoint = new DropReport?[_points.Count];
        _benchAt = _points.ToList().FindIndex(point => point.Kind == DropKind.StripBench);
        _hopperAt = _points.ToList().FindIndex(point => point.Kind == DropKind.Shredder);
    }

    /// <summary>
    /// One report per drop point, in the sorting file's order. The same list comes back until a report changes, and a
    /// report that did not change is the same object in the next list. The tank farm takes no pieces.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A drop point is of a kind the survey does not know.</exception>
    public IReadOnlyList<DropReport> Reports
    {
        get
        {
            for (var index = 0; index < _byPoint.Length; index++)
            {
                Refresh(index);
            }

            return _reports ??= _byPoint.OfType<DropReport>().ToList();
        }
    }

    /// <summary>Notes <paramref name="loose"/> in the drop point holding its centre of mass.</summary>
    public void Note(LoosePiece loose) => Changed(_noted.Note(loose));

    /// <summary>Drops <paramref name="piece"/>, which is gone or no longer free, from every drop point.</summary>
    public void Forget(Piece piece) => Changed(_noted.Forget(piece));

    /// <summary>The noted pieces in the strip bench's box but crew remains, in name order, for the bench.</summary>
    public IReadOnlyList<LoosePiece> OnBench() =>
        [.. _noted.In(_benchAt).Where(loose => !Remains.In(loose.Piece))];

    /// <summary>The noted pieces in the shredder's hopper but crew remains, in piece name order.</summary>
    public IReadOnlyList<Piece> InHopper() => [.. Inside(_hopperAt).Where(piece => !Remains.In(piece))];

    /// <summary>
    /// The noted pieces the lots of <see cref="ReportStock.Of"/> are made of, in the sorting file's order: those in a
    /// bin or the chute, and the parts the rack takes. Not the bench's work, nor the parts the rack refuses.
    /// </summary>
    public IReadOnlyList<Piece> ForSale() =>
        [.. Enumerable.Range(0, _points.Count).SelectMany(index => _builder.ForSale(_points[index], Inside(index)))];

    private IReadOnlyList<Piece> Inside(int index) => [.. _noted.In(index).Select(entry => entry.Piece)];

    private void Changed(IReadOnlyList<int> indexes)
    {
        foreach (var index in indexes)
        {
            _byPoint[index] = null;
        }
    }

    private void Refresh(int index)
    {
        if (_byPoint[index] is { } report && !_builder.Outdated(report))
        {
            return;
        }

        _byPoint[index] = _builder.Build(_points[index], Inside(index));
        _reports = null;
    }
}
