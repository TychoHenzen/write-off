using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the rescue explains itself on the screen. The two debug inputs put the player on 20 days of
/// food and water and drop the suit air to its last minutes. The rescue then comes after about 10 seconds, and the
/// HUD shows a notice with the Tender, the lost wreck and what each store lost, which stays up for more than 8
/// seconds, hides after about 20, and shows the same way when the player sits in the shuttle. A second rescue, with
/// the jaws empty by then, says no wreck is lost. The rescue is also the night's sleep: a player who would have
/// dozed off two seconds after it wakes rested.
/// </summary>
public partial class RescueNoticeSmoke : Node
{
    private const string Tender = "Your distress call was answered: the Tender took you in";
    private const string LostWreck = "The wreck in your jaws is lost";
    private const string NoWreck = "Your jaws were empty, so no wreck is lost";
    private const string Stores = "Food: lost 5,500 kcal (10%)\nWater: lost 8 L (10%)\nOxygen: raised to 2 days";

    // At half a second of play a frame, a dozen seconds of play pass in two dozen frames.
    private const double Speed = 30;
    private const int DozenSeconds = 24;
    private const double Dozen = 12;
    private const float Open = 0.01f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        await RunOutOfAir(tree);
        ExpectHidden("before the rescue");
        DozeOffInADozenSeconds();

        await Play(tree);
        ExpectShown("12 seconds in, 2 seconds after the rescue");
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.Text, Notice(LostWreck), "the notice's words");
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, false, "whether the jaws still hold the wreck");
        SmokeChecks.ExpectAbove(Bay.Player.Tired.ControlResponse, 1 - Open, "the controls a rescued player keeps");
        await Play(tree);
        ExpectShown("24 seconds in, 14 seconds after the rescue");
        await Play(tree);
        ExpectHidden("36 seconds in, 26 seconds after the rescue");

        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Boarded, "the shuttle after the board key");
        await RunOutOfAir(tree);
        await Play(tree);
        SmokeChecks.ExpectEqual(Bay.Hud.Supplies.IsVisibleInTree(), false, "whether the supplies show in the cockpit");
        ExpectShown("in the cockpit, 2 seconds after the second rescue");
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.Text, Notice(NoWreck), "the second notice's words, with empty jaws");
        SmokeChecks.Pass(this);
    }

    private static string Notice(string wreck) => $"{Tender}\n{wreck}\n{Stores}";

    private static async Task RunOutOfAir(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_stores_20_days");
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
    }

    private static Task Play(SceneTree tree) => StationChecks.PlayFast(tree, Speed, DozenSeconds);

    // The player has been awake so long that, a second into a severe wave, the next dozen seconds would be over. Only
    // the rescue's night of sleep, about 10 seconds in, can keep the controls open at the end of them.
    private void DozeOffInADozenSeconds()
    {
        var tunables = DataFiles.Load<TirednessTunables>("tiredness.json");
        Bay.Player.Tired.SetAwakeSeconds(TirednessChecks.WaveAt(tunables, tunables.SevereAfterSeconds, 1) - Dozen);
    }

    private void ExpectShown(string when) =>
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.IsVisibleInTree(), true, $"whether the notice shows {when}");

    private void ExpectHidden(string when) =>
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.IsVisibleInTree(), false, $"whether the notice shows {when}");
}
