using System;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

/// <summary>
/// Writes the day's lines and the ledger's to the HUD's supplies panel, and below them the suit air left while the
/// player lives on it.
/// </summary>
public sealed class SuppliesPanel(HudLayer hud, Func<StationDay, SurvivalTunables> use, SuitAir suitAir)
{
    /// <summary>Shows where <paramref name="today"/> stands.</summary>
    public void Show(StationDay today)
    {
        var panel = $"{SupplyReadout.Of(today, use(today))}\n{LedgerReadout.Of(today)}";
        hud.ShowSupplies(SuitAir.InUse(today.Stored) ? $"{panel}\n{suitAir.Readout}" : panel);
    }
}
