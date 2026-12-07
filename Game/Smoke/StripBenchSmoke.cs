using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: a wall panel left on the strip bench is worked on, then taken apart into four loose components,
/// one of each of its materials, which lie in the bench's box while every bin stays empty.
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
        var lines = Bay.Drops.GetNode<Label3D>("strip_bench_sign").Text.Split('\n');
        SmokeChecks.ExpectEqual(lines.Length, 5, $"the lines on the bench sign {string.Join(" | ", lines)}");
        ExpectComponent(lines, "48 kg", "light alloy");
        ExpectComponent(lines, "6 kg", "insulation foam");
        ExpectComponent(lines, "4 kg", "copper");
        ExpectComponent(lines, "2 kg", "ferrous");
        ExpectEmptyBins();
        SmokeChecks.Pass(this);
    }

    // The bench sign names the loose component of this mass and material, which lies in its box, on one line.
    private static void ExpectComponent(string[] lines, string mass, string material)
    {
        var named = lines.Count(line => $" {line} ".Contains($" {mass} ") && line.Contains(material));
        SmokeChecks.ExpectEqual(named, 1, $"the bench sign's lines on the {mass} {material} component");
    }

    private void ExpectEmptyBins()
    {
        var bins = Bay.Drops.Reports.OfType<BinReport>().Select(report => report.Point).ToList();
        SmokeChecks.ExpectEqual(bins.Count, 6, "the material bins");
        foreach (var bin in bins)
        {
            var sign = Bay.Drops.GetNode<Label3D>($"{bin.Id}_sign").Text;
            SmokeChecks.ExpectEqual(sign, $"{bin.Title}\nEmpty", $"the sign of the {bin.Id}");
        }
    }
}
