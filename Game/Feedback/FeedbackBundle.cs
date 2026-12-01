using Godot;
using WriteOff.Core.Feedback;

namespace WriteOff.Game.Feedback;

/// <summary>Saves a report into its own folder under the feedback folder.</summary>
public static class FeedbackBundle
{
    /// <summary>The folder a capture's report goes into.</summary>
    public static string FolderOf(FeedbackCapture capture, FeedbackTunables tunables) =>
        tunables.Folder.PathJoin(capture.Scene.FolderName);

    /// <summary>Writes the player's words and the capture as Markdown. Returns the first error, or Ok.</summary>
    public static Error Save(string text, FeedbackCapture capture, FeedbackTunables tunables)
    {
        var folder = FolderOf(capture, tunables);
        var made = MakeFolders(tunables.Folder, folder);
        if (made != Error.Ok)
        {
            return made;
        }

        var report = new FeedbackReport { Text = text, Scene = capture.Scene };
        return WriteText(folder.PathJoin(FeedbackReport.ReportFile), FeedbackMarkdown.Render(report));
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
