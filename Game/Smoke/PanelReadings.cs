using System;
using System.Globalization;
using System.Linq;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>The stores and morale as the supplies panel shows them.</summary>
public sealed record PanelReadings
{
    public required double Food { get; init; }

    public required double Water { get; init; }

    public required double Oxygen { get; init; }

    public required double Power { get; init; }

    public required double SuitStock { get; init; }

    public required double Morale { get; init; }

    public static PanelReadings Of(BreakingBay bay) =>
        new()
        {
            Food = Number(bay, "Food"),
            Water = Number(bay, "Water"),
            Oxygen = Number(bay, "Oxygen"),
            Power = Number(bay, "Power"),
            SuitStock = Number(bay, "Suit stock"),
            Morale = Number(bay, "Morale"),
        };

    /// <summary>The panel's line that starts with <paramref name="start"/>.</summary>
    public static string Line(BreakingBay bay, string start) =>
        bay.Hud.Supplies.Text.Split('\n').First(line => line.StartsWith(start + " ", StringComparison.Ordinal));

    // The first number on the panel's line for a store, such as 13750 for "Food 13,750 kcal, uses 2,750 kcal a day".
    private static double Number(BreakingBay bay, string store) =>
        double.Parse(
            Line(bay, store)[(store.Length + 1)..].Split(' ')[0], NumberStyles.Number, CultureInfo.InvariantCulture);
}
