using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// How a player powers a dead ship computer: pulls a battery bank loose, sets it down beside the computer, aims at the
/// computer and taps the records key. The check goes through the key itself, so the aim, the nearest-cell pick and the
/// cell's removal in <see cref="RecordsKey"/> are all under test.
/// </summary>
public static class RecordsKeyCheck
{
    // Metres in front of the screen the player stands, and how far in front and to the side of it the cell lies, which
    // keeps the cell out of the crosshair's ray and inside the plug's reach.
    private const float Stand = 1.5f;
    private const float CellFront = 0.5f;
    private const float CellAside = 1.1f;

    /// <summary>Plugs a loosened bank into <paramref name="terminal"/> by the records key, and checks it.</summary>
    public static async Task ExpectPlugged(BreakingBay bay, PartId terminal, Label3D screen)
    {
        var tree = bay.GetTree();
        var cell = LooseCell(bay);
        var body = (RigidBody3D)bay.Ship.Bodies.Of(cell.Id);
        var at = screen.GlobalPosition;
        var basis = screen.GlobalBasis;
        // The body's origin is not the middle of the part, so the move is measured from the middle.
        var middle = body.ToGlobal(bay.Ship.Graph.Part(cell.Id).Shape.Centroid.ToGodot());
        var target = at + (basis.Z * CellFront) + (basis.X * CellAside);
        Teleport.Body(body, new Transform3D(body.GlobalBasis, body.GlobalPosition + target - middle));
        bay.Player.GlobalPosition = at + (basis.Z * Stand);
        bay.Player.LookAt(at);
        await SmokeChecks.PhysicsFrames(tree, 2);
        var dead = bay.Ship.Graph.Part(terminal).Powered;
        SmokeChecks.ExpectEqual(dead, false, "whether the terminal was powered before the key");

        await SmokeChecks.Tap(tree, UiActions.ReadRecords);

        SmokeChecks.ExpectEqual(bay.Ship.Graph.Part(terminal).Powered, true, "whether the key powered the terminal");
        SmokeChecks.ExpectEqual(bay.Ship.Bodies.Find(cell.Id) is null, true, "whether the plugged cell is gone");
    }

    /// <summary>
    /// Looks down at <paramref name="computer"/> with a loosened bank lying to one side of it and taps the records key
    /// twice, as a player does on a console that has no screen to stand before: the first tap powers it and the second
    /// unplugs it. The aim, the pick of the part and the key's own wiring are all under test.
    /// </summary>
    public static async Task ExpectPlugThenUnplug(BreakingBay bay, PartId computer)
    {
        var cell = LooseCell(bay);
        var body = (RigidBody3D)bay.Ship.Bodies.Of(cell.Id);
        await BoardLooks.Over(bay, part => part.Id == computer);
        var beside = Middle(bay, computer) + (Vector3.Right * CellAside);
        Teleport.Body(body, new Transform3D(body.GlobalBasis, body.GlobalPosition + beside - Middle(bay, cell.Id)));
        await SmokeChecks.PhysicsFrames(bay.GetTree(), 2);

        await SmokeChecks.Tap(bay.GetTree(), UiActions.ReadRecords);
        SmokeChecks.ExpectEqual(bay.Ship.Graph.Part(computer).Powered, true, "whether the first tap powered it");
        await SmokeChecks.Tap(bay.GetTree(), UiActions.ReadRecords);
        SmokeChecks.ExpectEqual(bay.Ship.Graph.Part(computer).Powered, false, "whether the second tap unplugged it");
    }

    private static Part LooseCell(BreakingBay bay)
    {
        var cell = new PartCutter(bay.Ship).CutFree(Computers.IsPowerCell);
        SmokeChecks.ExpectEqual(cell is not null, true, "whether a battery bank could be loosened");
        return cell!;
    }

    private static Vector3 Middle(BreakingBay bay, PartId part) =>
        bay.Ship.Bodies.Of(part).ToGlobal(bay.Ship.Graph.Part(part).Shape.Centroid.ToGodot());
}
