using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>The station jaws that hold the keel: a pedestal up from the floor and a cheek on each side.</summary>
public sealed record JawsLayout
{
    /// <summary>The pedestal's width across the keel, in metres.</summary>
    public required float Width { get; init; }

    /// <summary>How much of the keel's length the jaws grip, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>Each cheek's thickness beside the keel, in metres.</summary>
    public required float CheekThickness { get; init; }

    /// <summary>The pedestal, then the cheek on the keel's -X side, then the one on its +X side.</summary>
    /// <param name="keel">The keel's bounds, in metres in the bay's frame.</param>
    /// <param name="floor">The height of the bay floor, in metres.</param>
    /// <exception cref="ArgumentException">The keel does not clear the floor.</exception>
    public IReadOnlyList<Box> Clamp(Box keel, float floor)
    {
        var bottom = keel.Center.Y - (keel.Size.Y / 2);
        if (bottom <= floor)
        {
            throw new ArgumentException("The keel must sit above the bay floor for the jaws to reach it.");
        }

        var pedestal = new Box(
            new Vector3(keel.Center.X, (floor + bottom) / 2, keel.Center.Z),
            new Vector3(Width, bottom - floor, Length));
        var offset = Vector3.UnitX * (keel.Size.X + CheekThickness) / 2;
        var cheek = new Vector3(CheekThickness, keel.Size.Y, Length);
        return [pedestal, new Box(keel.Center - offset, cheek), new Box(keel.Center + offset, cheek)];
    }

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive("jaws.width", Width)
            .Concat(TuningChecks.Positive("jaws.length", Length))
            .Concat(TuningChecks.Positive("jaws.cheek_thickness", CheekThickness));
}
