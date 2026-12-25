using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// Puts a role's modules on the outside of the hull, so that a tanker or a liner does not look like a hauler of the
/// same maker: a cylindrical tank on each side of a tank module's skin here, with the caps and straps of <see cref="TankFittings"/>, and a row of round windows along each
/// side of each deck of cabins in <see cref="SkinPortholes"/>. Each piece is bolted to the slab it stands on.
/// </summary>
internal static class SkinOutfit
{
    public static void Add(Skinning ctx, SkinRun run, IReadOnlyList<Band> bands)
    {
        foreach (var room in run.Rooms.Where(room => room.OnSpine))
        {
            switch (room.Module.Kind)
            {
                case ModuleKind.Tank:
                    Tanks(ctx, room, bands);
                    break;
                case ModuleKind.Cabins:
                    SkinPortholes.Add(ctx, room, bands);
                    break;
            }
        }
    }

    /// <summary>The id of the tank on the side <paramref name="side"/> points to, on the room's skin.</summary>
    public static string TankId(Room room, int side) => $"{SkinParts.Prefix}{room.Id}-tank-{ShipSides.Name(side)}";

    private static void Tanks(Skinning ctx, Room room, IReadOnlyList<Band> bands)
    {
        var tank = ctx.Plan.Tunables.Outfit.Tank;
        var z = (room.Start + room.End) / 2;
        var length = tank.LengthShare * (room.End - room.Start);
        var section = SkinSide.Section(bands, z);
        foreach (var side in ShipSides.Both)
        {
            var on = SkinSide.Landing(section.Skin, side, SkinSide.Middle(ctx, room));
            var middle = new Vector3(on.Point.X + (side * (tank.Radius - tank.Sink)), on.Point.Y, z);
            var corners = TankFittings.Disc(middle, tank.Radius);
            var shape = new SlabShape { Corners = corners, Thickness = length };
            var id = TankId(room, side);
            ctx.Draft.Add(Stock.Part(PartKind.Component, id, shape.Bounds()) with
            {
                Slab = shape,
                Materials = tank.Materials,
                Fluids = tank.Fluids,
                Look = "outer-tank",
            });
            ctx.Draft.BoltAt(id, section.Band.Slabs[on.Edge], new Vector3(on.Point.X, on.Point.Y, z));
            TankFittings.Add(ctx, new TankFittings.Barrel(id, middle, length, tank.Radius));
        }
    }
}
