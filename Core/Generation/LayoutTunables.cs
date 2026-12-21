using System.Globalization;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// How long a hauler can be, how many cargo holds each length carries and what hangs beside the spine, read from
/// <c>Data/generator.json</c>.
/// </summary>
public sealed record LayoutTunables
{
    private const string Name = "layout";

    /// <summary>
    /// Which deal of the seeded choices the haulers get. ASSUMPTION: it is chosen so that the first batch of 12 seeds
    /// shows 12 different layouts, and seed 1 stays the 55 m hauler with one hold that the bay starts with.
    /// </summary>
    public required int Roll { get; init; }

    /// <summary>The sizes a Class 1 hauler can be. It carries nothing beside the spine.</summary>
    public required IReadOnlyList<HaulerSize> ClassOne { get; init; }

    /// <summary>The sizes a Class 2 hauler can be.</summary>
    public required IReadOnlyList<HaulerSize> ClassTwo { get; init; }

    /// <summary>The drive pods a Class 2 hauler may have. A seed takes one entry, each equally likely.</summary>
    public required IReadOnlyList<PodSides> DrivePods { get; init; }

    /// <summary>
    /// The metres of spine a Class 2 module other than a cargo hold takes for each of its length shares.
    /// </summary>
    public required float MetresPerShare { get; init; }

    /// <summary>
    /// The shortest a Class 2 cargo hold may come out, in metres. ASSUMPTION: the shipped figure sits just under the
    /// shortest hold of the shipped sizes, because nothing states how short a hold can be.
    /// </summary>
    public required float ShortestHold { get; init; }

    /// <summary>
    /// The most a roof or side plate of a cargo hold or cargo pod is meant to weigh, in kilograms. A longer hold is
    /// plated in more bays. ASSUMPTION: the shipped figure leaves room under what the grapple moves and above the
    /// plates of the hauler the bay starts with, because nothing states how long a bay may be.
    /// </summary>
    public required float HeaviestHoldPlate { get; init; }

    /// <summary>The space between a module's side and the pod clamped beside it, in metres.</summary>
    public required float PodGap { get; init; }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive($"{Name}.pod_gap", PodGap)
            .Concat(TuningChecks.Positive($"{Name}.metres_per_share", MetresPerShare))
            .Concat(TuningChecks.Positive($"{Name}.shortest_hold", ShortestHold))
            .Concat(TuningChecks.Positive($"{Name}.heaviest_hold_plate", HeaviestHoldPlate))
            .Concat(Listed($"{Name}.class_one", ClassOne, ShipClass.One))
            .Concat(Listed($"{Name}.class_two", ClassTwo, ShipClass.Two))
            .Concat(DrivePods.Count == 0 ? [$"{Name}.drive_pods is empty"] : [])
            .Concat(Falling());

    private static IEnumerable<string> Listed(string name, IReadOnlyList<HaulerSize> sizes, ShipClass size) =>
        (sizes.Count == 0 ? [$"{name} is empty"] : Array.Empty<string>())
            .Concat(sizes.SelectMany((each, at) => each.Problems($"{name}[{at}]", size)));

    // A longer hauler never carries fewer holds than a shorter one.
    private IEnumerable<string> Falling()
    {
        var sizes = ClassOne.Concat(ClassTwo).OrderBy(size => size.Length).ThenBy(size => size.Holds).ToList();
        return sizes.Zip(sizes.Skip(1))
            .Where(pair => pair.Second.Holds < pair.First.Holds)
            .Select(pair => string.Create(
                CultureInfo.InvariantCulture,
                $"{Name}: the {pair.Second.Length} m hauler has fewer holds than the {pair.First.Length} m one"));
    }
}
