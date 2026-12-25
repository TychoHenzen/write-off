using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Generation;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the batch preview on data that fails every even seed but the fourth: those cards show no ship,
/// wear a box of their own and cannot be picked, so that a click on one leaves the preview open. Seed 4 is a Corvane
/// ship, built in the Halvorsen way, so it stays under the top.
/// </summary>
public partial class FailedSeedSmoke : Node
{
    // A top of 30,000 credits turns every Meridian and Sato-Brandt ship down, and with no rebuild allowed its seed
    // gives no ship.
    private const int MeridianTooDear = 30000;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        var shipped = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        var value = shipped.Value with { MaxValue = MeridianTooDear };
        var failing = shipped with { Value = value, MaxRejects = 0 };
        var yard = new Shipyard(failing, Bay.Ship.Art);
        Bay.Batch.Configure(new Berth(Bay, DataFiles.Load<BayLayout>("bay.json"), yard));
        await SmokeChecks.Tap(GetTree(), UiActions.BatchPreview);
        BatchCards.Expect(Bay.Batch, failing);
        ExpectEveryEvenSeedFailed();

        await SmokeGui.Click(GetTree(), Bay.Batch.Ships[1]);
        SmokeChecks.ExpectEqual(Bay.Batch.Visible, true, "whether a click on a failed card left the preview open");
        SmokeChecks.Pass(this);
    }

    private void ExpectEveryEvenSeedFailed()
    {
        var failed = Bay.Batch.Ships.Select((card, at) => (card, Seed: at + 1)).Where(entry => entry.card.Disabled);
        var seeds = string.Join(' ', failed.Select(entry => entry.Seed));
        SmokeChecks.ExpectEqual(seeds, "2 6 8 10 12", "the failed seeds");

        var card = Bay.Batch.Ships[1];
        var sameBox = card.GetThemeStylebox("disabled") == card.GetThemeStylebox("normal");
        SmokeChecks.ExpectEqual(sameBox, false, "whether a failed card wears a good card's box");
    }
}
