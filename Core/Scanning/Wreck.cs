using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Scanning;

/// <summary>The truths about a wreck that the scans read, which a player only learns for sure inside it.</summary>
public sealed record Wreck
{
    private const double Percent = 100;

    /// <summary>The seed the wreck was built from, which decides how far off the truth each reading sits.</summary>
    public required int Seed { get; init; }

    /// <summary>The middle of the wreck's bounds, in metres in its own frame.</summary>
    public required Vector3 Middle { get; init; }

    /// <summary>The wreck's mass, in kg.</summary>
    public required double Mass { get; init; }

    /// <summary>The wreck's length from bow to stern, in metres.</summary>
    public required double Length { get; init; }

    /// <summary>The wreck's width from side to side, in metres.</summary>
    public required double Width { get; init; }

    /// <summary>The space each of the wreck's parts fills, in metres in its own frame.</summary>
    public required IReadOnlyList<Box> Parts { get; init; }

    /// <summary>How long ago the wreck was built, in years.</summary>
    public required double Age { get; init; }

    /// <summary>The power still flowing aboard, in kilowatts.</summary>
    public required double Power { get; init; }

    /// <summary>Each material's share of the wreck's material mass, the largest first.</summary>
    public required IReadOnlyList<MaterialShare> Materials { get; init; }

    /// <summary>How many rooms still seal, whether or not they hold their air.</summary>
    public required int SealedRooms { get; init; }

    /// <summary>How many rooms still hold their air.</summary>
    public required int PressurisedRooms { get; init; }

    /// <summary>The name of the hazard of each part that is one, in the order the hazards are listed.</summary>
    public required IReadOnlyList<string> Hazards { get; init; }

    /// <summary>The truths of <paramref name="ship"/>, built into <paramref name="definition"/>.</summary>
    public static Wreck Of(GeneratedShip ship, ShipDefinition definition, IReadOnlyList<HazardTunables> hazards)
    {
        var bounds = Box.Around(definition.Parts.SelectMany(Corners));
        var rooms = ship.Condition.Rooms;
        return new Wreck
        {
            Seed = ship.Seed,
            Middle = bounds.Center,
            Mass = definition.Mass(),
            Length = bounds.Size.Z,
            Width = bounds.Size.X,
            Parts = [.. definition.Parts.Select(part => new Box(part.Center, part.Size))],
            Age = ship.Condition.Age,
            Power = ship.Condition.Power,
            Materials = SharesOf(definition),
            SealedRooms = rooms.Count(air => air != RoomAir.Vented),
            PressurisedRooms = rooms.Count(air => air == RoomAir.Pressurised),
            Hazards = [.. hazards.SelectMany(hazard => HazardsOf(definition, hazard))],
        };
    }

    private static IEnumerable<Vector3> Corners(PartDefinition part) =>
        [part.Center - (part.Size / 2), part.Center + (part.Size / 2)];

    // The order of the shares settles ties by id, as the assay lists its materials.
    private static IReadOnlyList<MaterialShare> SharesOf(ShipDefinition definition)
    {
        var assay = Assay.Of(definition.Parts.SelectMany(part => part.Materials), 0);
        return
        [
            .. assay.Materials.Select(entry => new MaterialShare(entry.Material, Percent * entry.Mass / assay.Total))
                .OrderByDescending(share => share.Percent),
        ];
    }

    private static IEnumerable<string> HazardsOf(ShipDefinition definition, HazardTunables hazard) =>
        definition.Parts.Where(part => part.Look == hazard.Look).Select(_ => hazard.Name);
}
