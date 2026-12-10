using WriteOff.Core.Generation;
using WriteOff.Core.Tuning;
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
    [InlineData("\"min_value\": 10000", "\"min_value\": 70000", "value.min_value is above value.max_value")]
    [InlineData("\"max_value\": 60000", "\"max_value\": 0", "value.max_value must be above 0")]
    [InlineData("\"price\": 0.2", "\"price\": 0", "value.prices.ferrous must be above 0")]
    public static void Parse_UnusableValue_FailsNamingIt(string find, string replace, string problem)
    {
        var json = DataFile.Text("generator.json");
        var broken = json.Replace(find, replace, StringComparison.Ordinal);
        Assert.NotEqual(json, broken);

        var error = Assert.Throws<InvalidDataException>(() =>
            TuningJson.Parse<GeneratorTunables>(broken, "generator.json"));

        Assert.Contains(problem, error.Message, StringComparison.Ordinal);
    }
}
