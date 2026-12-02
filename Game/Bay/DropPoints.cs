using System.Collections.Generic;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bins, parts rack, mixed chute, tank farm and strip bench. Each is a translucent box, a field that draws in and
/// stops a piece that touches it, and a sign above it that reads what it holds. Each physics frame the fields pull,
/// the survey is told of the pieces in the fields, the bench works on the part in its box, and a sign is written
/// again only when its report changed.
/// </summary>
public partial class DropPoints : Node3D
{
    private readonly List<Label3D> _signs = [];
    private CatchFields? _fields;
    private DropSurvey? _survey;
    private SurveyFeed? _feed;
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
        _feed = new SurveyFeed(_survey);
        _ship = ship;
        foreach (var point in rules.DropPoints)
        {
            var sign = DropPointNodes.Sign(point);
            AddChild(_fields.Add(point));
            AddChild(DropPointNodes.Box(point, BoxMaterial));
            AddChild(sign);
            _signs.Add(sign);
        }

        _feed.Refresh(Loose());
        ShowReports();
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
        _feed!.Refresh(Loose());
        var stripped = _bench!.Step(_ship!.Graph, _survey!.OnBench(), (float)delta);
        if (stripped is not null)
        {
            _ship.Apply(stripped);
            _feed.Refresh(Loose());
        }

        // After the step, which moves the bench's work, and a strip, which changes what the bins hold.
        ShowReports();
    }

    // Only what touches a field: the drop points sit in this node's frame, which is the bay's, and each field is its
    // box. ASSUMPTION: a piece whose centre of mass is in a box touches the box's field. A hollow piece, such as a
    // ring of frames around a box, can float with its centre inside and no frame touching; it goes uncounted, as
    // the field does not draw it in either.
    private IReadOnlyList<LoosePiece> Loose() => _ship!.Bodies.Free.Loose(Caught(), this);

    // A sign whose report is the same object as last time already reads it, so only a changed report is written.
    private void ShowReports()
    {
        var reports = _survey!.Reports;
        for (var index = 0; index < _signs.Count; index++)
        {
            if (index >= Reports.Count || !ReferenceEquals(Reports[index], reports[index]))
            {
                _signs[index].Text = reports[index].Text;
            }
        }

        Reports = reports;
    }
}
