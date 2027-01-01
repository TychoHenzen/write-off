using Godot;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>Station stores, suit air and rescue state.</summary>
public partial class StationStores : Node
{
    private StationDay _today = null!;
    private StationRescue _rescue = null!;
    private SuitAir _suitAir = null!;
    private SuppliesPanel _panel = null!;
    private StationMedicalTreatment _medicalTreatment = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public TirednessDriver Tired { get; set; } = null!;

    /// <summary>The bay whose jaws the rescue empties.</summary>
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public StationDay Today => _today;

    /// <summary>Primitive capture diagnostics; StationDay is not a Godot Variant.</summary>
    public double CaptureHealth() => _today.Stored.Health;

    public double CaptureMedicalTreatments() => _today.Stored.MedicalTreatments;
    public Catalogue Catalogue { get; private set; } = null!;
    public SuitAir SuitAir => _suitAir;

    public StationHealth Health { get; private set; } = null!;

    public event System.Action<Waking>? Woke;

    public override void _Ready()
    {
        var tunables = DataFiles.Load<SurvivalTunables>("survival.json");
        var distressTunables = DataFiles.Load<DistressTunables>("distress.json");
        var healthTunables = DataFiles.Load<HealthTunables>("health.json");
        Health = new StationHealth(this, healthTunables);
        _suitAir = new SuitAir(distressTunables);
        var tradeTunables = DataFiles.Load<TradeTunables>("trade.json");
        _medicalTreatment = new StationMedicalTreatment(Hud, Health, tradeTunables.NoticeSeconds);
        var tender = new Tender(tradeTunables);
        Catalogue = new Catalogue(DataFiles.Load<ModuleTunables>("modules.json"), tender, tunables);
        _rescue = new StationRescue(this, distressTunables, healthTunables);
        _panel = new SuppliesPanel(Hud, Catalogue.Use, _suitAir);
        StoresDevKeys.Register(this, _suitAir, _rescue);
        Track(tender.Opening(new Upkeep(tunables).FirstDay()));
    }

    public override void _PhysicsProcess(double delta)
    {
        _suitAir.Breathe(_today.Stored, delta);
        Tired.Tiredness.Wellbeing = Wellbeing.On(_today);
        if (_suitAir.Gone || _today.Stored.Health <= 0)
        {
            Rescue();
        }
        if (InputOwnership.CanUse("use_medical_treatment") && Input.IsActionJustPressed("use_medical_treatment"))
        {
            _medicalTreatment.Use(_today);
        }
        // The suit air falls with every frame of play, so the panel's line for it must follow.
        _panel.Show(_today);
    }

    /// <summary>Shows <paramref name="today"/> as the day the player is on.</summary>
    public void Track(StationDay today)
    {
        _today = today;
        Bay.Drops.Stored = today.Stock;
        _panel.Show(today);
    }

    public void Sleep() => Sleep(0);

    public void Sleep(double awakeSecondsAfter)
    {
        Bay.Ship.Discard(_today.ShredderRuns ? Bay.Drops.Hopper.Shred(Catalogue.Shredder) : []);
        Wake(new Upkeep(Catalogue.Use(_today)).EndDay(_today), Waking.Slept, awakeSecondsAfter);
    }

    private void Rescue() => Wake(_rescue.Carry(), Waking.Rescued);
    private void Wake(StationDay today, Waking reason, double awakeSeconds = 0)
    {
        Track(today);
        Tired.SetAwakeSeconds(awakeSeconds);
        Woke?.Invoke(reason);
    }
}
