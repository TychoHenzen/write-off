using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>A room that holds its air, on the small test ship, for the tests of what a cut into it does.</summary>
internal static class HeldAir
{
    /// <summary>
    /// A room 2 m on a side standing on <see cref="ShipFiles.KeelAndPlate"/>'s plate, from y 0.55 up.
    /// </summary>
    public static readonly Box Room = new(new(0, 1.5f, 0), new(2, 1.9f, 2));

    /// <summary><paramref name="ship"/> with <see cref="Room"/> inside it, still holding its air.</summary>
    public static ShipDefinition Sealed(ShipDefinition ship) => ship with { Indoors = [Room], Pressurised = [Room] };
}
