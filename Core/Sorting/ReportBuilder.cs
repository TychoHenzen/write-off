using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>Builds the report on a drop point, and says when a report it built no longer matches its inputs.</summary>
internal sealed class ReportBuilder
{
    private readonly PriceList _prices;
    private readonly BinTerms _terms;
    private readonly PartValues _values;
    private readonly TankFarm _tanks;
    private readonly ShredderStock _shredded;
    private readonly StripBench _bench;
    private readonly WorkshopDesk _desk;
    private readonly RecoveryRule _recovery;
    private readonly HazmatTerms? _hazmat;

    /// <param name="rules">The drop points and their rules.</param>
    /// <param name="prices">What the boxes' contents sell for.</param>
    /// <param name="stations">The tanks the tank farm shows, and the bench, whose work its report shows.</param>
    public ReportBuilder(SortingRules rules, PriceList prices, Stations stations)
    {
        _prices = prices;
        _recovery = rules.RecoveryBay;
        _hazmat = stations.Hazmat;
        _terms = new BinTerms(rules.Grades, prices);
        _values = new PartValues(rules.PartsRack, prices);
        _tanks = stations.Tanks;
        _shredded = stations.Shredded;
        _bench = stations.Bench;
        _desk = new WorkshopDesk(stations.UseKey) { ReadKey = stations.ReadKey, Broker = stations.Broker };
    }

    /// <summary>The report on <paramref name="inside"/>, the pieces in the box at <paramref name="point"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The point is of a kind the survey does not know.</exception>
    public DropReport Build(DropPoint point, IReadOnlyList<Piece> inside)
    {
        if (point.Kind == DropKind.RecoveryBay)
        {
            return RecoveryReport.Of(point, inside, _recovery);
        }

        var refused = inside.Where(Remains.In).ToList();
        var report = Reading(point, [.. inside.Except(refused)]);
        return report with { Refusals = [.. refused.Select(Refusal)] };
    }

    private static string Refusal(Piece piece) => $"{piece.Name} holds crew remains, which only the recovery bay takes";

    private DropReport Reading(DropPoint point, IReadOnlyList<Piece> inside) => point.Kind switch
    {
        DropKind.Bin => BinReport.Of(point, this.Held(point, inside), _terms),
        DropKind.PartsRack => RackReport.Of(point, inside, _values),
        DropKind.MixedChute => ChuteReport.Of(point, inside, _prices),
        DropKind.TankFarm => TankReport.Of(point, _tanks.Contents, _prices),
        DropKind.StripBench => BenchReport.Of(point, inside, _bench),
        DropKind.WorkshopBench => WorkshopReport.Of(point, inside, _desk),
        DropKind.Shredder => ShredderReport.Of(point, inside),
        DropKind.HazmatLocker => HazmatReport.Of(point, inside, _hazmat),
        _ => throw new ArgumentOutOfRangeException(nameof(point), point.Kind, "Unknown kind of drop point."),
    };

    /// <summary>
    /// The pieces of <paramref name="inside"/>, the pieces in the box at <paramref name="point"/>, that
    /// <see cref="ReportStock"/> counts as stock to sell: all of a bin's or the chute's, and the parts the rack takes.
    /// The bench holds work in hand, the workshop holds data cores, the hazmat locker holds reactor cores, and the
    /// tank farm takes no pieces. Crew remains are stock of the recovery bay alone.
    /// </summary>
    public IEnumerable<Piece> ForSale(DropPoint point, IReadOnlyList<Piece> inside) =>
        point.Kind == DropKind.RecoveryBay
            ? inside.Where(Remains.Alone)
            : Sellable(point, inside.Where(piece => !Remains.In(piece)).ToList());

    private IEnumerable<Piece> Sellable(DropPoint point, IReadOnlyList<Piece> inside) => point.Kind switch
    {
        DropKind.Bin or DropKind.MixedChute => inside,
        DropKind.WorkshopBench => inside.Where(piece => _desk.Broker is not null && BrokerDesk.Takes(piece)),
        DropKind.PartsRack => inside.Where(piece => _values.Rack.Refusal(piece) is null),
        DropKind.HazmatLocker => inside.Where(HazmatReport.Takes),
        _ => [],
    };

    // The pieces in a bin, and what the shredder sent it.
    private BinContents Held(DropPoint point, IReadOnlyList<Piece> inside) =>
        new() { Pieces = inside, Shredded = _shredded.Of(point.MaterialId!) };

    /// <summary>Whether what <paramref name="report"/> read besides its box's pieces has changed since.</summary>
    public bool Outdated(DropReport report) => report switch
    {
        // ASSUMPTION: a report reads only these three besides its box's pieces.
        TankReport tank => !tank.Contents.SequenceEqual(_tanks.Contents),
        BenchReport bench => bench.Work != _bench.Work,
        BinReport bin => bin.Shredded != _shredded.Of(bin.Point.MaterialId!),
        _ => false,
    };
}
