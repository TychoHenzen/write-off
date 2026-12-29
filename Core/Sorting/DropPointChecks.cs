using WriteOff.Core.Readouts;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>
/// The checks the sorting file's drop points pass: one bin for each listed stream and none for any other, one parts
/// rack, one mixed chute, one tank farm, one strip bench, one workshop bench, one shredder, one recovery bay, one
/// hazmat locker and no id used twice.
/// </summary>
internal static class DropPointChecks
{
    private static readonly DropKind[] OneEach =
    [
        DropKind.PartsRack, DropKind.MixedChute, DropKind.TankFarm, DropKind.StripBench, DropKind.WorkshopBench,
        DropKind.Shredder, DropKind.RecoveryBay, DropKind.HazmatLocker,
    ];

    public static IEnumerable<string> Of(SortingRules rules)
    {
        var points = rules.DropPoints;
        var bins = points.Where(point => point.Kind == DropKind.Bin).Select(point => point.MaterialId)
            .OfType<string>().ToList();
        var missing = rules.MaterialIds.Except(bins).Select(id => $"drop_points has no bin for {id}");
        var unlisted = bins.Except(rules.MaterialIds)
            .Select(id => $"drop_points has a bin for {id}, which is not a listed material");
        var counts = OneEach.Where(kind => points.Count(point => point.Kind == kind) != 1)
            .Select(kind => $"drop_points must hold exactly one {Wording.Words(kind)}");
        return points.SelectMany(point => point.Problems()).Select(problem => $"drop_points.{problem}")
            .Concat(TuningChecks.Repeated("drop_points", points.Select(point => point.Id)))
            .Concat(TuningChecks.Repeated("drop_points bins", bins))
            .Concat(missing)
            .Concat(unlisted)
            .Concat(counts);
    }
}
