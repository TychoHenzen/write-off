namespace WriteOff.Core.Generation;

/// <summary>How each maker builds.</summary>
public sealed record MakerSetTunables
{
    public required MakerTunables HalvorsenYards { get; init; }

    public required MakerTunables MeridianKinetic { get; init; }

    internal float WidestFrame => MathF.Max(HalvorsenYards.FrameSize, MeridianKinetic.FrameSize);

    internal float ThinnestFrame => MathF.Min(HalvorsenYards.FrameSize, MeridianKinetic.FrameSize);

    internal MakerTunables For(ShipMaker maker) =>
        maker == ShipMaker.HalvorsenYards ? HalvorsenYards : MeridianKinetic;

    internal IEnumerable<string> Problems() =>
        HalvorsenYards.Problems("makers.halvorsen_yards")
            .Concat(MeridianKinetic.Problems("makers.meridian_kinetic"))
            .Concat(HalvorsenYards.Skin.SlabProblems("makers.halvorsen_yards.skin"))
            .Concat(MeridianKinetic.Skin.TubeProblems("makers.meridian_kinetic.skin"));
}
