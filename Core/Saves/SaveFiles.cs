using System.Globalization;
using System.Text.RegularExpressions;

namespace WriteOff.Core.Saves;

/// <summary>
/// The files of the saves, one each, so an earlier save stays when a new one is made. A file's name carries the time
/// and day, so listing the saves reads no file.
/// </summary>
public static partial class SaveFiles
{
    private const string Stamp = "yyyyMMdd-HHmmssfff";

    /// <summary>A file name for <paramref name="game"/> that none of <paramref name="taken"/> has.</summary>
    public static string NameOf(SavedGame game, IEnumerable<string> taken)
    {
        var at = game.SavedAt.ToString(Stamp, CultureInfo.InvariantCulture);
        var stem = string.Create(CultureInfo.InvariantCulture, $"{at}-day{game.Station.Day.Number}");
        var used = taken.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        // Two saves in the same millisecond still keep both.
        return Enumerable.Range(1, int.MaxValue)
            .Select(number => number == 1 ? $"{stem}.json" : $"{stem}-{number}.json")
            .First(name => !used.Contains(name));
    }

    /// <summary>The saves among <paramref name="paths"/>, the newest first.</summary>
    public static IReadOnlyList<SaveSlot> Slots(IEnumerable<string> paths) =>
        [.. paths.SelectMany(Slot).OrderByDescending(slot => slot.SavedAt)];

    /// <summary>The save <paramref name="json"/> holds, which <paramref name="source"/> wrote.</summary>
    /// <exception cref="InvalidDataException">The text is not a save of this layout.</exception>
    public static SavedGame Read(string json, string source)
    {
        var game = SaveJson.Read<SavedGame>(json, source);
        if (game.Version != SavedGame.CurrentVersion)
        {
            throw new InvalidDataException($"{source}: it was written by another version of the game.");
        }

        var damaged = game.Board.Problems().ToList();
        return damaged.Count == 0
            ? game
            : throw new InvalidDataException($"{source}: its board is damaged at {string.Join(", ", damaged)}.");
    }

    private static IEnumerable<SaveSlot> Slot(string path)
    {
        var match = FileName().Match(Path.GetFileName(path));
        var culture = CultureInfo.InvariantCulture;
        if (!DateTime.TryParseExact(match.Groups["at"].Value, Stamp, culture, DateTimeStyles.None, out var at))
        {
            yield break;
        }

        var day = int.Parse(match.Groups["day"].Value, CultureInfo.InvariantCulture);
        yield return new SaveSlot { Path = path, Day = day, SavedAt = at };
    }

    [GeneratedRegex(@"^(?<at>\d{8}-\d{9})-day(?<day>\d{1,9})(-\d+)?\.json$")]
    private static partial Regex FileName();
}
