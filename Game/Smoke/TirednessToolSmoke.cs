using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the cutter in a tired player's hand. A heavy wave drifts the slice line off the plate's middle,
/// where the rested crosshair put it. A severe wave dozes the player off holding the lance, which goes on cutting the
/// console bolt after they let go, and a press while dozing does not change the tool in their hand.
/// </summary>
public partial class TirednessToolSmoke : Node
{
    // How far a heavy wave must move the slice line, in metres.
    private const float Moved = 0.05f;

    // The lance takes 1.5 s to cut the bolt. The wave begins 30 frames in, so the key goes up while the player dozes
    // and the bolt is still whole, and the frames after it are more than the cut still needs.
    private const int LetGoFrames = 40;
    private const int FinishFrames = 80;

    // In the ship's frame: an eye inside the hull and port panel 1a's middle, and an eye behind the console's bolt.
    private static readonly Vector3 PanelEye = new(-1.2f, 0.4f, -10);
    private static readonly Vector3 PanelMiddle = new(-3.7f, 0.4f, -10);
    private static readonly Vector3 BoltEye = new(0.6f, -2.3f, -10.8f);
    private static readonly Vector3 ConsoleBolt = new(0.6f, -2.9f, -9);

    private TirednessTunables _tunables = null!;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private TirednessDriver Tired => Bay.Player.Tired;

    public override async void _Ready()
    {
        _tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        await SmokeChecks.Tap(GetTree(), ToolControls.SelectCutter);
        await CheckDrift();
        await CheckDozingCut();
        SmokeChecks.Pass(this);
    }

    // The slice line runs up the view through the crosshair, so a hand drifted sideways moves it along the plate.
    private async Task CheckDrift()
    {
        await BaySmoke.LookFrom(Bay, PanelEye, PanelMiddle);
        var rested = MiddleOfSliceLine();
        Tired.SetAwakeSeconds(TirednessChecks.SidewaysPeak(_tunables));
        await SmokeChecks.PhysicsFrames(GetTree(), 3);
        var moved = rested.DistanceTo(MiddleOfSliceLine());
        SmokeChecks.ExpectAbove(moved, Moved, "how far a heavy wave moved the slice line, in m");
        Tired.SetAwakeSeconds(0);
    }

    private async Task CheckDozingCut()
    {
        var tree = GetTree();
        await BaySmoke.LookFrom(Bay, BoltEye, ConsoleBolt);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        BaySmoke.ExpectTarget(Bay, ConsoleBolt);
        Tired.SetAwakeSeconds(TirednessChecks.WaveAt(_tunables, _tunables.SevereAfterSeconds, -0.5));
        Input.ActionPress(ToolControls.UseTool);
        await SmokeChecks.PhysicsFrames(tree, LetGoFrames);
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, ConsoleBolt) is null, false, "whether the bolt is cut");
        await SmokeChecks.Tap(tree, ToolControls.SelectGrapple);
        var held = Bay.Player.Tools.Hand.Selection.Tool;
        SmokeChecks.ExpectEqual(held, ToolKind.Cutter, "the tool in hand after a press while dozing");
        await SmokeChecks.PhysicsFrames(tree, FinishFrames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, ConsoleBolt), null, "the bolt after dozing off cutting");
    }

    private Vector3 MiddleOfSliceLine()
    {
        var line = Bay.Player.Tools.Hand.SliceLine;
        SmokeChecks.ExpectEqual(line is null, false, "whether the cutter has a slice line");
        return ((line!.From + line.To) / 2).ToGodot();
    }
}
