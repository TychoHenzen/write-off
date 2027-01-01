using Godot;
using WriteOff.Core.Story;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Draws the strings. The player aims at one pin and presses use, then aims at a second pin and presses use, and a
/// string runs between the two.
/// </summary>
public partial class StringHand : Node
{
    private float _reach;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready() => _reach = DataFiles.Load<BoardTunables>("board.json").Reach;

    public override void _PhysicsProcess(double delta)
    {
        if (InputOwnership.CanUse(ToolControls.UseTool) && Input.IsActionJustPressed(ToolControls.UseTool)
            && BoardAim.Pin(Bay, _reach) is { } card)
        {
            Bay.Board.Use(card.Pin);
        }
    }
}
