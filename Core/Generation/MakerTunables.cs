using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>How heavily one maker builds.</summary>
public sealed record MakerTunables
{
    /// <summary>The width and height of a frame's cross-section, in metres.</summary>
    public required float FrameSize { get; init; }

    /// <summary>In kilograms per metre of frame.</summary>
    public required double FrameMassPerMetre { get; init; }

    /// <summary>In kilograms per square metre of plate.</summary>
    public required double PlateMassPerSquareMetre { get; init; }

    /// <summary>The shape family of the skin that wraps its ships.</summary>
    public required HullShape Hull { get; init; }

    /// <summary>The skin that wraps its ships.</summary>
    public required SkinTunables Skin { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.frame_size", FrameSize)
            .Concat(TuningChecks.Positive($"{name}.frame_mass_per_metre", FrameMassPerMetre))
            .Concat(TuningChecks.Positive($"{name}.plate_mass_per_square_metre", PlateMassPerSquareMetre))
            .Concat(Skin.Problems($"{name}.skin"))
            .Concat(Hull == HullShape.Slab
                ? Skin.SlabProblems($"{name}.skin")
                : Skin.TubeProblems($"{name}.skin"));
}
