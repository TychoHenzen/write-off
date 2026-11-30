using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bins, parts rack, mixed chute and tank farm. Each is a translucent box, a field that draws in and stops any
/// piece that touches it, and a sign above it that reads what it holds. All three are updated each physics frame.
/// </summary>
public partial class DropPoints : Node3D
{
    private readonly List<Area3D> _fields = [];
    private readonly List<Label3D> _signs = [];
    private SortingRules? _rules;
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
        _rules = rules;
        _survey = new DropSurvey(rules, tanks);
        _ship = ship;
        foreach (var point in rules.DropPoints)
        {
            var field = DropPointNodes.Field(point, rules.Catch);
            var sign = DropPointNodes.Sign(point);
            AddChild(field);
            AddChild(DropPointNodes.Box(point, BoxMaterial));
            AddChild(sign);
            _fields.Add(field);
            _signs.Add(sign);
        }

        Survey();
        SetPhysicsProcess(true);
    }

    public override void _Ready() => SetPhysicsProcess(_survey is not null);

    public override void _PhysicsProcess(double delta)
    {
        for (var index = 0; index < _fields.Count; index++)
        {
            DrawIn(_fields[index], _rules!.DropPoints[index].Box);
        }

        Survey();
    }

    // The field's own damping slows a piece; this pull carries it in until the survey counts it.
    private void DrawIn(Area3D field, Box box)
    {
        foreach (var body in field.GetOverlappingBodies().OfType<RigidBody3D>())
        {
            var pull = _rules!.Catch.PullOn(box, PieceBodies.CenterIn(this, body).ToNumerics()).ToGodot();
            if (pull != Vector3.Zero)
            {
                body.ApplyCentralForce(GlobalBasis * pull * body.Mass);
            }
        }
    }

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
