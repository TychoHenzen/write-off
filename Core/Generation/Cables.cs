namespace WriteOff.Core.Generation;

/// <summary>Runs the stretches of a line that go along the walls, joined through the doorways between them.</summary>
internal static class Cables
{
    public static void Add(ShipDraft draft, HullPlan plan, ShipLine line)
    {
        var modules = line.Runs.Where(run => run.Place == RunPlace.AlongWall).Select(run => run.Module)
            .Order()
            .ToList();
        foreach (var at in modules)
        {
            var cable = new CableStretch
            {
                Plan = plan,
                Line = new LineStretch(line.Network, plan.Rooms[at]),
                FromFront = modules.Contains(at - 1),
                ToRear = modules.Contains(at + 1),
            };
            CableRuns.Add(draft, cable);
            if (cable.FromFront)
            {
                CableTurns.Enter(draft, cable);
            }

            if (cable.ToRear)
            {
                CableTurns.Leave(draft, cable);
            }
        }
    }
}
