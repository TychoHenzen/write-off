using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Survival;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the grapple in a tired player's hand, on the console cut free of the ship. A heavy wave takes
/// the crosshair off the console, so the hook misses it until the hand is steady. A severe wave dozes the player off
/// holding the key, and the console stays on the tether after they let go, until the wave is over.
/// </summary>
public partial class TirednessGrappleSmoke : Node
{
    private const int HookFrames = 3;

    // The wave begins 30 frames in and lasts 240. The player lets go 10 frames into it.
    private const int LetGoFrames = 40;
    private const int HoldFrames = 20;
    private const int WaveFrames = 240;

    private static readonly PartId Console = new("console");

    // In the ship's frame: an eye 10 m aft of the console, where the hand's drift of at most 0.15 rad is 1.5 m wide of
    // it and the console is only 1.6 m by 1 m, and the console's aft face.
    private static readonly Vector3 Eye = new(0, 0, 1.1f);
    private static readonly Vector3 ConsoleFace = new(0, -2.4f, -8.6f);

    private TirednessTunables _tunables = null!;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private ToolHand Hand => Bay.Player.Tools.Hand;

    private TirednessDriver Tired => Bay.Player.Tired;

    public override async void _Ready()
    {
        var tree = GetTree();
        _tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Console));
        await SmokeChecks.Tap(tree, ToolControls.SelectGrapple);
        await BaySmoke.LookFrom(Bay, Eye, ConsoleFace);
        Input.ActionPress(ToolControls.UseTool);
        await CheckDrift(tree);
        await CheckDozing(tree);
        SmokeChecks.Pass(this);
    }

    // The key stays down, so the grapple hooks the console as soon as the crosshair is on it.
    private async Task CheckDrift(SceneTree tree)
    {
        var peak = TirednessChecks.WaveAt(_tunables, _tunables.HeavyAfterSeconds, _tunables.MildWaveSeconds / 2);
        Tired.SetAwakeSeconds(peak);
        await SmokeChecks.PhysicsFrames(tree, HookFrames);
        SmokeChecks.ExpectEqual(Hand.Grapple.Tether?.Part, null, "the part on the grapple in a heavy wave");
        Tired.SetAwakeSeconds(0);
        await SmokeChecks.PhysicsFrames(tree, HookFrames);
        SmokeChecks.ExpectEqual(Hand.Grapple.Tether?.Part, Console, "the part on the grapple once the hand is steady");
    }

    private async Task CheckDozing(SceneTree tree)
    {
        Tired.SetAwakeSeconds(TirednessChecks.WaveAt(_tunables, _tunables.SevereAfterSeconds, -0.5));
        await SmokeChecks.PhysicsFrames(tree, LetGoFrames);
        Input.ActionRelease(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, HoldFrames);
        SmokeChecks.ExpectEqual(Hand.Grapple.Tether?.Part, Console, "the part on the grapple after dozing off");
        await SmokeChecks.PhysicsFrames(tree, WaveFrames);
        SmokeChecks.ExpectEqual(Hand.Grapple.Tether is null, true, "whether the grapple lets go once the wave is over");
    }
}
