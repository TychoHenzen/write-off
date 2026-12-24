namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// How gently the skin changes its reach from one module to the next. A maker asks for a ramp at least so long, or so
/// large a share of the shorter module, and the skin takes the slope that gives every change that length.
/// </summary>
internal static class Ramps
{
    // A change smaller than this is rounding, and would ask for a ramp far longer than any module.
    private const float Smallest = 0.05f;

    /// <summary>
    /// How many metres along the ship the reach takes to change by one metre: the maker's slope run, or more where a
    /// change between neighbours is small enough that the slope run would ramp it over too short a length.
    /// </summary>
    public static float Run(IReadOnlyList<Plateau> modules, SkinTunables skin)
    {
        var (length, share) = (skin.RampLength ?? 0, skin.RampShare ?? 0);
        var needed = modules.Zip(modules.Skip(1))
            .Select(pair => (Change: Math.Abs(pair.First.Level - pair.Second.Level), Shorter: Shorter(pair)))
            .Where(each => each.Change > Smallest)
            .Select(each => Math.Max(length, share * each.Shorter) / each.Change);
        return needed.Append(skin.SlopeRun).Max();
    }

    private static float Shorter((Plateau First, Plateau Second) pair) =>
        Math.Min(pair.First.To - pair.First.From, pair.Second.To - pair.Second.From);
}
