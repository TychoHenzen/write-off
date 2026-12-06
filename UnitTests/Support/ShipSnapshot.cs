using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// A generated ship as committed under <c>Generation/Snapshots/</c>: its stats, and its parts and joints in the form
/// of a ship file. The file is embedded in the test assembly, so reading it touches no file.
/// </summary>
internal sealed record ShipSnapshot : ITunables
{
    public required ShipStats Stats { get; init; }

    public required ShipDefinition Ship { get; init; }

    public static ShipSnapshot Load(string name)
    {
        using var stream = typeof(ShipSnapshot).Assembly.GetManifestResourceStream($"Snapshots/{name}")
            ?? throw new InvalidOperationException($"The snapshot {name} is not embedded in the test assembly.");
        using var reader = new StreamReader(stream);
        return TuningJson.Parse<ShipSnapshot>(reader.ReadToEnd(), name);
    }

    public IEnumerable<string> Problems() => this.Ship.Problems();
}
