using System.Numerics;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Generation;

/// <summary>
/// The records every ship's computer keeps whatever happened to it: its maintenance record, and its nav history, the
/// last places the ship fixed its position in the ring. Each says only what the ship itself shows.
/// </summary>
internal static class ShipRecords
{
    // The rows of noise points the nav fixes read, apart from every other seeded roll: the point (fix, row, 0).
    private const int RadiusRow = 5;
    private const int BearingRow = 6;
    private const int Fixes = 3;

    // ASSUMPTION: the ring's fixes are a distance from the planet's centre in thousands of km and a bearing in degrees,
    // because nothing yet gives the ring a coordinate system, and a haulier works in the dust between 70 and 140
    // thousand km out.
    private const int NearestRing = 70;
    private const int RingDepth = 70;
    private const int Bearings = 360;

    /// <summary>The maintenance record and the nav history of <paramref name="ship"/>.</summary>
    public static IReadOnlyList<Document> Of(GeneratedShip ship) =>
    [
        new(DocumentKind.MaintenanceRecord, Maintenance(ship)),
        new(DocumentKind.NavHistory, Navigation(ship.Seed)),
        new(DocumentKind.CrewRoster, Roster(ship.Roster)),
    ];

    private static string Maintenance(GeneratedShip ship)
    {
        var maker = Wording.Capitalised(Wording.Words(ship.Stats.Maker));
        var fires = ship.History.Count(served => served.Kind == ServiceEventKind.Fire);
        var repairs = fires == 0 ? "No repairs on file." : "Engineering rewired after the fire.";
        var (role, modules) = (Wording.Words(ship.Stats.Role), ship.Modules.Count + ship.Pods.Count);
        return Wording.Invariant(
            $"{maker} {role}, {ship.Condition.Age:0} years in service, {modules} modules. {repairs}");
    }

    private static string Roster(IReadOnlyList<string> names) =>
        string.Join('\n', names.Select((name, at) => Wording.Invariant($"Bunk {at + 1}: {name}")));

    private static string Navigation(int seed) => string.Join(
        '\n',
        Enumerable.Range(1, Fixes).Select(fix => Wording.Invariant($"Fix {fix}: {Radius(seed, fix)}")));

    private static string Radius(int seed, int fix)
    {
        var thousands = NearestRing + SeedRoll.Below(RingDepth, seed, new Vector3(fix, RadiusRow, 0));
        var bearing = SeedRoll.Below(Bearings, seed, new Vector3(fix, BearingRow, 0));
        return Wording.Invariant($"{thousands},000 km from the planet, bearing {bearing} deg");
    }
}
