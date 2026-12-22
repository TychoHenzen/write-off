using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;

namespace WriteOff.Core.Station;

/// <summary>
/// The Tender's catalogue of self-sufficiency modules: each with its price and the days it takes to pay for itself,
/// and what building one does to the station's daily use. The module under the cursor stands in square brackets.
/// </summary>
public sealed class Catalogue(ModuleTunables modules, Tender tender, SurvivalTunables daily)
{
    /// <summary>What a day of <paramref name="today"/> uses up, with its built modules running.</summary>
    public SurvivalTunables Use(StationDay today) => modules.Effective(daily, today.Modules);

    /// <summary>The cursor after <paramref name="step"/>: up and down go round the modules.</summary>
    public int Moved(int cursor, CursorStep step)
    {
        var count = modules.Modules.Count;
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
        var rows = modules.Modules.Select((module, at) =>
        {
            var line = this.Line(module, today, board);
            return (at == cursor ? $"[{line}]" : line) + Effect(module);
        });
        return string.Join('\n', rows.Prepend("Build once, then run it on kits from the Tender.").Prepend(head));
    }

    /// <summary>Builds the module under <paramref name="cursor"/>, if the Tender calls and credits suffice.</summary>
    public TradeResult Buy(StationDay today, int cursor)
    {
        var module = modules.Modules[cursor];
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
        return new(built, Wording.Invariant($"Built {module.Name} for {module.Price:#,0} cr. It runs from tomorrow"));
    }

    private string Line(StationModule module, StationDay today, PriceBoard board) =>
        today.Modules.Contains(module.Id) ? $"{module.Name}: installed" : this.Offer(module, board);

    private string Offer(StationModule module, PriceBoard board)
    {
        var days = module.PaybackDays(daily, board);
        var payback = days is null ? "never pays for itself" : $"pays back in {Wording.Counted(days.Value, "day")}";
        return Wording.Invariant($"{module.Name}: {module.Price:#,0} cr, {payback}");
    }

    private static string Effect(StationModule module)
    {
        var need = SupplyNeed.Of(module.Supply).Label.ToLowerInvariant();
        var kits = Wording.Invariant($"{module.RunningKits:0.##}");
        return Wording.Invariant($"\n    makes {module.Saves:0%} of the {need} you use, and takes {kits} kits a day");
    }
}
