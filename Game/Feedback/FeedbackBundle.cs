using Godot;
using WriteOff.Core.Feedback;

namespace WriteOff.Game.Feedback;

/// <summary>Saves a report into its own folder under the feedback folder.</summary>
public static class FeedbackBundle
{
    /// <summary>The folder a capture's report goes into.</summary>
    public static string FolderOf(FeedbackCapture capture, FeedbackTunables tunables) =>
        tunables.Folder.PathJoin(capture.Scene.FolderName);

    /// <summary>The report of the player's words, the capture and the newest log lines.</summary>
    public static FeedbackReport ReportOf(string text, FeedbackCapture capture, FeedbackTunables tunables) =>
        new FeedbackReport
        {
            Text = text,
            Scene = capture.Scene,
            HasScreenshot = capture.Screenshot is not null,
            Log = RecentLog.Tail(ReadLog(), tunables.LogLines),
        };

    /// <summary>Writes the report as Markdown, then the capture's last frame. Returns the first error, or Ok.</summary>
    public static Error Save(FeedbackReport report, FeedbackCapture capture, FeedbackTunables tunables)
    {
        var folder = FolderOf(capture, tunables);
        var made = MakeFolders(tunables.Folder, folder);
        if (made != Error.Ok)
        {
            return made;
        }

        var written = WriteText(folder.PathJoin(FeedbackReport.ReportFile), FeedbackMarkdown.Render(report));
        if (written != Error.Ok)
        {
            return written;
        }

        return SaveImage(capture.Screenshot, folder);
    }

    private static Error SaveImage(Image? image, string folder) =>
        image?.SavePng(folder.PathJoin(FeedbackReport.ScreenshotFile)) ?? Error.Ok;

    private static string ReadLog()
    {
        var path = ProjectSettings.GetSetting("debug/file_logging/log_path").AsString();
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        return file?.GetAsText() ?? $"(cannot read {path}: {FileAccess.GetOpenError()})";
    }

    private static Error MakeFolders(string parent, string folder)
    {
        var made = MakeFolder(parent);
        return made == Error.Ok ? MakeFolder(folder) : made;
    }

    // Not MakeDirRecursiveAbsolute: it prints an engine ERROR on failure, which fails the smoke run.
    private static Error MakeFolder(string path)
    {
        var made = DirAccess.MakeDirAbsolute(path);
        return made == Error.AlreadyExists ? Error.Ok : made;
    }

    private static Error WriteText(string path, string text)
    {
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        if (file is null)
        {
            return FileAccess.GetOpenError();
        }

        return file.StoreString(text) ? Error.Ok : file.GetError();
    }
}
