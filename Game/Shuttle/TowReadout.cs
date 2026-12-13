using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>The cockpit's readout of the tractor beam: its heat gauge and what it reads of the wreck in tow.</summary>
public partial class TowReadout : PanelContainer
{
    [Export]
    public ProgressBar Heat { get; set; } = null!;

    [Export]
    public Label Wreck { get; set; } = null!;

    /// <summary>Shows the gauge at <paramref name="heat"/>, where 1 is full, over <paramref name="lines"/>.</summary>
    public void Update(float heat, IEnumerable<string> lines)
    {
        Heat.Value = heat;
        Wreck.Text = string.Join('\n', lines);
        Visible = true;
    }
}
