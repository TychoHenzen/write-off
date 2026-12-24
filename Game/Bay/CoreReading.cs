using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.Game.Bay;

/// <summary>
/// The press of the records key at the workshop bench: it reads the first sealed data core lying there, which the
/// broker then values at half. A press with the crosshair anywhere but on the bench or the core, or out of the
/// tool's reach, reads nothing and says so, because a read cannot be undone.
/// </summary>
internal sealed class CoreReading(BreakingBay bay, CollisionObject3D bench)
{
    /// <summary>Reads the core if <paramref name="hit"/>, the crosshair's cast, is on the bench.</summary>
    /// <returns>What to tell the player.</returns>
    public string Press(Godot.Collections.Dictionary hit)
    {
        var report = bay.Drops.Reports.OfType<WorkshopReport>().FirstOrDefault();
        var unread = report?.Cores.FirstOrDefault(core => !core.Parts[0].Opened);
        if (unread is null)
        {
            return "No sealed data core lies on the workshop bench";
        }

        var core = unread.Parts[0];
        if (!OnBench(hit, core.Id))
        {
            return "Aim at the workshop bench, within reach, to read its data core";
        }

        bay.Ship.Apply(Computers.Read(bay.Ship.Graph, core.Id));
        return $"Read the data core {core.Id}. The broker now offers less for it.\n{Computers.RecordsOf(core)}";
    }

    private bool OnBench(Godot.Collections.Dictionary hit, PartId core) =>
        hit.Count > 0 && hit["collider"].AsGodotObject() is { } target
        && (target == bench || target == bay.Ship.Bodies.Find(core));
}
