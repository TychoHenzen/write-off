using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>What the generator's data file must say about a maker's skin before it can build with it.</summary>
public sealed class GeneratorSkinTunablesTests
{
    [Theory]
    [InlineData("\"thickness\": 0.05", "\"thickness\": 0",
        "makers.halvorsen_yards.skin.thickness must be above 0")]
    [InlineData("\"mass_per_square_metre\": 0.03", "\"mass_per_square_metre\": 0",
        "makers.meridian_kinetic.skin.mass_per_square_metre must be above 0")]
    [InlineData("\"side_reach\": 0.2,", "\"side_reach\": 0,",
        "makers.halvorsen_yards.skin.side_reach must be above 0")]
    [InlineData("\"crown\": 0.9", "\"crown\": 0",
        "makers.halvorsen_yards.skin.crown must be above 0")]
    [InlineData("\"chamfer\": 0.3", "\"chamfer\": 0",
        "makers.halvorsen_yards.skin.chamfer must be above 0")]
    [InlineData("\"sides\": 20", "\"sides\": 2",
        "makers.meridian_kinetic.skin.sides must be above 0")]
    [InlineData("\"roundness\": 2.4", "\"roundness\": 1",
        "makers.meridian_kinetic.skin.roundness must be above 1, was 1")]
    [InlineData("\"roundness\": 2.4", "\"roundness\": 0",
        "makers.meridian_kinetic.skin.roundness must be above 1, was 0")]
    [InlineData("\"sides\": 20,",
        "\"sides\": 18, \"canopy\": { \"width\": 0.5, \"length\": 0.7, \"height\": 1.3, \"rake\": 2, "
        + "\"window\": 0.65 },",
        "makers.meridian_kinetic.skin.canopy needs sides divisible by 4")]
    [InlineData("\"nose_share\": 0.07", "\"nose_share\": 0",
        "makers.halvorsen_yards.skin.nose_share must be above 0")]
    [InlineData("\"along\": 1, \"scale\": 0.4", "\"along\": 0, \"scale\": 0.4",
        "makers.halvorsen_yards.skin.nose[0].along must be above 0")]
    [InlineData("\"nose\": [{", "\"nose\": [{ \"along\": 0.5, \"scale\": 0.7 }, {",
        "makers.halvorsen_yards.skin.bow needs a nose of one ring, the tip")]
    [InlineData("\"height\": 0.4, \"roof\": 0.1", "\"height\": 0, \"roof\": 0.1",
        "makers.halvorsen_yards.skin.bow.height must be above 0")]
    [InlineData("\"height\": 0.4, \"roof\": 0.1", "\"height\": 0.4, \"roof\": 1",
        "makers.halvorsen_yards.skin.bow.roof must be 0 or more and under 1")]
    [InlineData("\"width\": 0.5, \"length\": 0.7", "\"width\": 1.5, \"length\": 0.7",
        "makers.halvorsen_yards.skin.canopy.width must be 1 or less")]
    [InlineData("\"height\": 1.3, \"rake\": 2", "\"height\": 0, \"rake\": 2",
        "makers.halvorsen_yards.skin.canopy.height must be above 0")]
    [InlineData("\"window\": 0.65", "\"window\": 1",
        "makers.halvorsen_yards.skin.canopy.window must be under 1")]
    [InlineData("\"along\": 1, \"scale\": 0.4", "\"along\": 1, \"scale\": 0",
        "makers.halvorsen_yards.skin.nose[0].scale must be above 0")]
    [InlineData("\"joint_scale\": 1,", "\"joint_scale\": 0,",
        "makers.halvorsen_yards.skin.joint_scale must be above 0")]
    [InlineData("\"joint_reach\": 1.5", "\"joint_reach\": 0",
        "makers.halvorsen_yards.skin.joint_reach must be above 0")]
    [InlineData("\"joint_flat\": 0.5,", "\"joint_flat\": -1,",
        "makers.meridian_kinetic.skin.joint_flat must be 0 or more")]
    [InlineData("\"slope_run\": 2.0", "\"slope_run\": 0",
        "makers.halvorsen_yards.skin.slope_run must be above 0")]
    [InlineData("\"stern_scale\": 0.85", "\"stern_scale\": 0",
        "makers.halvorsen_yards.skin.stern_scale must be above 0")]
    [InlineData("\"length\": 2.5, \"length_ratio\": 1.2", "\"length\": 0, \"length_ratio\": 1.2",
        "makers.halvorsen_yards.skin.bell.length must be above 0")]
    [InlineData("\"mouth\": 0.27, \"flare\": 1.9", "\"mouth\": 0, \"flare\": 1.9",
        "makers.halvorsen_yards.skin.bell.mouth must be above 0")]
    [InlineData("\"flare\": 1.9", "\"flare\": 1.5",
        "makers.halvorsen_yards.skin.bell.flare must be 1.8 or more")]
    [InlineData("\"length_ratio\": 1.2", "\"length_ratio\": 1",
        "makers.halvorsen_yards.skin.bell.length_ratio must be 1.2 or more")]
    [InlineData("\"curve\": 1.7", "\"curve\": 0.5",
        "makers.halvorsen_yards.skin.bell.curve must be 1 or more")]
    [InlineData("\"sides\": 16 }", "\"sides\": 14 }",
        "makers.halvorsen_yards.skin.bell.sides must be an even number of 16 or more")]
    public static void Parse_UnusableSkinValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<GeneratorTunables>("generator.json", new(find, replace)),
            StringComparison.Ordinal);
}
