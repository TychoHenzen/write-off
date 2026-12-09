using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

public sealed class ShipDefinitionTests
{
    [Fact]
    public static void Problems_KeelAndPlate_None() => Assert.Empty(ShipFiles.KeelAndPlate.Problems());

    [Fact]
    public static void Problems_FlatPart_NamesTheAxis()
    {
        var flat = ShipFiles.Box("flat", new(0, 2, 0), new(1, 0, 1));

        Assert.Equal(["flat.size.y must be above 0, was 0"], ShipFiles.With([flat], []).Problems());
    }

    [Fact]
    public static void Problems_EmptyMaterials_SaysSo() =>
        Assert.Equal(["bare has no materials"], ShipFiles.With([ShipFiles.Cube("bare", [])], []).Problems());

    [Fact]
    public static void Problems_MaterialsMissing_SaysSo() =>
        Assert.Equal(["bare has no materials"], ShipFiles.With([ShipFiles.Cube("bare", null!)], []).Problems());

    [Fact]
    public static void Problems_BadMassAndRepeatedMaterial_NamesTheMaterial()
    {
        var mixed = ShipFiles.Cube(
            "mixed",
            [
                MaterialMass.Of(Streams.LightAlloy, -1),
                MaterialMass.Of(Streams.LightAlloy, 5),
            ]);

        Assert.Equal(
            ["mixed.light_alloy must be above 0, was -1", "mixed lists light_alloy more than once"],
            ShipFiles.With([mixed], []).Problems());
    }

    [Fact]
    public static void Problems_RepeatedPartAndMissingKeel_NamesBoth()
    {
        var ship = ShipFiles.KeelAndPlate with
        {
            Keel = "nose",
            Parts = [.. ShipFiles.KeelAndPlate.Parts, ShipFiles.Box("plate", new(0, 2, 0), Vector3.One)],
        };

        Assert.Equal(["part plate is defined more than once", "keel nose is not a part"], ship.Problems());
    }

    [Fact]
    public static void Problems_JointsToUnknownPartsOrItself_NameTheJointNumber()
    {
        var joints = new[]
        {
            ShipFiles.Joint(JointKind.Bolt, ("keel", "nose"), Vector3.Zero),
            ShipFiles.Joint(JointKind.Clip, ("plate", "plate"), Vector3.Zero),
        };

        Assert.Equal(
            ["joint 1 names unknown part nose", "joint 2 joins plate to itself"],
            ShipFiles.With([], joints).Problems());
    }

    // A part's mass comes from its materials and fluids, so a typed one would be dropped without a word.
    [Fact]
    public static void Parse_PartWithAMassKey_IsRefused()
    {
        const string Ship = """
            {
              "name": "ship", "keel": "keel", "joints": [],
              "parts": [{
                "id": "keel", "kind": "frame", "mass": 5,
                "center": { "x": 0, "y": 0, "z": 0 }, "size": { "x": 1, "y": 1, "z": 1 },
                "materials": [{ "material": "ferrous", "mass": 1 }]
              }]
            }
            """;

        var error = Assert.Throws<InvalidDataException>(() => TuningJson.Parse<ShipDefinition>(Ship, "ship.json"));

        Assert.Contains("mass", error.Message, StringComparison.Ordinal);
    }
}
