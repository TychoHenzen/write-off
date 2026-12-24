using WriteOff.Core.Generation;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class GeneratorTunablesTests
{
    [Theory]
    [InlineData("\"plate_thickness\": 0.1", "\"plate_thickness\": 0", "plate_thickness must be above 0")]
    [InlineData("\"bolt_inset\": 0.6", "\"bolt_inset\": 0", "bolt_inset must be above 0")]
    [InlineData("\"sign_lift\": 0.9", "\"sign_lift\": -1", "sign_lift must be above 0")]
    [InlineData("\"mass_per_metre\": 280", "\"mass_per_metre\": 0", "keel.mass_per_metre must be above 0")]
    [InlineData("\"width\": 3, \"height\"", "\"width\": 0, \"height\"", "door.width must be above 0")]
    [InlineData("\"width\": 3, \"height\"", "\"width\": 30, \"height\"", "modules.bridge is too small for the door")]
    [InlineData("\"depth\": 2.4", "\"depth\": 0", "airlock.depth must be above 0")]
    [InlineData("\"suit_width\": 0.9", "\"suit_width\": 0", "suit_width must be above 0")]
    [InlineData("\"max_rejects\": 20", "\"max_rejects\": 0", "max_rejects must be above 0")]
    [InlineData("\"frame_size\": 0.5", "\"frame_size\": 0", "makers.halvorsen_yards.frame_size must be above 0")]
    [InlineData("\"length_share\": 20", "\"length_share\": 0", "modules.cargo.length_share must be above 0")]
    [InlineData("\"to\": 2.1", "\"to\": 5", "modules.cargo.trench reaches the wall")]
    [InlineData("\"to\": 2.1", "\"to\": 0.5", "modules.cargo.trench width must be above 0")]
    [InlineData("\"along\": 0.42", "\"along\": 2", "modules.bridge.kits[0].props[1].along must be from 0 to 1")]
    [InlineData("\"look\": \"chair\"", "\"look\": \"\"", "modules.bridge.kits[0].props[1].look is empty")]
    [InlineData("\"crew\": 2, \"mat", "\"crew\": -1, \"mat",
        "modules.quarters.kits[0].props[1].crew must be 0 or more")]
    [InlineData("\"fewest\": 1", "\"fewest\": 0", "crew.class_one.fewest must be above 0")]
    [InlineData("\"most\": 3", "\"most\": 1", "crew.class_two.most is below crew.class_two.fewest")]
    [InlineData("\"class\": \"one\"", "\"class\": \"two\"",
        "modules.drive.kits has none for halvorsen_yards ships of class one")]
    [InlineData("[{ \"material\": \"ferrous\", \"mass\": 60 }]", "[]", "has no materials")]
    [InlineData("\"mass\": 8 }, { \"material\": \"polymer\", \"mass\": 4 }", "\"mass\": 0 }", "fittings.breaker")]
    [InlineData("\"size\": 0.2, \"offset\": -1", "\"size\": 0.4, \"offset\": -1", "lines.power.size must be below")]
    [InlineData("\"x\": 0.7, \"y\": 0.6", "\"x\": 0, \"y\": 0.6", "fittings.valve.size.x must be above 0")]
    [InlineData("\"fire_chance\": 0.5", "\"fire_chance\": 1.5", "history.fire_chance must be from 0 to 1")]
    [InlineData("\"fire_chance\": 0.5", "\"fire_chance\": -0.5", "history.fire_chance must be from 0 to 1")]
    [InlineData("\"sealed_chance\": 0.5", "\"sealed_chance\": 2", "history.condition.sealed_chance must be from 0")]
    [InlineData("\"pressurised_chance\": 0.5", "\"pressurised_chance\": -1", "condition.pressurised_chance must be")]
    [InlineData("\"from\": 60, \"to\": 95", "\"from\": 60, \"to\": 50", "history.condition.early_age must run up")]
    [InlineData("\"from\": 25, \"to\": 60", "\"from\": -5, \"to\": 60", "history.condition.middle_age must run up")]
    [InlineData("\"from\": 0, \"to\": 40", "\"from\": 50, \"to\": 40", "history.condition.power must run up")]
    [InlineData("\"from\": 0.5, \"to\": 1 }", "\"from\": 0, \"to\": 1 }", "part_condition must stay from 0.01")]
    [InlineData("\"from\": 0.5, \"to\": 1 }", "\"from\": 0.001, \"to\": 0.004 }", "part_condition must stay from 0.01")]
    [InlineData("\"from\": 0.5, \"to\": 1 }", "\"from\": 0.5, \"to\": 2 }", "part_condition must stay from 0.01")]
    [InlineData("\"from\": 0.5, \"to\": 1 }", "\"from\": 0.9, \"to\": 0.5 }", "part_condition must run up")]
    [InlineData("\"min_value\": 10000", "\"min_value\": 80000", "value.min_value is above value.max_value")]
    [InlineData("\"max_value\": 70000", "\"max_value\": 0", "value.max_value must be above 0")]
    [InlineData("\"price\": 0.2", "\"price\": 0", "value.prices.ferrous must be above 0")]
    [InlineData("\"length\": 48", "\"length\": 35", "layout.class_two[0].length leaves a cargo hold shorter")]
    [InlineData("\"metres_per_share\": 1", "\"metres_per_share\": 1.2", "layout.class_two[0].length leaves")]
    [InlineData("\"shortest_hold\": 11", "\"shortest_hold\": 0", "layout.shortest_hold must be above 0")]
    [InlineData("\"heaviest_hold_plate\": 950", "\"heaviest_hold_plate\": 0", "layout.heaviest_hold_plate must be")]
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
    [InlineData("\"roundness\": 2.4", "\"roundness\": 0",
        "makers.meridian_kinetic.skin.roundness must be above 0")]
    [InlineData("\"nose_share\": 0.09", "\"nose_share\": 0",
        "makers.halvorsen_yards.skin.nose_share must be above 0")]
    [InlineData("\"along\": 0.5, \"scale\": 0.75", "\"along\": 0, \"scale\": 0.75",
        "makers.halvorsen_yards.skin.nose[1].along must be above 0")]
    [InlineData("\"along\": 1, \"scale\": 0.35", "\"along\": 1, \"scale\": 0",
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
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem) =>
        Assert.Contains(
            problem,
            DataFile.ProblemOf<GeneratorTunables>("generator.json", new(find, replace)),
            StringComparison.Ordinal);
}
