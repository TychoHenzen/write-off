using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Fluids, and a small ship with a full tank on it, for the drain kit's tests.</summary>
internal static class Tanks
{
    public static readonly Fluid Fuel = new("fuel");
    public static readonly Fluid Water = new("water");

    public static readonly PartId TankId = new("tank");

    /// <summary>A 100 kg steel tank holding 400 kg of fuel and 20 kg of water: 520 kg in all.</summary>
    public static PartDefinition Tank { get; } = ShipFiles.Box("tank", new(0, 0.85f, 0), new(0.5f, 0.5f, 0.5f)) with
    {
        Kind = PartKind.Component,
        Fluids = [Of(Fuel, 400), Of(Water, 20)],
    };

    /// <summary>
    /// <see cref="ShipFiles.KeelAndPlate"/> with <see cref="Tank"/> standing on the plate, held by bolt 1 at y 0.6.
    /// </summary>
    public static StructureGraph Ship { get; } = ShipFiles.Assemble(
        ShipFiles.With([Tank], [ShipFiles.Joint(JointKind.Bolt, ("plate", "tank"), new Vector3(0, 0.6f, 0))]));

    public static FluidMass Of(Fluid fluid, double mass) => new FluidMass { Fluid = fluid, Mass = mass };
}
