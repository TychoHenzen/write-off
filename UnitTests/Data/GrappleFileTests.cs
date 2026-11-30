using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped grapple file loads, and its numbers fit the hauler the bay starts with.</summary>
public sealed class GrappleFileTests
{
    private static readonly GrappleTunables Grapple = DataFile.Load<GrappleTunables>("grapple.json");

    private static readonly StructureGraph Hauler = ShipAssembly.Assemble(
        DataFile.Load<ShipDefinition>("hauler.json"),
        DataFile.Load<StructureTunables>("structure.json"),
        "hauler.json");

    [Fact]
    public static void GrappleJson_Loads_MovesAPanelButNotAHullPlate()
    {
        Assert.True(Grapple.MaxMass > MassOf("panel-port-1a"), $"The grapple moves up to {Grapple.MaxMass} kg.");
        Assert.True(Grapple.MaxMass < MassOf("hull-port-1"), $"The grapple moves up to {Grapple.MaxMass} kg.");
    }

    // ASSUMPTION: a full fuel tank is too heavy to tow, so the drain kit comes before the grapple.
    [Fact]
    public static void GrappleJson_FuelTank_TooHeavyFullButMovableDrained()
    {
        var tank = new PartId("fuel-tank");

        Assert.True(Grapple.MaxMass < MassOf("fuel-tank"), $"The grapple moves up to {Grapple.MaxMass} kg.");
        Assert.True(Grapple.MaxMass > Draining.Drain(Hauler, tank).Graph.Part(tank).Mass);
    }

    [Fact]
    public static void GrappleJson_Range_ReachesFurtherThanTheTools() =>
        Assert.True(Grapple.Range > DataFile.Load<ToolTunables>("tools.json").Reach);

    private static double MassOf(string part) => new Piece([Hauler.Part(new PartId(part))]).Mass;
}
