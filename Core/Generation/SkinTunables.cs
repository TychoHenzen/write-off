using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// How one maker shapes the skin that wraps its ship: one hull over every module, narrowing to a nose at the bow, with
/// a bell round each engine at the stern.
/// </summary>
public sealed record SkinTunables
{
    /// <summary>How thick the skin's slabs are, in metres.</summary>
    public required float Thickness { get; init; }

    /// <summary>The mass of a slab for each square metre of its face, in kilograms. The skin is a fairing.</summary>
    public required double MassPerSquareMetre { get; init; }

    /// <summary>How far the skin stands out from the side plates, in metres.</summary>
    public required float SideReach { get; init; }

    /// <summary>How far the skin stands above the roof and below the floor beams, in metres.</summary>
    public required float Crown { get; init; }

    /// <summary>The leg of the slanted slabs at the corners of a slab hull's section, in metres.</summary>
    public float? Chamfer { get; init; }

    /// <summary>How many slabs go round a tube hull's section. Tube hulls only.</summary>
    public int? Sides { get; init; }

    /// <summary>How square a tube hull's section is: 2 is an ellipse and more is squarer. Tube hulls only.</summary>
    public float? Roundness { get; init; }

    /// <summary>The nose's length as a share of the length of the run of modules it caps.</summary>
    public required float NoseShare { get; init; }

    /// <summary>The nose's rings from the bow back, the last one the blunt tip.</summary>
    public required IReadOnlyList<NoseRing> Nose { get; init; }

    /// <summary>How much bigger than the larger of two modules the skin is at the joint between them.</summary>
    public required float JointScale { get; init; }

    /// <summary>How far each side of a joint the skin takes to rise to the joint's size, in metres.</summary>
    public required float JointReach { get; init; }

    /// <summary>How far each side of a joint the skin stays at the joint's size, in metres. Zero for a peak.</summary>
    public required float JointFlat { get; init; }

    /// <summary>How long the bell round an engine is, in metres.</summary>
    public required float BellLength { get; init; }

    /// <summary>The bell's mouth as a share of the engine's width.</summary>
    public required float BellFlare { get; init; }

    /// <summary>How many slabs go round a bell, an even number.</summary>
    public required int BellSides { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.thickness", Thickness)
            .Concat(TuningChecks.Positive($"{name}.mass_per_square_metre", MassPerSquareMetre))
            .Concat(TuningChecks.Positive($"{name}.side_reach", SideReach))
            .Concat(TuningChecks.Positive($"{name}.crown", Crown))
            .Concat(TuningChecks.Positive($"{name}.nose_share", NoseShare))
            .Concat(TuningChecks.Positive($"{name}.joint_scale", JointScale))
            .Concat(TuningChecks.Positive($"{name}.joint_reach", JointReach))
            .Concat(Flat(name))
            .Concat(TuningChecks.Positive($"{name}.bell_length", BellLength))
            .Concat(TuningChecks.Positive($"{name}.bell_flare", BellFlare))
            .Concat(Nose.SelectMany((ring, at) => RingProblems($"{name}.nose[{at}]", ring)))
            .Concat(Evenly(name))
            .Concat(Nose.Count > 0 ? [] : [$"{name}.nose needs at least one ring"]);

    /// <summary>The problems with a skin that a slab hull is built from.</summary>
    internal IEnumerable<string> SlabProblems(string name) =>
        TuningChecks.Positive($"{name}.chamfer", Chamfer ?? 0);

    /// <summary>The problems with a skin that a tube hull is built from.</summary>
    internal IEnumerable<string> TubeProblems(string name) =>
        TuningChecks.Positive($"{name}.sides", (Sides ?? 0) - 2)
            .Concat(TuningChecks.Positive($"{name}.roundness", Roundness ?? 0));

    private static IEnumerable<string> RingProblems(string name, NoseRing ring) =>
        TuningChecks.Positive($"{name}.along", ring.Along)
            .Concat(TuningChecks.Positive($"{name}.scale", ring.Scale));

    private IEnumerable<string> Flat(string name) =>
        JointFlat >= 0 ? [] : [$"{name}.joint_flat must be 0 or more"];

    private IEnumerable<string> Evenly(string name) =>
        BellSides > 2 && BellSides % 2 == 0 ? [] : [$"{name}.bell_sides must be an even number above 2"];
}
