using System.Linq;
using Godot;
using WriteOff.Core.Power;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The key that reads a wreck's records. Pressed with the crosshair on a dead ship computer, it plugs the nearest
/// battery bank into it, which then shows its records. Pressed anywhere else, it reads the data core on the workshop
/// bench, which the broker then values at half. The player is told what each press did.
/// </summary>
public partial class RecordsKey : Node
{
    private readonly ShipComputers _computers = new(
        DataFiles.Load<PowerTunables>("power.json"),
        BayControls.Keys(UiActions.ReadRecords));

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _PhysicsProcess(double delta)
    {
        if (!Input.IsActionJustPressed(UiActions.ReadRecords) || !CanPress())
        {
            return;
        }

        var aimed = AimedPart();
        if (aimed is { } computer && Computers.IsTerminal(Bay.Ship.Graph.Part(computer)))
        {
            Plug(computer);
            return;
        }

        ReadCore();
    }

    private bool CanPress() => Bay.Player.Tools.Camera.Current && Bay.Player.Tired.ControlResponse > 0;

    private PartId? AimedPart()
    {
        var player = Bay.Player;
        var hit = ToolAim.Cast(player.Tired.Aim(player.Tools.Camera), player.Tools.Hand.Reach, player.GetRid());
        return ToolAim.Of(Bay.Ship, hit, Vector3.Right)?.Part;
    }

    private void Plug(PartId computer)
    {
        var ship = Bay.Ship;
        var cell = NearestCell(computer);
        var attempt = new PlugAttempt(computer, cell?.Id, cell is null ? 0 : (float)Between(cell.Id, computer));
        var result = _computers.Plug(ship.Graph, attempt);
        Say(result.Notice);
        if (result.Change is { } change)
        {
            ship.Discard(ship.Bodies.Find(attempt.Cell!.Value) is RigidBody3D body ? [body] : []);
            ship.Apply(change);
        }
    }

    // The battery bank that still has a body in the bay and lies closest to the computer.
    private Part? NearestCell(PartId computer) => Bay.Ship.Graph.Parts
        .Where(part => Computers.IsPowerCell(part) && Bay.Ship.Bodies.Find(part.Id) is not null)
        .OrderBy(part => Between(part.Id, computer))
        .FirstOrDefault();

    // The metres between the middles of two parts, wherever their bodies have gone.
    private double Between(PartId one, PartId other) => Middle(one).DistanceTo(Middle(other));

    private Vector3 Middle(PartId part) =>
        Bay.Ship.Bodies.Of(part).ToGlobal(Bay.Ship.Graph.Part(part).Shape.Centroid.ToGodot());

    private void ReadCore()
    {
        var report = Bay.Drops.Reports.OfType<WorkshopReport>().FirstOrDefault();
        var unread = report?.Cores.FirstOrDefault(core => !core.Parts[0].Opened);
        if (unread is null)
        {
            Say("No sealed data core lies on the workshop bench");
            return;
        }

        var core = unread.Parts[0];
        Bay.Ship.Apply(Computers.Read(Bay.Ship.Graph, core.Id));
        Say($"Read the data core {core.Id}. The broker now offers less for it.\n{Computers.RecordsOf(core)}");
    }

    private void Say(string notice)
    {
        if (notice.Length > 0)
        {
            Bay.Hud.ShowRescue(notice, _computers.NoticeSeconds);
        }
    }
}
