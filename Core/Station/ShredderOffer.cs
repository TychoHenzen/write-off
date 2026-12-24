using WriteOff.Core.Readouts;
using WriteOff.Core.Survival;

namespace WriteOff.Core.Station;

/// <summary>How the Tender's catalogue words the shredder: the line that names it, and what it does.</summary>
internal static class ShredderOffer
{
    /// <summary>The shredder's price while it is on offer, or that it is installed and whether it is on.</summary>
    public static string Line(ShredderTunables shredder, StationDay today)
    {
        if (!today.Modules.Contains(ShredderTunables.Id))
        {
            return Wording.Invariant($"{shredder.Name}: {shredder.Price:#,0} cr");
        }

        return $"{shredder.Name}: installed, switched {(today.ShredderOn ? "on" : "off")}";
    }

    /// <summary>What the shredder sorts, and the power it uses on each night it runs.</summary>
    public static string Effect(ShredderTunables shredder)
    {
        var streams = string.Join(" and ", shredder.Targets.Select(target => target.MaterialId.Replace('_', ' ')));
        var power = Wording.Invariant($"{shredder.PowerKwh:0.##}");
        var sorts = $"\n    sorts the mixed scrap in its hopper into {streams}";
        return sorts + $"\n    uses {power} kWh of power on each night it runs";
    }
}
