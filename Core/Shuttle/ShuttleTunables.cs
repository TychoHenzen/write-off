using System.Numerics;
using WriteOff.Core.Eva;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle: its thrusters, its pad in the bay and its close pass, from <c>Data/shuttle.json</c>.</summary>
public sealed record ShuttleTunables : ITunables
{
    /// <summary>The shuttle's thrusters and mouse look, which work as the suit's, with numbers of their own.</summary>
    public required EvaTunables Flight { get; init; }

    /// <summary>Where the shuttle's middle sits on its pad, in metres from the bay's centre.</summary>
    public required Vector3 Pad { get; init; }

    /// <summary>How near the shuttle's middle the suit has to be to board it, in metres.</summary>
    public required float BoardReach { get; init; }

    /// <summary>
    /// How near the wreck's middle the shuttle has to be to fly itself in for a close pass, in metres.
    /// </summary>
    public required float ApproachReach { get; init; }

    /// <summary>How fast the shuttle flies in to make a close pass, in m/s.</summary>
    public required float ApproachSpeed { get; init; }

    /// <summary>How far from the wreck's middle the shuttle makes a close pass, in metres.</summary>
    public required float Standoff { get; init; }

    /// <summary>How long a notice from the shuttle stays on the screen, in seconds.</summary>
    public required float NoticeSeconds { get; init; }

    /// <summary>How much reaction mass the shuttle burns for each metre it flies with nothing in tow, in kg.</summary>
    public required float FuelPerMetre { get; init; }

    /// <summary>
    /// How much reaction mass each kg of towed wreck adds to the burn for each metre the shuttle flies, in kg.
    /// </summary>
    public required float FuelPerTowedKgMetre { get; init; }

    public IEnumerable<string> Problems() =>
        Flight.Problems()
            .Concat(TuningChecks.Positive("board_reach", BoardReach))
            .Concat(TuningChecks.Positive("approach_reach", ApproachReach))
            .Concat(TuningChecks.Positive("approach_speed", ApproachSpeed))
            .Concat(TuningChecks.Positive("standoff", Standoff))
            .Concat(TuningChecks.Positive("notice_seconds", NoticeSeconds))
            .Concat(TuningChecks.Positive("fuel_per_metre", FuelPerMetre))
            .Concat(TuningChecks.Positive("fuel_per_towed_kg_metre", FuelPerTowedKgMetre));
}
