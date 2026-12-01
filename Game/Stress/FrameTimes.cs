using System;
using System.Collections.Generic;
using System.Linq;

namespace WriteOff.Game.Stress;

/// <summary>What a run of frames cost: each whole frame, and the scripts within it, in milliseconds.</summary>
public sealed class FrameTimes
{
    private readonly List<double> _frames = [];
    private readonly List<double> _scripts = [];

    /// <summary>Notes one frame.</summary>
    public void Add(double frame, double scripts)
    {
        _frames.Add(frame);
        _scripts.Add(scripts);
    }

    /// <summary>The frames' median, 95th percentile and the scripts' median, as table cells.</summary>
    public string Cells() => FormattableString.Invariant(
        $"{Percentile(_frames, 0.5):F2} | {Percentile(_frames, 0.95):F2} | {Percentile(_scripts, 0.5):F2}");

    // The smallest value at least this share of the values are at or below.
    private static double Percentile(List<double> values, double share)
    {
        var sorted = values.Order().ToList();
        return sorted[(int)Math.Ceiling(share * sorted.Count) - 1];
    }
}
