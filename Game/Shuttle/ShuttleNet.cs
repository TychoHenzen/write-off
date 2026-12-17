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

    /// <summary>What the net holds now.</summary>
    public CargoNet Net { get; private set; } = null!;

    public override void _Ready()
    {
        var field = DataFiles.Load<FieldTunables>("field.json");
        Net = new CargoNet(field);
        _work = new StripWork(Scanner, field, Net);
    }

    public override void _PhysicsProcess(double delta)
    {
        var flying = Scanner.Hangar.State == ShuttleState.Flying;
        if (flying && Input.IsActionPressed(UiActions.FieldStrip))
        {
            _work.Hold(delta);
        }
        else
        {
            _work.Let();
        }

        if (_flying && !flying)
        {
            Land();
        }

        _flying = flying;
    }

    private void Land()
    {
        var lots = Net.Unload();
        Stores.Track(Stores.Today.Stowed(lots).Flown(Scanner.Craft.FuelUsed));
        if (lots.Count > 0)
        {
            Scanner.Cockpit.Say(CargoNet.Unloaded(lots));
        }
    }
}
