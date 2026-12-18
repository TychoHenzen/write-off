using System.Collections;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using WriteOff.Core.Generation;
using WriteOff.Core.Tuning;

/// <summary>
/// Writes every <c>seed-&lt;number&gt;.json</c> in a saved-ship folder again from the code, in the layout the file has,
/// so only what the code changed shows in its diff. <c>tools/snapshots/record.mjs</c> runs it from the folder that
/// holds <c>Data/</c>, and names the folder and the seeds. Every file is made before the first is written, so a
/// generator error leaves them all as they were.
/// </summary>
internal static class Recorder
{
    // The names and enum spellings TuningJson reads a file with.
    private static readonly JsonSerializerOptions Compact = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        IncludeFields = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { LeaveOutWhatIsNotThere } },
    };

    private static readonly JsonSerializerOptions Indented = new(Compact) { WriteIndented = true };

    private static void Main(string[] args)
    {
        var folder = args[0];
        var tunables = TuningJson.Parse<GeneratorTunables>(File.ReadAllText("Data/generator.json"), "generator.json");
        var files = args.Skip(1)
            .Select(seed => (Path: Path.Combine(folder, $"seed-{seed}.json"), Seed: int.Parse(seed)))
            .Select(file => (file.Path, Text: Recorded(file.Seed, tunables)))
            .ToList();
        foreach (var file in files)
        {
            File.WriteAllText(file.Path, file.Text);
        }
    }

    private static string Recorded(int seed, GeneratorTunables tunables)
    {
        var made = ShipGenerator.Generate(seed, tunables.History);
        var ship = JsonSerializer.SerializeToNode(GeneratedShipAssembly.Define(made, tunables), Compact)!.AsObject();
        var stats = JsonSerializer.Serialize(made.Stats, Indented).Split('\n').Select(line => line.Trim());
        var fields = ship.Select(field => $"    \"{field.Key}\": {Written(field.Value!)}");
        return $"{{\n  \"stats\": {string.Join(' ', stats)},\n  \"ship\": {{\n{string.Join(",\n", fields)}\n  }}\n}}\n";
    }

    // A list takes one line for each thing in it, so a change to one part shows as one changed line.
    private static string Written(JsonNode value) => value is JsonArray items
        ? $"[\n{string.Join(",\n", items.Select(item => "      " + item!.ToJsonString()))}\n    ]"
        : value.ToJsonString();

    // A ship file holds no computed value, and leaves out a list, word or number that a part does not have. A vector
    // states all three of its components.
    private static void LeaveOutWhatIsNotThere(JsonTypeInfo type)
    {
        foreach (var property in type.Properties.Where(_ => type.Type != typeof(Vector3)))
        {
            property.ShouldSerialize = property.Set is null ? (_, _) => false : (_, value) => IsThere(value);
        }
    }

    private static bool IsThere(object? value) => value switch
    {
        IEnumerable items => items.GetEnumerator().MoveNext(),
        int number => number != 0,
        float number => number != 0,
        _ => value is not null,
    };
}
