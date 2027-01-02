using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;

namespace WriteOff.Core.Trade;

/// <summary>
/// The Tender's supply screen: every need with what is in store of it, and the options the Tender sells for it, each
/// with its price and what sets it apart. The option under the cursor stands in square brackets.
/// </summary>
public sealed class SupplyScreen(SurvivalTunables daily)
{
    /// <summary>The screen on <paramref name="today"/>, at <paramref name="board"/>'s prices.</summary>
    public string Of(StationDay today, PriceBoard board, SupplyCursor cursor)
    {
        var head = Wording.Invariant($"The Tender's supplies, day {today.Number}. Credits: {today.Credits:#,0} cr");
        var chosen = cursor.Chosen(board);
        var needs = board.Needs.Select(kind =>
            Need(kind, today.Stored, board) + Row(board.OptionsOf(kind), chosen, today.Credits));
        return string.Join('\n', needs.Prepend("Buy what you want: a need you skip costs nothing.").Prepend(head));
    }

    private string Need(SupplyKind kind, Supplies stored, PriceBoard board)
    {
        var need = SupplyNeed.Of(kind);
        var held = need.InStore(stored);
        var use = need.DailyUse(daily);
        if (use <= 0)
        {
            var note = kind == SupplyKind.Medical ? ", used only after an injury" : string.Empty;
            return $"{need.Label}: {need.Amount(held)} in store{note}\n";
        }

        var days = Wording.Invariant($"{held / use:0.#}");
        var pack = Sized(board.OptionsOf(kind)) ? string.Empty : ", each pack is 1 day";
        return $"{need.Label}: {days} days in store{pack}\n";
    }

    private string Row(IReadOnlyList<SupplyRate> options, SupplyRate chosen, double credits)
    {
        var offers = options.Select(option =>
        {
            var offer = this.Offer(option, options, credits);
            return option == chosen ? $"[{offer}]" : offer;
        });
        return string.Join("   ", offers);
    }

    // The options of a need differ in price alone when their packs differ in size, or in the food's grade.
    private static bool Sized(IReadOnlyList<SupplyRate> options) =>
        options.Select(option => option.Pack).Distinct().Count() > 1;

    private string Offer(SupplyRate option, IReadOnlyList<SupplyRate> options, double credits)
    {
        var size = Sized(options) ? $", {this.Size(option)}" : string.Empty;
        var price = Wording.Invariant($"{option.Name}{size}: {option.Price:0.0} cr");
        var affordability = option.Price <= credits
            ? ", affordable"
            : Wording.Invariant($", short {option.Price - credits:0.0} cr");
        return price + Saving(option, options[0]) + this.Effect(option) + affordability;
    }

    private string Size(SupplyRate option)
    {
        var need = SupplyNeed.Of(option.Supply);
        var use = need.DailyUse(daily);
        return use <= 0 ? need.Amount(option.Pack) : Wording.Counted((int)Math.Round(option.Pack / use), "day");
    }

    // What a unit of a bigger pack costs less than a unit of the standard one, as a share.
    private static string Saving(SupplyRate option, SupplyRate standard)
    {
        var share = 1 - (option.Price / option.Pack / (standard.Price / standard.Pack));
        return option.Pack > standard.Pack ? Wording.Invariant($", {share:0%} cheaper") : string.Empty;
    }

    private string Effect(SupplyRate option) =>
        option.Grade switch
        {
            FoodGrade.Fresh => Wording.Invariant($", +{daily.FreshFoodMorale:0.#} morale"),
            FoodGrade.RationBricks => Wording.Invariant($", -{daily.RationBricksMoraleLoss:0.#} morale"),
            _ => string.Empty,
        };
}
