using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the driver cannot undo the weld between ring 1's floor beam and the keel, the precision cutter
/// cuts it without slag, and the lance takes a console bolt fast and leaves slag on both parts.
/// </summary>
public partial class CutterSmoke : Node
{
    private const int TryFrames = 20;

    // 6 s with the precision cutter on a weld, and 1.5 s with the lance on a bolt, with a few frames to spare.
    private const int PrecisionWeldFrames = 365;
    private const int LanceBoltFrames = 95;

    // In the ship's frame: an eye ahead of ring 1 and the weld it looks at, and an eye behind the console and a bolt.
    private static readonly Vector3 WeldEye = new(0, -2.6f, -14);
    private static readonly Vector3 KeelWeld = new(0, -3.4f, -12);
    private static readonly Vector3 BoltEye = new(0.6f, -2.3f, -10.8f);
    private static readonly Vector3 ConsoleBolt = new(0.6f, -2.9f, -9);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await BaySmoke.LookFrom(Bay, WeldEye, KeelWeld);
        BaySmoke.ExpectTarget(Bay, KeelWeld);
        await SmokeChecks.Hold(tree, ToolControls.UseTool, TryFrames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, KeelWeld) is null, false, "whether the driver undid the weld");

        await SmokeChecks.Tap(tree, ToolControls.SelectCutter);
        await Cut(KeelWeld, PrecisionWeldFrames);
        SmokeChecks.ExpectEqual(SlagOn("ring1-floor"), 0, "the slag the precision cutter left");

        await BaySmoke.LookFrom(Bay, BoltEye, ConsoleBolt);
        await SmokeChecks.Tap(tree, ToolControls.SwitchCutterMode);
        BaySmoke.ExpectTarget(Bay, ConsoleBolt);
        await Cut(ConsoleBolt, LanceBoltFrames);
        SmokeChecks.ExpectAbove((float)SlagOn("console"), 0, "the slag the lance left on the console");
        SmokeChecks.ExpectAbove((float)SlagOn("deck-1"), 0, "the slag the lance left on the deck");
        SmokeChecks.Pass(this);
    }

    private async Task Cut(Vector3 joint, int frames)
    {
        await SmokeChecks.Hold(GetTree(), ToolControls.UseTool, frames);
        SmokeChecks.ExpectEqual(BaySmoke.JointAt(Bay, joint), null, $"the joint at {joint} after the cutter");
    }

    private double SlagOn(string part) => Bay.Ship.Graph.Part(new PartId(part)).Slag;
}
