using WriteOff.Core.Materials;
namespace WriteOff.Core.Sorting;
/// <summary>Reads what the drop points hold as stock buyers pay for, one lot for each thing they buy.</summary>
public static class ReportStock
{
    /// <summary>The channel of the intact parts the parts rack holds.</summary>
    public const string Parts = "parts";
    /// <summary>The channel of the fluids in the tank farm.</summary>
    public const string Fluids = "fluids";
    /// <summary>The channel of what pays as mixed scrap: the mixed chute, and any bin graded below C.</summary>
    public const string MixedScrap = "mixed_scrap";
    /// <summary>The lots the <paramref name="reports"/> read, not counting a drop point with nothing to sell.</summary>
    public static IReadOnlyList<StockLot> Of(IEnumerable<DropReport> reports) =>
        [.. reports.SelectMany(Lots).Where(lot => lot.Kilograms > 0)];
    /// <summary>The lots the reports read, with hazmat cores offered to <paramref name="buyer"/>.</summary>
    public static IReadOnlyList<StockLot> Of(IEnumerable<DropReport> reports, HazmatBuyer buyer) =>
        [.. reports.SelectMany(report => report is HazmatReport hazmat ? hazmat.LotsFor(buyer) : Lots(report))
            .Where(lot => lot.Kilograms > 0)];
    /// <summary>A lot of stream <paramref name="material"/> in <paramref name="grade"/>. Below C it is scrap.</summary>
    public static StockLot Graded(string material, Grade grade, double kilograms) =>
        grade == Grade.MixedScrap ? new(MixedScrap, null, kilograms) : new(material, grade, kilograms);

    /// <summary>The channel <paramref name="point"/> takes stock of, or null for a point that holds none.</summary>
    public static string? ChannelOf(DropPoint point) =>
        point.Kind switch
        {
            DropKind.Bin => point.MaterialId,
            DropKind.PartsRack => Parts,
            DropKind.MixedChute => MixedScrap,
            DropKind.TankFarm => Fluids,
            DropKind.RecoveryBay => RecoveryRule.Channel,
            DropKind.HazmatLocker => HazmatTerms.Channel,
            _ => null,
        };

    private static IEnumerable<StockLot> Lots(DropReport report) =>
        report switch
        {
            WorkshopReport workshop => workshop.Lots,
            RecoveryReport recovery => recovery.Lots,
            HazmatReport hazmat => hazmat.Lots,
            _ => [Lot(report)],
        };

    private static StockLot Lot(DropReport report) =>
        report switch
        {
            BinReport { Graded: { } graded } bin => Graded(bin.Point.MaterialId!, graded.Grade, bin.Mass),
            ChuteReport chute => new(MixedScrap, null, chute.Mass),
            RackReport rack => new(Parts, null, rack.TakenMass),
            TankReport tanks => new(Fluids, null, tanks.Contents.Sum(fluid => fluid.Mass)),
            // The strip bench holds work in hand, not stock: what it strips is in the bins.
            _ => new(MixedScrap, null, 0),
        };
}
