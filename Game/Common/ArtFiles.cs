using Godot;

namespace WriteOff.Game.Common;

/// <summary>
/// The one loader for art from the private assets repository mounted at <c>res://Assets/</c>. A clone can lack it,
/// and CI never checks it out, so a missing file is no error: the caller keeps its graybox look instead.
/// </summary>
public static class ArtFiles
{
    /// <summary>The resource at <paramref name="path"/>, or null when the path is empty or nothing is there.</summary>
    public static T? Load<T>(string path)
        where T : Resource =>
        path.Length > 0 && ResourceLoader.Exists(path) ? ResourceLoader.Load<T>(path) : null;
}
