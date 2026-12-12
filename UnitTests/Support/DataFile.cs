using WriteOff.Core.Tuning;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>Loads the real files in <c>Data/</c>, which the test project copies next to the test assembly.</summary>
internal static class DataFile
{
    public static T Load<T>(string name)
        where T : ITunables =>
        TuningJson.Parse<T>(Text(name), name);

    /// <summary>The file's text, for a test that loads a changed copy.</summary>
    public static string Text(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", name));

    /// <summary>
    /// What loading file <paramref name="name"/> says is wrong once <paramref name="edit"/> has changed one value. The
    /// edit has to change the file, so a typo in it cannot pass for a file that loads.
    /// </summary>
    public static string ProblemOf<T>(string name, Edit edit)
        where T : ITunables
    {
        var json = Text(name).ReplaceLineEndings("\n");
        var broken = json.Replace(edit.Find, edit.Replace, StringComparison.Ordinal);
        Assert.NotEqual(json, broken);

        return Assert.Throws<InvalidDataException>(() => TuningJson.Parse<T>(broken, name)).Message;
    }

    /// <summary>Text to find in a data file and the text to put in its place.</summary>
    public readonly record struct Edit(string Find, string Replace);
}
