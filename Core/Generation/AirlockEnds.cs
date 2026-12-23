using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Closes an airlock with a wall at its front and rear, and the hatch clipped between them.</summary>
internal static class AirlockEnds
{
    /// <summary>The look of the plate that marks an airlock from outside: its ceiling.</summary>
    public const string Look = "airlock";

    /// <summary>
    /// The look of the hatch in its outer wall. It keeps the ceiling's signal colour but has a look of its own, so it
    /// can be drawn as a hatch while the ceiling stays a plate.
    /// </summary>
    public const string HatchLook = "airlock-hatch";

    private const string Hatch = "hatch";

    public static void Add(ShipDraft draft, AirlockSpace space)
    {
        var thickness = space.Plan.Thickness;
        Wall(draft, space, new("fore", space.Bay.From));
        Wall(draft, space, new("aft", space.Bay.To - thickness));
        var low = new Vector3(space.Outboard - thickness, space.Plan.DeckLevel, space.Bay.From + thickness);
        var high = new Vector3(space.Outboard, space.Ceiling, space.Bay.To - thickness);
        var door = Stock.Plate(space.Plan, space.Id(Hatch), Box.Around([low, high]));
        draft.Add(door with { Look = HatchLook, SliceLook = Look });
        draft.Join(JointKind.Clip, space.Id("fore"), space.Id(Hatch));
        draft.Join(JointKind.Clip, space.Id("aft"), space.Id(Hatch));
    }

    private static void Wall(ShipDraft draft, AirlockSpace space, AirlockWall wall)
    {
        var low = new Vector3(space.Inboard, space.Plan.DeckLevel, wall.From);
        var high = new Vector3(space.Outboard, space.Ceiling, wall.From + space.Plan.Thickness);
        draft.Add(Stock.Plate(space.Plan, space.Id(wall.Name), Box.Around([low, high])));
        draft.Seam(JointKind.Bolt, space.Id("floor"), space.Id(wall.Name));
        draft.Seam(JointKind.Bolt, space.Id("ceiling"), space.Id(wall.Name));
    }
}
