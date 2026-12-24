using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class RegistryTunablesTests
{
    private const string OtherNames = ", \"Ostara\", \"Pale Harvest\", \"Wren of Tamsin\", " +
        "\"Lantern Bay\", \"Iron Margaret\", \"Kestrel Dawn\", \"Long Meridian\"]";

    [Theory]
    [InlineData("\"swapped_chance\": 0.17", "\"swapped_chance\": 1.5", "registry.swapped_chance must be from 0 to 1")]
    [InlineData("\"lost_chance\": 0.17", "\"lost_chance\": -1", "registry.lost_chance must be from 0 to 1")]
    [InlineData("\"swapped_chance\": 0.17", "\"swapped_chance\": 0.9", "add up to over 1")]
    [InlineData("\"halvorsen_prefix\": \"HY\"", "\"halvorsen_prefix\": \"\"", "registry.halvorsen_prefix is empty")]
    [InlineData("\"meridian_prefix\": \"MK\"", "\"meridian_prefix\": \"\"", "registry.meridian_prefix is empty")]
    [InlineData(OtherNames, "]", "registry.names needs at least two")]
    [InlineData("\"x\": 1.6, \"y\": 0.5", "\"x\": 0, \"y\": 0.5", "registry.plate_size.x must be above 0")]
    [InlineData("\"plate_height\": 1.4", "\"plate_height\": 0", "registry.plate_height must be above 0")]
    [InlineData("\"ferrous\", \"mass\": 6 }]", "\"ferrous\", \"mass\": 0 }]", "registry.plate_materials")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<GeneratorTunables>("generator.json", new(find, replace)),
            StringComparison.Ordinal);
}
