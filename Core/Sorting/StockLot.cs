using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
namespace WriteOff.Core.Sorting;
/// <summary>An amount of sorted stock in one channel of the Tender's buyers.</summary>
/// <param name="Channel">
/// The channel: a material stream's id such as <c>ferrous</c>, or <c>parts</c>, <c>fluids</c> or <c>mixed_scrap</c>.
/// </param>
/// <param name="Grade">How pure a material stream's stock is. The other channels have no grade, so it is null.</param>
/// <param name="Kilograms">How much there is, in kg.</param>
/// <param name="Part">
/// The name of the part when the lot is one part cut off in the field, which the stock keeps apart so the rack can say
/// what it holds. An amount of material has none, so it is null.
/// </param>
public readonly record struct StockLot(string Channel, Grade? Grade, double Kilograms, string? Part = null)
{
    /// <summary>The channel in words, with the grade when it has one, such as "ferrous, grade A".</summary>
    public string Name => Channel.Replace('_', ' ') + (Grade is { } grade ? $", {Wording.Of(grade)}" : "");
}
