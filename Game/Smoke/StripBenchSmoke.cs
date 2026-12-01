using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: a wall panel left on the strip bench is worked on, then taken apart, and each of its four
/// materials is credited to its own bin as clean stock.
/// </summary>
public partial class StripBenchSmoke : Node
{
    // One second in, the bench is a fifth of the way through the panel.
    private const int SetupFrames = 60;

    // sorting.json: 1 s to set up plus 60 kg at 15 kg/s is 5 s, which the 6 s of both waits cover with frames to spare.
    private const int StripFrames = 300;

    private static readonly PartId Panel = new("panel-port-1a");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Panel));
        var body = DropSmoke.Place(Bay, Panel, DropSmoke.Center(Bay, "strip_bench"));
        await SmokeChecks.PhysicsFrames(GetTree(), SetupFrames);

        var sign = Bay.Drops.GetNode<Label3D>("strip_bench_sign").Text;
        var work = DropSmoke.Report<BenchReport>(Bay, "strip_bench").Work;
        SmokeChecks.ExpectEqual(work?.Part, Panel, "the part the bench works on");
        SmokeChecks.ExpectEqual(sign.StartsWith("Strip bench\nStripping panel-port-1a: "), true, $"the sign {sign}");
        await SmokeChecks.PhysicsFrames(GetTree(), StripFrames);

        SmokeChecks.ExpectEqual(Bay.Ship.Graph.Has(Panel), false, "whether the ship still has the panel");
        SmokeChecks.ExpectEqual(IsInstanceValid(body), false, "whether the panel's body is still there");
        DropSmoke.ExpectFieldBodies(Bay, "once the bench strips the panel");
        ExpectStripped("light_alloy_bin", 48);
        ExpectStripped("insulation_foam_bin", 6);
        ExpectStripped("copper_bin", 4);
        ExpectStripped("ferrous_bin", 2);
        var alloy = Bay.Drops.GetNode<Label3D>("light_alloy_bin_sign").Text;
        SmokeChecks.ExpectEqual(alloy, "Light alloy bin\n48 kg stripped\n100% light alloy, grade A", "the alloy sign");
        SmokeChecks.Pass(this);
    }

    private void ExpectStripped(string bin, double mass) =>
        SmokeChecks.ExpectEqual(DropSmoke.Report<BinReport>(Bay, bin).Stripped, mass, $"the {bin}'s stripped mass");
}
