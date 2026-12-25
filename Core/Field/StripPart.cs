using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
namespace WriteOff.Core.Field;
/// <summary>
/// A part of a wreck that can be cut off in the field: its id in the wreck, its mass in kg, what its materials are
/// worth in credits (which ranks the parts) and the stock it becomes once it is home.
/// </summary>
public readonly record struct StripPart(string Id, double Mass, double Worth, StockLot Lot)
{
    /// <summary>The part <paramref name="part"/> of a wreck, or null when it cannot be cut off in the field.</summary>
    // A frame carries the wreck's load, and a part that holds fluid is live, so it would have to be drained first.
    // Crew remains are never stock of the parts channel: only the recovery bay takes them, so the strip leaves them.
    internal static StripPart? Of(PartDefinition part, StripPricing pricing)
    {
        if (part.Kind == PartKind.Frame || part.Fluids.Count > 0 || part.Look == Remains.Look)
        {
            return null;
        }
        var main = part.Materials.MaxBy(entry => entry.Mass)!;
        var lot = part.Kind == PartKind.Component
            ? new StockLot(ReportStock.Parts, null, part.Mass(), part.Id)
            : ReportStock.Graded(main.Material.Id, pricing.Grades.GradeOf(main.Mass / part.Mass()), part.Mass());
        return new StripPart(part.Id, part.Mass(), pricing.Prices.PartWorth(part), lot);
    }
}
