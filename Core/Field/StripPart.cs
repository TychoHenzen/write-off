using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
namespace WriteOff.Core.Field;
/// <summary>A part of a wreck that can be cut off in the field, and the stock it becomes once it is home.</summary>
/// <param name="Id">The part's id, which names it in the wreck.</param>
/// <param name="Mass">The part's mass, in kg.</param>
/// <param name="Worth">What the part's materials are worth, in credits, which ranks the parts.</param>
/// <param name="Lot">What the part is as stock: a part for the rack, or a plate for its material's bin.</param>
public readonly record struct StripPart(string Id, double Mass, double Worth, StockLot Lot)
{
    /// <summary>
    /// The part <paramref name="part"/> of a wreck, or null when it cannot be cut off in the field. A frame carries
    /// the wreck's load, and a part that holds fluid is live, so it would have to be drained before the net.
    /// </summary>
    internal static StripPart? Of(PartDefinition part, StripPricing pricing)
    {
        if (part.Kind == PartKind.Frame || part.Fluids.Count > 0)
        {
            return null;
        }
        var main = part.Materials.MaxBy(entry => entry.Mass)!;
        var lot = part.Kind == PartKind.Component
            ? new StockLot(ReportStock.Parts, null, part.Mass())
            : ReportStock.Graded(main.Material.Id, pricing.Grades.GradeOf(main.Mass / part.Mass()), part.Mass());
        return new StripPart(part.Id, part.Mass(), pricing.Prices.PartWorth(part), lot);
    }
}
