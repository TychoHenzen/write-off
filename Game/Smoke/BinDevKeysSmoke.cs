using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: in the generated hauler of seed 1, the 36 kg coolant pipe dropped into the light alloy bin reads
/// grade A, and then the debug input <c>dev_bin_mixed_piece</c> puts a 2.3 kg cable piece in beside it, so the bin's
/// sign reads two pieces, grade B and a lower worth. This is the sign the capture tool's <c>bins.json</c> shows.
/// </summary>
public partial class BinDevKeysSmoke : Node
{
    // Four seconds at most for a dropped piece to enter the bin and show on its sign. The scene stops at 600 frames.
    private const int SettleFrames = 240;
    private const string Bin = "light_alloy_bin";
    private const string DirtyPiece = "dev_bin_mixed_piece";
    private const string DirtySign =
        "Light alloy bin|2 pieces, 38 kg|93.9% light alloy, grade B|Worth 92 credits|"
        + "Dragging it down: data-turn-in-quarters2";
    private static readonly PartId Pipe = new("coolant-pipe-reactor4");

    // In the bay's frame, from the bin's centre: the pipe starts 1.5 m over the bin's top and drops in at 2 m/s.
    private static readonly Vector3 DropFrom = new(0, 4.5f, 0);
    private static readonly Vector3 DropVelocity = new(0, -2, 0);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Pipe));
        Bay.Ship.Bodies.Free.Wake((RigidBody3D)Bay.Ship.Bodies.Of(Pipe));
        var pipe = DropSmoke.Place(Bay, Pipe, DropSmoke.Center(Bay, Bin) + DropFrom);
        pipe.LinearVelocity = Bay.Drops.GlobalBasis * DropVelocity;
        await Settle(1);
        var clean = Report();
        SmokeChecks.ExpectEqual(clean.Graded?.Grade, Grade.A, "the grade of the bin with the pipe alone");

        await SmokeChecks.Tap(GetTree(), DirtyPiece);
        await Settle(2);

        var dirty = Report();
        SmokeChecks.ExpectEqual(dirty.Graded?.Grade, Grade.B, "the grade of the bin with the cable piece in");
        SmokeChecks.ExpectBelow((float)dirty.Worth, (float)clean.Worth, "the bin's worth with the cable piece in");
        DropSmoke.ExpectSign(Bay, Bin);
        var sign = Bay.Drops.GetNode<Label3D>($"{Bin}_sign").Text.Replace('\n', '|');
        SmokeChecks.ExpectEqual(sign, DirtySign, "the sign of the light alloy bin with the cable piece in");
        SmokeChecks.Pass(this);
    }

    private BinReport Report() => DropSmoke.Report<BinReport>(Bay, Bin);

    // Runs physics frames until the bin counts this many pieces, or the frames run out and the checks that follow fail.
    private async Task Settle(int pieces)
    {
        for (var tick = 0; tick < SettleFrames && Report().Count != pieces; tick++)
        {
            await SmokeChecks.PhysicsFrames(GetTree(), 1);
        }
    }
}
