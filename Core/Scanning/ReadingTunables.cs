using WriteOff.Core.Tuning;

namespace WriteOff.Core.Scanning;

/// <summary>How closely the scanner reads one kind of value, read from <c>Data/scanning.json</c>.</summary>
public sealed record ReadingTunables
{
    private const double Decade = 10;

    // The reading is written in steps no coarser than a fifth of its give or take, so 200 t reads in tens of tonnes.
    private const double StepsInGiveOrTake = 5;

    /// <summary>The give or take, as a share of the true value.</summary>
    public required double Share { get; init; }

    /// <summary>The least give or take, in the value's own unit.</summary>
    public required double Least { get; init; }

    /// <summary>The finest step the reading is written in, in the value's own unit.</summary>
    public required double Step { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.share", Share)
            .Concat(TuningChecks.Positive($"{name}.least", Least))
            .Concat(TuningChecks.Positive($"{name}.step", Step));

    /// <summary>
    /// What the scanner reads of <paramref name="truth"/>, which is not below zero. The reading sits off the truth by
    /// <paramref name="offset"/>, between -1 and 1, of its give or take, so the truth alone never shows. The reading
    /// and the give or take are written in whole steps of the power of ten at or below a fifth of the give or take,
    /// never below zero, and the give or take widens by what that rounding moved the reading, so the range still holds
    /// the truth.
    /// </summary>
    public Estimate Of(double truth, double offset)
    {
        var giveOrTake = Math.Max(Share * truth, Least);
        var read = truth + (offset * giveOrTake);
        var step = Math.Max(Step, Math.Pow(Decade, Math.Floor(Math.Log10(giveOrTake / StepsInGiveOrTake))));
        var shown = Math.Max(0, Math.Round(read / step) * step);
        return new Estimate(shown, Math.Ceiling((giveOrTake + Math.Abs(read - shown)) / step) * step);
    }
}
