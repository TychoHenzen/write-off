using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The step of <see cref="FeedbackSmoke"/> that saves a report whose capture holds an image, because a headless run
/// takes none: the saved folder must hold screenshot.png beside report.md, and report.md must name it.
/// </summary>
public static class FeedbackScreenshotSaves
{
    private const int Side = 8;

    /// <summary>Saves a report with a screenshot under the tunables' folder and checks the folder it makes.</summary>
    public static void Expect(BreakingBay bay, FeedbackTunables tunables)
    {
        FeedbackFolders.Clear(tunables.Folder);
        var image = Image.CreateEmpty(Side, Side, false, Image.Format.Rgba8);
        var capture = FeedbackCapture.Take(bay).WithScreenshot(image);
        var report = FeedbackBundle.ReportOf(FeedbackSaves.Words, capture, tunables);
        var saved = FeedbackBundle.Save(report, capture, tunables);
        SmokeChecks.ExpectEqual(saved, Error.Ok, "the save of a report with an image");

        var folder = FeedbackFolders.Only(tunables.Folder);
        var files = string.Join(",", DirAccess.GetFilesAt(folder));
        SmokeChecks.ExpectEqual(files, "report.md,screenshot.png", "the files saved with an image");
        var text = FileAccess.GetFileAsString(folder.PathJoin(FeedbackReport.ReportFile));
        var named = text.Contains($"- Screenshot: {FeedbackReport.ScreenshotFile}", System.StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(named, true, "whether report.md names the screenshot");
        var loaded = Image.LoadFromFile(folder.PathJoin(FeedbackReport.ScreenshotFile));
        SmokeChecks.ExpectEqual(loaded.GetWidth(), Side, "the width of the saved screenshot");
        FeedbackFolders.Clear(tunables.Folder);
    }
}
