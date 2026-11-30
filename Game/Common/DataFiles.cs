using Godot;
using WriteOff.Core.Tuning;

namespace WriteOff.Game.Common;

/// <summary>The one loader for <c>res://Data/*.json</c>. Nodes read their tunables through it at startup.</summary>
public static class DataFiles
{
    private const string Folder = "res://Data/";

    /// <summary>Reads and validates a data file.</summary>
    /// <param name="name">The file name inside <c>Data/</c>, such as <c>eva.json</c>.</param>
    /// <exception cref="System.IO.InvalidDataException">The file is missing or does not fit the type.</exception>
    public static T Load<T>(string name)
        where T : ITunables
    {
        using var file = FileAccess.Open(Folder + name, FileAccess.ModeFlags.Read)
            ?? throw new System.IO.InvalidDataException($"{name}: cannot open it ({FileAccess.GetOpenError()})");
        return TuningJson.Parse<T>(file.GetAsText(), name);
    }
}
