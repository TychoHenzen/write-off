using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Controls;
using WriteOff.Core.Survival;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Hud;

/// <summary>Updates the existing suit HUD from real movement, stores and tool state.</summary>
public sealed class HudInstruments
{
    private static readonly string[] SlotActions =
        [ToolControls.SelectDriver, ToolControls.SelectCutter, ToolControls.SelectGrapple, ToolControls.SelectDrainKit];
    private readonly HudLayer _hud;
    private readonly EvaPlayer _player;
    private readonly Label[] _slots;
    private readonly string _medicalKey;
    private ToolKind? _shownTool;
    public HudInstruments(HudLayer hud, EvaPlayer player, ControlBindings controls)
    {
        _hud = hud;
        _player = player;
        _slots = hud.Readouts.ToolChoices.GetChildren().OfType<Label>().ToArray();
        for (var index = 0; index < _slots.Length; index++)
        {
            var binding = Binding(controls, SlotActions[index]);
            _slots[index].Text = $"{InputBindings.Describe(binding)}\n{binding.Label}";
        }
        _medicalKey = InputBindings.Describe(Binding(controls, "use_medical_treatment"));
        var help = InputBindings.Describe(Binding(controls, "toggle_help"));
        var status = InputBindings.Describe(Binding(controls, "toggle_station_status"));
        hud.Readouts.HelpHint.Text = $"{help} Controls  |  {status} Station status";
    }

    private static ActionBinding Binding(ControlBindings controls, string action) =>
        controls.Actions.First(binding => binding.Action == action);

    public void Update()
    {
        _hud.Speed.Text = string.Create(CultureInfo.InvariantCulture, $"{_player.Velocity.Length():0.0} m/s");
        UpdateTool();
        UpdateVitals(_player.Stores.Today.Stored, _player.Stores.SuitAir);
    }
    private void UpdateTool()
    {
        var tools = _player.Tools;
        var toolReadout = tools.Readout;
        var lines = toolReadout.Split('\n');
        _hud.Readouts.ToolSlot.TooltipText = toolReadout;
        _hud.Tool.Text = string.Join('\n', lines.Take(4));
        var selected = tools.Hand.Selection.Tool;
        _hud.Tool.Visible = lines.Length > 1 || selected == ToolKind.Cutter;
        Highlight(selected);
        _hud.Readouts.Work.Visible = tools.Hand.Progress is not null;
        if (tools.Hand.Progress is { } progress)
        {
            _hud.Readouts.Work.Value = progress.Fraction * 100;
        }
    }

    private void Highlight(ToolKind selected)
    {
        if (_shownTool == selected)
        {
            return;
        }

        for (var index = 0; index < _slots.Length; index++)
        {
            _slots[index].AddThemeStyleboxOverride("normal",
                index == (int)selected ? _hud.Readouts.SelectedToolStyle : _hud.Readouts.IdleToolStyle);
        }

        _shownTool = selected;
    }
    private void UpdateVitals(Supplies stored, SuitAir air)
    {
        var oxygen = SuitAir.InUse(stored) ? air.Readout : $"Station O2 {stored.OxygenKg:0.0} kg";
        _hud.Readouts.Vitals.Text = string.Create(CultureInfo.InvariantCulture,
            $"{oxygen}  |  Reserve {air.RemainingFraction * 100:0}%");
        _hud.Readouts.OxygenReserve.Value = air.RemainingFraction * 100;
        _hud.Readouts.HealthText.Text = string.Create(CultureInfo.InvariantCulture, $"Health {stored.Health:0}/100");
        _hud.Readouts.HealthGauge.Value = stored.Health;
        UpdateWarning(stored, air);
    }
    private void UpdateWarning(Supplies stored, SuitAir air)
    {
        var lowAir = air.Low;
        _hud.Readouts.Alert.Text = lowAir ? "LOW SUIT AIR" : stored.Health < 100 ? "INJURED" : string.Empty;
        _hud.Readouts.Alert.Visible = _hud.Readouts.Alert.Text.Length > 0;
        _hud.Readouts.AlertHint.Visible = _hud.Readouts.Alert.Visible;
        _hud.Readouts.AlertHint.Text = lowAir ? "Restock station oxygen"
            : stored.MedicalTreatments > 0 ? $"{_medicalKey}: use treatment" : "No medical treatment in stock";
    }
}
