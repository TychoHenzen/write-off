using Godot;
using WriteOff.Core.Controls;
using WriteOff.Game.Player;

namespace WriteOff.Game.Hud;

/// <summary>
/// The crosshair, the ship's nameplate and what the validation pass found on it, the speed readout, the tool panel,
/// the rescue's notice and the controls help, which the controls file writes.
/// </summary>
public partial class HudLayer : CanvasLayer
{
    private HudInstruments? _instruments;
    private HudOverlays? _overlays;

    [Export]
    public Label Speed { get; set; } = null!;

    [Export]
    public Label Vitals { get; set; } = null!;

    [Export]
    public ProgressBar OxygenReserve { get; set; } = null!;

    [Export]
    public Label HealthText { get; set; } = null!;

    [Export]
    public ProgressBar HealthGauge { get; set; } = null!;

    [Export]
    public Label Tool { get; set; } = null!;

    [Export]
    public Control ToolSlot { get; set; } = null!;

    [Export]
    public HBoxContainer ToolChoices { get; set; } = null!;

    [Export]
    public StyleBoxFlat SelectedToolStyle { get; set; } = null!;

    [Export]
    public StyleBoxFlat IdleToolStyle { get; set; } = null!;

    [Export]
    public ProgressBar Work { get; set; } = null!;

    [Export]
    public Label Alert { get; set; } = null!;

    [Export]
    public Label AlertHint { get; set; } = null!;

    [Export]
    public Label HelpHint { get; set; } = null!;

    [Export]
    public Control Help { get; set; } = null!;

    [Export]
    public Label HelpPrimary { get; set; } = null!;

    [Export]
    public Label HelpSecondary { get; set; } = null!;

    /// <summary>Names the ship in the bay: its maker, era and length for a generated one.</summary>
    [Export]
    public Label Nameplate { get; set; } = null!;

    /// <summary>What the validation pass found on a generated ship. A hand-built one leaves it empty.</summary>
    [Export]
    public Label Inspection { get; set; } = null!;

    /// <summary>The day, the station's stores with what a day uses of each, morale and the next meal.</summary>
    [Export]
    public Label Supplies { get; set; } = null!;

    /// <summary>The notice of a rescue, which stays up for some seconds of play wherever the player is.</summary>
    [Export]
    public RescueNotice Rescue { get; set; } = null!;

    [Export]
    public ImpactNotice Impact { get; set; } = null!;

    /// <summary>Starts showing the player's speed and tool, and prepares the categorized controls sheet.</summary>
    public void Watch(EvaPlayer player, ControlBindings controls)
    {
        HelpPrimary.Text = ControlsSheet.Left(controls);
        HelpSecondary.Text = ControlsSheet.Right(controls);
        _instruments = new HudInstruments(this, player, controls);
        _overlays = new HudOverlays(Help, Supplies);
        Help.Hide();
        Supplies.Hide();
        SetProcess(true);
    }

    /// <summary>Shows the name of the ship in the bay, and under it what the validation pass found.</summary>
    public void ShowShip(string name, string inspection)
    {
        Nameplate.Text = name;
        Inspection.Text = inspection;
    }

    /// <summary>Shows the supplies panel's text.</summary>
    public void ShowSupplies(string readout) => Supplies.Text = readout;

    /// <summary>Shows what the rescue was and cost for <paramref name="seconds"/> of play, then hides it.</summary>
    public void ShowRescue(string notice, double seconds) => Rescue.Announce(notice, seconds);

    /// <summary>Hides the suit's instruments and station status while the player is aboard.</summary>
    public void Board()
    {
        _overlays?.CloseStatus();
        System.Array.ForEach(SuitReadouts, control => control.Hide());
        Tool.Hide();
        Work.Hide();
        Alert.Hide();
        AlertHint.Hide();
        SetProcess(false);
    }

    /// <summary>Restores the instruments, not the on-demand station status, outside the shuttle.</summary>
    public void Disembark()
    {
        System.Array.ForEach(SuitReadouts, control => control.Show());
        SetProcess(true);
    }

    public override void _Ready() => SetProcess(_instruments is not null);

    public override void _Process(double delta) => _instruments!.Update();

    private Control[] SuitReadouts =>
        [Speed, Vitals, OxygenReserve, HealthText, HealthGauge, ToolSlot, Nameplate, Inspection, HelpHint];

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_overlays?.Handle(@event, IsProcessing() && !Rescue.Page.IsOpen) == true)
        {
            GetViewport().SetInputAsHandled();
        }
    }
}
