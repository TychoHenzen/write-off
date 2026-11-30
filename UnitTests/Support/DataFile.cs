using WriteOff.Core.Tuning;

namespace WriteOff.UnitTests.Support;

/// <summary>Loads the real files in <c>Data/</c>, which the test project copies next to the test assembly.</summary>
internal static class DataFile
{
    public static T Load<T>(string name)
        where T : ITunables =>
        TuningJson.Parse<T>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", name)), name);
}
