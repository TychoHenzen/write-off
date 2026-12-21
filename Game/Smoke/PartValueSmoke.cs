using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of what the real bay shows of a part's worth. With the driver out, the tool panel reads the
/// console's part value and scrap value, and a wall panel's scrap value alone. Once the console is out of the ship and
/// on the parts rack, the rack's sign reads what the console is worth whole.
/// </summary>
public partial class PartValueSmoke : Node
{
    // Six seconds for the rack's field to draw the console in and the sign to read it.
    private const int CatchFrames = 360;

    private static readonly PartId Console = new("console");

    // In the ship's frame: an eye behind the console and the console's middle, then an eye 2 m from a wall panel and
    // the panel's middle.
    private static readonly Vector3 ConsoleEye = new(0.6f, -2.3f, -10.8f);
    private static readonly Vector3 ConsoleMiddle = new(0, -2.4f, -9);
    private static readonly Vector3 PanelEye = new(-1.75f, 0.4f, -10);
    private static readonly Vector3 PanelMiddle = new(-3.75f, 0.4f, -10);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await BaySmoke.LookFrom(Bay, ConsoleEye, ConsoleMiddle);
        SmokeChecks.ExpectEqual(
            PanelLines().Last(),
            "Part value 684 credits at 80% condition, scrap value 285 credits",
            "the tool panel's line on the console");
        await BaySmoke.LookFrom(Bay, PanelEye, PanelMiddle);
        SmokeChecks.ExpectEqual(PanelLines().Last(), "Scrap value 213 credits", "the panel's line on the wall panel");

        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Console));
        DropSmoke.Place(Bay, Console, DropSmoke.Center(Bay, "parts_rack") + new Vector3(0, 1.5f, 0));
        await SmokeChecks.PhysicsFrames(GetTree(), CatchFrames);
        DropSmoke.ExpectSignShows(Bay, "parts_rack", "1 part: console\nWorth 684 credits");
        SmokeChecks.Pass(this);
    }

    private string[] PanelLines() => Bay.Player.Tools.Readout.Split('\n');
}
