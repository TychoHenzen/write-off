using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Eva;
using WriteOff.Core.Feedback;
using WriteOff.Core.Generation;
using WriteOff.Core.Physics;
using WriteOff.Core.Story;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;
using WriteOff.Game.Preview;
using WriteOff.Game.Ship;
using WriteOff.Game.Story;

namespace WriteOff.Game.Bay;

/// <summary>
/// The breaking bay. As the main scene it is also the composition root: it loads the data files, wires up nodes and
/// docks the ship, and docks the next hauler when asked.
/// </summary>
public partial class BreakingBay : Node3D
{
    public Berth Berth { get; private set; } = null!;
    public StoryDesk Story { get; private set; } = null!;
    internal int? RestoreSeed { get; set; }

    /// <summary>What the player has found, which a loaded save replaces.</summary>
    public EvidenceBoard Board { get; set; } = new();

    [Export]
    public EvaPlayer Player { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    [Export]
    public TractorBeams Beams { get; set; } = null!;

    /// <summary>The station's stores, which keep the sorted stock when a ship leaves the bins.</summary>
    [Export]
    public StationStores Stores { get; set; } = null!;

    [Export]
    public PieceBudget Budget { get; set; } = null!;

    [Export]
    public FeedbackForm Feedback { get; set; } = null!;

    [Export]
    public Crater Crater { get; set; } = null!;

    [Export]
    public BatchPreview Batch { get; set; } = null!;

    /// <summary>The time since dawn and the station's power through the shadow.</summary>
    [Export]
    public BayPower Power { get; set; } = null!;

    /// <summary>A hand-built ship file to break instead of the generated hauler, as the smoke checks do.</summary>
    [Export]
    public string ShipFile { get; set; } = "";

    public override void _Ready()
    {
        var controls = BayControls.Load();
        var layout = DataFiles.Load<BayLayout>("bay.json");

        AddChild(BayFence.Build(layout.Walls()));
        Crater.Build(DataFiles.Load<CraterLayout>("crater.json"), layout.Floor);
        Ship.Position = layout.ShipOrigin.ToGodot();
        Player.Position = layout.PlayerSpawn.ToGodot();
        Player.Configure(DataFiles.Load<EvaTunables>("eva.json"));
        Budget.Configure(new ActiveBodyBudget(DataFiles.Load<PhysicsTunables>("physics.json")));
        Hud.Watch(Player, controls);
        var generator = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var yard = StoryShelf.Begin(this, new Shipyard(generator, Ship.Art), RestoreSeed);
        Berth = new Berth(this, layout, yard);
        BerthKeys.AddTo(this, Berth);
        Story = StoryDesk.Open(this, yard.World);
        if (RestoreSeed is null)
        {
            Berth.Dock(ShipFile);
        }
        Batch.Configure(Berth);
        Feedback.Configure(DataFiles.Load<FeedbackTunables>("feedback.json"), this, new GitHubCli());
    }
}
