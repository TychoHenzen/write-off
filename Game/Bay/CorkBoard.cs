using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The corkboard of what the player has found, hanging on the outcrop of rock behind the workshop bench. It draws the
/// bay's evidence board and draws it again whenever a pin or a string is added, or a pin is picked up or put down, or a
/// save replaces the board.
/// </summary>
public partial class CorkBoard : Node3D
{
    private BoardTunables _tunables = null!;
    private RockSurface _rock = null!;
    private Node3D? _hang;
    private Shown _shown;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public Material Cork { get; set; } = null!;

    [Export]
    public Material Frame { get; set; } = null!;

    /// <summary>The paper a found item is pinned on.</summary>
    [Export]
    public Material Card { get; set; } = null!;

    /// <summary>The photo's picture, drawn over the top of its card.</summary>
    [Export]
    public Material Picture { get; set; } = null!;

    [Export]
    public Material Pin { get; set; } = null!;

    /// <summary>The pin head of the pin the player holds, to draw a string from.</summary>
    [Export]
    public Material Held { get; set; } = null!;

    [Export]
    public Material Cord { get; set; } = null!;

    public override void _Ready()
    {
        _tunables = DataFiles.Load<BoardTunables>("board.json");
        _rock = new RockSurface(DataFiles.Load<CraterLayout>("crater.json").Outcrop);
    }

    public override void _PhysicsProcess(double delta)
    {
        var board = Bay.Board;
        var now = new Shown(board, board.Pins.Count, board.Strings.Count, board.Held);
        if (_hang is not null && now == _shown)
        {
            return;
        }

        _shown = now;
        Retire(_hang);
        var look = new BoardLook(Cork, Frame, Card, Picture, Pin, Held, Cord);
        var wall = new BoardWall(_rock, Bay.GlobalTransform.AffineInverse() * GlobalTransform);
        _hang = BoardBuild.Of(board, new BoardKit(_tunables, look, wall));
        AddChild(_hang);
    }

    // Out of the tree at once, so the new drawing takes the old one's name and the old cards leave the crosshair's ray.
    private void Retire(Node3D? old)
    {
        if (old is not null)
        {
            RemoveChild(old);
            old.QueueFree();
        }
    }

    private readonly record struct Shown(EvidenceBoard Board, int Pins, int Strings, PinId? Held);
}
