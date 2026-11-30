using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace WriteOff.Core.Tuning;

/// <summary>
/// Reads a data file into a tunables record. A missing value, an unknown name or an unusable number fails the load
/// with every problem listed, so a typo in a data file can never fall back to a silent default.
/// </summary>
public static class TuningJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,

        // System.Numerics keeps vector components in fields, so a vector reads as { "x": 1, "y": 0, "z": 2 }.
        IncludeFields = true,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { RequireVectorComponents } },
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false) },
    };

    /// <summary>Parses <paramref name="json"/> and validates it.</summary>
    /// <param name="json">The data file's text.</param>
    /// <param name="source">The file name, used in error messages.</param>
    /// <exception cref="InvalidDataException">The text does not fit the type, or a value is unusable.</exception>
    public static T Parse<T>(string json, string source)
        where T : ITunables
    {
        T? value;
        try
        {
            value = JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (JsonException e)
        {
            throw new InvalidDataException($"{source}: {Describe(e)}", e);
        }

        if (value is null)
        {
            throw new InvalidDataException($"{source}: the file holds null instead of an object.");
        }

        ThrowIfAny(value.Problems(), source);
        return value;
    }

    /// <summary>Fails with every problem listed, when there are any.</summary>
    /// <param name="problems">What is wrong with the data, one sentence each.</param>
    /// <param name="source">The file name, used in the error message.</param>
    /// <exception cref="InvalidDataException">There is at least one problem.</exception>
    public static void ThrowIfAny(IEnumerable<string> problems, string source)
    {
        var listed = problems.ToList();
        if (listed.Count > 0)
        {
            throw new InvalidDataException($"{source}: {string.Join("; ", listed)}");
        }
    }

    // Without this, a vector that leaves out a component would read that component as 0.
    private static void RequireVectorComponents(JsonTypeInfo info)
    {
        if (info.Type.Namespace != typeof(Vector3).Namespace)
        {
            return;
        }

        foreach (var component in info.Properties)
        {
            component.IsRequired = true;
        }
    }

    // Some serializer messages leave out where the bad value was. Add the path when they do.
    private static string Describe(JsonException e) =>
        e.Path is null || e.Message.Contains(e.Path, StringComparison.Ordinal)
            ? e.Message
            : $"{e.Message} Path: {e.Path}";
}
