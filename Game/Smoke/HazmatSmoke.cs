using System.Linq;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>A reactor core cut from the wreck reaches the hazmat locker and shows both buyers' offers.</summary>
public partial class HazmatSmoke : Node
{
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await SmokeChecks.Tap(tree, "dev_reactor_core_in_locker");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);

        var report = DropSmoke.Report<HazmatReport>(Bay, "hazmat_locker");
        SmokeChecks.ExpectEqual(report.Cores.Count > 0, true, "whether a reactor core reached the hazmat locker");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "licensed handler offers a bounty of 600 credits");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "broker offers 900 credits");
        DropSmoke.ExpectSignShows(Bay, "hazmat_locker", "no questions asked");
        var lots = ReportStock.Of(Bay.Drops.Reports).Where(lot => lot.Channel == HazmatTerms.Channel).ToList();
        SmokeChecks.ExpectEqual(lots.Count > 0, true, "whether the locker has reactor cores for sale");
        SmokeChecks.ExpectEqual(lots.All(lot => lot.Offer == 600 && lot.Buyer == "the licensed handler"), true,
            "whether each core has the licensed handler's bounty");
        SmokeChecks.Pass(this);
    }
}
