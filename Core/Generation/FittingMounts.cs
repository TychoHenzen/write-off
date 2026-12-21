namespace WriteOff.Core.Generation;

// ASSUMPTION: a breaker shuts the power cable and a valve the fuel main, because nothing says which lines the
// fittings shut.
/// <summary>
/// Puts each breaker beside the power cable and each valve on the fuel pipe, or at a pod's clamp on the pod's own
/// feeds.
/// </summary>
internal static class FittingMounts
{
    public static void Add(ShipDraft draft, HullPlan plan, IReadOnlyList<ShipFitting> fittings)
    {
        foreach (var mount in fittings.Select((fitting, at) => new FittingMount(fitting, at + 1)))
        {
            if (mount.Fitting.Kind == FittingKind.Breaker)
            {
                Breakers.Add(draft, plan, mount);
                continue;
            }

            Valves.Add(draft, plan, mount);
        }
    }
}
