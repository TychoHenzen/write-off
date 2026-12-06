using System.Collections.Generic;
using Godot;
using WriteOff.Core.Sorting;

namespace WriteOff.Game.Bay;

/// <summary>The signs over the drop points, one each in the sorting file's order, and what they read.</summary>
public sealed class DropSigns
{
    private readonly List<Label3D> _signs = [];

    /// <summary>The reports the signs read.</summary>
    public IReadOnlyList<DropReport> Reports { get; private set; } = [];

    /// <summary>Makes the sign of <paramref name="point"/>, for the caller to add to the drop points' node.</summary>
    public Label3D Add(DropPoint point)
    {
        _signs.Add(DropPointNodes.Sign(point));
        return _signs[^1];
    }

    /// <summary>Writes each of <paramref name="reports"/> on its sign.</summary>
    // A sign whose report is the same object as last time already reads it, so only a changed report is written.
    public void Show(IReadOnlyList<DropReport> reports)
    {
        for (var index = 0; index < _signs.Count; index++)
        {
            if (index >= Reports.Count || !ReferenceEquals(Reports[index], reports[index]))
            {
                _signs[index].Text = reports[index].Text;
            }
        }

        Reports = reports;
    }
}
