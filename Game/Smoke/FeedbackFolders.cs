using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The report folders a scripted check saves into: clearing them before and after the check, and finding the one
/// a check saved.
/// </summary>
public static class FeedbackFolders
{
    /// <summary>Deletes every report folder under <paramref name="root"/>, then the root itself.</summary>
    public static void Clear(string root)
    {
        // Listing a missing folder prints an engine ERROR, which fails the smoke run.
        if (!DirAccess.DirExistsAbsolute(root))
        {
            return;
        }

        foreach (var name in DirAccess.GetDirectoriesAt(root))
        {
            var folder = root.PathJoin(name);
            foreach (var file in DirAccess.GetFilesAt(folder))
            {
                DirAccess.RemoveAbsolute(folder.PathJoin(file));
            }

            DirAccess.RemoveAbsolute(folder);
        }

        DirAccess.RemoveAbsolute(root);
    }

    /// <summary>The one report folder under <paramref name="root"/>.</summary>
    /// <exception cref="System.InvalidOperationException">There is not exactly one.</exception>
    public static string Only(string root)
    {
        var folders = DirAccess.GetDirectoriesAt(root);
        SmokeChecks.ExpectEqual(folders.Length, 1, "the report folders saved");
        return root.PathJoin(folders[0]);
    }
}
