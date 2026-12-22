using System.Collections.Generic;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Player;
using WriteOff.Game.Ship;
using PriceList = WriteOff.Core.Materials.PriceList;

namespace WriteOff.Game.Bay;

/// <summary>
/// The bins, parts rack, mixed chute, tank farm and strip bench, each a translucent box, a field that draws in and
/// stops a piece that touches it, and a sign that reads what it holds. Each physics frame the fields pull, the survey
/// hears of pieces that may have moved, the bench works on its part, and a changed report rewrites its sign.
/// </summary>
public partial class DropPoints : Node3D
{
    private readonly PriceList _prices = DataFiles.Load<PriceList>("prices.json");
    private DropSigns _signs = new();
    private HeldPiece _held = new();
    private CatchFields? _fields;
    private DropSurvey? _survey;
    private SurveyFeed? _feed;
    private BenchWork? _work;
    private ShipView? _ship;

    [Export]
    public Material BoxMaterial { get; set; } = null!;

    /// <summary>The player, whose grapple can take a piece back out of a field.</summary>
    [Export]
    public EvaPlayer Player { get; set; } = null!;

    /// <summary>The station's tanks, which the tank farm shows and the drain kit pumps into.</summary>
    public TankFarm Tanks { get; private set; } = new();

    /// <summary>The sorted stock in store, which each sign adds a line for.</summary>
    public Stockroom Stored { get; set; } = Stockroom.Empty;

    /// <summary>What each drop point held at the last physics frame, in the sorting file's order.</summary>
    public IReadOnlyList<DropReport> Reports => _signs.Reports;

    /// <summary>
    /// Builds each drop point of <paramref name="rules"/>, empty and in place of any built before, then reads the free
    /// pieces of <paramref name="ship"/> in the fields each physics frame. The tank farm shows what
    /// <paramref name="tanks"/> holds. Each sign shows what its contents would sell for, by <c>prices.json</c>.
    /// </summary>
    public void Build(SortingRules rules, TankFarm tanks, ShipView ship)
    {
        Nodes.Discard(GetChildren());
        Tanks = tanks;
        _signs = new DropSigns();
        _held = new HeldPiece();
        _fields = new CatchFields(rules.Catch);
        var bench = new StripBench(rules);
        var stations = new Stations(tanks, bench) { UseKey = BayControls.Keys(ToolControls.UseTool) };
        _survey = new DropSurvey(rules, _prices, stations);
        _feed = new SurveyFeed(_survey, _fields, ship.Bodies.Free);
        _work = new BenchWork(bench, _survey, _feed);
        _ship = ship;
        var overlay = new MaterialOverlay(rules.Catalog);
        foreach (var point in rules.DropPoints)
        {
            AddChild(_fields.Add(point));
            AddChild(DropPointNodes.Box(point, BoxMaterial, overlay));
            AddChild(_signs.Add(point));
        }

        _signs.Show(_survey.Reports, Stored);
        SetPhysicsProcess(true);
    }

    /// <summary>Each free piece that touches a drop point's field, and so is being drawn in.</summary>
    public IEnumerable<RigidBody3D> Caught() => _fields?.Caught() ?? [];

    /// <summary>The free pieces the Tender pays for when it buys the sorted stock.</summary>
    public IReadOnlyList<RigidBody3D> ForSale() =>
        _survey is { } survey && _feed is { } feed ? feed.BodiesOf(survey.ForSale()) : [];

    public override void _Ready()
    {
        // After the player's tools, so a part the bench strips is gone before the next frame's rays look for it.
        ProcessPhysicsPriority = 1;
        SetPhysicsProcess(_survey is not null);
    }

    public override void _PhysicsProcess(double delta)
    {
        var held = _held.Follow(_ship!.Bodies.HeldBy(Player.Tools.Hand.Grapple));
        _fields!.DrawIn(this, _ship.Bodies.Free.Awake, held);
        _feed!.Refresh(this);
        _work!.Step(_ship, this, (float)delta);

        // After the step, which moves the bench's work, and a strip, which changes what lies on the bench.
        _signs.Show(_survey!.Reports, Stored);
    }
}
