using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>Works out what each drop point holds from where the free pieces are.</summary>
public sealed class DropSurvey
{
    private readonly SortingRules _rules;
    private readonly TankFarm _tanks;
    private readonly StripBench _bench;

    /// <param name="rules">The drop points and their rules.</param>
    /// <param name="tanks">The tanks the drain kit pumps into, which the tank farm shows.</param>
    /// <param name="bench">The strip bench, which sends clean material to the bins.</param>
    public DropSurvey(SortingRules rules, TankFarm tanks, StripBench bench)
    {
        _rules = rules;
        _tanks = tanks;
        _bench = bench;
    }

    /// <summary>
    /// One report per drop point, in the sorting file's order. A piece is in a drop point when its centre of mass
    /// is in the box. The tank farm takes no pieces; each bin also counts what the strip bench sent it.
    /// </summary>
    public IReadOnlyList<DropReport> Survey(IReadOnlyList<LoosePiece> loose) =>
        _rules.DropPoints.Select(point => Report(point, Inside(point, loose))).ToList();

    private static IReadOnlyList<Piece> Inside(DropPoint point, IReadOnlyList<LoosePiece> loose) =>
        // ASSUMPTION: a piece is in a drop point when its centre of mass is, wherever its edges reach.
        loose.Where(entry => point.Box.Contains(entry.Center)).Select(entry => entry.Piece).ToList();

    private DropReport Report(DropPoint point, IReadOnlyList<Piece> inside) => point.Kind switch
    {
        DropKind.Bin => BinReport.Of(point, Contents(point, inside), _rules.Grades),
        DropKind.PartsRack => RackReport.Of(point, inside, _rules.PartsRack),
        DropKind.MixedChute => ChuteReport.Of(point, inside),
        DropKind.TankFarm => new TankReport { Point = point, Contents = _tanks.Contents },
        DropKind.StripBench => BenchReport.Of(point, inside, _bench),
        _ => throw new ArgumentOutOfRangeException(nameof(point), point.Kind, "Unknown kind of drop point."),
    };

    private BinContents Contents(DropPoint point, IReadOnlyList<Piece> inside)
    {
        var stripped = _bench.Stock.MassOf(point.Material);
        return new BinContents { Pieces = inside, Stripped = stripped };
    }
}
