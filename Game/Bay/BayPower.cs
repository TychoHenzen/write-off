using Godot;
using WriteOff.Core.Power;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The time since dawn and the station's power through the planet's shadow. Each physics frame it asks the Core where
/// the day stands, with the battery banks installed, and has the bay's lights show it. A new day starts at dawn.
/// </summary>
public partial class BayPower : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public BayLights Lights { get; set; } = null!;

    /// <summary>The station's power rules.</summary>
    public StationPower Station { get; private set; } = null!;

    /// <summary>Seconds of play since the day's dawn, which a save keeps.</summary>
    public double SecondsSinceDawn { get; set; }

    /// <summary>Where the station is in its orbit now.</summary>
    public ShadowPhase Phase => Station.At(SecondsSinceDawn, Bay.Stores.Today.BatteryBanks);

    public override void _Ready()
    {
        Station = new StationPower(DataFiles.Load<PowerTunables>("power.json"));
        Bay.Stores.Woke += _ => SecondsSinceDawn = 0;
        if (OS.IsDebugBuild())
        {
            PowerDevKeys.AddTo(this);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        SecondsSinceDawn += delta;
        Lights.Show(Phase);
    }
}
