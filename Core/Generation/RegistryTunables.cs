using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// What the relay's public registry of ships says about the serial plate on a hauler's hull, and the plate itself, read
/// from <c>Data/generator.json</c>.
/// </summary>
public sealed record RegistryTunables
{
    /// <summary>
    /// The chance, from 0 to 1, that a hauler wears another maker's ship's serial. ASSUMPTION: about one in six, so
    /// that the evidence stays a rare find.
    /// </summary>
    public required float SwappedChance { get; init; }

    /// <summary>
    /// The chance, from 0 to 1, that the registry lists a hauler as lost with all hands. ASSUMPTION: about one in six,
    /// so that the evidence stays a rare find.
    /// </summary>
    public required float LostChance { get; init; }

    /// <summary>The letters a Halvorsen Yards serial starts with.</summary>
    public required string HalvorsenPrefix { get; init; }

    /// <summary>The letters a Meridian Kinetic serial starts with.</summary>
    public required string MeridianPrefix { get; init; }

    /// <summary>The letters a Corvane Haulage serial starts with.</summary>
    public required string CorvanePrefix { get; init; }

    /// <summary>The letters a Sato-Brandt serial starts with.</summary>
    public required string SatoBrandtPrefix { get; init; }

    /// <summary>The names the registry knows ships by, of which a swapped serial's ship has two.</summary>
    public required IReadOnlyList<string> Names { get; init; }

    /// <summary>The serial plate's full size along each axis, in metres.</summary>
    public required Vector3 PlateSize { get; init; }

    /// <summary>How far above the deck the middle of the serial plate stands, in metres.</summary>
    public required float PlateHeight { get; init; }

    public required IReadOnlyList<MaterialMass> PlateMaterials { get; init; }

    internal string PrefixOf(ShipMaker maker) => maker switch
    {
        ShipMaker.HalvorsenYards => HalvorsenPrefix,
        ShipMaker.MeridianKinetic => MeridianPrefix,
        ShipMaker.CorvaneHaulage => CorvanePrefix,
        _ => SatoBrandtPrefix,
    };

    internal IEnumerable<string> Problems() =>
        Chance("swapped_chance", SwappedChance)
            .Concat(Chance("lost_chance", LostChance))
            .Concat(SwappedChance + LostChance > 1 ? ["registry.swapped_chance and lost_chance add up to over 1"] : [])
            .Concat(EmptyPrefixes())
            .Concat(Names.Count < 2 ? ["registry.names needs at least two names"] : [])
            .Concat(TuningChecks.Positive("registry.plate_size", PlateSize))
            .Concat(TuningChecks.Positive("registry.plate_height", PlateHeight))
            .Concat(MaterialChecks.Of("registry.plate_materials", PlateMaterials));

    private IEnumerable<string> EmptyPrefixes() =>
        new (string Name, string Prefix)[]
        {
            ("halvorsen_prefix", HalvorsenPrefix),
            ("meridian_prefix", MeridianPrefix),
            ("corvane_prefix", CorvanePrefix),
            ("sato_brandt_prefix", SatoBrandtPrefix),
        }.Where(entry => entry.Prefix.Length == 0).Select(entry => $"registry.{entry.Name} is empty");

    private static IEnumerable<string> Chance(string name, float value) =>
        value is < 0 or > 1 ? [$"registry.{name} must be from 0 to 1"] : [];
}
