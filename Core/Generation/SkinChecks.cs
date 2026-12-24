using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The checks of a skin's nose, joint beads and ramps, which only look at one skin's own numbers.</summary>
internal static class SkinChecks
{
    public static IEnumerable<string> Shape(string name, SkinTunables skin) =>
        Flat(name, skin)
            .Concat(Ramp(name, skin))
            .Concat(Perch(name, skin))
            .Concat(skin.Nose.SelectMany((ring, at) => RingProblems($"{name}.nose[{at}]", ring)))
            .Concat(skin.Nose.Count > 0 ? [] : [$"{name}.nose needs at least one ring"]);

    private static IEnumerable<string> RingProblems(string name, NoseRing ring) =>
        TuningChecks.Positive($"{name}.along", ring.Along)
            .Concat(TuningChecks.Positive($"{name}.scale", ring.Scale));

    private static IEnumerable<string> Ramp(string name, SkinTunables skin) =>
        (skin.RampLength ?? 0) >= 0 && (skin.RampShare ?? 0) >= 0
            ? []
            : [$"{name}.ramp_length and ramp_share must be 0 or more"];

    // A tube has a flat top only when its side count is a multiple of 4, and the canopy stands on that flat.
    private static IEnumerable<string> Perch(string name, SkinTunables skin) =>
        skin.Canopy is null || skin.Sides is null || skin.Sides % 4 == 0
            ? []
            : [$"{name}.canopy needs sides divisible by 4, so the tube has a flat top to stand it on"];

    private static IEnumerable<string> Flat(string name, SkinTunables skin) =>
        skin.JointFlat >= 0 ? [] : [$"{name}.joint_flat must be 0 or more"];
}
