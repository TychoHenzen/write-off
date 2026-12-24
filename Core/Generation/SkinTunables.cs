using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>How one maker shapes the skin of its ship: one hull, a nose, a closed stern and bells.</summary>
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

    /// <summary>The leg of the slanted slabs along the roof of a slab hull's section, in metres.</summary>
    public float? Chamfer { get; init; }

    /// <summary>The leg of the slanted slabs along the floor of a slab hull's section, in metres.</summary>
    public float? BottomChamfer { get; init; }

    /// <summary>How many slabs go round a tube hull's section. Tube hulls only.</summary>
    public int? Sides { get; init; }

    /// <summary>How square a tube hull's section is: 2 is an ellipse and more is squarer. Tube hulls only.</summary>
    public float? Roundness { get; init; }

    /// <summary>The nose's length as a share of the length of the run of modules it caps.</summary>
    public required float NoseShare { get; init; }

    /// <summary>The nose's rings from the bow back, the last one the blunt tip.</summary>
    public required IReadOnlyList<NoseRing> Nose { get; init; }

    /// <summary>The metres of ship the skin takes to change its reach by one metre: 1.73 is 30 degrees.</summary>
    public required float SlopeRun { get; init; }

    /// <summary>
    /// The fewest metres of ship that the skin takes to change its reach from one module to the next. Left out, it
    /// takes only what its slope run needs.
    /// </summary>
    public float? RampLength { get; init; }

    /// <summary>
    /// The share of the shorter of two neighbouring modules that the skin takes to change its reach from one to the
    /// other, when that is longer than the ramp length. Left out, it adds nothing.
    /// </summary>
    public float? RampShare { get; init; }

    /// <summary>The size of the plate that closes the stern, as a share of the stern's section.</summary>
    public required float SternScale { get; init; }

    /// <summary>How much the skin swells at a joint, as a share of the hull beside it. 1 is no bead.</summary>
    public required float JointScale { get; init; }

    /// <summary>How far each side of a joint's flat the bead takes to fall back to the hull, in metres.</summary>
    public required float JointReach { get; init; }

    /// <summary>How far each side of a joint the bead stays at its full size, in metres. Zero for a peak.</summary>
    public required float JointFlat { get; init; }

    /// <summary>The engine bells behind the stern.</summary>
    public required BellTunables Bell { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.thickness", Thickness)
            .Concat(TuningChecks.Positive($"{name}.mass_per_square_metre", MassPerSquareMetre))
            .Concat(TuningChecks.Positive($"{name}.side_reach", SideReach))
            .Concat(TuningChecks.Positive($"{name}.crown", Crown))
            .Concat(TuningChecks.Positive($"{name}.nose_share", NoseShare))
            .Concat(TuningChecks.Positive($"{name}.slope_run", SlopeRun))
            .Concat(TuningChecks.Positive($"{name}.stern_scale", SternScale))
            .Concat(TuningChecks.Positive($"{name}.joint_scale", JointScale))
            .Concat(TuningChecks.Positive($"{name}.joint_reach", JointReach))
            .Concat(Flat(name))
            .Concat(Ramp(name))
            .Concat(Bell.Problems($"{name}.bell"))
            .Concat(Nose.SelectMany((ring, at) => RingProblems($"{name}.nose[{at}]", ring)))
            .Concat(Nose.Count > 0 ? [] : [$"{name}.nose needs at least one ring"]);

    /// <summary>The problems with a skin that a slab hull is built from.</summary>
    internal IEnumerable<string> SlabProblems(string name) =>
        TuningChecks.Positive($"{name}.chamfer", Chamfer ?? 0)
            .Concat(TuningChecks.Positive($"{name}.bottom_chamfer", BottomChamfer ?? 0));

    /// <summary>The problems with a skin that a tube hull is built from.</summary>
    internal IEnumerable<string> TubeProblems(string name) =>
        TuningChecks.Positive($"{name}.sides", (Sides ?? 0) - 2)
            .Concat(TuningChecks.Positive($"{name}.roundness", Roundness ?? 0));

    private static IEnumerable<string> RingProblems(string name, NoseRing ring) =>
        TuningChecks.Positive($"{name}.along", ring.Along)
            .Concat(TuningChecks.Positive($"{name}.scale", ring.Scale));

    private IEnumerable<string> Ramp(string name) =>
        (RampLength ?? 0) >= 0 && (RampShare ?? 0) >= 0 ? [] : [$"{name}.ramp_length and ramp_share must be 0 or more"];

    private IEnumerable<string> Flat(string name) =>
        JointFlat >= 0 ? [] : [$"{name}.joint_flat must be 0 or more"];
}
