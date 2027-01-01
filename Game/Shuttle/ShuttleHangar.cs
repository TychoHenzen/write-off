using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's pad in the bay. Its controls board the shuttle and leave it, launch it off the pad for the player to
/// fly out to the ring and fly it home, as <see cref="ShuttleTrip"/> rules, and it hands the view and the controls
/// between the suit and the cockpit.
/// </summary>
public partial class ShuttleHangar : Node
{
    private ShuttleTunables _tunables = null!;

    [Export]
    public ShuttleSeat Seat { get; set; } = null!;

    [Export]
    public ShuttleCraft Craft { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    [Export]
    public RingField Ring { get; set; } = null!;

    /// <summary>Where the shuttle is and whether the player is aboard.</summary>
    public ShuttleState State { get; private set; } = ShuttleState.Parked;

    public override void _Ready()
    {
        _tunables = DataFiles.Load<ShuttleTunables>("shuttle.json");
        Craft.Configure(_tunables, CheckRingApproach);
        Cockpit.Watch(Craft, _tunables.NoticeSeconds);
        Park(ShuttleState.Parked);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.BoardShuttle))
        {
            Go(ShuttleTrip.Board(State, Seat.SuitDistance, _tunables));
        }

        if (@event.IsActionPressed(UiActions.LaunchShuttle))
        {
            Go(ShuttleTrip.Launch(State));
        }
    }

    private void Go(ShuttleStep step)
    {
        var from = State;
        State = step.State;
        Cockpit.Say(step.Notice);
        Cockpit.Show(State);
        if (from == State)
        {
            return;
        }

        System.Action move = State switch
        {
            ShuttleState.Boarded when from == ShuttleState.Parked => Seat.Board,
            ShuttleState.Parked => Seat.Leave,
            ShuttleState.Flying => () => _ = Launch(),
            _ => () => Park(ShuttleState.Boarded),
        };
        move();
    }

    private Vector3 CheckRingApproach(Vector3 position, Vector3 velocity, double delta)
    {
        var allowed = Ring.LimitApproach(position, velocity, delta);
        if (!allowed.IsEqualApprox(velocity))
        {
            Cockpit.Say(Ring.IsBuildFailed ? "Ring preparation failed. Return to the bay."
                : "Ring is being prepared. Hold outside the approach boundary.");
        }

        return allowed;
    }

    // The shuttle lifts off where it stands, so the player flies it up out of the bay and on to the ring, which is
    // built by then.
    private async Task Launch()
    {
        Park(ShuttleState.Flying);
        await Ring.BuildAsync();
    }

    // The shuttle sits on its pad with its nose toward the far end of the bay, where the ship is and, beyond the rock,
    // the ring.
    private void Park(ShuttleState state)
    {
        var pad = GetParent<Node3D>().ToGlobal(_tunables.Pad.ToGodot());
        Craft.Place(pad, pad + Vector3.Forward, state);
    }
}
