using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that the rescue explains itself on the screen. The two debug inputs put the player on 20 days of
/// food and water and drop the suit air to its last minutes. The rescue then comes after about 10 seconds, and the
/// HUD shows a notice with the Tender, the lost wreck and what each store lost, which stays up for more than 8
/// seconds, hides after about 20, and shows the same way when the player sits in the shuttle.
/// </summary>
public partial class RescueNoticeSmoke : Node
{
    private static readonly string[] Words =
    [
        "Your distress call was answered: the Tender took you in",
        "The wreck in your jaws is lost",
        "Food: lost 5,500 kcal (10%)",
        "Water: lost 8 L (10%)",
        "Oxygen: raised to 2 days",
    ];

    // At half a second of play a frame, a dozen seconds of play pass in two dozen frames.
    private const double Speed = 30;
    private const int DozenSeconds = 24;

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

        await Play(tree);
        ExpectShown("12 seconds in, 2 seconds after the rescue");
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.Text, string.Join('\n', Words), "the notice's words");
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, false, "whether the jaws still hold the wreck");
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
        SmokeChecks.Pass(this);
    }

    private static async Task RunOutOfAir(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, "dev_stores_20_days");
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
    }

    private static Task Play(SceneTree tree) => StationChecks.PlayFast(tree, Speed, DozenSeconds);

    private void ExpectShown(string when) =>
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.IsVisibleInTree(), true, $"whether the notice shows {when}");

    private void ExpectHidden(string when) =>
        SmokeChecks.ExpectEqual(Bay.Hud.Rescue.IsVisibleInTree(), false, $"whether the notice shows {when}");
}
