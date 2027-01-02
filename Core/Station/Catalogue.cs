using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;

namespace WriteOff.Core.Station;

/// <summary>
/// The Tender's catalogue of self-sufficiency modules, each with its price and the days it takes to pay for itself,
/// and what building one does to the station's daily use, then the shredder. The row under the cursor stands in square
/// brackets.
/// </summary>
public sealed class Catalogue(ModuleTunables modules, Tender tender, SurvivalTunables daily)
{
    /// <summary>The shredder the catalogue ends with.</summary>
    public ShredderTunables Shredder => modules.Shredder;

    /// <summary>What a day of <paramref name="today"/> uses up, with its built modules running.</summary>
    public SurvivalTunables Use(StationDay today) =>
        modules.Shredder.Runs(modules.Effective(daily, today.Modules), today);

    /// <summary>The cursor after <paramref name="step"/>: up and down go round the modules.</summary>
    public int Moved(int cursor, CursorStep step)
    {
        var count = modules.Modules.Count + 1;
        return step switch
        {
            CursorStep.Up => (cursor + count - 1) % count,
            CursorStep.Down => (cursor + 1) % count,
            _ => cursor,
        };
    }

    /// <summary>The catalogue on <paramref name="today"/> at <paramref name="board"/>'s prices.</summary>
    public string Of(StationDay today, PriceBoard board, int cursor)
    {
        var head = Wording.Invariant($"The Tender's catalogue, day {today.Number}. Credits: {today.Credits:#,0} cr");
        var shredder = ShredderOffer.Line(modules.Shredder, today);
        if (!today.Modules.Contains(ShredderTunables.Id))
        {
            shredder += Affordability(modules.Shredder.Price, today.Credits);
        }
        var rows = modules.Modules
            .Select((module, at) => Marked(this.Line(module, today, board), at, cursor) + Effect(module))
            .Append(Marked(shredder, modules.Modules.Count, cursor) + ShredderOffer.Effect(modules.Shredder));
        return string.Join('\n', rows.Prepend("Build once, then run it on kits from the Tender.").Prepend(head));
    }

    /// <summary>Builds what the cursor marks, if the Tender calls and credits suffice.</summary>
    public TradeResult Buy(StationDay today, int cursor)
    {
        var module = this.RowAt(cursor);
        if (!tender.Calls(today.Number))
        {
            return new(today, tender.Away(today));
        }

        if (today.Modules.Contains(module.Id))
        {
            return new(today, $"{module.Name} is installed already");
        }

        if (today.Credits < module.Price)
        {
            var lack = Wording.Invariant($"{module.Price:#,0} cr and you hold {today.Credits:#,0} cr");
            return new(today, $"{module.Name} costs {lack}");
        }

        var built = today with { Credits = today.Credits - module.Price, Modules = [.. today.Modules, module.Id] };
        return new(built, Wording.Invariant($"Built {module.Name} for {module.Price:#,0} cr. {module.Runs}"));
    }

    // The row at the cursor: a module, or the shredder after them.
    private CatalogueRow RowAt(int cursor) => cursor < modules.Modules.Count
        ? CatalogueRow.Of(modules.Modules[cursor])
        : CatalogueRow.Of(modules.Shredder);

    private static string Marked(string line, int at, int cursor) => at == cursor ? $"[{line}]" : line;

    private string Line(StationModule module, StationDay today, PriceBoard board) =>
        today.Modules.Contains(module.Id) ? $"{module.Name}: installed" : this.Offer(module, today.Credits, board);

    private string Offer(StationModule module, double credits, PriceBoard board)
    {
        var days = module.PaybackDays(daily, board);
        var payback = days is null ? "never pays for itself" : $"pays back in {Wording.Counted(days.Value, "day")}";
        return Wording.Invariant(
            $"{module.Name}: {module.Price:#,0} cr, {payback}{Affordability(module.Price, credits)}");
    }

    private static string Affordability(double price, double credits) =>
        price <= credits ? ", affordable" : Wording.Invariant($", short {price - credits:#,0.#} cr");

    private static string Effect(StationModule module)
    {
        var need = SupplyNeed.Of(module.Supply).Label.ToLowerInvariant();
        var kits = Wording.Invariant($"{module.RunningKits:0.##}");
        return Wording.Invariant($"\n    makes {module.Saves:0%} of the {need} you use, and takes {kits} kits a day");
    }
}
