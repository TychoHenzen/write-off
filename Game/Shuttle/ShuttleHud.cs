using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Readouts;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The cockpit's readouts: where the shuttle is and how fast it flies, the panels of the long-range scan and the close
/// pass, and a notice line that says what the last shuttle control did.
/// </summary>
public partial class ShuttleHud : CanvasLayer
{
    private ShuttleCraft? _craft;
    private ShuttleState _state;
    private float _noticeSeconds;
    private double _noticeLeft;

    [Export]
    public Label Status { get; set; } = null!;

    [Export]
    public Label Notice { get; set; } = null!;

    [Export]
    public Control LongRangePanel { get; set; } = null!;

    [Export]
    public Label LongRange { get; set; } = null!;

    /// <summary>The drawing of the wreck's silhouette under the long-range readings.</summary>
    [Export]
    public SilhouetteView Outline { get; set; } = null!;

    [Export]
    public Control ClosePassPanel { get; set; } = null!;

    [Export]
    public Label ClosePass { get; set; } = null!;

    /// <summary>The end of the status line, such as the marked place the shuttle is near. Empty for none.</summary>
    public string StatusTail { get; set; } = "";
    public string Waypoint { get; set; } = "";

    /// <summary>Starts showing <paramref name="craft"/>'s readouts, with each notice up for its seconds.</summary>
    public void Watch(ShuttleCraft craft, float noticeSeconds)
    {
        _craft = craft;
        _noticeSeconds = noticeSeconds;
        Show(ShuttleState.Parked);
        SetProcess(true);
    }

    /// <summary>Shows the readouts of a shuttle in <paramref name="state"/>. Only one in the ring scans.</summary>
    public void Show(ShuttleState state)
    {
        _state = state;
        Status.Visible = state != ShuttleState.Parked;
        LongRangePanel.Visible &= state == ShuttleState.Flying;
        ClosePassPanel.Visible &= state == ShuttleState.Flying;
    }

    /// <summary>Puts <paramref name="notice"/> on the notice line for a while. An empty notice clears it.</summary>
    public void Say(string notice)
    {
        Notice.Text = notice;
        _noticeLeft = _noticeSeconds;
    }

    /// <summary>
    /// Opens the long-range panel on <paramref name="lines"/>, with <paramref name="silhouette"/> drawn under them.
    /// </summary>
    public void ShowLongRange(IEnumerable<string> lines, Silhouette silhouette)
    {
        Open(LongRangePanel, LongRange, ["LONG-RANGE SCAN", .. lines, silhouette.Line]);
        Outline.Trace(silhouette);
    }

    /// <summary>Opens the close-pass panel on <paramref name="lines"/>.</summary>
    public void ShowClosePass(IEnumerable<string> lines) => Open(ClosePassPanel, ClosePass, ["CLOSE PASS", .. lines]);

    public override void _Process(double delta)
    {
        var speed = _craft!.Velocity.Length();
        var waypoint = Waypoint.Length == 0 ? "" : $"    waypoint {Waypoint}";
        Status.Text = Wording.Invariant(
            $"{ShuttleTrip.Where(_state)}    {speed:0.0} m/s    fuel used {_craft.FuelUsed:0.0} kg{StatusTail}{waypoint}");
        _noticeLeft -= delta;
        Notice.Visible = _noticeLeft > 0;
    }

    public override void _Ready() => SetProcess(_craft is not null);

    private static void Open(Control panel, Label label, IEnumerable<string> lines)
    {
        label.Text = string.Join('\n', lines.ToList());
        panel.Visible = true;
    }
}
