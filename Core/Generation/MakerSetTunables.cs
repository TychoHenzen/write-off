namespace WriteOff.Core.Generation;

/// <summary>How each maker builds.</summary>
public sealed record MakerSetTunables
{
    public required MakerTunables HalvorsenYards { get; init; }

    public required MakerTunables MeridianKinetic { get; init; }

    public required MakerTunables CorvaneHaulage { get; init; }

    public required MakerTunables SatoBrandt { get; init; }

    internal float WidestFrame => All.Max(entry => entry.Value.FrameSize);

    internal float ThinnestFrame => All.Min(entry => entry.Value.FrameSize);

    private IReadOnlyList<KeyValuePair<string, MakerTunables>> All =>
    [
        new("halvorsen_yards", HalvorsenYards),
        new("meridian_kinetic", MeridianKinetic),
        new("corvane_haulage", CorvaneHaulage),
        new("sato_brandt", SatoBrandt),
    ];

    internal MakerTunables For(ShipMaker maker) => maker switch
    {
        ShipMaker.HalvorsenYards => HalvorsenYards,
        ShipMaker.MeridianKinetic => MeridianKinetic,
        ShipMaker.CorvaneHaulage => CorvaneHaulage,
        _ => SatoBrandt,
    };

    internal IEnumerable<string> Problems() =>
        All.SelectMany(entry => entry.Value.Problems($"makers.{entry.Key}"));
}
