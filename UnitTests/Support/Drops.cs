using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// A small sorting file for the drop point tests: two streams, ferrous and light alloy, and eight 2 m drop points in
/// a row along x. The ferrous bin is at 0, the light alloy bin at 4, the parts rack at 8, the mixed chute at 12, the
/// tank farm at 16, the strip bench at 20, the workshop bench at 24, the shredder at 28 and the hazmat locker at 36.
/// The strip bench takes 1 s
/// to set up and strips 10 kg a second.
/// </summary>
internal static class Drops
{
    public static readonly GradeScale Grades = new GradeScale { A = 0.98, B = 0.9, C = 0.75 };

    public static readonly DropPoint FerrousBin = Bin("ferrous", 0);
    public static readonly DropPoint AlloyBin = Bin("light_alloy", 4);
    public static readonly DropPoint Rack = Point(DropKind.PartsRack, 8);
    public static readonly DropPoint Chute = Point(DropKind.MixedChute, 12);
    public static readonly DropPoint TankFarm = Point(DropKind.TankFarm, 16);
    public static readonly DropPoint Bench = Point(DropKind.StripBench, 20);
    public static readonly DropPoint Workshop = Point(DropKind.WorkshopBench, 24);
    public static readonly DropPoint Shredder = Point(DropKind.Shredder, 28);
    public static readonly DropPoint Recovery = Point(DropKind.RecoveryBay, 32);
    public static readonly DropPoint Hazmat = Point(DropKind.HazmatLocker, 36);

    public static SortingRules Rules { get; } = new SortingRules
    {
        Catalog = [Listing("ferrous", "#c8423b"), Listing("light_alloy", "#4fa3e0")],
        FluidIds = ["fuel", "water", "hydraulic_oil"],
        Grades = Grades,
        PartsRack = new RackRule { Kinds = [PartKind.Component] },
        StripBench = new StripRule
        {
            Setup = 1,
            Rate = 10,
            ComponentDensity = 100,
            ComponentMinSide = 0.25f,
            ComponentGap = 0.1f,
        },
        RecoveryBay = RecoveryPay.Rule,
        Catch = new CatchField { Pull = 3, LinearDamp = 3, AngularDamp = 3 },
        DropPoints = [FerrousBin, AlloyBin, Rack, Chute, TankFarm, Bench, Workshop, Shredder],
    };

    /// <summary>The drop points that are not bins.</summary>
    public static IReadOnlyList<DropPoint> Others { get; } =
        [Rack, Chute, TankFarm, Bench, Workshop, Shredder, Recovery, Hazmat];

    /// <summary>
    /// The same rules with the recovery bay beside the other drop points. <see cref="Rules"/> leaves it out, so the
    /// tests of the survey over the original drop points keep their report numbers.
    /// </summary>
    public static SortingRules WithHazmat { get; } = Rules with { DropPoints = [.. Rules.DropPoints, Hazmat] };

    public static SortingRules WithRecovery { get; } =
        Rules with { DropPoints = [.. Rules.DropPoints, Recovery, Hazmat] };

    public static MaterialListing Listing(string id, string colour) => new MaterialListing { Id = id, Colour = colour };

    public static DropPoint Bin(string material, float x)
    {
        var point = Point(DropKind.Bin, x);
        return point with { Id = $"{material}_bin", MaterialId = material };
    }

    public static DropPoint Point(DropKind kind, float x) => new DropPoint
    {
        Id = kind.ToString(),
        Kind = kind,
        Center = new Vector3(x, 0, 0),
        Size = new Vector3(2, 2, 2),
    };

    /// <summary>A one-part piece: a component of ferrous and light alloy, in kg. A zero mass is left out.</summary>
    public static Piece Lump(string id, double ferrous, double alloy) => new([Part(id, ferrous, alloy)]);

    /// <summary>A 1 m component at the origin, of ferrous and light alloy, in kg. A zero mass is left out.</summary>
    public static Part Part(string id, double ferrous, double alloy) => new Part
    {
        Id = new PartId(id),
        Kind = PartKind.Component,
        Shape = Prism.FromBox(Vector3.Zero, Vector3.One),
        Composition = [.. Masses(ferrous, alloy)],
    };

    /// <summary><paramref name="piece"/> with its centre of mass at <paramref name="x"/> on the row.</summary>
    public static LoosePiece At(Piece piece, float x) => new(piece, new Vector3(x, 0, 0));

    private static IEnumerable<MaterialMass> Masses(double ferrous, double alloy) =>
        new[] { MaterialMass.Of(Streams.Ferrous, ferrous), MaterialMass.Of(Streams.LightAlloy, alloy) }
            .Where(entry => entry.Mass > 0);
}
