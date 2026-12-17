using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The input action <c>dev_bin_mixed_piece</c> of the debug build, which frees one small cable piece of the docked
/// ship and drops it into the light alloy bin, so a bin that holds a clean piece also holds a dirty one. A shot's
/// "press" list in the capture tool can send it, because the cable pieces sit inside the hull and freeing one by hand
/// costs more shots than a shots file has. It has no key, and <c>Data/controls.json</c> leaves it out, so the help
/// never lists it. A release export frees this node and never has the action.
/// </summary>
public partial class BinDevKeys : Node
{
    private const string MixedPiece = "dev_bin_mixed_piece";
    private const string Bin = "light_alloy_bin";

    // ASSUMPTION: the capture tool docks the generated hauler of seed 1, where this cable piece weighs 2.3 kg and holds
    // no light alloy, so beside the 36 kg coolant pipe the bin reads 94% light alloy, grade B. Another ship has no such
    // piece, and the action then does nothing.
    private static readonly PartId Piece = new("data-turn-in-quarters2");

    // In the bay's frame, from the bin's centre: 1.5 m over the bin's top, which is 3 m up, and to one side so it
    // misses a pipe that lies along the bin's middle. It drops in at 2 m/s, because the field sees only a body that
    // crosses into it.
    private static readonly Vector3 DropFrom = new(3, 4.5f, 3);
    private static readonly Vector3 DropVelocity = new(0, -2, 0);

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    public override void _Ready()
    {
        if (!OS.IsDebugBuild())
        {
            QueueFree();
            return;
        }

        if (!InputMap.HasAction(MixedPiece))
        {
            InputMap.AddAction(MixedPiece);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(MixedPiece) && Ship.Shown && Ship.Graph.Has(Piece))
        {
            DropPiece();
        }
    }

    private void DropPiece()
    {
        foreach (var joint in Ship.Graph.JointsOf(Piece))
        {
            Ship.Apply(Severing.Sever(Ship.Graph, joint.Id, 0));
        }

        var body = (RigidBody3D)Ship.Bodies.Of(Piece);
        Ship.Bodies.Free.Wake(body);
        var bin = Drops.Reports.First(report => report.Point.Id == Bin).Point.Center.ToGodot();
        body.GlobalPosition += Drops.ToGlobal(bin + DropFrom) - Drops.ToGlobal(PieceBodies.CenterIn(Drops, body));
        body.LinearVelocity = Drops.GlobalBasis * DropVelocity;
        body.AngularVelocity = Vector3.Zero;
    }
}
