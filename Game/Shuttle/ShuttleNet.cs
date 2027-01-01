using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's cargo net and the strip control that fills it, which <see cref="StripWork"/> handles. Landing unloads
/// the net into the station's store and counts the flight's fuel against the stores.
/// </summary>
public partial class ShuttleNet : Node
{
    private StripWork _work = null!;
    private bool _flying;

    /// <summary>The scanner, which picks the wreck ahead and reaches the shuttle, the ring and the cockpit.</summary>
    [Export]
    public ShuttleScanner Scanner { get; set; } = null!;

    /// <summary>The station's stores, which take the net's parts and the flight's fuel on landing.</summary>
    [Export]
    public StationStores Stores { get; set; } = null!;

    /// <summary>The cutting beam, glow and sparks, on the shuttle.</summary>
    [Export]
    public CutRig Rig { get; set; } = null!;

    /// <summary>The cargo net as it shows through the cockpit window, on the shuttle.</summary>
    [Export]
    public NetModel Cargo { get; set; } = null!;

    /// <summary>What the net holds now.</summary>
    public CargoNet Net { get; private set; } = null!;

    public override void _Ready()
    {
        var field = DataFiles.Load<FieldTunables>("field.json");
        Net = new CargoNet(field);
        Cargo.Follow(Net, field.CutSeconds);
        _work = new StripWork(Scanner, field, new StripGear(Net, Rig, Cargo));
    }

    public override void _PhysicsProcess(double delta)
    {
        Work(delta);
        var flying = Scanner.Hangar.State == ShuttleState.Flying;
        if (_flying && !flying)
        {
            Land();
        }

        _flying = flying;
    }

    // The strip control cuts while the shuttle flies, and a cut half made is dropped when it is let go.
    private void Work(double delta)
    {
        if (InputOwnership.CanUse(UiActions.FieldStrip) && Scanner.Hangar.State == ShuttleState.Flying
            && Input.IsActionPressed(UiActions.FieldStrip))
        {
            _work.Hold(delta);
            return;
        }

        _work.Let();
    }

    private void Land()
    {
        var lots = Net.Unload();
        Cargo.Empty();
        Stores.Track(Stores.Today.Stowed(lots).Flown(Scanner.Craft.FuelUsed));
        if (lots.Count > 0)
        {
            Scanner.Cockpit.Say(CargoNet.Unloaded(lots));
        }
    }
}
