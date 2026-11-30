using System.Text.Json;
using System.Text.Json.Serialization;

namespace WriteOff.Core.Tuning;

/// <summary>
/// Reads a value that a data file writes as its id string, such as a material. An empty or missing id fails the load.
/// Whether the id names something the game knows is checked once every file is loaded.
/// </summary>
public abstract class IdJsonConverter<T> : JsonConverter<T>
{
    private readonly string _problem;

    /// <param name="noun">What the value is, for the error: <c>material</c>.</param>
    /// <param name="example">A valid id, for the error: <c>ferrous</c>.</param>
    protected IdJsonConverter(string noun, string example) =>
        _problem = $"A {noun} must be a non-empty string, such as \"{example}\".";

    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var id = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        return string.IsNullOrWhiteSpace(id) ? throw new JsonException(_problem) : Create(id);
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        writer.WriteStringValue(IdOf(value));

    /// <summary>The value an id names.</summary>
    protected abstract T Create(string id);

    /// <summary>The id a value is written as.</summary>
    protected abstract string IdOf(T value);
}
