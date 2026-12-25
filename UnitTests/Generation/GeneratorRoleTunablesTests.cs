using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Unusable roles, added makers and their data in <c>generator.json</c> fail the load.</summary>
public sealed class GeneratorRoleTunablesTests
{
    private const string TankerSizes =
        "\"sizes\": [{ \"length\": 48, \"holds\": 1 }, { \"length\": 62, \"holds\": 2 }, " +
        "{ \"length\": 69, \"holds\": 3 }]";

    [Theory]
    [InlineData("\"share\": 2, \"front\"", "\"share\": 0, \"front\"", "roles.roles[1].share must be above 0")]
    [InlineData("\"hold\": \"tank\", ", "", "roles.roles[1].hold is missing")]
    [InlineData(TankerSizes, "\"sizes\": []", "roles.roles[1].sizes is empty")]
    [InlineData(
        "\"length\": 62, \"holds\": 2 }, { \"length\": 69, \"holds\": 3 }]",
        "\"length\": 62, \"holds\": 3 }]",
        "roles.Tanker: a 62 m ship leaves a bulk module shorter than layout.shortest_hold")]
    [InlineData("\"role\": \"liner\"", "\"role\": \"tanker\"", "roles.roles names Liner other than once")]
    [InlineData("\"batch_scan\": 400", "\"batch_scan\": 0", "batch_scan must be above 0")]
    [InlineData("\"from\": 5, \"to\": 25", "\"from\": 5, \"to\": 2", "history.condition.late_age must run up")]
    [InlineData("\"corvane_prefix\": \"CH\"", "\"corvane_prefix\": \"\"", "registry.corvane_prefix is empty")]
    [InlineData("\"sato_brandt_prefix\": \"SB\"", "\"sato_brandt_prefix\": \"\"", "sato_brandt_prefix is empty")]
    [InlineData(
        "\"junction_box\": { \"size\": { \"x\": 0.7, \"y\": 0.3",
        "\"junction_box\": { \"size\": { \"x\": 0.7, \"y\": 0",
        "fittings.junction_box.size.y must be above 0")]
    [InlineData("\"ceiling_trim_width\": 1.4", "\"ceiling_trim_width\": 0", "ceiling_trim_width must be above 0")]
    [InlineData("\"hull\": \"slab\"", "\"hull\": \"tube\"", "makers.halvorsen_yards.skin")]
    [InlineData("\"frame_size\": 0.45", "\"frame_size\": 0", "makers.corvane_haulage.frame_size must be above 0")]
    [InlineData("\"frame_size\": 0.4,", "\"frame_size\": 0,", "makers.sato_brandt.frame_size must be above 0")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<GeneratorTunables>("generator.json", new(find, replace)),
            StringComparison.Ordinal);
}
