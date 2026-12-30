using System;
using WriteOff.Core.Survival;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The debug inputs, with no key and no line in the controls file, that let one capture or smoke run put two players
/// at the same second awake with different supplies and morale. <see cref="AddTo"/> names them. The
/// <c>dev_awake_N</c> ones also start the next wave's announcement of a tired player (see <see cref="DevAwake"/>).
/// </summary>
public static class WellbeingDevKeys
{
    // The food and water the examples of #220 leave in store when they say "in store".
    private const double FoodInStoreKcal = 13_750;
    private const double WaterInStoreLitres = 20;

    private static readonly int[] AwakeSeconds = [720, 900, 1200, 1500, 1900, 2300, 2400];

    /// <summary>Adds every key of this class under <paramref name="stores"/>.</summary>
    public static void AddTo(StationStores stores)
    {
        DevKey.AddTo(stores, "dev_food_gone", () => Change(stores, day => Food(day, 0)));
        DevKey.AddTo(stores, "dev_water_gone", () => Change(stores, day => Water(day, 0)));
        DevKey.AddTo(stores, "dev_water_four", () => Change(stores, day => Water(day, 4)));
        DevKey.AddTo(stores, "dev_stores_gone", () => Change(stores, day => Water(Food(day, 0), 0)));
        DevKey.AddTo(stores, "dev_stores_back", () => Change(stores, day => Back(day)));
        DevKey.AddTo(stores, "dev_morale_minus_5", () => Change(stores, day => day with { Morale = -5 }));
        DevKey.AddTo(stores, "dev_morale_0", () => Change(stores, day => day with { Morale = 0 }));
        DevKey.AddTo(stores, "dev_morale_5", () => Change(stores, day => day with { Morale = 5 }));
        DevKey.AddTo(stores, "dev_morale_20", () => Change(stores, day => day with { Morale = 20 }));
        DevKey.AddTo(stores, "dev_player_rested", () => stores.Tired.SetAwakeSeconds(0));
        var tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        foreach (var seconds in AwakeSeconds)
        {
            DevKey.AddTo(stores, $"dev_awake_{seconds}", () => DevAwake.Stay(stores, tunables, seconds));
        }
    }

    // Shows the changed day and tells the player's tiredness of it at once, so the next press already counts it.
    private static void Change(StationStores stores, Func<StationDay, StationDay> change)
    {
        stores.Track(change(stores.Today));
        stores.Tired.Tiredness.Wellbeing = Wellbeing.On(stores.Today);
    }

    private static StationDay Food(StationDay day, double kcal) => day with { Stored = day.Stored.WithFood(kcal) };

    private static StationDay Water(StationDay day, double litres) =>
        day with { Stored = day.Stored with { WaterLitres = litres } };

    private static StationDay Back(StationDay day) => Water(Food(day, FoodInStoreKcal), WaterInStoreLitres);
}
