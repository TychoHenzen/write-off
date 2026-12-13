using System.Collections.Generic;
using Godot;
using WriteOff.Core.Scanning;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// Draws the wreck's silhouette on the long-range panel, one square per cell: the sure hull solid, and the edge the
/// scan is unsure of faint, so the drawing shows its error bars.
/// </summary>
public partial class SilhouetteView : Control
{
    private IReadOnlyList<IReadOnlyList<SilhouetteCell>> _rows = [];

    /// <summary>The side of one cell on the screen, in pixels, unless the wreck is too long for that to fit.</summary>
    [Export]
    public float CellPixels { get; set; } = 5;

    /// <summary>How wide the drawing may be, in pixels.</summary>
    [Export]
    public float MaxWidth { get; set; } = 396;

    /// <summary>The colour of the cells that are hull for sure.</summary>
    [Export]
    public Color Hull { get; set; } = new(0.35f, 0.8f, 1f, 0.95f);

    /// <summary>The colour of the cells that may or may not be hull.</summary>
    [Export]
    public Color Maybe { get; set; } = new(0.35f, 0.8f, 1f, 0.3f);

    private float Cell => _rows.Count == 0 ? CellPixels : Mathf.Min(CellPixels, MaxWidth / _rows[0].Count);

    /// <summary>Draws <paramref name="silhouette"/> in place of the last one.</summary>
    public void Trace(Silhouette silhouette)
    {
        _rows = silhouette.Rows;
        CustomMinimumSize = new Vector2(_rows[0].Count, _rows.Count) * Cell;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var cell = Cell;
        for (var row = 0; row < _rows.Count; row++)
        {
            for (var column = 0; column < _rows[row].Count; column++)
            {
                // A pixel's gap between cells keeps the grid readable as a scan rather than a picture.
                var square = new Rect2(new Vector2(column, row) * cell, new Vector2(cell - 1, cell - 1));
                DrawRect(square, ColorOf(_rows[row][column]));
            }
        }
    }

    private Color ColorOf(SilhouetteCell cell) => cell switch
    {
        SilhouetteCell.Hull => Hull,
        SilhouetteCell.Maybe => Maybe,
        _ => Colors.Transparent,
    };
}
