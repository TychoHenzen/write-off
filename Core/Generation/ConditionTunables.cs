using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Generation;

/// <summary>How the years leave a ship, read from the history in <c>Data/generator.json</c>.</summary>
public sealed record ConditionTunables
{
    private const string Name = "history.condition";

    // The rolls of one seed lie in a row of their own, clear of the origin, where HistoryTunables rolls for a fire.
    private const int Row = 1;

    // The age and the power take the first two rolls of the row, and each room two more after them.
    private const int RoomRolls = 2;

    /// <summary>The ages of the ships of the early era, in years.</summary>
    public required SpanTunables EarlyAge { get; init; }

    /// <summary>The ages of the ships of the middle era, in years.</summary>
    public required SpanTunables MiddleAge { get; init; }

    /// <summary>The ages of the ships of the late era, in years.</summary>
    public required SpanTunables LateAge { get; init; }

    /// <summary>The power still flowing aboard, in kilowatts.</summary>
    public required SpanTunables Power { get; init; }

    /// <summary>The chance, from 0 to 1, that a room still seals.</summary>
    public required float SealedChance { get; init; }

    /// <summary>The chance, from 0 to 1, that a room that still seals still holds its air.</summary>
    public required float PressurisedChance { get; init; }

    internal IEnumerable<string> Problems() =>
        EarlyAge.Problems($"{Name}.early_age")
            .Concat(MiddleAge.Problems($"{Name}.middle_age"))
            .Concat(LateAge.Problems($"{Name}.late_age"))
            .Concat(Power.Problems($"{Name}.power"))
            .Concat(Chance("sealed_chance", SealedChance))
            .Concat(Chance("pressurised_chance", PressurisedChance));

    // ASSUMPTION: a ship's age, its power and the air of each room are drawn from its seed alone, because nothing
    // yet says how its service life sets them.
    // ASSUMPTION: design decision 5 of #146 gives every hauler a room that holds air, so the room that came nearest to
    // sealing holds it when none rolled it. A sealed_chance of 0 turns that off, since it is how a ship whose rooms all
    // open to space is asked for.

    /// <summary>
    /// The state the years left the ship of <paramref name="seed"/> in, with its <paramref name="rooms"/> rooms.
    /// </summary>
    internal ShipCondition Of(int seed, ShipEra era, int rooms) => new()
    {
        Age = AgesOf(era).At(Roll(seed, 0)),
        Power = Power.At(Roll(seed, 1)),
        Rooms = Aired(seed, rooms),
    };

    private SpanTunables AgesOf(ShipEra era) => era switch
    {
        ShipEra.Early => EarlyAge,
        ShipEra.Middle => MiddleAge,
        _ => LateAge,
    };

    private List<RoomAir> Aired(int seed, int rooms)
    {
        var air = Enumerable.Range(0, rooms).Select(room => AirOf(seed, RoomRolls * (room + 1))).ToList();
        if (SealedChance > 0 && rooms > 0 && !air.Contains(RoomAir.Pressurised))
        {
            air[Enumerable.Range(0, rooms).MinBy(room => Roll(seed, RoomRolls * (room + 1)))] = RoomAir.Pressurised;
        }

        return air;
    }

    private RoomAir AirOf(int seed, int roll)
    {
        if (Roll(seed, roll) >= SealedChance)
        {
            return RoomAir.Vented;
        }

        return Roll(seed, roll + 1) < PressurisedChance ? RoomAir.Pressurised : RoomAir.Sealed;
    }

    // A roll is the noise of the seed at a lattice point, a value from 0 to 1 that the seed alone decides.
    private static float Roll(int seed, int number) => (ValueNoise.At(new Vector3(number, Row, 0), seed) + 1) / 2;

    private static IEnumerable<string> Chance(string name, float chance) =>
        chance is < 0 or > 1 ? [$"{Name}.{name} must be from 0 to 1"] : [];
}
