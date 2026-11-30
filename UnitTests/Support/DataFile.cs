using WriteOff.Core.Tuning;

namespace WriteOff.UnitTests.Support;

/// <summary>Loads the real files in <c>Data/</c>, which the test project copies next to the test assembly.</summary>
internal static class DataFile
{
    public static T Load<T>(string name)
        where T : ITunables =>
        TuningJson.Parse<T>(Text(name), name);

    /// <summary>The file's text, for a test that loads a changed copy.</summary>
    public static string Text(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", name));
}
