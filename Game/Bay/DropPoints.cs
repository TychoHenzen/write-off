using System.Collections.Generic;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bins, parts rack, mixed chute and tank farm. Each is a translucent box, a field that brings a piece thrown into
/// it to rest, and a sign above it that reads what it holds. The signs are read again each physics frame.
/// </summary>
public partial class DropPoints : Node3D
{
    private readonly List<Label3D> _signs = [];
    private DropSurvey? _survey;
    private ShipView? _ship;

    [Export]
    public Material BoxMaterial { get; set; } = null!;

    /// <summary>What each drop point held at the last physics frame, in the sorting file's order.</summary>
    public IReadOnlyList<DropReport> Reports { get; private set; } = [];

    /// <summary>
    /// Builds each drop point of <paramref name="rules"/>, then reads the free pieces of <paramref name="ship"/> each
    /// physics frame. The tank farm shows what <paramref name="tanks"/> holds.
    /// </summary>
    public void Build(SortingRules rules, TankFarm tanks, ShipView ship)
    {
        _survey = new DropSurvey(rules, tanks);
        _ship = ship;
        foreach (var point in rules.DropPoints)
        {
            AddChild(DropPointNodes.Field(point, rules.Catch));
            AddChild(DropPointNodes.Box(point, BoxMaterial));
            var sign = DropPointNodes.Sign(point);
            AddChild(sign);
            _signs.Add(sign);
        }

        Survey();
        SetPhysicsProcess(true);
    }

    public override void _Ready() => SetPhysicsProcess(_survey is not null);

    public override void _PhysicsProcess(double delta) => Survey();

    // The drop points sit in this node's frame, which is the bay's.
    private void Survey()
    {
        Reports = _survey!.Survey(_ship!.Bodies.Loose(_ship.Graph, this));
        for (var index = 0; index < _signs.Count; index++)
        {
            _signs[index].Text = Reports[index].Text;
        }
    }
}
