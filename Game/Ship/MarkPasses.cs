using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// What is drawn over parts for the marks of the ship's past: one pass for each mark that has a material, chained
/// through <see cref="Material.NextPass"/>. Each pass is a copy of its mark's material named after the mark, so
/// chaining it never changes what another part wears, and parts that carry the same marks share one chain.
/// </summary>
// ASSUMPTION: Godot does not draw a chain of passes in its order, so each mark's material sets by its render priority
// which mark lies over which.
public sealed class MarkPasses
{
    private readonly Godot.Collections.Dictionary<string, Material> _marks;
    private readonly Dictionary<string, Material> _chains = new(StringComparer.Ordinal);

    /// <param name="marks">The material of each mark, by mark, such as <c>Scorched</c>.</param>
    public MarkPasses(Godot.Collections.Dictionary<string, Material> marks)
    {
        _marks = marks;
    }

    /// <summary>
    /// The chain that draws each of <paramref name="marks"/> that has a material, in their order, or null when none
    /// has one.
    /// </summary>
    public Material? For(IEnumerable<string> marks)
    {
        var drawn = marks.Where(_marks.ContainsKey).Distinct().ToList();
        if (drawn.Count == 0)
        {
            return null;
        }

        var key = string.Join(' ', drawn);
        if (!_chains.TryGetValue(key, out var chain))
        {
            chain = drawn.AsEnumerable().Reverse().Aggregate<string, Material?>(null, Pass)!;
            _chains[key] = chain;
        }

        return chain;
    }

    /// <summary>The mark each pass of <paramref name="overlay"/> draws, in the order of its passes.</summary>
    public static IEnumerable<string> Drawn(Material? overlay)
    {
        for (var pass = overlay; pass is not null; pass = pass.NextPass)
        {
            yield return pass.ResourceName;
        }
    }

    private Material Pass(Material? next, string mark)
    {
        var pass = (Material)_marks[mark].Duplicate();
        pass.ResourceName = mark;
        pass.NextPass = next;
        return pass;
    }
}
