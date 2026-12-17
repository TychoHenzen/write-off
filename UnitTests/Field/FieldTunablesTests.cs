using WriteOff.Core.Field;
using WriteOff.UnitTests.Support;
using Xunit;
namespace WriteOff.UnitTests.Field;
public sealed class FieldTunablesTests
{
    [Fact]
    [Trait("Example", "E18")]
    public static void TooBig_HalvorsenHauler_IsTooBigToTow() =>
        Assert.True(FieldWrecks.Field.TooBig(Hauled.Definition(1).Mass()));

    [Fact]
    [Trait("Example", "E18")]
    public static void TooBig_MeridianHauler_CanBeTowed() =>
        Assert.False(FieldWrecks.Field.TooBig(Hauled.Definition(2).Mass()));

    [Fact]
    [Trait("Example", "E18")]
    public static void TooBigNotice_TooBigWreck_SaysSoWithItsMassAndTheBeamsLimit()
    {
        var notice = FieldWrecks.Field.TooBigNotice(58_871);

        Assert.Equal("Too big to tow: 58,871 kg, and the beam takes 50,000 kg. Strip its parts in the field", notice);
    }

    [Theory]
    [InlineData("\"max_tow_mass\": 50000", "\"max_tow_mass\": 0", "max_tow_mass must be above 0")]
    [InlineData("\"strip_reach\": 120", "\"strip_reach\": -1", "strip_reach must be above 0")]
    [InlineData("\"cut_seconds\": 3", "\"cut_seconds\": 0", "cut_seconds must be above 0")]
    [InlineData("\"net_capacity\": 800", "\"net_capacity\": 0", "net_capacity must be above 0")]
    public static void Parse_BrokenValue_FailsNamingIt(string find, string replace, string problem)
    {
        var message = DataFile.ProblemOf<FieldTunables>("field.json", new(find, replace));

        Assert.Contains(problem, message, StringComparison.Ordinal);
    }
}
