using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: ring 1's floor frame, 400 kg, cut free and dropped into the ferrous bin, comes to rest there and
/// shows on the bin's sign. Hooked from above the bin, reeled in a notch and swung up and away from the bin on the
/// grapple, it is wholly out of the bin within 60 seconds, and the bin's sign reads empty.
/// </summary>
public partial class BinPullOutSmoke : Node
{
    // Six seconds for the dropped frame to come to rest in the bin and show on its sign.
    private const int SettleFrames = 360;

    // 60 seconds of physics frames at 60 a second.
    private const int PullOutFrames = 3600;
    private const float AtRest = 0.05f;
    private const string Bin = "ferrous_bin";
    private const string Counted = "1 piece, 400 kg";
    private const string Empty = "Ferrous bin\nEmpty";

    private static readonly PartId Frame = new("ring1-floor");

    // In the bay's frame, from the bin's centre: the frame starts 1.5 m over the bin's top, which is 3 m up, and drops
    // in at 2 m/s. The field sees only a body that crosses into it, so a frame put straight inside goes uncounted.
    private static readonly Vector3 DropFrom = new(0, 4.5f, 0);
    private static readonly Vector3 DropVelocity = new(0, -2, 0);

    // In the bay's frame, from the bin's centre: an eye 8 m up, 5 m over the bin's top, and 1 m to one side, so the
    // view onto the frame is not straight down. Then, from the eye, a point up and out past the bin's end.
    private static readonly Vector3 Eye = new(1, 8, 0);
    private static readonly Vector3 AwayFromBin = new(0, 4, -8);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    private Grapple Grapple => Bay.Player.Tools.Hand.Grapple;

    private Area3D Field => Bay.Drops.GetNode<Area3D>(Bin);

    public override async void _Ready()
    {
        var bin = DropSmoke.Center(Bay, Bin);
        var frame = await DropIn(bin);
        SmokeChecks.ExpectEqual(Sign().Split('\n')[1], Counted, "the ferrous bin's count");
        SmokeChecks.ExpectBelow(frame.LinearVelocity.Length(), AtRest, "the frame's speed in the bin");

        await SmokeChecks.Tap(GetTree(), ToolControls.SelectGrapple);
        await LookFrom(bin + Eye, bin);
        await BaySmoke.HoldAndReel(GetTree());
        SmokeChecks.ExpectEqual(Grapple.Tether?.Part, Frame, "the part on the grapple");
        await LookFrom(bin + Eye, bin + Eye + AwayFromBin);
        await PullOut(frame);

        SmokeChecks.ExpectEqual(Field.OverlapsBody(frame), false, "whether the frame still touches the ferrous bin");
        SmokeChecks.ExpectEqual(Sign(), Empty, "the ferrous bin's sign once the frame is out");
        Input.ActionRelease(ToolControls.UseTool);
        SmokeChecks.Pass(this);
    }

    // Cuts the frame free and drops it into the bin, then waits until it rests there on the sign, or six seconds pass.
    private async Task<RigidBody3D> DropIn(Vector3 bin)
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Frame));
        Bay.Ship.Bodies.Free.Wake((RigidBody3D)Bay.Ship.Bodies.Of(Frame));
        var frame = DropSmoke.Place(Bay, Frame, bin + DropFrom);
        frame.LinearVelocity = Bay.Drops.GlobalBasis * DropVelocity;
        for (var tick = 0; tick < SettleFrames; tick++)
        {
            await SmokeChecks.PhysicsFrames(GetTree(), 1);
            if (Sign().Contains(Counted) && frame.LinearVelocity.Length() < AtRest)
            {
                break;
            }
        }

        return frame;
    }

    // Holds the frame on the grapple until it is wholly out of the bin and the sign reads empty, or 60 seconds pass.
    private async Task PullOut(RigidBody3D frame)
    {
        for (var tick = 0; tick < PullOutFrames; tick++)
        {
            if (!Field.OverlapsBody(frame) && Sign() == Empty)
            {
                return;
            }

            await SmokeChecks.PhysicsFrames(GetTree(), 1);
        }
    }

    // BaySmoke.LookFrom takes the ship's frame, and the bin's places are in the bay's.
    private Task LookFrom(Vector3 eye, Vector3 target) =>
        BaySmoke.LookFrom(Bay, InShip(eye), InShip(target));

    private Vector3 InShip(Vector3 inBay) => Bay.Ship.ToLocal(Bay.Drops.ToGlobal(inBay));

    private string Sign() => Bay.Drops.GetNode<Label3D>($"{Bin}_sign").Text;
}
