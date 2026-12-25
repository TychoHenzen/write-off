using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
namespace WriteOff.Core.Sorting;
/// <summary>Sorted stock in one channel; Part names the one part cut off in the field it is, or is null.</summary>
public readonly record struct StockLot(string Channel, Grade? Grade, double Kilograms, string? Part = null)
{
    /// <summary>What the lot's buyer offered for it as a whole, in credits, or null for a price per kg.</summary>
    public double? Offer { get; init; }

    /// <summary>Who made the <see cref="Offer"/>, such as the broker.</summary>
    public string Buyer { get; init; } = "the broker";

    /// <summary>How much selling the lot raises the player's morale, in morale points.</summary>
    public double Morale { get; init; }

    /// <summary>The channel in words, with the grade when it has one, such as "ferrous, grade A".</summary>
    public string Name => Channel.Replace('_', ' ') + (Grade is { } grade ? $", {Wording.Of(grade)}" : "");
}
