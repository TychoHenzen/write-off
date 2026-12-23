using System.Linq;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Saves;

/// <summary>The breaking bay as a save holds it.</summary>
public static class BaySaves
{
    public static SavedBay Of(BreakingBay bay)
    {
        var docking = bay.Berth.Fitting.Last;
        var ship = bay.Ship;
        var bodies = ship.Graph.Parts
            .Select(part => (part.Id, Body: ship.Bodies.Find(part.Id)))
            .Where(entry => entry.Body is not null)
            .ToList();
        return new SavedBay
        {
            Ship = new SavedShip { Seed = docking.Named.Seed, File = docking.File, Readout = docking.Readout },
            NextSeed = bay.Berth.NextSeed,
            Changes = ShipRecord.Between(docking.Graph, ship.Graph),
            Clamped = [.. bodies.Where(entry => entry.Body is not RigidBody3D).Select(entry => entry.Id)],
            Pieces = [.. bodies.GroupBy(entry => entry.Body, entry => entry.Id).Where(group => group.Key is RigidBody3D)
                .Select(group => new SavedPiece { Parts = [.. group], Body = BodySaves.Of((RigidBody3D)group.Key!) })],
            Flattened = docking.Crush is { } crush ? FlatSaves.Of(crush, part => Mesh(ship, part)) : [],
            Tanks = bay.Drops.Tanks.Contents,
            Shredded = bay.Drops.Hopper.Stock.Contents,
        };
    }

    private static MeshInstance3D? Mesh(ShipView ship, PartId part) =>
        ship.Bodies.Find(part) is { } body ? PartNodes.FindMesh(body, part) : null;
}
