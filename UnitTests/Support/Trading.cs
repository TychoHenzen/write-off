using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using Xunit;
namespace WriteOff.UnitTests.Support;
/// <summary>The real trade file with the Tender, the price relay and the runway built on it.</summary>
internal static class Trading
{
    public static readonly TradeTunables Trade = DataFile.Load<TradeTunables>("trade.json");
    public static readonly SurvivalTunables Survival = DataFile.Load<SurvivalTunables>("survival.json");
    public static readonly Tender Tender = new(Trade);
    public static readonly PriceRelay Relay = new(Trade);
    public static readonly Runway Runway = new(Survival);
    public static readonly ModuleTunables Modules = DataFile.Load<ModuleTunables>("modules.json");
    public static readonly Catalogue Shelf = new(Modules, Tender, Survival);

    /// <summary>The days the Tender does not call, among the first five.</summary>
    public static TheoryData<int> AwayDays => new() { 1, 2, 4, 5 };

    /// <summary>The first day, as the game opens it: the starting stores and the starting credits.</summary>
    public static StationDay FirstDay() => Tender.Opening(new Upkeep(Survival).FirstDay());

    /// <summary><paramref name="day"/> with its number set to <paramref name="number"/>.</summary>
    public static StationDay OnDay(StationDay day, int number) => day with { Number = number };

    /// <summary>A lot of ferrous of the given grade, in kg.</summary>
    public static StockLot Ferrous(Grade grade, double kilograms) => new("ferrous", grade, kilograms);
}
