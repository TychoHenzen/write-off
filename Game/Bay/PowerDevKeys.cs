namespace WriteOff.Game.Bay;

/// <summary>
/// The debug inputs that move the day to the shadow pass, so a capture or a smoke check need not wait for it. They have
/// no key and no line in the controls file, and only a debug build adds them.
/// </summary>
public static class PowerDevKeys
{
    /// <summary>
    /// Adds the keys <c>dev_shadow_starts</c>, <c>dev_fuel_cells_run_out</c>, which moves to the moment the fuel cells
    /// alone run dry whatever banks are installed, <c>dev_sun_returns</c> and <c>dev_bank_on_bench</c>.
    /// </summary>
    public static void AddTo(BayPower power)
    {
        DevKey.AddTo(power, "dev_shadow_starts", () => power.SecondsSinceDawn = power.Station.ShadowStarts);
        DevKey.AddTo(power, "dev_fuel_cells_run_out", () => power.SecondsSinceDawn = power.Station.RunsOut(0));
        DevKey.AddTo(power, "dev_sun_returns", () => power.SecondsSinceDawn = power.Station.ShadowEnds);
        DevKey.AddTo(power, "dev_bank_on_bench", new BankToBench(power.Bay).Move);
    }
}
