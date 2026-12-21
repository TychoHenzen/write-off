using System.Text.Json;
using System.Text.Json.Serialization;

namespace WriteOff.Core.Saves;

/// <summary>How a save is written as JSON and read back, value for value.</summary>
public static class SaveJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        // System.Numerics keeps vector and quaternion components in fields.
        IncludeFields = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>The value <paramref name="json"/> holds, which <paramref name="source"/> wrote.</summary>
    /// <exception cref="InvalidDataException">The text is not a whole value of the type.</exception>
    public static T Read<T>(string json, string source)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, Options)
                ?? throw new InvalidDataException($"{source}: the file holds null instead of an object.");
        }
        catch (Exception e) when (e is JsonException or ArgumentException)
        {
            throw new InvalidDataException($"{source}: {e.Message}", e);
        }
    }
}
