using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A step of <see cref="FeedbackSmoke"/>: while two reports are being filed, the line shows the newer report, and
/// only its result, whichever filing ends first. The smoke run's gh answers at once, so this step finishes the
/// filings itself.
/// </summary>
public static class NoticeOrder
{
    private const string Older = "user://feedback/older";
    private const string Newer = "user://feedback/newer";
    private const string Address = "https://github.com/TychoHenzen/write-off/issues/131";

    // Long enough for a timer that an older filing started to have cleared the line.
    private const int PastNoticeFrames = 50;
    private const int ResultFrames = 3;

    public static async Task Expect(SceneTree tree, SavedNotice notice, double seconds)
    {
        await OlderEndsFirst(tree, notice, seconds);
        await NewerEndsFirst(tree, notice, seconds);
    }

    private static async Task OlderEndsFirst(SceneTree tree, SavedNotice notice, double seconds)
    {
        var older = new TaskCompletionSource<FeedbackFiling>();
        var newer = new TaskCompletionSource<FeedbackFiling>();
        notice.Announce(Older, older.Task, seconds);
        notice.Announce(Newer, newer.Task, seconds);
        older.SetResult(FeedbackFiling.Unfiled("no network"));
        await SmokeChecks.PhysicsFrames(tree, PastNoticeFrames);
        ExpectShown(notice, Filing(Newer), "the newer notice when the older filing ended first");
        var filed = FeedbackFiling.Filed(Address, boardProblem: null);
        newer.SetResult(filed);
        await SmokeChecks.PhysicsFrames(tree, ResultFrames);
        ExpectShown(notice, filed.Notice(Globalized(Newer)), "the newer filing's result after the older one's end");
        await SmokeChecks.PhysicsFrames(tree, PastNoticeFrames);
        ExpectCleared(notice, "the newer filing's result when its own time is over");
    }

    private static async Task NewerEndsFirst(SceneTree tree, SavedNotice notice, double seconds)
    {
        var older = new TaskCompletionSource<FeedbackFiling>();
        var newer = new TaskCompletionSource<FeedbackFiling>();
        notice.Announce(Older, older.Task, seconds);
        notice.Announce(Newer, newer.Task, seconds);
        var filed = FeedbackFiling.Filed(Address, boardProblem: null);
        newer.SetResult(filed);
        await SmokeChecks.PhysicsFrames(tree, ResultFrames);
        older.SetResult(FeedbackFiling.Unfiled("no network"));
        await SmokeChecks.PhysicsFrames(tree, ResultFrames);
        ExpectShown(notice, filed.Notice(Globalized(Newer)), "the newer filing's result after the older one's end");
        await SmokeChecks.PhysicsFrames(tree, PastNoticeFrames);
        ExpectCleared(notice, "the newer filing's result when its own time is over");
    }

    private static string Globalized(string folder) => ProjectSettings.GlobalizePath(folder);

    private static string Filing(string folder) => $"Feedback saved to {Globalized(folder)}, filing a GitHub issue";

    private static void ExpectShown(SavedNotice notice, string text, string what)
    {
        SmokeChecks.ExpectEqual(notice.Text, text, what);
        SmokeChecks.ExpectEqual(notice.Visible, true, $"whether the line shows {what}");
    }

    private static void ExpectCleared(SavedNotice notice, string what)
    {
        SmokeChecks.ExpectEqual(notice.Text, string.Empty, what);
        SmokeChecks.ExpectEqual(notice.Visible, false, $"whether the line is hidden after {what}");
    }
}
