namespace WriteOff.Core.Generation.Hull;

/// <summary>One module's stretch along the ship, and how far out the skin has to reach on one side of it.</summary>
/// <param name="From">Where the stretch starts along Z, in metres.</param>
/// <param name="To">Where it ends, in metres.</param>
/// <param name="Level">How far out its plating reaches on this side, in metres.</param>
internal readonly record struct Plateau(float From, float To, float Level);

/// <summary>
/// How far out the skin reaches on one side of its section along a run: the smallest reach that holds every module,
/// never falls between two modules that reach farther, and never changes faster than one metre in <c>run</c> metres,
/// so a change of reach slopes over the narrower module and never steps at the joint.
/// </summary>
internal sealed class Reach
{
    // How far either side of a place the rate of change is read, in metres.
    private const float Probe = 0.002f;

    private readonly IReadOnlyList<Plateau> _plateaus;
    private readonly float _run;

    /// <param name="modules">The modules front to back.</param>
    /// <param name="run">How many metres along the ship the reach takes to change by one metre.</param>
    public Reach(IReadOnlyList<Plateau> modules, float run)
    {
        _plateaus = Filled(modules);
        _run = run;
    }

    /// <summary>How far out the skin reaches at <paramref name="z"/>.</summary>
    public float At(float z) => _plateaus.Max(each => each.Level - (Gap(each, z) / _run));

    /// <summary>The places where the reach changes its rate of change, the run's two ends included.</summary>
    public IEnumerable<float> Breaks() =>
        _plateaus.SelectMany(each => new[] { each.From, each.To }).Concat(Crossings()).Where(Bends);

    // A valley between two modules that reach farther is filled to the lower of the two heights beside it.
    private static List<Plateau> Filled(IReadOnlyList<Plateau> modules)
    {
        var levels = modules.Select(each => each.Level).ToList();
        return [.. modules.Select((each, at) =>
            each with { Level = Math.Min(levels.Take(at + 1).Max(), levels.Skip(at).Max()) })];
    }

    private static float Gap(Plateau plateau, float z) => Math.Max(0, Math.Max(plateau.From - z, z - plateau.To));

    // Whether the reach changes at a different rate just behind this place than just ahead of it.
    private bool Bends(float z) => Math.Abs(At(z + Probe) - (2 * At(z)) + At(z - Probe)) > 1e-4f;

    private IEnumerable<float> Crossings() =>
        _plateaus.SelectMany(first => _plateaus.SelectMany(second => Between(first, second)));

    // Where the slope that leaves <paramref name="first"/> meets the top of <paramref name="second"/>, or the slope
    // that leaves <paramref name="second"/> from the other side.
    private IEnumerable<float> Between(Plateau first, Plateau second)
    {
        var drop = (first.Level - second.Level) * _run;
        if (drop > 0)
        {
            yield return first.To + drop;
            yield return first.From - drop;
        }

        var meet = (drop + first.To + second.From) / 2;
        if (first.To <= meet && meet <= second.From)
        {
            yield return meet;
        }
    }
}
