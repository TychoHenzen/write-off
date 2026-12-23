using WriteOff.Core.Readouts;

namespace WriteOff.Core.Power;

/// <summary>
/// The station's power through the shadow pass: how long the fuel cells and the installed battery banks last, and
/// whether the floodlights have power at a moment of the day.
/// </summary>
public sealed class StationPower(PowerTunables tunables)
{
    /// <summary>How long the notice of an installed battery bank stays up, in seconds of play.</summary>
    public double NoticeSeconds => tunables.InstallNoticeSeconds;

    /// <summary>The seconds after dawn at which the shadow pass starts.</summary>
    public double ShadowStarts => tunables.ShadowStartsAfterSeconds;

    /// <summary>The seconds after dawn at which the sun comes back.</summary>
    public double ShadowEnds => ShadowStarts + Seconds(tunables.ShadowHours);

    /// <summary>
    /// The seconds after dawn at which the power runs out with <paramref name="batteryBanks"/> installed, or the
    /// moment the sun comes back when it lasts the whole pass.
    /// </summary>
    public double RunsOut(int batteryBanks) =>
        ShadowStarts + Seconds(Math.Min(Hours(batteryBanks), tunables.ShadowHours));

    /// <summary>The shadow phase <paramref name="secondsSinceDawn"/> into a day.</summary>
    // ASSUMPTION: a bank installed in the dark is charged, so the lights come back at once while it lasts.
    public ShadowPhase At(double secondsSinceDawn, int batteryBanks)
    {
        if (secondsSinceDawn < ShadowStarts || secondsSinceDawn >= ShadowEnds)
        {
            return ShadowPhase.Sunlit;
        }

        return secondsSinceDawn < RunsOut(batteryBanks) ? ShadowPhase.Powered : ShadowPhase.Dark;
    }

    /// <summary>The night screen's line: how much of the shadow pass the station's power lasts.</summary>
    public string Line(int batteryBanks)
    {
        var pass = tunables.ShadowHours;
        var power = Hours(batteryBanks);
        var line = Wording.Invariant($"Power through the shadow: {Math.Min(power, pass):0.#} h of {pass:0.#} h");
        return power > pass ? Wording.Invariant($"{line}, {power - pass:0.#} h to spare") : line;
    }

    private double Hours(int batteryBanks) => tunables.FuelCellHours + (batteryBanks * tunables.BatteryBankHours);

    private double Seconds(double hours) => hours * tunables.SecondsPerShadowHour;
}
