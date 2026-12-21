using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Smoke;

/// <summary>The time the rescue's notice stays up, played fast and checked on the screen.</summary>
public sealed class RescueNoticeClock(BreakingBay bay)
{
    // At half a second of play a frame, a dozen seconds of play pass in two dozen frames.
    private const double Speed = 30;
    private const int DozenSeconds = 24;

    public static Task Play(SceneTree tree) => StationChecks.PlayFast(tree, Speed, DozenSeconds);

    // The end-day key puts the dawn's page away without ending the day, and the notice's time starts then.
    /// <summary>Puts the dawn's page away with its key and checks how long the notice then stays.</summary>
    public async Task ClosePageAndTime(SceneTree tree)
    {
        var page = bay.Hud.GetNode<PageScreen>("PageLayer/Page");
        var day = bay.Stores.Today.Number;
        SmokeChecks.ExpectEqual(page.IsOpen, true, "whether the dawn's page is up");
        await SmokeChecks.Tap(tree, UiActions.EndDay);
        SmokeChecks.ExpectEqual(page.IsOpen, false, "whether the dawn's page is up after its key");
        SmokeChecks.ExpectEqual(bay.Stores.Today.Number, day, "the day after the page's key");
        await Play(tree);
        ExpectShown("12 seconds after the page closed");
        await Play(tree);
        ExpectHidden("24 seconds after the page closed");
    }

    public void ExpectShown(string when) =>
        SmokeChecks.ExpectEqual(bay.Hud.Rescue.IsVisibleInTree(), true, $"whether the notice shows {when}");

    public void ExpectHidden(string when) =>
        SmokeChecks.ExpectEqual(bay.Hud.Rescue.IsVisibleInTree(), false, $"whether the notice shows {when}");
}
