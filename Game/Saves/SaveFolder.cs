using System.Collections.Generic;
using System.IO;
using WriteOff.Core.Saves;

namespace WriteOff.Game.Saves;

/// <summary>The saves in a folder on disk, as <see cref="SaveFiles"/> names and reads them.</summary>
public sealed class SaveFolder(string folder)
{
    /// <summary>Writes <paramref name="game"/> as a new save and returns its slot.</summary>
    public SaveSlot Write(SavedGame game)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, SaveFiles.NameOf(game, Directory.EnumerateFiles(folder)));
        File.WriteAllText(path, SaveJson.Write(game));
        return new SaveSlot { Path = path, Day = game.Station.Day.Number, SavedAt = game.SavedAt };
    }

    /// <summary>Every save, the newest first.</summary>
    public IReadOnlyList<SaveSlot> List() =>
        Directory.Exists(folder) ? SaveFiles.Slots(Directory.EnumerateFiles(folder)) : [];

    public static SavedGame Read(SaveSlot slot) => SaveFiles.Read(File.ReadAllText(slot.Path), slot.Path);
}
