using System.Collections.Generic;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bins, parts rack, mixed chute, tank farm and strip bench. Each is a translucent box, a field that draws in and
/// stops a piece that touches it, and a sign above it that reads what it holds. Each physics frame the fields pull,
/// the bench works on the part in its box, and the signs are read again, from the pieces in the fields alone.
/// </summary>
public partial class DropPoints : Node3D
{
    private readonly List<Label3D> _signs = [];
    private CatchFields? _fields;
    private DropSurvey? _survey;
    private StripBench? _bench;
    private ShipView? _ship;

    [Export]
    public Material BoxMaterial { get; set; } = null!;

    /// <summary>What each drop point held at the last physics frame, in the sorting file's order.</summary>
    public IReadOnlyList<DropReport> Reports { get; private set; } = [];

    /// <summary>
    /// Builds each drop point of <paramref name="rules"/>, then reads the free pieces of <paramref name="ship"/> in the
    /// fields each physics frame. The tank farm shows what <paramref name="tanks"/> holds.
    /// </summary>
    public void Build(SortingRules rules, TankFarm tanks, ShipView ship)
    {
        _fields = new CatchFields(rules.Catch);
        _bench = new StripBench(rules);
        _survey = new DropSurvey(rules, tanks, _bench);
        _ship = ship;
        foreach (var point in rules.DropPoints)
        {
            var sign = DropPointNodes.Sign(point);
            AddChild(_fields.Add(point));
            AddChild(DropPointNodes.Box(point, BoxMaterial));
            AddChild(sign);
            _signs.Add(sign);
        }

        Survey(Loose());
        SetPhysicsProcess(true);
    }

    /// <summary>Each free piece that touches a drop point's field, and so is being drawn in.</summary>
    public IEnumerable<RigidBody3D> Caught() => _fields?.Caught() ?? [];

    public override void _Ready()
    {
        // After the player's tools, so a part the bench strips is gone before the next frame's rays look for it.
        ProcessPhysicsPriority = 1;
        SetPhysicsProcess(_survey is not null);
    }

    public override void _PhysicsProcess(double delta)
    {
        _fields!.DrawIn(this, _ship!.Bodies.Free.Awake);
        var loose = Loose();
        var stripped = _bench!.Step(_ship!.Graph, loose, (float)delta);
        if (stripped is not null)
        {
            _ship.Apply(stripped);
            loose = Loose();
        }

        Survey(loose);
    }

    // Only what touches a field: the drop points sit in this node's frame, which is the bay's, and each field is its
    // box. ASSUMPTION: a piece whose centre of mass is in a box touches the box's field. A hollow piece, such as a
    // ring of frames around a box, can float with its centre inside and no frame touching; it goes uncounted, as
    // the field does not draw it in either.
    private IReadOnlyList<LoosePiece> Loose() => _ship!.Bodies.Free.Loose(Caught(), this);

    private void Survey(IReadOnlyList<LoosePiece> loose)
    {
        Reports = _survey!.Survey(loose);
        for (var index = 0; index < _signs.Count; index++)
        {
            _signs[index].Text = Reports[index].Text;
        }
    }
}
