using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Sorting;

namespace WriteOff.Game.Bay;

/// <summary>The signs over the drop points, one each in the sorting file's order, and what they read.</summary>
public sealed class DropSigns
{
    private readonly List<Label3D> _signs = [];
    private Stockroom _stored = Stockroom.Empty;

    /// <summary>The reports the signs read.</summary>
    public IReadOnlyList<DropReport> Reports { get; private set; } = [];

    /// <summary>Makes the sign of <paramref name="point"/>, for the caller to add to the drop points' node.</summary>
    public Label3D Add(DropPoint point)
    {
        _signs.Add(DropPointNodes.Sign(point));
        return _signs[^1];
    }

    /// <summary>
    /// Writes each of <paramref name="reports"/> on its sign, and the lines for what <paramref name="stored"/> holds.
    /// </summary>
    // A sign whose report and store are the same objects as last time already reads them, so only a change is written.
    public void Show(IReadOnlyList<DropReport> reports, Stockroom stored)
    {
        for (var index = 0; index < _signs.Count; index++)
        {
            if (Changed(index, reports, stored))
            {
                var report = reports[index];
                _signs[index].Text = string.Join('\n', stored.LinesAt(report.Point).Prepend(report.Text));
            }
        }

        Reports = reports;
        _stored = stored;
    }

    private bool Changed(int index, IReadOnlyList<DropReport> reports, Stockroom stored) =>
        !ReferenceEquals(_stored, stored) || index >= Reports.Count || !ReferenceEquals(Reports[index], reports[index]);
}
