using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The size and contents of one kind of module.</summary>
public sealed record ModuleTunables
{
    /// <summary>The module's share of the ship's length, against the shares of the other modules.</summary>
    public required float LengthShare { get; init; }

    /// <summary>How many stretches of plating the module has between its end walls.</summary>
    public required int Bays { get; init; }

    /// <summary>Between the middles of the posts on either side, in metres.</summary>
    public required float Width { get; init; }

    /// <summary>The height of the middle of the roof beams in the ship's frame, in metres.</summary>
    public required float Roof { get; init; }

    /// <summary>The open channels in the deck, or none.</summary>
    public TrenchTunables? Trench { get; init; }

    /// <summary>What stands in the module.</summary>
    public required IReadOnlyList<PropTunables> Props { get; init; }

    // How far the module's own machinery sticks out behind its rear wall, in metres.
    internal float SternDepth =>
        Props.Where(prop => prop.Mount == PropMount.Stern).Select(prop => prop.Size.Z).DefaultIfEmpty(0).Max();

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.length_share", LengthShare)
            .Concat(TuningChecks.Positive($"{name}.bays", Bays))
            .Concat(TuningChecks.Positive($"{name}.width", Width))
            .Concat(Trench?.Problems($"{name}.trench") ?? [])
            .Concat(Props.SelectMany((prop, index) => prop.Problems($"{name}.props[{index}]")));
}
