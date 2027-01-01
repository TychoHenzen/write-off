using Godot;

namespace WriteOff.Game.Hud;

/// <summary>Scene bindings for the contextual suit instruments and on-demand controls.</summary>
public partial class HudReadoutNodes : Node
{
    [Export]
    public Label Vitals { get; set; } = null!;

    [Export]
    public ProgressBar OxygenReserve { get; set; } = null!;

    [Export]
    public Label HealthText { get; set; } = null!;

    [Export]
    public ProgressBar HealthGauge { get; set; } = null!;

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
    public Label HelpPrimary { get; set; } = null!;

    [Export]
    public Label HelpSecondary { get; set; } = null!;

    public Control[] Persistent => [Vitals, OxygenReserve, HealthText, HealthGauge, ToolSlot, HelpHint];

    public void HideContext(Control tool)
    {
        tool.Hide();
        Work.Hide();
        Alert.Hide();
        AlertHint.Hide();
    }
}
