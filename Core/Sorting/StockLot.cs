using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
namespace WriteOff.Core.Sorting;
/// <summary>An amount of sorted stock in one channel of the Tender's buyers.</summary>
/// <param name="Channel">The channel: a stream id such as <c>ferrous</c>, or <c>parts</c>, <c>fluids</c>.</param>
/// <param name="Grade">How pure a material stream's stock is, or null in the other channels.</param>
/// <param name="Kilograms">How much there is, in kg.</param>
/// <param name="Part">The name of the one part cut off in the field that the lot is, or null.</param>
public readonly record struct StockLot(string Channel, Grade? Grade, double Kilograms, string? Part = null)
{
    /// <summary>The channel in words, with the grade when it has one, such as "ferrous, grade A".</summary>
    public string Name => Channel.Replace('_', ' ') + (Grade is { } grade ? $", {Wording.Of(grade)}" : "");
}
