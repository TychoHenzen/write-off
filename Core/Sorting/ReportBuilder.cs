using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>Builds the report on a drop point, and says when a report it built no longer matches its inputs.</summary>
internal sealed class ReportBuilder
{
    private readonly SortingRules _rules;
    private readonly TankFarm _tanks;
    private readonly StripBench _bench;

    /// <param name="rules">The drop points and their rules.</param>
    /// <param name="tanks">The tanks the drain kit pumps into, which the tank farm shows.</param>
    /// <param name="bench">The strip bench, which sends clean material to the bins.</param>
    public ReportBuilder(SortingRules rules, TankFarm tanks, StripBench bench)
    {
        _rules = rules;
        _tanks = tanks;
        _bench = bench;
    }

    /// <summary>The report on <paramref name="inside"/>, the pieces in the box at <paramref name="point"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The point is of a kind the survey does not know.</exception>
    public DropReport Build(DropPoint point, IReadOnlyList<Piece> inside) => point.Kind switch
    {
        DropKind.Bin => BinReport.Of(point, Contents(point, inside), _rules.Grades),
        DropKind.PartsRack => RackReport.Of(point, inside, _rules.PartsRack),
        DropKind.MixedChute => ChuteReport.Of(point, inside),
        DropKind.TankFarm => new TankReport { Point = point, Contents = _tanks.Contents },
        DropKind.StripBench => BenchReport.Of(point, inside, _bench),
        _ => throw new ArgumentOutOfRangeException(nameof(point), point.Kind, "Unknown kind of drop point."),
    };

    /// <summary>Whether what <paramref name="report"/> read besides its box's pieces has changed since.</summary>
    public bool Outdated(DropReport report) => report switch
    {
        // ASSUMPTION: a report reads only these three besides its box's pieces.
        TankReport tank => !tank.Contents.SequenceEqual(_tanks.Contents),
        BenchReport bench => bench.Work != _bench.Work,
        BinReport bin => bin.Stripped != _bench.Stock.MassOf(bin.Point.Material),
        _ => false,
    };

    private BinContents Contents(DropPoint point, IReadOnlyList<Piece> inside)
    {
        var stripped = _bench.Stock.MassOf(point.Material);
        return new BinContents { Pieces = inside, Stripped = stripped };
    }
}
