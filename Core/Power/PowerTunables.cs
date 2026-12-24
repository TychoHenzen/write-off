using WriteOff.Core.Tuning;

namespace WriteOff.Core.Power;

/// <summary>
/// The planet's shadow over the station and the power that carries it through, read from <c>Data/power.json</c>. The
/// station passes through the shadow once a day, and only the battery banks and the fuel cells feed it there.
/// </summary>
public sealed record PowerTunables : ITunables
{
    /// <summary>How long after dawn the shadow pass starts, in seconds of play.</summary>
    // ASSUMPTION: design decision 7 of #122 sets 10 minutes as a starting value.
    public required double ShadowStartsAfterSeconds { get; init; }

    /// <summary>The seconds of play one hour of the shadow pass takes.</summary>
    public required double SecondsPerShadowHour { get; init; }

    /// <summary>How long the shadow pass lasts, in hours.</summary>
    public required double ShadowHours { get; init; }

    /// <summary>How long the fuel cells carry the station in the shadow, in hours.</summary>
    public required double FuelCellHours { get; init; }

    /// <summary>The hours one installed battery bank adds to that.</summary>
    public required double BatteryBankHours { get; init; }

    /// <summary>How long the notice of an installed battery bank stays on the screen, in seconds of play.</summary>
    public required double InstallNoticeSeconds { get; init; }

    /// <summary>How far a power cell may lie from a ship computer and still be plugged into it, in metres.</summary>
    // ASSUMPTION: a cell within 3 m is within a player's reach of the computer, as the driver's reach is 3 m.
    public required double PlugReach { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("shadow_starts_after_seconds", ShadowStartsAfterSeconds)
            .Concat(TuningChecks.Positive("seconds_per_shadow_hour", SecondsPerShadowHour))
            .Concat(TuningChecks.Positive("shadow_hours", ShadowHours))
            .Concat(TuningChecks.Positive("fuel_cell_hours", FuelCellHours))
            .Concat(TuningChecks.Positive("battery_bank_hours", BatteryBankHours))
            .Concat(TuningChecks.Positive("install_notice_seconds", InstallNoticeSeconds))
            .Concat(TuningChecks.Positive("plug_reach", PlugReach));
}
