using WriteOff.Core.Survival;
namespace WriteOff.Core.Trade;
/// <summary>What a sale or a purchase left: the station's day after it, and what to tell the player.</summary>
public readonly record struct TradeResult(StationDay Day, string Notice);
