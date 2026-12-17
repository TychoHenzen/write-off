using WriteOff.Core.Readouts;
using WriteOff.Core.Tuning;
namespace WriteOff.Core.Field;
/// <summary>The wrecks too big to tow and the field strip that works them, read from <c>Data/field.json</c>.</summary>
public sealed record FieldTunables : ITunables
{
    /// <summary>The heaviest wreck the tow beam can bring home, in kg. A heavier wreck is too big to tow.</summary>
    // ASSUMPTION: the GDD gives no limit, so the limit sits between the generator's two hauler masses, 38 t and 59 t.
    public required double MaxTowMass { get; init; }

    /// <summary>How near the wreck's middle the shuttle has to be to strip it, in metres.</summary>
    public required float StripReach { get; init; }

    /// <summary>How long the strip control is held to cut one part off, in seconds.</summary>
    public required double CutSeconds { get; init; }

    /// <summary>How much the shuttle's cargo net holds, in kg. The GDD calls the net small (docs/GDD.md:90).</summary>
    public required double NetCapacity { get; init; }

    /// <summary>Whether a wreck of <paramref name="mass"/> kg is too big to tow.</summary>
    public bool TooBig(double mass) => mass > MaxTowMass;

    /// <summary>What the cockpit says of a wreck that the beam can tow, which needs no stripping.</summary>
    public const string TowableNotice = "This wreck is light enough to tow: lock the tractor beam on it";

    /// <summary>What the cockpit says when the shuttle is <paramref name="distance"/> metres from the wreck.</summary>
    public string TooFarNotice(float distance) =>
        Wording.Invariant($"The wreck is {distance:0} m away. Strip it from within {StripReach:0} m");

    /// <summary>The tow beam's refusal to lock on a wreck of <paramref name="mass"/> kg that is too big.</summary>
    public string TooBigNotice(double mass) =>
        Wording.Invariant(
            $"Too big to tow: {mass:#,0} kg, and the beam takes {MaxTowMass:#,0} kg. Strip its parts in the field");

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("max_tow_mass", MaxTowMass)
            .Concat(TuningChecks.Positive("strip_reach", StripReach))
            .Concat(TuningChecks.Positive("cut_seconds", CutSeconds))
            .Concat(TuningChecks.Positive("net_capacity", NetCapacity));
}
