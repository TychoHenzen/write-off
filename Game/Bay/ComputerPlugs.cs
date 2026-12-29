using System.Linq;
using Godot;
using WriteOff.Core.Power;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the records key does to a ship computer it is pressed on. A dead computer takes the nearest loose battery bank
/// as its power cell. A powered one has its cell unplugged, which is how the player cuts its power before freeing it,
/// because freeing a powered computer surges it.
/// </summary>
public sealed class ComputerPlugs(BreakingBay bay, ShipComputers computers)
{
    /// <summary>Plugs a cell into <paramref name="computer"/> if it is dead, and unplugs it if it is powered.</summary>
    public void Press(PartId computer)
    {
        var graph = bay.Ship.Graph;
        var result = graph.Part(computer).Powered ? ShipComputers.Unplug(graph, computer) : Plug(computer);
        if (result.Notice.Length > 0)
        {
            bay.Hud.ShowRescue(result.Notice, computers.NoticeSeconds);
        }

        if (result.Change is { } change)
        {
            bay.Ship.Apply(change);
        }
    }

    // ASSUMPTION: the cell is spent once it is plugged in, since its body is gone from the bay, so an unplug only
    // takes the power off the computer and gives no cell back.
    private PlugResult Plug(PartId computer)
    {
        var cell = NearestCell(computer);
        var attempt = new PlugAttempt(computer, cell?.Id, cell is null ? 0 : (float)Between(cell.Id, computer));
        var result = computers.Plug(bay.Ship.Graph, attempt);
        if (result.Change is not null)
        {
            var body = bay.Ship.Bodies.Find(attempt.Cell!.Value) as RigidBody3D;
            bay.Ship.Discard(body is null ? [] : [body]);
        }

        return result;
    }

    // The battery bank that still has a body in the bay and lies closest to the computer.
    private Part? NearestCell(PartId computer) => bay.Ship.Graph.Parts
        .Where(part => Computers.IsPowerCell(part) && bay.Ship.Bodies.Find(part.Id) is not null)
        .OrderBy(part => Between(part.Id, computer))
        .FirstOrDefault();

    // The metres between the middles of two parts, wherever their bodies have gone.
    private double Between(PartId one, PartId other) => Middle(one).DistanceTo(Middle(other));

    private Vector3 Middle(PartId part) =>
        bay.Ship.Bodies.Of(part).ToGlobal(bay.Ship.Graph.Part(part).Shape.Centroid.ToGodot());
}
