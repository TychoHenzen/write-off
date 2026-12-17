using WriteOff.Core.Controls;
using WriteOff.Core.Tuning;
using Xunit;

namespace WriteOff.UnitTests.Controls;

public sealed class ControlBindingsTests
{
    private static readonly ControlBindings Bindings = new()
    {
        Actions = [Bind("brake", "Brake", "Shift"), Bind("roll_left", "Roll left", "Q")],
    };

    [Fact]
    public static void Problems_EveryActionLabelledAndBound_None() => Assert.Empty(Bindings.Problems());

    [Fact]
    public static void Problems_BlankLabelNoKeysAndDuplicate_NamesEach()
    {
        var broken = new ControlBindings { Actions = [Bind("brake", " "), Bind("brake", "Brake", "Shift")] };

        Assert.Equal(["brake has no label", "brake has no keys", "brake is bound more than once"], broken.Problems());
    }

    [Fact]
    public static void Listed_ActionLeftOutOfTheHelp_IsNotListed()
    {
        const string json = """
            { "actions": [
                { "action": "brake", "label": "Brake", "keys": ["Shift"] },
                { "action": "buy", "label": "Buy", "keys": ["7"], "listed": false }] }
            """;

        var bindings = TuningJson.Parse<ControlBindings>(json, "controls.json");

        Assert.Equal(["brake"], bindings.Listed.Select(binding => binding.Action));
        Assert.Equal(["brake", "buy"], bindings.Actions.Select(binding => binding.Action));
    }

    [Fact]
    public static void Parse_NullKeys_ReportsNoKeys()
    {
        const string json = """{ "actions": [{ "action": "brake", "label": "Brake", "keys": null }] }""";

        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<ControlBindings>(json, "controls.json"));

        Assert.Equal("controls.json: brake has no keys", error.Message);
    }

    [Fact]
    public static void Require_EveryActionBound_Passes() => Bindings.Require(["brake"], "controls.json");

    [Fact]
    public static void Require_UnboundActions_FailsNamingThem()
    {
        var error = Assert.Throws<InvalidDataException>(
            () => Bindings.Require(["brake", "thrust_up", "thrust_down"], "controls.json"));

        Assert.Equal("controls.json: no binding for thrust_up, thrust_down", error.Message);
    }

    private static ActionBinding Bind(string action, string label, params string[] keys) =>
        new ActionBinding { Action = action, Label = label, Keys = keys };
}
