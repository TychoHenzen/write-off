using System.Text.Json;
using System.Text.Json.Serialization;

namespace WriteOff.Core.Materials;

/// <summary>
/// Reads a <see cref="Material"/> from its id string. Whether the id names a listed stream is checked against
/// <c>Data/sorting.json</c> once both files are loaded.
/// </summary>
public sealed class MaterialJsonConverter : JsonConverter<Material>
{
    public override Material Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var id = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        return string.IsNullOrWhiteSpace(id)
            ? throw new JsonException("A material must be a non-empty string, such as \"ferrous\".")
            : new Material(id);
    }

    public override void Write(Utf8JsonWriter writer, Material value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Id);
}
