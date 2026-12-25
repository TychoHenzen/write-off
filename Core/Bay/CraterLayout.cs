using System.Numerics;
using System.Text.Json.Serialization;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>
/// The asteroid the bay is dug into, read from <c>Data/crater.json</c>: a ball of rock with a crescent-shaped crater
/// bitten out of its side, a chamber dug into the crater's back wall, and a small outcrop of rock behind the workshop
/// bench for the evidence board to hang on.
/// </summary>
public sealed record CraterLayout : ITunables
{
    /// <summary>The asteroid's rock.</summary>
    public required RockBall Asteroid { get; init; }

    /// <summary>The ball of rock that is dug away above the bay's floor to leave the crater.</summary>
    public required RockBall Bite { get; init; }

    /// <summary>
    /// A ball of rock that stands in the bay's open space, behind the workshop bench, and is added to the rock after
    /// the bite is dug, so the bite never cuts it. The bay has no rock wall near the bench, so this is the wall.
    /// </summary>
    public required RockBall Outcrop { get; init; }

    /// <summary>The centre of the chamber dug into the crater's back wall, in metres in the bay's frame.</summary>
    public required Vector3 ChamberCenter { get; init; }

    /// <summary>The chamber's full size along each axis, in metres.</summary>
    public required Vector3 ChamberSize { get; init; }

    [JsonIgnore]
    public Box Chamber => new(ChamberCenter, ChamberSize);

    public IEnumerable<string> Problems() =>
        Asteroid.Problems("asteroid")
            .Concat(Bite.Problems("bite"))
            .Concat(Outcrop.Problems("outcrop"))
            .Concat(TuningChecks.Positive("chamber_size", ChamberSize));

    /// <summary>
    /// A box that holds all of the bite above <paramref name="floor"/>, a height in metres in the bay's frame, and
    /// none of it below. Digging away only the bite inside this box gives the crater a flat floor at that height.
    /// </summary>
    public Box AboveFloor(float floor)
    {
        var reach = Bite.Reach;
        var top = Bite.Center.Y + reach.Y;
        var center = new Vector3(Bite.Center.X, (top + floor) / 2, Bite.Center.Z);
        return new Box(center, new Vector3(2 * reach.X, top - floor, 2 * reach.Z));
    }
}
