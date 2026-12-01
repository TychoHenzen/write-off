using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The steps of <see cref="FeedbackSmoke"/> after a report is saved: what the saved folder holds, and a second
/// report whose notice must outlast the time of the first one's.
/// </summary>
public static class FeedbackSaves
{
    /// <summary>How long the smoke run's notices stay up: 30 frames at its 60 frames a second.</summary>
    public const double NoticeSeconds = 0.5;

    /// <summary>The words the player types into the form.</summary>
    public const string Words = "The cutter stalled on the keel weld.";

    /// <summary>A line printed just before Send, which the report's log tail must hold.</summary>
    public const string Marker = "FeedbackSmoke log marker";

    // The second report saves 16 frames after the first: 10 here, 2 for the key, 1 for typing, 3 for the click.
    // 20 frames later the first notice's 30 frames are over and the second's are not; 20 more and both are.
    private const int BetweenSendsFrames = 10;
    private const int PastNoticeFrames = 20;

    /// <summary>Checks the one report folder under <paramref name="root"/> and the notice that names it.</summary>
    public static void ExpectReport(FeedbackForm form, string root)
    {
        var folder = FeedbackFolders.Only(root);
        SmokeChecks.ExpectEqual(form.Notice.Text, NoticeOf(folder), "the saved notice");
        // Headless, the renderer gives no image, so the report folder holds no screenshot.
        SmokeChecks.ExpectEqual(string.Join(",", DirAccess.GetFilesAt(folder)), "report.md", "the files saved");
        var report = FileAccess.GetFileAsString(folder.PathJoin(FeedbackReport.ReportFile));
        foreach (var part in new[] { Words, "## Context", "## Bay", "- Screenshot: none", "## Recent log", Marker })
        {
            var held = report.Contains(part, StringComparison.Ordinal);
            SmokeChecks.ExpectEqual(held, true, $"whether report.md holds {part}");
        }
    }

    /// <summary>
    /// Sends a second report while the first notice is up, then checks that the second notice is still up when the
    /// first one's time is over, and gone once its own is.
    /// </summary>
    public static async Task SecondNoticeOutlastsTheFirst(SceneTree tree, FeedbackForm form, string root)
    {
        FeedbackFolders.Clear(root);
        await SmokeChecks.PhysicsFrames(tree, BetweenSendsFrames);
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        await SmokeGui.Type(tree, Words);
        await SmokeGui.Click(tree, form.Send);
        var notice = NoticeOf(FeedbackFolders.Only(root));
        await SmokeChecks.PhysicsFrames(tree, PastNoticeFrames);
        SmokeChecks.ExpectEqual(form.Notice.Text, notice, "the second notice when the first one's time is over");
        await SmokeChecks.PhysicsFrames(tree, PastNoticeFrames);
        SmokeChecks.ExpectEqual(form.Notice.Text, string.Empty, "the second notice when its own time is over");
    }

    private static string NoticeOf(string folder) => $"Feedback saved to {ProjectSettings.GlobalizePath(folder)}";
}
